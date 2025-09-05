using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;

namespace WinFormsApp0905
{
    public partial class Form1 : Form
    {
        // 請依環境調整連線字串
        private const string connectionString =
            "Data Source=KLINHAPY\\SQLEXPRESS;Initial Catalog=20250809hw2;Integrated Security=True;Encrypt=False";

        private readonly DataTable _dtFaculty = new();
        private readonly DataTable _dtStudent = new();
        private readonly DataTable _dtCourse = new();
        private readonly DataTable _dtEnroll = new();
        private readonly DataTable _dtLogin = new();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;

            // 圖片拖放/雙擊上傳（教職員與學生）
            picFaculty.AllowDrop = true;
            picFaculty.DragEnter += Pic_DragEnter;
            picFaculty.DragDrop  += Pic_DragDrop;
            picFaculty.DoubleClick += btnFUpload_Click;

            picStudent.AllowDrop = true;
            picStudent.DragEnter += Pic_DragEnter;
            picStudent.DragDrop  += Pic_DragDrop;
            picStudent.DoubleClick += btnSUpload_Click;
        }

        // 通用的拖放支援
        private void Pic_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
                ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Pic_DragDrop(object? sender, DragEventArgs e)
        {
            var files = e.Data?.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;

            var bytes = File.ReadAllBytes(files[0]);
            var pb = (PictureBox)sender!;
            pb.Image?.Dispose();
            pb.Image = BytesToImage(bytes);
            pb.Tag = bytes; // 儲存在 Tag，點「儲存」時會寫入 DB
        }

        // --------------- Form lifecycle ---------------
        private async void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                UseWaitCursor = true;

                await EnsureDatabaseAsync(); // 新增：若 DB 不存在則自動建立

                await LoadFacultyAsync();
                await LoadStudentAsync();
                await LoadCourseAsync();
                await LoadEnrollmentAsync();
                await LoadLoginAsync();

