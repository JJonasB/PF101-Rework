<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FinalProject
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        ParentPnl = New Panel()
        Panel3 = New Panel()
        dgvTask = New DataGridView()
        Label2 = New Label()
        Panel2 = New Panel()
        btnClear = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        cbPriority = New ComboBox()
        Label7 = New Label()
        dateDueDate = New DateTimePicker()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        txtDescription = New TextBox()
        txtTaskName = New TextBox()
        Label3 = New Label()
        Header = New Panel()
        Label1 = New Label()
        taskID = New DataGridViewTextBoxColumn()
        taskName = New DataGridViewTextBoxColumn()
        taskDescription = New DataGridViewTextBoxColumn()
        taskDueDate = New DataGridViewTextBoxColumn()
        taskPriority = New DataGridViewTextBoxColumn()
        taskStatus = New DataGridViewTextBoxColumn()
        ParentPnl.SuspendLayout()
        Panel3.SuspendLayout()
        CType(dgvTask, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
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
        ParentPnl.Size = New Size(1600, 900)
        ParentPnl.TabIndex = 0
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(dgvTask)
        Panel3.Controls.Add(Label2)
        Panel3.Dock = DockStyle.Fill
        Panel3.Location = New Point(308, 104)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1292, 796)
        Panel3.TabIndex = 2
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
        dgvTask.Size = New Size(1161, 681)
        dgvTask.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(61, 34)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 37)
        Label2.TabIndex = 0
        Label2.Text = "All Task"
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(btnClear)
        Panel2.Controls.Add(btnDelete)
        Panel2.Controls.Add(btnUpdate)
        Panel2.Controls.Add(btnAdd)
        Panel2.Controls.Add(cbPriority)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(dateDueDate)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(txtDescription)
        Panel2.Controls.Add(txtTaskName)
        Panel2.Controls.Add(Label3)
        Panel2.Dock = DockStyle.Left
        Panel2.Location = New Point(0, 104)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(308, 796)
        Panel2.TabIndex = 1
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(16, 706)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(258, 49)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear Fields"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(16, 651)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(258, 49)
        btnDelete.TabIndex = 5
        btnDelete.Text = "Delete Task"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(16, 596)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(258, 49)
        btnUpdate.TabIndex = 5
        btnUpdate.Text = "Update Task"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(16, 541)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(258, 49)
        btnAdd.TabIndex = 5
        btnAdd.Text = "Add Task"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' cbPriority
        ' 
        cbPriority.FormattingEnabled = True
        cbPriority.Items.AddRange(New Object() {"Low", "Medium", "High"})
        cbPriority.Location = New Point(16, 474)
        cbPriority.Name = "cbPriority"
        cbPriority.Size = New Size(258, 33)
        cbPriority.TabIndex = 4
        cbPriority.Text = "Select Priority"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(16, 446)
        Label7.Name = "Label7"
        Label7.Size = New Size(74, 25)
        Label7.TabIndex = 2
        Label7.Text = "Priority"
        ' 
        ' dateDueDate
        ' 
        dateDueDate.Format = DateTimePickerFormat.Short
        dateDueDate.Location = New Point(16, 387)
        dateDueDate.Name = "dateDueDate"
        dateDueDate.Size = New Size(258, 31)
        dateDueDate.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(16, 359)
        Label6.Name = "Label6"
        Label6.Size = New Size(90, 25)
        Label6.TabIndex = 2
        Label6.Text = "Due Date"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(16, 233)
        Label5.Name = "Label5"
        Label5.Size = New Size(108, 25)
        Label5.TabIndex = 2
        Label5.Text = "Description"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(16, 103)
        Label4.Name = "Label4"
        Label4.Size = New Size(100, 25)
        Label4.TabIndex = 2
        Label4.Text = "Task Name"
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(16, 261)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(258, 53)
        txtDescription.TabIndex = 1
        ' 
        ' txtTaskName
        ' 
        txtTaskName.Location = New Point(16, 131)
        txtTaskName.Multiline = True
        txtTaskName.Name = "txtTaskName"
        txtTaskName.Size = New Size(258, 53)
        txtTaskName.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(16, 34)
        Label3.Name = "Label3"
        Label3.Size = New Size(184, 37)
        Label3.TabIndex = 0
        Label3.Text = "Add/Edit Task"
        ' 
        ' Header
        ' 
        Header.Controls.Add(Label1)
        Header.Dock = DockStyle.Top
        Header.Location = New Point(0, 0)
        Header.Name = "Header"
        Header.Size = New Size(1600, 104)
        Header.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(89, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(255, 46)
        Label1.TabIndex = 0
        Label1.Text = "To-do List Crud"
        ' 
        ' taskID
        ' 
        taskID.DataPropertyName = "taskID"
        taskID.HeaderText = "ID"
        taskID.MinimumWidth = 6
        taskID.Name = "taskID"
        taskID.ReadOnly = True
        ' 
        ' taskName
        ' 
        taskName.DataPropertyName = "taskName"
        taskName.HeaderText = "Name"
        taskName.MinimumWidth = 6
        taskName.Name = "taskName"
        taskName.ReadOnly = True
        ' 
        ' taskDescription
        ' 
        taskDescription.DataPropertyName = "taskDescription"
        taskDescription.HeaderText = "Description"
        taskDescription.MinimumWidth = 6
        taskDescription.Name = "taskDescription"
        taskDescription.ReadOnly = True
        ' 
        ' taskDueDate
        ' 
        taskDueDate.DataPropertyName = "taskDueDate"
        taskDueDate.HeaderText = "Due Date"
        taskDueDate.MinimumWidth = 6
        taskDueDate.Name = "taskDueDate"
        taskDueDate.ReadOnly = True
        ' 
        ' taskPriority
        ' 
        taskPriority.DataPropertyName = "taskPriority"
        taskPriority.HeaderText = "Priority"
        taskPriority.MinimumWidth = 6
        taskPriority.Name = "taskPriority"
        taskPriority.ReadOnly = True
        ' 
        ' taskStatus
        ' 
        taskStatus.DataPropertyName = "taskStatus"
        taskStatus.HeaderText = "Status"
        taskStatus.MinimumWidth = 6
        taskStatus.Name = "taskStatus"
        taskStatus.ReadOnly = True
        ' 
        ' FinalProject
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(ParentPnl)
        Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4)
        Name = "FinalProject"
        Size = New Size(1600, 900)
        ParentPnl.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(dgvTask, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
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

End Class
