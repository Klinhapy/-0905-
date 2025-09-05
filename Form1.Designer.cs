namespace WinFormsApp0905
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // 共用控制項
        private TabControl tabMain;

        // Faculty
        private DataGridView dgvFaculty;
        private TextBox txtFacultyId;
        private TextBox txtFacultyName;
        private TextBox txtFTitle;
        private TextBox txtFOffice;
        private TextBox txtFPhone;
        private TextBox txtFCollege;
        private TextBox txtFEmail;
        private PictureBox picFaculty;
        private Button btnFNew;
        private Button btnFSave;
        private Button btnFDelete;
        private Button btnFUpload;
        private Button btnFRefresh;

        // Student
        private DataGridView dgvStudent;
        private TextBox txtStudentId;
        private TextBox txtStudentName;
        private TextBox txtGpa;
        private TextBox txtSCredits;
        private TextBox txtSMajor;
        private TextBox txtSchoolYear;
        private TextBox txtSEmail;
        private PictureBox picStudent;
        private Button btnSNew;
        private Button btnSSave;
        private Button btnSDelete;
        private Button btnSUpload;
        private Button btnSRefresh;

        // Course
        private DataGridView dgvCourse;
        private TextBox txtCourseId;
        private TextBox txtCourseName;
        private TextBox txtCourseCredit;
        private TextBox txtClassroom;
        private TextBox txtSchedule;
        private TextBox txtEnrollment;
        private TextBox txtCourseFacultyId;
        private Button btnCNew;
        private Button btnCSave;
        private Button btnCDelete;
        private Button btnCRefresh;

        // Enrollment
        private DataGridView dgvEnroll;
        private TextBox txtSCId;
        private TextBox txtSCStudentId;
        private TextBox txtSCCourseId;
        private TextBox txtSCCredit;
        private TextBox txtSCMajor;
        private Button btnENew;
        private Button btnESave;
        private Button btnEDelete;
        private Button btnERefresh;

        // Login
        private DataGridView dgvLogin;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private TextBox txtLoginFacultyId;
        private TextBox txtLoginStudentId;
        private Button btnLNew;
        private Button btnLSave;
        private Button btnLDelete;
        private Button btnLRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                picFaculty?.Image?.Dispose();
                picStudent?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();

            // Form
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Text = "學系資料管理系統";

            // TabControl
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(tabMain);

            // Create tabs
            var tabFaculty = new TabPage("教職員");
            var tabStudent = new TabPage("學生");
            var tabCourse = new TabPage("課程");
            var tabEnroll = new TabPage("修課");
            var tabLogin = new TabPage("登入");

            tabMain.TabPages.AddRange(new[] { tabFaculty, tabStudent, tabCourse, tabEnroll, tabLogin });

            // Faculty layout
            {
                var split = new SplitContainer
                {
                    Dock = DockStyle.Fill,
                    SplitterDistance = 520
                };
                tabFaculty.Controls.Add(split);

                dgvFaculty = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                dgvFaculty.SelectionChanged += dgvFaculty_SelectionChanged;
                split.Panel1.Controls.Add(dgvFaculty);

                var right = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                split.Panel2.Controls.Add(right);

                var lblId = new Label { Text = "faculty_id", Location = new Point(12, 16), AutoSize = true };
                txtFacultyId = new TextBox { Location = new Point(120, 12), Width = 220 };  

                var lblName = new Label { Text = "faculty_name", Location = new Point(12, 52), AutoSize = true };
                txtFacultyName = new TextBox { Location = new Point(120, 48), Width = 220 };

                var lblTitle = new Label { Text = "title", Location = new Point(12, 88), AutoSize = true };
                txtFTitle = new TextBox { Location = new Point(120, 84), Width = 220 };

                var lblOffice = new Label { Text = "office", Location = new Point(12, 124), AutoSize = true };
                txtFOffice = new TextBox { Location = new Point(120, 120), Width = 220 };

                var lblPhone = new Label { Text = "phone", Location = new Point(12, 160), AutoSize = true };
                txtFPhone = new TextBox { Location = new Point(120, 156), Width = 220 };

                var lblCollege = new Label { Text = "college", Location = new Point(12, 196), AutoSize = true };
                txtFCollege = new TextBox { Location = new Point(120, 192), Width = 220 };

                var lblEmail = new Label { Text = "email", Location = new Point(12, 232), AutoSize = true };
                txtFEmail = new TextBox { Location = new Point(120, 228), Width = 220 };

                var lblPhoto = new Label { Text = "照片", Location = new Point(370, 16), AutoSize = true };
                picFaculty = new PictureBox
                {
                    Location = new Point(370, 40),
                    Size = new Size(200, 200),
                    BorderStyle = BorderStyle.FixedSingle,
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                btnFUpload = new Button { Text = "上傳照片", Location = new Point(370, 250), Width = 200 };
                btnFUpload.Click += btnFUpload_Click;

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(8)
                };
                btnFRefresh = new Button { Text = "重新整理", Width = 100 };
                btnFDelete = new Button { Text = "刪除", Width = 100 };
                btnFSave = new Button { Text = "儲存", Width = 100 };
                btnFNew = new Button { Text = "新增/清除", Width = 100 };

                btnFRefresh.Click += btnFRefresh_Click;
                btnFDelete.Click += btnFDelete_Click;
                btnFSave.Click += btnFSave_Click;
                btnFNew.Click += btnFNew_Click;

                flow.Controls.AddRange(new Control[] { btnFRefresh, btnFDelete, btnFSave, btnFNew });
                right.Controls.AddRange(new Control[]
                {
                    lblId, txtFacultyId, lblName, txtFacultyName, lblTitle, txtFTitle, lblOffice, txtFOffice,
                    lblPhone, txtFPhone, lblCollege, txtFCollege, lblEmail, txtFEmail, lblPhoto, picFaculty, btnFUpload, flow
                });
                flow.BringToFront();
            }

            // Student layout
            {
                var split = new SplitContainer
                {
                    Dock = DockStyle.Fill,
                    SplitterDistance = 520
                };
                tabStudent.Controls.Add(split);

                dgvStudent = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                dgvStudent.SelectionChanged += dgvStudent_SelectionChanged;
                split.Panel1.Controls.Add(dgvStudent);

                var right = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                split.Panel2.Controls.Add(right);

                var y = 16;
                int gap = 36;

                var lblId = new Label { Text = "student_id", Location = new Point(12, y), AutoSize = true };
                txtStudentId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblName = new Label { Text = "student_name", Location = new Point(12, y), AutoSize = true };
                txtStudentName = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblGpa = new Label { Text = "gpa", Location = new Point(12, y), AutoSize = true };
                txtGpa = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblCredits = new Label { Text = "credits", Location = new Point(12, y), AutoSize = true };
                txtSCredits = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblMajor = new Label { Text = "major", Location = new Point(12, y), AutoSize = true };
                txtSMajor = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblYear = new Label { Text = "schoolYear", Location = new Point(12, y), AutoSize = true };
                txtSchoolYear = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblEmail = new Label { Text = "email", Location = new Point(12, y), AutoSize = true };
                txtSEmail = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblPhoto = new Label { Text = "照片", Location = new Point(370, 16), AutoSize = true };
                picStudent = new PictureBox
                {
                    Location = new Point(370, 40),
                    Size = new Size(200, 200),
                    BorderStyle = BorderStyle.FixedSingle,
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                btnSUpload = new Button { Text = "上傳照片", Location = new Point(370, 250), Width = 200 };
                btnSUpload.Click += btnSUpload_Click;

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(8)
                };
                btnSRefresh = new Button { Text = "重新整理", Width = 100 };
                btnSDelete = new Button { Text = "刪除", Width = 100 };
                btnSSave = new Button { Text = "儲存", Width = 100 };
                btnSNew = new Button { Text = "新增/清除", Width = 100 };

                btnSRefresh.Click += btnSRefresh_Click;
                btnSDelete.Click += btnSDelete_Click;
                btnSSave.Click += btnSSave_Click;
                btnSNew.Click += btnSNew_Click;

                flow.Controls.AddRange(new Control[] { btnSRefresh, btnSDelete, btnSSave, btnSNew });
                right.Controls.AddRange(new Control[]
                {
                    lblId, txtStudentId, lblName, txtStudentName, lblGpa, txtGpa, lblCredits, txtSCredits,
                    lblMajor, txtSMajor, lblYear, txtSchoolYear, lblEmail, txtSEmail, lblPhoto, picStudent, btnSUpload, flow
                });
                flow.BringToFront();
            }

            // Course layout
            {
                var split = new SplitContainer
                {
                    Dock = DockStyle.Fill,
                    SplitterDistance = 520
                };
                tabCourse.Controls.Add(split);

                dgvCourse = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                dgvCourse.SelectionChanged += dgvCourse_SelectionChanged;
                split.Panel1.Controls.Add(dgvCourse);

                var right = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                split.Panel2.Controls.Add(right);

                var y = 16;
                int gap = 36;

                var lblId = new Label { Text = "course_id", Location = new Point(12, y), AutoSize = true };
                txtCourseId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblName = new Label { Text = "course", Location = new Point(12, y), AutoSize = true };
                txtCourseName = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblCredit = new Label { Text = "credit", Location = new Point(12, y), AutoSize = true };
                txtCourseCredit = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblRoom = new Label { Text = "classroom", Location = new Point(12, y), AutoSize = true };
                txtClassroom = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblSchedule = new Label { Text = "schedule", Location = new Point(12, y), AutoSize = true };
                txtSchedule = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblEnroll = new Label { Text = "enrollment", Location = new Point(12, y), AutoSize = true };
                txtEnrollment = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblFid = new Label { Text = "faculty_id", Location = new Point(12, y), AutoSize = true };
                txtCourseFacultyId = new TextBox { Location = new Point(120, y - 4), Width = 220 };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(8)
                };
                btnCRefresh = new Button { Text = "重新整理", Width = 100 };
                btnCDelete = new Button { Text = "刪除", Width = 100 };
                btnCSave = new Button { Text = "儲存", Width = 100 };
                btnCNew = new Button { Text = "新增/清除", Width = 100 };

                btnCRefresh.Click += btnCRefresh_Click;
                btnCDelete.Click += btnCDelete_Click;
                btnCSave.Click += btnCSave_Click;
                btnCNew.Click += btnCNew_Click;

                flow.Controls.AddRange(new Control[] { btnCRefresh, btnCDelete, btnCSave, btnCNew });
                right.Controls.AddRange(new Control[]
                {
                    lblId, txtCourseId, lblName, txtCourseName, lblCredit, txtCourseCredit,
                    lblRoom, txtClassroom, lblSchedule, txtSchedule, lblEnroll, txtEnrollment, lblFid, txtCourseFacultyId, flow
                });
                flow.BringToFront();
            }

            // Enrollment layout
            {
                var split = new SplitContainer
                {
                    Dock = DockStyle.Fill,
                    SplitterDistance = 520
                };
                tabEnroll.Controls.Add(split);

                dgvEnroll = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                dgvEnroll.SelectionChanged += dgvEnroll_SelectionChanged;
                split.Panel1.Controls.Add(dgvEnroll);

                var right = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                split.Panel2.Controls.Add(right);

                var y = 16;
                int gap = 36;

                var lblId = new Label { Text = "s_course_id", Location = new Point(12, y), AutoSize = true };
                txtSCId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblSid = new Label { Text = "student_id", Location = new Point(12, y), AutoSize = true };
                txtSCStudentId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblCid = new Label { Text = "course_id", Location = new Point(12, y), AutoSize = true };
                txtSCCourseId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblCredit = new Label { Text = "credit", Location = new Point(12, y), AutoSize = true };
                txtSCCredit = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblMajor = new Label { Text = "major", Location = new Point(12, y), AutoSize = true };
                txtSCMajor = new TextBox { Location = new Point(120, y - 4), Width = 220 };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(8)
                };
                btnERefresh = new Button { Text = "重新整理", Width = 100 };
                btnEDelete = new Button { Text = "刪除", Width = 100 };
                btnESave = new Button { Text = "儲存", Width = 100 };
                btnENew = new Button { Text = "新增/清除", Width = 100 };

                btnERefresh.Click += btnERefresh_Click;
                btnEDelete.Click += btnEDelete_Click;
                btnESave.Click += btnESave_Click;
                btnENew.Click += btnENew_Click;

                flow.Controls.AddRange(new Control[] { btnERefresh, btnEDelete, btnESave, btnENew });
                right.Controls.AddRange(new Control[] { lblId, txtSCId, lblSid, txtSCStudentId, lblCid, txtSCCourseId, lblCredit, txtSCCredit, lblMajor, txtSCMajor, flow });
                flow.BringToFront();
            }

            // Login layout
            {
                var split = new SplitContainer
                {
                    Dock = DockStyle.Fill,
                    SplitterDistance = 520
                };
                tabLogin.Controls.Add(split);

                dgvLogin = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                dgvLogin.SelectionChanged += dgvLogin_SelectionChanged;
                split.Panel1.Controls.Add(dgvLogin);

                var right = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                split.Panel2.Controls.Add(right);

                var y = 16;
                int gap = 36;

                var lblU = new Label { Text = "user_name", Location = new Point(12, y), AutoSize = true };
                txtUserName = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblP = new Label { Text = "pass_word", Location = new Point(12, y), AutoSize = true };
                txtPassword = new TextBox { Location = new Point(120, y - 4), Width = 220, UseSystemPasswordChar = true };
                y += gap;

                var lblFid = new Label { Text = "faculty_id", Location = new Point(12, y), AutoSize = true };
                txtLoginFacultyId = new TextBox { Location = new Point(120, y - 4), Width = 220 };
                y += gap;

                var lblSid = new Label { Text = "student_id", Location = new Point(12, y), AutoSize = true };
                txtLoginStudentId = new TextBox { Location = new Point(120, y - 4), Width = 220 };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(8)
                };
                btnLRefresh = new Button { Text = "重新整理", Width = 100 };
                btnLDelete = new Button { Text = "刪除", Width = 100 };
                btnLSave = new Button { Text = "儲存", Width = 100 };
                btnLNew = new Button { Text = "新增/清除", Width = 100 };

                btnLRefresh.Click += btnLRefresh_Click;
                btnLDelete.Click += btnLDelete_Click;
                btnLSave.Click += btnLSave_Click;
                btnLNew.Click += btnLNew_Click;

                flow.Controls.AddRange(new Control[] { btnLRefresh, btnLDelete, btnLSave, btnLNew });
                right.Controls.AddRange(new Control[] { lblU, txtUserName, lblP, txtPassword, lblFid, txtLoginFacultyId, lblSid, txtLoginStudentId, flow });
                flow.BringToFront();
            }

            ResumeLayout(true);
            PerformLayout();
        }

        #endregion
    }
}
