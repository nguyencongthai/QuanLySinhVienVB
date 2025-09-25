<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        DataGridView1 = New DataGridView()
        btnXemChiTiet = New Button()
        btnXemDiem = New Button()
        btnXemMonHoc = New Button()
        btnDangXuat = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(776, 306)
        DataGridView1.TabIndex = 0
        ' 
        ' btnXemChiTiet
        ' 
        btnXemChiTiet.Location = New Point(12, 324)
        btnXemChiTiet.Name = "btnXemChiTiet"
        btnXemChiTiet.Size = New Size(246, 55)
        btnXemChiTiet.TabIndex = 1
        btnXemChiTiet.Text = "Xem thông tin chi tiết"
        btnXemChiTiet.UseVisualStyleBackColor = True
        ' 
        ' btnXemDiem
        ' 
        btnXemDiem.Location = New Point(276, 324)
        btnXemDiem.Name = "btnXemDiem"
        btnXemDiem.Size = New Size(246, 55)
        btnXemDiem.TabIndex = 1
        btnXemDiem.Text = "Xem điểm"
        btnXemDiem.UseVisualStyleBackColor = True
        ' 
        ' btnXemMonHoc
        ' 
        btnXemMonHoc.Location = New Point(542, 324)
        btnXemMonHoc.Name = "btnXemMonHoc"
        btnXemMonHoc.Size = New Size(246, 55)
        btnXemMonHoc.TabIndex = 1
        btnXemMonHoc.Text = "Xem các môn học hiện có"
        btnXemMonHoc.UseVisualStyleBackColor = True
        ' 
        ' btnDangXuat
        ' 
        btnDangXuat.Location = New Point(542, 385)
        btnDangXuat.Name = "btnDangXuat"
        btnDangXuat.Size = New Size(246, 55)
        btnDangXuat.TabIndex = 1
        btnDangXuat.Text = "Đăng xuất"
        btnDangXuat.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnXemMonHoc)
        Controls.Add(btnDangXuat)
        Controls.Add(btnXemDiem)
        Controls.Add(btnXemChiTiet)
        Controls.Add(DataGridView1)
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Manager"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnXemChiTiet As Button
    Friend WithEvents btnXemDiem As Button
    Friend WithEvents btnXemMonHoc As Button
    Friend WithEvents btnDangXuat As Button
End Class
