Imports System.Data.SqlClient

Public Class Form5
    Private tenSV As String
    Private checkval As Integer

    ' Constructor nhận dữ liệu từ Form A
    Public Sub New(ten As String, check As Integer)
        InitializeComponent()
        tenSV = ten
        checkval = check
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter 'Căn giữa header
        DataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter 'Căn giữa nội dung tất cả cell
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill 'Fill đầy bảng
        If checkval = 1 Then
            DataGridView1.ReadOnly = False 'Tắt ReadOnly
            DataGridView1.AllowUserToAddRows = True 'Cho phép thêm dòng mới
            DataGridView1.EditMode = DataGridViewEditMode.EditOnEnter 'Edit On Enter
        ElseIf checkval = 2 Then
            DataGridView1.ReadOnly = True 'Bật ReadOnly
            DataGridView1.AllowUserToAddRows = False 'Không cho phép thêm dòng mới
        End If
        LoadDiemThiSinhVien()
    End Sub

    Private Sub LoadDiemThiSinhVien()
        Dim connStr As String = "Data Source=whitejacketsvpn.duckdns.org,1433;Initial Catalog=NguyenCongThai_QuanLySinhVien;User ID=sa;Password=Nhungnhakhoahoct@i3; TrustServerCertificate=True"
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim sql As String = "Select sv.HoTen, dt.Diem, dt.NgayThi
                                 from DiemThi dt
                                 inner join MonHoc mh ON dt.MaMH = mh.MaMH
                                 inner join SinhVien sv ON sv.MaSV = dt.MaSV
                                 where sv.HoTen = @ten"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ten", tenSV)
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        End Using
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class