                if (dgvFaculty.Rows.Count > 0) dgvFaculty.Rows[0].Selected = true;
                if (dgvStudent.Rows.Count > 0) dgvStudent.Rows[0].Selected = true;
                if (dgvCourse.Rows.Count > 0) dgvCourse.Rows[0].Selected = true;
                if (dgvEnroll.Rows.Count > 0) dgvEnroll.Rows[0].Selected = true;
                if (dgvLogin.Rows.Count > 0) dgvLogin.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化載入失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // 將原本連到 LocalDB 的 EnsureDatabaseAsync 改為只在目前連線上檢查/建立必要結構
        private static async Task EnsureDatabaseAsync()
        {
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
-- Faculty
IF OBJECT_ID(N'dbo.Faculty', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Faculty(
        faculty_id nvarchar(50) NOT NULL PRIMARY KEY,
        faculty_name nvarchar(100) NULL,
        title nvarchar(100) NULL,
        office nvarchar(100) NULL,
        phone nvarchar(50) NULL,
        college nvarchar(100) NULL,
        email nvarchar(100) NULL
    );
END
IF COL_LENGTH('dbo.Faculty','fimage') IS NULL
    ALTER TABLE dbo.Faculty ADD fimage varbinary(max) NULL;

-- Student
IF OBJECT_ID(N'dbo.Student', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Student(
        student_id nvarchar(50) NOT NULL PRIMARY KEY,
        student_name nvarchar(100) NULL,
        gpa float NULL,
        credits int NULL,
        major nvarchar(100) NULL,
        schoolYear nvarchar(50) NULL,
        email nvarchar(100) NULL
    );
END
IF COL_LENGTH('dbo.Student','simage') IS NULL
    ALTER TABLE dbo.Student ADD simage varbinary(max) NULL;

-- 其他資料表（若需要）
IF OBJECT_ID(N'dbo.Course', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Course(
        course_id nvarchar(50) NOT NULL PRIMARY KEY,
        course nvarchar(200) NULL,
        credit int NULL,
        classroom nvarchar(100) NULL,
        schedule nvarchar(100) NULL,
        enrollment int NULL,
        faculty_id nvarchar(50) NULL
    );
END

IF OBJECT_ID(N'dbo.StudentCourse', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentCourse(
        s_course_id int NOT NULL PRIMARY KEY,
        student_id nvarchar(50) NULL,
        course_id nvarchar(50) NULL,
        credit int NULL,
        major nvarchar(100) NULL
    );
END

IF OBJECT_ID(N'dbo.LogIn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LogIn(
        user_name nvarchar(50) NOT NULL PRIMARY KEY,
        pass_word nvarchar(100) NULL,
        faculty_id nvarchar(50) NULL,
        student_id nvarchar(50) NULL
    );
END";
            await cmd.ExecuteNonQueryAsync();
        }

        // --------------- Faculty ---------------
        private async Task LoadFacultyAsync()
        {
            _dtFaculty.Clear();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(@"
                SELECT faculty_id, faculty_name, title, office, phone, college, email
                FROM dbo.Faculty
                ORDER BY faculty_id;", conn);
            using var da = new SqlDataAdapter(cmd);
            await conn.OpenAsync();
            da.Fill(_dtFaculty);
            dgvFaculty.DataSource = _dtFaculty;
        }

        private async Task<byte[]?> GetFacultyImageAsync(string facultyId)
        {
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("SELECT fimage FROM dbo.Faculty WHERE faculty_id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", facultyId);
            await conn.OpenAsync();
            var obj = await cmd.ExecuteScalarAsync();
            return obj is DBNull or null ? null : (byte[])obj;
        }

        private void dgvFaculty_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvFaculty.CurrentRow == null) return;
            var row = (dgvFaculty.CurrentRow.DataBoundItem as DataRowView)?.Row;
            if (row == null) return;

            txtFacultyId.Text = row["faculty_id"]?.ToString();
            txtFacultyName.Text = row["faculty_name"]?.ToString();
            txtFTitle.Text = row["title"]?.ToString();
            txtFOffice.Text = row["office"]?.ToString();
            txtFPhone.Text = row["phone"]?.ToString();
            txtFCollege.Text = row["college"]?.ToString();
            txtFEmail.Text = row["email"]?.ToString();

            _ = LoadFacultyImageToUIAsync(txtFacultyId.Text);
        }

        private async Task LoadFacultyImageToUIAsync(string facultyId)
        {
            try
            {
                var bytes = await GetFacultyImageAsync(facultyId);
                picFaculty.Image?.Dispose();
                picFaculty.Image = bytes == null ? null : BytesToImage(bytes);
                picFaculty.Tag = bytes; // 保留現有影像 bytes，供更新時使用
            }
            catch
            {
                // 若影像載入失敗，不影響其他欄位
                picFaculty.Image = null;
                picFaculty.Tag = null;
            }
        }

        private void btnFNew_Click(object sender, EventArgs e)
        {
            ClearFacultyForm();
            txtFacultyId.Focus();
        }

        private async void btnFRefresh_Click(object sender, EventArgs e)
        {
            await LoadFacultyAsync();
        }

        private void btnFUpload_Click(object sender, EventArgs e)
        {
            var bytes = SelectImageBytesViaDialog();
            if (bytes != null)
            {
                picFaculty.Image?.Dispose();
                picFaculty.Image = BytesToImage(bytes);
                picFaculty.Tag = bytes;
            }
        }

        private async void btnFSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyId.Text))
            {
                MessageBox.Show("faculty_id 不可為空。", "驗證", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UseWaitCursor = true;

                var id = txtFacultyId.Text.Trim();
                var name = NullIfEmpty(txtFacultyName.Text);
                var title = NullIfEmpty(txtFTitle.Text);
                var office = NullIfEmpty(txtFOffice.Text);
                var phone = NullIfEmpty(txtFPhone.Text);
                var college = NullIfEmpty(txtFCollege.Text);
                var email = NullIfEmpty(txtFEmail.Text);
                var img = picFaculty.Tag as byte[]; // 可能為 null

                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                // 判斷是否存在
                bool exists;
                using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo.Faculty WHERE faculty_id=@id;", conn))
                {
                    check.Parameters.AddWithValue("@id", id);
                    exists = Convert.ToInt32(await check.ExecuteScalarAsync() ?? 0) > 0;
                }

                if (exists)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE dbo.Faculty SET
                            faculty_name=@name, title=@title, office=@office, phone=@phone, college=@college, email=@mail,
                            fimage = @img
                        WHERE faculty_id=@id;", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@title", (object?)title ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@office", (object?)office ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", (object?)phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@college", (object?)college ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mail", (object?)email ?? DBNull.Value);
                    cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = (object?)img ?? DBNull.Value;
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO dbo.Faculty
                            (faculty_id, faculty_name, title, office, phone, college, email, fimage)
                        VALUES (@id, @name, @title, @office, @phone, @college, @mail, @img);", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@title", (object?)title ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@office", (object?)office ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", (object?)phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@college", (object?)college ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mail", (object?)email ?? DBNull.Value);
                    cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = (object?)img ?? DBNull.Value;
                    await cmd.ExecuteNonQueryAsync();
                }

