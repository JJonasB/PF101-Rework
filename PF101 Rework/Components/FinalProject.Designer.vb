<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FinalProject
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        ParentPnl = New Panel()
        Panel3 = New Panel()
        btnCancel = New Button()
        btnSave = New Button()
        dgvTask = New DataGridView()
        taskID = New DataGridViewTextBoxColumn()
        taskName = New DataGridViewTextBoxColumn()
        taskDescription = New DataGridViewTextBoxColumn()
        taskDueDate = New DataGridViewTextBoxColumn()
        taskPriority = New DataGridViewTextBoxColumn()
        taskStatus = New DataGridViewTextBoxColumn()
        Label2 = New Label()
        Panel2 = New Panel()
        pnlFields = New Panel()
        cbStatus = New ComboBox()
        Label8 = New Label()
        cbPriority = New ComboBox()
        Label7 = New Label()
        dateDueDate = New DateTimePicker()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        txtDescription = New TextBox()
        txtTaskName = New TextBox()
        Label3 = New Label()
        btnClear = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        Header = New Panel()
        btnClose = New Button()
        Label1 = New Label()
        ParentPnl.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvTask, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        pnlFields.SuspendLayout()
        Header.SuspendLayout()
        SuspendLayout()
        ' 
        ' ParentPnl
        ' 
        ParentPnl.Controls.Add(Panel3)
        ParentPnl.Controls.Add(Panel2)
        ParentPnl.Controls.Add(Header)
        ParentPnl.Dock = DockStyle.Fill
        ParentPnl.Location = New Point(0, 0)
        ParentPnl.Margin = New Padding(4)
        ParentPnl.Name = "ParentPnl"
        ParentPnl.Size = New Size(1800, 900)
        ParentPnl.TabIndex = 0
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(btnCancel)
        Panel3.Controls.Add(btnSave)
        Panel3.Controls.Add(dgvTask)
        Panel3.Controls.Add(Label2)
        Panel3.Dock = DockStyle.Fill
        Panel3.Location = New Point(308, 104)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1232, 741)
        Panel3.TabIndex = 2
        ' 
        ' btnCancel
        ' 
        btnCancel.Enabled = False
        btnCancel.Location = New Point(989, 687)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(258, 49)
        btnCancel.TabIndex = 6
        btnCancel.Text = "&Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Enabled = False
        btnSave.Location = New Point(716, 687)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(258, 49)
        btnSave.TabIndex = 6
        btnSave.Text = "&Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' dgvTask
        ' 
        dgvTask.AllowUserToAddRows = False
        dgvTask.AllowUserToDeleteRows = False
        dgvTask.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTask.BackgroundColor = SystemColors.ButtonFace
        dgvTask.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTask.Columns.AddRange(New DataGridViewColumn() {taskID, taskName, taskDescription, taskDueDate, taskPriority, taskStatus})
        dgvTask.GridColor = Color.Gainsboro
        dgvTask.Location = New Point(61, 74)
        dgvTask.Name = "dgvTask"
        dgvTask.ReadOnly = True
        dgvTask.RowHeadersWidth = 51
        dgvTask.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTask.Size = New Size(1186, 607)
        dgvTask.TabIndex = 1
        ' 
        ' taskID
        ' 
        taskID.DataPropertyName = "taskID"
        taskID.FillWeight = 77.6346054F
        taskID.HeaderText = "ID"
        taskID.MinimumWidth = 6
        taskID.Name = "taskID"
        taskID.ReadOnly = True
        ' 
        ' taskName
        ' 
        taskName.DataPropertyName = "taskName"
        taskName.FillWeight = 77.6346054F
        taskName.HeaderText = "Name"
        taskName.MinimumWidth = 6
        taskName.Name = "taskName"
        taskName.ReadOnly = True
        ' 
        ' taskDescription
        ' 
        taskDescription.DataPropertyName = "taskDescription"
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        taskDescription.DefaultCellStyle = DataGridViewCellStyle1
        taskDescription.FillWeight = 211.826981F
        taskDescription.HeaderText = "Description"
        taskDescription.MinimumWidth = 6
        taskDescription.Name = "taskDescription"
        taskDescription.ReadOnly = True
        ' 
        ' taskDueDate
        ' 
        taskDueDate.DataPropertyName = "taskDueDate"
        taskDueDate.FillWeight = 77.6346054F
        taskDueDate.HeaderText = "Due Date"
        taskDueDate.MinimumWidth = 6
        taskDueDate.Name = "taskDueDate"
        taskDueDate.ReadOnly = True
        ' 
        ' taskPriority
        ' 
        taskPriority.DataPropertyName = "taskPriority"
        taskPriority.FillWeight = 77.6346054F
        taskPriority.HeaderText = "Priority"
        taskPriority.MinimumWidth = 6
        taskPriority.Name = "taskPriority"
        taskPriority.ReadOnly = True
        ' 
        ' taskStatus
        ' 
        taskStatus.DataPropertyName = "taskStatus"
        taskStatus.FillWeight = 77.6346054F
        taskStatus.HeaderText = "Status"
        taskStatus.MinimumWidth = 6
        taskStatus.Name = "taskStatus"
        taskStatus.ReadOnly = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(61, 34)
        Label2.Name = "Label2"
        Label2.Size = New Size(88, 30)
        Label2.TabIndex = 0
        Label2.Text = "All Task"
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(pnlFields)
        Panel2.Controls.Add(btnClear)
        Panel2.Controls.Add(btnDelete)
        Panel2.Controls.Add(btnUpdate)
        Panel2.Controls.Add(btnAdd)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 104)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(308, 741)
        Panel2.TabIndex = 1
        ' 
        ' pnlFields
        ' 
        pnlFields.Controls.Add(cbStatus)
        pnlFields.Controls.Add(Label8)
        pnlFields.Controls.Add(cbPriority)
        pnlFields.Controls.Add(Label7)
        pnlFields.Controls.Add(dateDueDate)
        pnlFields.Controls.Add(Label6)
        pnlFields.Controls.Add(Label5)
        pnlFields.Controls.Add(Label4)
        pnlFields.Controls.Add(txtDescription)
        pnlFields.Controls.Add(txtTaskName)
        pnlFields.Controls.Add(Label3)
        pnlFields.Enabled = False
        pnlFields.Location = New Point(1, 0)
        pnlFields.Name = "pnlFields"
        pnlFields.Size = New Size(304, 549)
        pnlFields.TabIndex = 6
        ' 
        ' cbStatus
        ' 
        cbStatus.FormattingEnabled = True
        cbStatus.Items.AddRange(New Object() {"Pending", "Done"})
        cbStatus.Location = New Point(15, 488)
        cbStatus.Name = "cbStatus"
        cbStatus.Size = New Size(258, 27)
        cbStatus.TabIndex = 4
        cbStatus.Text = "Select Status"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(15, 460)
        Label8.Name = "Label8"
        Label8.Size = New Size(50, 20)
        Label8.TabIndex = 2
        Label8.Text = "Status"
        ' 
        ' cbPriority
        ' 
        cbPriority.FormattingEnabled = True
        cbPriority.Items.AddRange(New Object() {"Low", "Medium", "High"})
        cbPriority.Location = New Point(15, 408)
        cbPriority.Name = "cbPriority"
        cbPriority.Size = New Size(258, 27)
        cbPriority.TabIndex = 4
        cbPriority.Text = "Select Priority"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(15, 380)
        Label7.Name = "Label7"
        Label7.Size = New Size(60, 20)
        Label7.TabIndex = 2
        Label7.Text = "Priority"
        ' 
        ' dateDueDate
        ' 
        dateDueDate.Format = DateTimePickerFormat.Short
        dateDueDate.Location = New Point(15, 330)
        dateDueDate.Name = "dateDueDate"
        dateDueDate.Size = New Size(258, 27)
        dateDueDate.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(15, 302)
        Label6.Name = "Label6"
        Label6.Size = New Size(73, 20)
        Label6.TabIndex = 2
        Label6.Text = "Due Date"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(15, 201)
        Label5.Name = "Label5"
        Label5.Size = New Size(87, 20)
        Label5.TabIndex = 2
        Label5.Text = "Description"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(15, 103)
        Label4.Name = "Label4"
        Label4.Size = New Size(83, 20)
        Label4.TabIndex = 2
        Label4.Text = "Task Name"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(15, 229)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(258, 53)
        txtDescription.TabIndex = 1
        ' 
        ' txtTaskName
        ' 
        txtTaskName.Location = New Point(15, 131)
        txtTaskName.Multiline = True
        txtTaskName.Name = "txtTaskName"
        txtTaskName.Size = New Size(258, 53)
        txtTaskName.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(15, 34)
        Label3.Name = "Label3"
        Label3.Size = New Size(149, 30)
        Label3.TabIndex = 0
        Label3.Text = "Add/Edit Task"
        ' 
        ' btnClear
        ' 
        btnClear.Enabled = False
        btnClear.Location = New Point(16, 720)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(258, 49)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear Fields"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(16, 665)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(258, 49)
        btnDelete.TabIndex = 5
        btnDelete.Text = "&Delete Task"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(16, 610)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(258, 49)
        btnUpdate.TabIndex = 5
        btnUpdate.Text = "&Update Task"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(16, 555)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(258, 49)
        btnAdd.TabIndex = 5
        btnAdd.Text = "&Add Task"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' Header
        ' 
        Header.Controls.Add(btnClose)
        Header.Controls.Add(Label1)
        Header.Dock = DockStyle.Top
        Header.Location = New Point(0, 0)
        Header.Name = "Header"
        Header.Size = New Size(1540, 104)
        Header.TabIndex = 0
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(1297, 30)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(258, 49)
        btnClose.TabIndex = 7
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(89, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(203, 37)
        Label1.TabIndex = 0
        Label1.Text = "To-do List Crud"
        ' 
        ' FinalProject
        ' 
        AutoScaleMode = AutoScaleMode.None
        ClientSize = New Size(1540, 845)
        Controls.Add(ParentPnl)
        Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(0)
        Name = "FinalProject"
        ParentPnl.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvTask, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        pnlFields.ResumeLayout(False)
        pnlFields.PerformLayout()
        Header.ResumeLayout(False)
        Header.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents ParentPnl As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Header As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTaskName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cbPriority As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents dateDueDate As DateTimePicker
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents dgvTask As DataGridView
    Friend WithEvents taskID As DataGridViewTextBoxColumn
    Friend WithEvents taskName As DataGridViewTextBoxColumn
    Friend WithEvents taskDescription As DataGridViewTextBoxColumn
    Friend WithEvents taskDueDate As DataGridViewTextBoxColumn
    Friend WithEvents taskPriority As DataGridViewTextBoxColumn
    Friend WithEvents taskStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents cbStatus As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents pnlFields As Panel

End Class
