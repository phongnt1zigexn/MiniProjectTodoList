<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbTask = New System.Windows.Forms.Label()
        Me.txtTask = New System.Windows.Forms.TextBox()
        Me.lbPriority = New System.Windows.Forms.Label()
        Me.cmbPriority = New System.Windows.Forms.ComboBox()
        Me.lstTasks = New System.Windows.Forms.ListBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnToggleDone = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(349, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(170, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "To-do List"
        '
        'lbTask
        '
        Me.lbTask.AutoSize = True
        Me.lbTask.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTask.Location = New System.Drawing.Point(201, 110)
        Me.lbTask.Name = "lbTask"
        Me.lbTask.Size = New System.Drawing.Size(98, 20)
        Me.lbTask.TabIndex = 1
        Me.lbTask.Text = "Task Name"
        '
        'txtTask
        '
        Me.txtTask.Location = New System.Drawing.Point(97, 140)
        Me.txtTask.Name = "txtTask"
        Me.txtTask.Size = New System.Drawing.Size(307, 20)
        Me.txtTask.TabIndex = 2
        '
        'lbPriority
        '
        Me.lbPriority.AutoSize = True
        Me.lbPriority.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPriority.Location = New System.Drawing.Point(603, 110)
        Me.lbPriority.Name = "lbPriority"
        Me.lbPriority.Size = New System.Drawing.Size(64, 20)
        Me.lbPriority.TabIndex = 3
        Me.lbPriority.Text = "Priority"
        '
        'cmbPriority
        '
        Me.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPriority.FormattingEnabled = True
        Me.cmbPriority.Items.AddRange(New Object() {"Low", "Medium", "High"})
        Me.cmbPriority.Location = New System.Drawing.Point(563, 138)
        Me.cmbPriority.Name = "cmbPriority"
        Me.cmbPriority.Size = New System.Drawing.Size(140, 21)
        Me.cmbPriority.TabIndex = 4
        '
        'lstTasks
        '
        Me.lstTasks.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.lstTasks.FormattingEnabled = True
        Me.lstTasks.Location = New System.Drawing.Point(97, 182)
        Me.lstTasks.Name = "lstTasks"
        Me.lstTasks.Size = New System.Drawing.Size(606, 160)
        Me.lstTasks.TabIndex = 5
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(97, 380)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(96, 23)
        Me.btnAdd.TabIndex = 6
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnToggleDone
        '
        Me.btnToggleDone.Location = New System.Drawing.Point(254, 380)
        Me.btnToggleDone.Name = "btnToggleDone"
        Me.btnToggleDone.Size = New System.Drawing.Size(126, 23)
        Me.btnToggleDone.TabIndex = 7
        Me.btnToggleDone.Text = "Mark Done/Undone"
        Me.btnToggleDone.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(454, 380)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(96, 23)
        Me.btnEdit.TabIndex = 8
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(607, 380)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(96, 23)
        Me.btnDelete.TabIndex = 9
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnToggleDone)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.lstTasks)
        Me.Controls.Add(Me.cmbPriority)
        Me.Controls.Add(Me.lbPriority)
        Me.Controls.Add(Me.txtTask)
        Me.Controls.Add(Me.lbTask)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lbTask As Label
    Friend WithEvents txtTask As TextBox
    Friend WithEvents lbPriority As Label
    Friend WithEvents cmbPriority As ComboBox
    Friend WithEvents lstTasks As ListBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnToggleDone As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
End Class
