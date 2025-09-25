Imports System.Data.SqlClient

Public Class Form3
    Dim connectionString As String = "Data Source=whitejacketsvpn.duckdns.org,1433;Initial Catalog=NguyenCongThai_QuanLySinhVien;User ID=sa;Password=Nhungnhakhoahoct@i3; TrustServerCertificate=True"
    Dim check As Integer = 2
    Private Sub LoadData()
        Try
            Using conn As New SqlConnection(connectionString) 'Mở kết nối đến server
                conn.Open() 'Mở cơ sở dữ liệu
                Dim query As String = "SELECT HoTen FROM SinhVien" 'Câu lệnh truy xuất dữ liệu
                Dim da As New SqlDataAdapter(query, conn) 'Lấy dữ liệu cho bảng
                Dim dt As New DataTable() 'Tạo data cho bảng
                da.Fill(dt) 'Nhận dữ liệu ra bảng
                DataGridView1.DataSource = dt 'Cho DataGridView1 nhận data

            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvSinhVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter 'Căn giữa header
        DataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter 'Căn giữa nội dung tất cả cell
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill 'Fill đầy bảng

        DataGridView1.ReadOnly = True 'Bật ReadOnly
        DataGridView1.AllowUserToAddRows = False 'Không cho phép thêm dòng mới
        DataGridView1.EditMode = DataGridViewEditMode.EditOnEnter 'Edit On Enter

        LoadData()
    End Sub

    Private Sub btnXemChiTiet_Click(sender As Object, e As EventArgs) Handles btnXemChiTiet.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim SinhVienDuocChon As String = DataGridView1.CurrentRow.Cells("HoTen").Value.ToString()
            Dim f As New Form4(SinhVienDuocChon, check)
            f.ShowDialog()
        Else
            MessageBox.Show("Chọn 1 sinh viên!")
        End If
    End Sub

    Private Sub btnDangXuat_Click(sender As Object, e As EventArgs) Handles btnDangXuat.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btnXemDiem_Click(sender As Object, e As EventArgs) Handles btnXemDiem.Click
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim SinhVienDuocChon As String = DataGridView1.CurrentRow.Cells("HoTen").Value.ToString()
            Dim f As New Form5(SinhVienDuocChon, check)
            f.ShowDialog()
        Else
            MessageBox.Show("Chọn 1 sinh viên!")
        End If
    End Sub

    Private Sub btnXemMonHoc_Click(sender As Object, e As EventArgs) Handles btnXemMonHoc.Click
        Dim f As New Form6(check)
        f.ShowDialog()
    End Sub
End Class