<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        btnXemMonHoc = New Button()
        btnDangXuat = New Button()
        btnXemDiem = New Button()
        btnXemChiTiet = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnXemMonHoc
        ' 
        btnXemMonHoc.Location = New Point(542, 323)
        btnXemMonHoc.Name = "btnXemMonHoc"
        btnXemMonHoc.Size = New Size(246, 55)
        btnXemMonHoc.TabIndex = 3
        btnXemMonHoc.Text = "Xem các môn học hiện có"
        btnXemMonHoc.UseVisualStyleBackColor = True
        ' 
        ' btnDangXuat
        ' 
        btnDangXuat.Location = New Point(542, 384)
        btnDangXuat.Name = "btnDangXuat"
        btnDangXuat.Size = New Size(246, 55)
        btnDangXuat.TabIndex = 4
        btnDangXuat.Text = "Đăng xuất"
        btnDangXuat.UseVisualStyleBackColor = True
        ' 
        ' btnXemDiem
        ' 
        btnXemDiem.Location = New Point(276, 323)
        btnXemDiem.Name = "btnXemDiem"
        btnXemDiem.Size = New Size(246, 55)
        btnXemDiem.TabIndex = 5
        btnXemDiem.Text = "Xem điểm"
        btnXemDiem.UseVisualStyleBackColor = True
        ' 
        ' btnXemChiTiet
        ' 
        btnXemChiTiet.Location = New Point(12, 323)
        btnXemChiTiet.Name = "btnXemChiTiet"
        btnXemChiTiet.Size = New Size(246, 55)
        btnXemChiTiet.TabIndex = 6
        btnXemChiTiet.Text = "Xem thông tin chi tiết"
        btnXemChiTiet.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 11)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(776, 306)
        DataGridView1.TabIndex = 2
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnXemMonHoc)
        Controls.Add(btnDangXuat)
        Controls.Add(btnXemDiem)
        Controls.Add(btnXemChiTiet)
        Controls.Add(DataGridView1)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Manager"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnXemMonHoc As Button
    Friend WithEvents btnDangXuat As Button
    Friend WithEvents btnXemDiem As Button
    Friend WithEvents btnXemChiTiet As Button
    Friend WithEvents DataGridView1 As DataGridView
End Class