                await LoadFacultyAsync();
                await SelectRowByKeyAsync(dgvFaculty, "faculty_id", id);
                MessageBox.Show("教職員資料已儲存。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"儲存失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void btnFDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyId.Text)) return;
            var id = txtFacultyId.Text.Trim();
            if (MessageBox.Show($"確定刪除 Faculty: {id} 嗎？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UseWaitCursor = true;
                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.Faculty WHERE faculty_id=@id;", conn);
                cmd.Parameters.AddWithValue("@id", id);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                await LoadFacultyAsync();
                ClearFacultyForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void ClearFacultyForm()
        {
            txtFacultyId.Clear();
            txtFacultyName.Clear();
            txtFTitle.Clear();
            txtFOffice.Clear();
            txtFPhone.Clear();
            txtFCollege.Clear();
            txtFEmail.Clear();
            picFaculty.Image?.Dispose();
            picFaculty.Image = null;
            picFaculty.Tag = null;
        }

        // --------------- Student ---------------
        private async Task LoadStudentAsync()
        {
            _dtStudent.Clear();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(@"
                SELECT student_id, student_name, gpa, credits, major, schoolYear, email
                FROM dbo.Student
                ORDER BY student_id;", conn);
            using var da = new SqlDataAdapter(cmd);
            await conn.OpenAsync();
            da.Fill(_dtStudent);
            dgvStudent.DataSource = _dtStudent;
        }

        private async Task<byte[]?> GetStudentImageAsync(string studentId)
        {
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("SELECT simage FROM dbo.Student WHERE student_id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", studentId);
            await conn.OpenAsync();
            var obj = await cmd.ExecuteScalarAsync();
            return obj is DBNull or null ? null : (byte[])obj;
        }

        private void dgvStudent_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvStudent.CurrentRow == null) return;
            var row = (dgvStudent.CurrentRow.DataBoundItem as DataRowView)?.Row;
            if (row == null) return;

            txtStudentId.Text = row["student_id"]?.ToString();
            txtStudentName.Text = row["student_name"]?.ToString();
            txtGpa.Text = row["gpa"]?.ToString();
            txtSCredits.Text = row["credits"]?.ToString();
            txtSMajor.Text = row["major"]?.ToString();
            txtSchoolYear.Text = row["schoolYear"]?.ToString();
            txtSEmail.Text = row["email"]?.ToString();

            _ = LoadStudentImageToUIAsync(txtStudentId.Text);
        }

        private async Task LoadStudentImageToUIAsync(string studentId)
        {
            try
            {
                var bytes = await GetStudentImageAsync(studentId);
                picStudent.Image?.Dispose();
                picStudent.Image = bytes == null ? null : BytesToImage(bytes);
                picStudent.Tag = bytes;
            }
            catch
            {
                picStudent.Image = null;
                picStudent.Tag = null;
            }
        }

        private void btnSNew_Click(object sender, EventArgs e)
        {
            ClearStudentForm();
            txtStudentId.Focus();
        }

        private async void btnSRefresh_Click(object sender, EventArgs e)
        {
            await LoadStudentAsync();
        }

        private void btnSUpload_Click(object sender, EventArgs e)
        {
            var bytes = SelectImageBytesViaDialog();
            if (bytes != null)
            {
                picStudent.Image?.Dispose();
                picStudent.Image = BytesToImage(bytes);
                picStudent.Tag = bytes;
            }
        }

        private async void btnSSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text))
            {
                MessageBox.Show("student_id 不可為空。", "驗證", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UseWaitCursor = true;

                var id = txtStudentId.Text.Trim();
                var name = NullIfEmpty(txtStudentName.Text);
                var gpa = ParseNullableDouble(txtGpa.Text);
                var credits = ParseNullableInt(txtSCredits.Text);
                var major = NullIfEmpty(txtSMajor.Text);
                var schoolYear = NullIfEmpty(txtSchoolYear.Text);
                var email = NullIfEmpty(txtSEmail.Text);
                var img = picStudent.Tag as byte[];

                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                bool exists;
                using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo.Student WHERE student_id=@id;", conn))
                {
                    check.Parameters.AddWithValue("@id", id);
                    exists = Convert.ToInt32(await check.ExecuteScalarAsync() ?? 0) > 0;
                }

                if (exists)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE dbo.Student SET
                            student_name=@name, gpa=@gpa, credits=@credits, major=@major, schoolYear=@schoolYear, email=@mail,
                            simage=@img
                        WHERE student_id=@id;", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gpa", (object?)gpa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credits", (object?)credits ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@major", (object?)major ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@schoolYear", (object?)schoolYear ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mail", (object?)email ?? DBNull.Value);
                    cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = (object?)img ?? DBNull.Value;
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO dbo.Student
                            (student_id, student_name, gpa, credits, major, schoolYear, email, simage)
                        VALUES (@id, @name, @gpa, @credits, @major, @schoolYear, @mail, @img);", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@gpa", (object?)gpa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credits", (object?)credits ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@major", (object?)major ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@schoolYear", (object?)schoolYear ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mail", (object?)email ?? DBNull.Value);
                    cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = (object?)img ?? DBNull.Value;
                    await cmd.ExecuteNonQueryAsync();
                }

                await LoadStudentAsync();
                await SelectRowByKeyAsync(dgvStudent, "student_id", id);
                MessageBox.Show("學生資料已儲存。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"儲存失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void btnSDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text)) return;
            var id = txtStudentId.Text.Trim();
            if (MessageBox.Show($"確定刪除 Student: {id} 嗎？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UseWaitCursor = true;
                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.Student WHERE student_id=@id;", conn);
                cmd.Parameters.AddWithValue("@id", id);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                await LoadStudentAsync();
                ClearStudentForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void ClearStudentForm()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtGpa.Clear();
            txtSCredits.Clear();
            txtSMajor.Clear();
            txtSchoolYear.Clear();
            txtSEmail.Clear();
            picStudent.Image?.Dispose();
            picStudent.Image = null;
            picStudent.Tag = null;
        }

        // --------------- Course ---------------
        private async Task LoadCourseAsync()
        {
            _dtCourse.Clear();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(@"
                SELECT course_id, course, credit, classroom, schedule, enrollment, faculty_id
                FROM dbo.Course
                ORDER BY course_id;", conn);
            using var da = new SqlDataAdapter(cmd);
            await conn.OpenAsync();
            da.Fill(_dtCourse);
            dgvCourse.DataSource = _dtCourse;
        }

        private void dgvCourse_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCourse.CurrentRow == null) return;
            var row = (dgvCourse.CurrentRow.DataBoundItem as DataRowView)?.Row;
            if (row == null) return;

            txtCourseId.Text = row["course_id"]?.ToString();
            txtCourseName.Text = row["course"]?.ToString();
            txtCourseCredit.Text = row["credit"]?.ToString();
            txtClassroom.Text = row["classroom"]?.ToString();
            txtSchedule.Text = row["schedule"]?.ToString();
            txtEnrollment.Text = row["enrollment"]?.ToString();
            txtCourseFacultyId.Text = row["faculty_id"]?.ToString();
        }

        private void btnCNew_Click(object sender, EventArgs e)
        {
            txtCourseId.Clear();
            txtCourseName.Clear();
            txtCourseCredit.Clear();
            txtClassroom.Clear();
            txtSchedule.Clear();
            txtEnrollment.Clear();
            txtCourseFacultyId.Clear();
            txtCourseId.Focus();
        }

        private async void btnCRefresh_Click(object sender, EventArgs e)
        {
            await LoadCourseAsync();
        }

        private async void btnCSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseId.Text))
            {
                MessageBox.Show("course_id 不可為空。", "驗證", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UseWaitCursor = true;

                var id = txtCourseId.Text.Trim();
                var name = NullIfEmpty(txtCourseName.Text);
                var credit = ParseNullableInt(txtCourseCredit.Text);
                var classroom = NullIfEmpty(txtClassroom.Text);
                var schedule = NullIfEmpty(txtSchedule.Text);
                var enrollment = ParseNullableInt(txtEnrollment.Text);
                var facultyId = NullIfEmpty(txtCourseFacultyId.Text);

                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                bool exists;
                using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo.Course WHERE course_id=@id;", conn))
                {
                    check.Parameters.AddWithValue("@id", id);
                    exists = Convert.ToInt32(await check.ExecuteScalarAsync() ?? 0) > 0;
                }

                if (exists)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE dbo.Course SET
                            course=@course, credit=@credit, classroom=@classroom, schedule=@schedule, enrollment=@enroll, faculty_id=@fid
                        WHERE course_id=@id;", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@course", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credit", (object?)credit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@classroom", (object?)classroom ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@schedule", (object?)schedule ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@enroll", (object?)enrollment ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fid", (object?)facultyId ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO dbo.Course
                            (course_id, course, credit, classroom, schedule, enrollment, faculty_id)
                        VALUES (@id, @course, @credit, @classroom, @schedule, @enroll, @fid);", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@course", (object?)name ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credit", (object?)credit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@classroom", (object?)classroom ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@schedule", (object?)schedule ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@enroll", (object?)enrollment ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fid", (object?)facultyId ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }

                await LoadCourseAsync();
                await SelectRowByKeyAsync(dgvCourse, "course_id", id);
                MessageBox.Show("課程資料已儲存。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"儲存失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void btnCDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseId.Text)) return;
            var id = txtCourseId.Text.Trim();
            if (MessageBox.Show($"確定刪除 Course: {id} 嗎？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UseWaitCursor = true;
                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.Course WHERE course_id=@id;", conn);
                cmd.Parameters.AddWithValue("@id", id);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                await LoadCourseAsync();
                btnCNew_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // --------------- Enrollment (StudentCourse) ---------------
        private async Task LoadEnrollmentAsync()
        {
            _dtEnroll.Clear();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(@"
                SELECT s_course_id, student_id, course_id, credit, major
                FROM dbo.StudentCourse
                ORDER BY s_course_id;", conn);
            using var da = new SqlDataAdapter(cmd);
            await conn.OpenAsync();
            da.Fill(_dtEnroll);
            dgvEnroll.DataSource = _dtEnroll;
        }

        private void dgvEnroll_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEnroll.CurrentRow == null) return;
            var row = (dgvEnroll.CurrentRow.DataBoundItem as DataRowView)?.Row;
            if (row == null) return;

            txtSCId.Text = row["s_course_id"]?.ToString();
            txtSCStudentId.Text = row["student_id"]?.ToString();
            txtSCCourseId.Text = row["course_id"]?.ToString();
            txtSCCredit.Text = row["credit"]?.ToString();
            txtSCMajor.Text = row["major"]?.ToString();
        }

        private void btnENew_Click(object sender, EventArgs e)
        {
            txtSCId.Clear();
            txtSCStudentId.Clear();
            txtSCCourseId.Clear();
            txtSCCredit.Clear();
            txtSCMajor.Clear();
            txtSCId.Focus();
        }

        private async void btnERefresh_Click(object sender, EventArgs e)
        {
            await LoadEnrollmentAsync();
        }

        private async void btnESave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSCId.Text, out var pk))
            {
                MessageBox.Show("s_course_id 必須為整數。", "驗證", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UseWaitCursor = true;
                var sid = NullIfEmpty(txtSCStudentId.Text);
                var cid = NullIfEmpty(txtSCCourseId.Text);
                var credit = ParseNullableInt(txtSCCredit.Text);
                var major = NullIfEmpty(txtSCMajor.Text);

                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                bool exists;
                using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo.StudentCourse WHERE s_course_id=@id;", conn))
                {
                    check.Parameters.AddWithValue("@id", pk);
                    exists = Convert.ToInt32(await check.ExecuteScalarAsync() ?? 0) > 0;
                }

                if (exists)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE dbo.StudentCourse SET
                            student_id=@sid, course_id=@cid, credit=@credit, major=@major
                        WHERE s_course_id=@id;", conn);
                    cmd.Parameters.AddWithValue("@id", pk);
                    cmd.Parameters.AddWithValue("@sid", (object?)sid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cid", (object?)cid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credit", (object?)credit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@major", (object?)major ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO dbo.StudentCourse
                            (s_course_id, student_id, course_id, credit, major)
                        VALUES (@id, @sid, @cid, @credit, @major);", conn);
                    cmd.Parameters.AddWithValue("@id", pk);
                    cmd.Parameters.AddWithValue("@sid", (object?)sid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cid", (object?)cid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@credit", (object?)credit ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@major", (object?)major ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }

                await LoadEnrollmentAsync();
                await SelectRowByKeyAsync(dgvEnroll, "s_course_id", pk.ToString());
                MessageBox.Show("修課資料已儲存。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"儲存失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void btnEDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSCId.Text, out var pk)) return;
            if (MessageBox.Show($"確定刪除 StudentCourse: {pk} 嗎？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UseWaitCursor = true;
                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.StudentCourse WHERE s_course_id=@id;", conn);
                cmd.Parameters.AddWithValue("@id", pk);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                await LoadEnrollmentAsync();
                btnENew_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // --------------- Login ---------------
        private async Task LoadLoginAsync()
        {
            _dtLogin.Clear();
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(@"
                SELECT user_name, pass_word, faculty_id, student_id
                FROM dbo.LogIn
                ORDER BY user_name;", conn);
            using var da = new SqlDataAdapter(cmd);
            await conn.OpenAsync();
            da.Fill(_dtLogin);
            dgvLogin.DataSource = _dtLogin;
        }

        private void dgvLogin_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvLogin.CurrentRow == null) return;
            var row = (dgvLogin.CurrentRow.DataBoundItem as DataRowView)?.Row;
            if (row == null) return;

            txtUserName.Text = row["user_name"]?.ToString();
            txtPassword.Text = row["pass_word"]?.ToString();
            txtLoginFacultyId.Text = row["faculty_id"]?.ToString();
            txtLoginStudentId.Text = row["student_id"]?.ToString();
        }

        private void btnLNew_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtLoginFacultyId.Clear();
            txtLoginStudentId.Clear();
            txtUserName.Focus();
        }

        private async void btnLRefresh_Click(object sender, EventArgs e)
        {
            await LoadLoginAsync();
        }

        private async void btnLSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("user_name 不可為空。", "驗證", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UseWaitCursor = true;

                var uname = txtUserName.Text.Trim();
                var pwd = NullIfEmpty(txtPassword.Text);
                var fid = NullIfEmpty(txtLoginFacultyId.Text);
                var sid = NullIfEmpty(txtLoginStudentId.Text);

                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                bool exists;
                using (var check = new SqlCommand("SELECT COUNT(1) FROM dbo.LogIn WHERE user_name=@u;", conn))
                {
                    check.Parameters.AddWithValue("@u", uname);
                    exists = Convert.ToInt32(await check.ExecuteScalarAsync() ?? 0) > 0;
                }

                if (exists)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE dbo.LogIn SET
                            pass_word=@p, faculty_id=@fid, student_id=@sid
                        WHERE user_name=@u;", conn);
                    cmd.Parameters.AddWithValue("@u", uname);
                    cmd.Parameters.AddWithValue("@p", (object?)pwd ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fid", (object?)fid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sid", (object?)sid ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO dbo.LogIn
                            (user_name, pass_word, faculty_id, student_id)
                        VALUES (@u, @p, @fid, @sid);", conn);
                    cmd.Parameters.AddWithValue("@u", uname);
                    cmd.Parameters.AddWithValue("@p", (object?)pwd ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fid", (object?)fid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sid", (object?)sid ?? DBNull.Value);
                    await cmd.ExecuteNonQueryAsync();
                }

                await LoadLoginAsync();
                await SelectRowByKeyAsync(dgvLogin, "user_name", uname);
                MessageBox.Show("登入資料已儲存。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"儲存失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void btnLDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text)) return;
            var uname = txtUserName.Text.Trim();
            if (MessageBox.Show($"確定刪除 LogIn: {uname} 嗎？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UseWaitCursor = true;
                using var conn = new SqlConnection(connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.LogIn WHERE user_name=@u;", conn);
                cmd.Parameters.AddWithValue("@u", uname);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                await LoadLoginAsync();
                btnLNew_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刪除失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        // --------------- Helpers ---------------
        private static string? NullIfEmpty(string? s)
            => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        private static int? ParseNullableInt(string? s)
            => int.TryParse(s, out var v) ? v : null;

        private static double? ParseNullableDouble(string? s)
            => double.TryParse(s, out var v) ? v : null;

        private static byte[]? SelectImageBytesViaDialog()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "選擇照片",
                Filter = "影像檔|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = false,
                CheckFileExists = true
            };
            if (ofd.ShowDialog() != DialogResult.OK) return null;

            return File.ReadAllBytes(ofd.FileName);
        }

        private static Image BytesToImage(byte[] bytes)
        {
            using var ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }

        private static async Task SelectRowByKeyAsync(DataGridView grid, string keyColumn, string key)
        {
            await Task.Yield();
            foreach (DataGridViewRow r in grid.Rows)
            {
                if (r.DataBoundItem is DataRowView drv)
                {
                    var val = drv.Row[keyColumn]?.ToString();
                    if (string.Equals(val, key, StringComparison.OrdinalIgnoreCase))
                    {
                        r.Selected = true;
                        grid.CurrentCell = r.Cells[0];
                        grid.FirstDisplayedScrollingRowIndex = r.Index;
                        break;
                    }
                }
            }
        }
    }
}
