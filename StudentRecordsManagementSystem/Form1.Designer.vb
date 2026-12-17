<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmStudent
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStudent))
        pnlHeader = New Panel()
        Label1 = New Label()
        lblAdmission = New Label()
        lblStudentName = New Label()
        lblGender = New Label()
        lblDOB = New Label()
        lblCourse = New Label()
        lblYear = New Label()
        lblPhone = New Label()
        lblEmail = New Label()
        txtAdmission = New TextBox()
        txtStudentName = New TextBox()
        rbMale = New RadioButton()
        rbFemale = New RadioButton()
        dtDOB = New DateTimePicker()
        cboCourse = New ComboBox()
        cboYear = New ComboBox()
        txtPhone = New TextBox()
        txtEmail = New TextBox()
        picPhoto = New PictureBox()
        GroupBox1 = New GroupBox()
        btnBrowse = New Button()
        btnNew = New Button()
        btnSave = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnSearch = New Button()
        btnClear = New Button()
        btnExit = New Button()
        Label2 = New Label()
        txtSearch = New TextBox()
        Button1 = New Button()
        dgvStudents = New DataGridView()
        colAdmission = New DataGridViewTextBoxColumn()
        colName = New DataGridViewTextBoxColumn()
        colGender = New DataGridViewTextBoxColumn()
        colDOB = New DataGridViewTextBoxColumn()
        colCourse = New DataGridViewTextBoxColumn()
        colYear = New DataGridViewTextBoxColumn()
        colPhone = New DataGridViewTextBoxColumn()
        colEmail = New DataGridViewTextBoxColumn()
        StatusStrip1 = New StatusStrip()
        ToolStripStatusLabel1 = New ToolStripStatusLabel()
        ToolStripStatusLabel2 = New ToolStripStatusLabel()
        ToolStripStatusLabel3 = New ToolStripStatusLabel()
        ToolStripStatusLabel4 = New ToolStripStatusLabel()
        pnlHeader.SuspendLayout()
        CType(picPhoto, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        StatusStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.RoyalBlue
        pnlHeader.Controls.Add(Label1)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1349, 48)
        pnlHeader.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Dock = DockStyle.Fill
        Label1.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(1349, 48)
        Label1.TabIndex = 1
        Label1.Text = "STUDENT RECORDS MANAGEMENT SYSTEM"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblAdmission
        ' 
        lblAdmission.AutoSize = True
        lblAdmission.Location = New Point(28, 60)
        lblAdmission.Name = "lblAdmission"
        lblAdmission.Size = New Size(101, 17)
        lblAdmission.TabIndex = 1
        lblAdmission.Text = "Admission No : "
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Location = New Point(28, 92)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(102, 17)
        lblStudentName.TabIndex = 2
        lblStudentName.Text = "Student Name : "
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(28, 127)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(62, 17)
        lblGender.TabIndex = 3
        lblGender.Text = "Gender : "
        ' 
        ' lblDOB
        ' 
        lblDOB.AutoSize = True
        lblDOB.Location = New Point(28, 163)
        lblDOB.Name = "lblDOB"
        lblDOB.Size = New Size(92, 17)
        lblDOB.TabIndex = 4
        lblDOB.Text = "Date of Birth : "
        ' 
        ' lblCourse
        ' 
        lblCourse.AutoSize = True
        lblCourse.Location = New Point(28, 199)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(60, 17)
        lblCourse.TabIndex = 5
        lblCourse.Text = "Course : "
        ' 
        ' lblYear
        ' 
        lblYear.AutoSize = True
        lblYear.Location = New Point(28, 235)
        lblYear.Name = "lblYear"
        lblYear.Size = New Size(44, 17)
        lblYear.TabIndex = 6
        lblYear.Text = "Year : "
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.Location = New Point(28, 268)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(55, 17)
        lblPhone.TabIndex = 7
        lblPhone.Text = "Phone : "
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(28, 301)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(50, 17)
        lblEmail.TabIndex = 8
        lblEmail.Text = "Email : "
        ' 
        ' txtAdmission
        ' 
        txtAdmission.Location = New Point(186, 57)
        txtAdmission.Name = "txtAdmission"
        txtAdmission.Size = New Size(153, 25)
        txtAdmission.TabIndex = 9
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(186, 88)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(300, 25)
        txtStudentName.TabIndex = 10
        ' 
        ' rbMale
        ' 
        rbMale.AutoSize = True
        rbMale.Location = New Point(186, 127)
        rbMale.Name = "rbMale"
        rbMale.Size = New Size(55, 21)
        rbMale.TabIndex = 11
        rbMale.TabStop = True
        rbMale.Text = "Male"
        rbMale.UseVisualStyleBackColor = True
        ' 
        ' rbFemale
        ' 
        rbFemale.AutoSize = True
        rbFemale.Location = New Point(275, 127)
        rbFemale.Name = "rbFemale"
        rbFemale.Size = New Size(67, 21)
        rbFemale.TabIndex = 12
        rbFemale.TabStop = True
        rbFemale.Text = "Female"
        rbFemale.UseVisualStyleBackColor = True
        ' 
        ' dtDOB
        ' 
        dtDOB.Location = New Point(186, 157)
        dtDOB.Name = "dtDOB"
        dtDOB.Size = New Size(240, 25)
        dtDOB.TabIndex = 13
        ' 
        ' cboCourse
        ' 
        cboCourse.FormattingEnabled = True
        cboCourse.Items.AddRange(New Object() {"Computer Science ", "Diploma in Information Technology (DIT)", "Diplpoma in Business Information Technology (DBIT)", "Software Engineering ", "Cyber Security"})
        cboCourse.Location = New Point(186, 191)
        cboCourse.Name = "cboCourse"
        cboCourse.Size = New Size(240, 25)
        cboCourse.TabIndex = 14
        ' 
        ' cboYear
        ' 
        cboYear.FormattingEnabled = True
        cboYear.Items.AddRange(New Object() {"Year 1 ", "Year 2 ", "Year 3 ", "Year 4"})
        cboYear.Location = New Point(186, 227)
        cboYear.Name = "cboYear"
        cboYear.Size = New Size(240, 25)
        cboYear.TabIndex = 15
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(186, 265)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(192, 25)
        txtPhone.TabIndex = 16
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(186, 301)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(330, 25)
        txtEmail.TabIndex = 17
        ' 
        ' picPhoto
        ' 
        picPhoto.BorderStyle = BorderStyle.FixedSingle
        picPhoto.Image = CType(resources.GetObject("picPhoto.Image"), Image)
        picPhoto.Location = New Point(31, 30)
        picPhoto.Name = "picPhoto"
        picPhoto.Size = New Size(204, 153)
        picPhoto.SizeMode = PictureBoxSizeMode.StretchImage
        picPhoto.TabIndex = 18
        picPhoto.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnBrowse)
        GroupBox1.Controls.Add(picPhoto)
        GroupBox1.Location = New Point(973, 76)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(265, 250)
        GroupBox1.TabIndex = 19
        GroupBox1.TabStop = False
        GroupBox1.Text = "Photo"
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Image = CType(resources.GetObject("btnBrowse.Image"), Image)
        btnBrowse.ImageAlign = ContentAlignment.MiddleLeft
        btnBrowse.Location = New Point(87, 207)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(89, 35)
        btnBrowse.TabIndex = 20
        btnBrowse.Text = "Browse"
        btnBrowse.TextImageRelation = TextImageRelation.ImageBeforeText
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' btnNew
        ' 
        btnNew.Image = CType(resources.GetObject("btnNew.Image"), Image)
        btnNew.ImageAlign = ContentAlignment.MiddleLeft
        btnNew.Location = New Point(161, 363)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(66, 38)
        btnNew.TabIndex = 20
        btnNew.Text = "New"
        btnNew.TextImageRelation = TextImageRelation.ImageBeforeText
        btnNew.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Image = CType(resources.GetObject("btnSave.Image"), Image)
        btnSave.ImageAlign = ContentAlignment.MiddleLeft
        btnSave.Location = New Point(303, 363)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(75, 37)
        btnSave.TabIndex = 21
        btnSave.Text = "Save"
        btnSave.TextImageRelation = TextImageRelation.ImageBeforeText
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Image = CType(resources.GetObject("btnUpdate.Image"), Image)
        btnUpdate.ImageAlign = ContentAlignment.MiddleLeft
        btnUpdate.Location = New Point(467, 363)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(86, 37)
        btnUpdate.TabIndex = 22
        btnUpdate.Text = "Update"
        btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Image = CType(resources.GetObject("btnDelete.Image"), Image)
        btnDelete.ImageAlign = ContentAlignment.MiddleLeft
        btnDelete.Location = New Point(657, 363)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(89, 37)
        btnDelete.TabIndex = 23
        btnDelete.Text = "Delete"
        btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnSearch
        ' 
        btnSearch.Image = CType(resources.GetObject("btnSearch.Image"), Image)
        btnSearch.ImageAlign = ContentAlignment.MiddleLeft
        btnSearch.Location = New Point(844, 363)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(83, 37)
        btnSearch.TabIndex = 24
        btnSearch.Text = "Search"
        btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Image = CType(resources.GetObject("btnClear.Image"), Image)
        btnClear.ImageAlign = ContentAlignment.MiddleLeft
        btnClear.Location = New Point(1004, 363)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 37)
        btnClear.TabIndex = 25
        btnClear.Text = "Clear"
        btnClear.TextImageRelation = TextImageRelation.ImageBeforeText
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Image = CType(resources.GetObject("btnExit.Image"), Image)
        btnExit.ImageAlign = ContentAlignment.MiddleLeft
        btnExit.Location = New Point(1177, 363)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 37)
        btnExit.TabIndex = 26
        btnExit.Text = "Exit"
        btnExit.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.RoyalBlue
        Label2.Location = New Point(42, 421)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 17)
        Label2.TabIndex = 27
        Label2.Text = "Search Student"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(161, 418)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(701, 25)
        txtSearch.TabIndex = 28
        txtSearch.Text = "Enter Admission No, Name, Course or Phone"
        ' 
        ' Button1
        ' 
        Button1.Image = CType(resources.GetObject("Button1.Image"), Image)
        Button1.ImageAlign = ContentAlignment.MiddleLeft
        Button1.Location = New Point(857, 411)
        Button1.Name = "Button1"
        Button1.Size = New Size(104, 37)
        Button1.TabIndex = 29
        Button1.Text = "Search"
        Button1.TextImageRelation = TextImageRelation.ImageBeforeText
        Button1.UseVisualStyleBackColor = True
        ' 
        ' dgvStudents
        ' 
        dgvStudents.AllowUserToAddRows = False
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Columns.AddRange(New DataGridViewColumn() {colAdmission, colName, colGender, colDOB, colCourse, colYear, colPhone, colEmail})
        dgvStudents.Location = New Point(28, 449)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.ReadOnly = True
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStudents.Size = New Size(1297, 150)
        dgvStudents.TabIndex = 30
        ' 
        ' colAdmission
        ' 
        colAdmission.HeaderText = "Admission No"
        colAdmission.Name = "colAdmission"
        colAdmission.ReadOnly = True
        ' 
        ' colName
        ' 
        colName.HeaderText = "Name"
        colName.Name = "colName"
        colName.ReadOnly = True
        ' 
        ' colGender
        ' 
        colGender.HeaderText = "Gender"
        colGender.Name = "colGender"
        colGender.ReadOnly = True
        ' 
        ' colDOB
        ' 
        colDOB.HeaderText = "Date of Birth"
        colDOB.Name = "colDOB"
        colDOB.ReadOnly = True
        ' 
        ' colCourse
        ' 
        colCourse.HeaderText = "Course "
        colCourse.Name = "colCourse"
        colCourse.ReadOnly = True
        ' 
        ' colYear
        ' 
        colYear.HeaderText = "Year"
        colYear.Name = "colYear"
        colYear.ReadOnly = True
        ' 
        ' colPhone
        ' 
        colPhone.HeaderText = "Phone"
        colPhone.Name = "colPhone"
        colPhone.ReadOnly = True
        ' 
        ' colEmail
        ' 
        colEmail.HeaderText = "Email"
        colEmail.Name = "colEmail"
        colEmail.ReadOnly = True
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Items.AddRange(New ToolStripItem() {ToolStripStatusLabel1, ToolStripStatusLabel2, ToolStripStatusLabel3, ToolStripStatusLabel4})
        StatusStrip1.Location = New Point(0, 727)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Size = New Size(1349, 22)
        StatusStrip1.TabIndex = 31
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' ToolStripStatusLabel1
        ' 
        ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        ToolStripStatusLabel1.Size = New Size(77, 17)
        ToolStripStatusLabel1.Text = "Status: Ready"
        ' 
        ' ToolStripStatusLabel2
        ' 
        ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        ToolStripStatusLabel2.Size = New Size(76, 17)
        ToolStripStatusLabel2.Text = "16-May-2024"
        ' 
        ' ToolStripStatusLabel3
        ' 
        ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        ToolStripStatusLabel3.Size = New Size(77, 17)
        ToolStripStatusLabel3.Text = "11: 25: 30 AM"
        ' 
        ' ToolStripStatusLabel4
        ' 
        ToolStripStatusLabel4.Name = "ToolStripStatusLabel4"
        ToolStripStatusLabel4.Size = New Size(65, 17)
        ToolStripStatusLabel4.Text = "Connected"
        ' 
        ' frmStudent
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1349, 749)
        Controls.Add(StatusStrip1)
        Controls.Add(dgvStudents)
        Controls.Add(Button1)
        Controls.Add(txtSearch)
        Controls.Add(Label2)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnSearch)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnSave)
        Controls.Add(btnNew)
        Controls.Add(GroupBox1)
        Controls.Add(txtEmail)
        Controls.Add(txtPhone)
        Controls.Add(cboYear)
        Controls.Add(cboCourse)
        Controls.Add(dtDOB)
        Controls.Add(rbFemale)
        Controls.Add(rbMale)
        Controls.Add(txtStudentName)
        Controls.Add(txtAdmission)
        Controls.Add(lblEmail)
        Controls.Add(lblPhone)
        Controls.Add(lblYear)
        Controls.Add(lblCourse)
        Controls.Add(lblDOB)
        Controls.Add(lblGender)
        Controls.Add(lblStudentName)
        Controls.Add(lblAdmission)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmStudent"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Records Management System"
        pnlHeader.ResumeLayout(False)
        CType(picPhoto, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblAdmission As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblDOB As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents lblYear As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtAdmission As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents rbMale As RadioButton
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents dtDOB As DateTimePicker
    Friend WithEvents cboCourse As ComboBox
    Friend WithEvents cboYear As ComboBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents picPhoto As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents colAdmission As DataGridViewTextBoxColumn
    Friend WithEvents colName As DataGridViewTextBoxColumn
    Friend WithEvents colGender As DataGridViewTextBoxColumn
    Friend WithEvents colDOB As DataGridViewTextBoxColumn
    Friend WithEvents colCourse As DataGridViewTextBoxColumn
    Friend WithEvents colYear As DataGridViewTextBoxColumn
    Friend WithEvents colPhone As DataGridViewTextBoxColumn
    Friend WithEvents colEmail As DataGridViewTextBoxColumn
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel4 As ToolStripStatusLabel

End Class
