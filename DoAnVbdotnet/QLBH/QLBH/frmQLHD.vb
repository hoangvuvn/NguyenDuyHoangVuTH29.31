Imports System.Data.SqlClient

Public Class frmQLHD

    Private Sub frmQLHD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadComboBox()
    End Sub

    Private Sub LoadData()
        Using conn As SqlConnection = GetConnection()
            Dim da As New SqlDataAdapter("SELECT * FROM HoaDon", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub LoadComboBox()
        Using conn As SqlConnection = GetConnection()
            Dim daKH As New SqlDataAdapter("SELECT MaKH FROM KhachHang", conn)
            Dim dtKH As New DataTable()
            daKH.Fill(dtKH)
            cboMaKH.DataSource = dtKH
            cboMaKH.DisplayMember = "MaKH"
            Dim daNV As New SqlDataAdapter("SELECT MaNV FROM NhanVien", conn)
            Dim dtNV As New DataTable()
            daNV.Fill(dtNV)
            cboMaNV.DataSource = dtNV
            cboMaNV.DisplayMember = "MaNV"
            Dim daSP As New SqlDataAdapter("SELECT MaSP, DonGia FROM SanPham", conn)
            Dim dtSP As New DataTable()
            daSP.Fill(dtSP)
            cboMaSP.DataSource = dtSP
            cboMaSP.DisplayMember = "MaSP"
            cboMaSP.ValueMember = "DonGia"
        End Using
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If txtMaHD.Text = "" Or cboMaKH.Text = "" Or cboMaNV.Text = "" Or cboMaSP.Text = "" Or txtSoLuong.Text = "" Then
            MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo")
            Exit Sub
        End If

        Dim donGia As Integer = CInt(cboMaSP.SelectedValue)
        Dim soLuong As Integer = CInt(txtSoLuong.Text)
        Dim tongTien As Integer = donGia * soLuong
        txtTongTien.Text = tongTien.ToString()
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sqlHD As String = "INSERT INTO HoaDon(MaHD, NgayLap, MaKH, MaNV, TongTien) VALUES(@MaHD,@NgayLap,@MaKH,@MaNV,@TongTien)"
            Dim cmdHD As New SqlCommand(sqlHD, conn)
            cmdHD.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdHD.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
            cmdHD.Parameters.AddWithValue("@MaKH", cboMaKH.Text)
            cmdHD.Parameters.AddWithValue("@MaNV", cboMaNV.Text)
            cmdHD.Parameters.AddWithValue("@TongTien", tongTien)
            cmdHD.ExecuteNonQuery()
            Dim sqlCT As String = "INSERT INTO ChiTietHD(MaHD, MaSP, SoLuong) VALUES(@MaHD,@MaSP,@SoLuong)"
            Dim cmdCT As New SqlCommand(sqlCT, conn)
            cmdCT.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdCT.Parameters.AddWithValue("@MaSP", cboMaSP.Text)
            cmdCT.Parameters.AddWithValue("@SoLuong", soLuong)
            cmdCT.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Thêm hóa đơn thành công!", "Thông báo")
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sqlHD As String = "UPDATE HoaDon SET NgayLap=@NgayLap, MaKH=@MaKH, MaNV=@MaNV, TongTien=@TongTien WHERE MaHD=@MaHD"
            Dim cmdHD As New SqlCommand(sqlHD, conn)
            cmdHD.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdHD.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
            cmdHD.Parameters.AddWithValue("@MaKH", cboMaKH.Text)
            cmdHD.Parameters.AddWithValue("@MaNV", cboMaNV.Text)
            cmdHD.Parameters.AddWithValue("@TongTien", txtTongTien.Text)
            cmdHD.ExecuteNonQuery()
            Dim sqlCT As String = "UPDATE ChiTietHD SET MaSP=@MaSP, SoLuong=@SoLuong WHERE MaHD=@MaHD"
            Dim cmdCT As New SqlCommand(sqlCT, conn)
            cmdCT.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdCT.Parameters.AddWithValue("@MaSP", cboMaSP.Text)
            cmdCT.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
            cmdCT.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Sửa hóa đơn thành công!", "Thông báo")
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sqlCT As String = "DELETE FROM ChiTietHD WHERE MaHD=@MaHD"
            Dim cmdCT As New SqlCommand(sqlCT, conn)
            cmdCT.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdCT.ExecuteNonQuery()
            Dim sqlHD As String = "DELETE FROM HoaDon WHERE MaHD=@MaHD"
            Dim cmdHD As New SqlCommand(sqlHD, conn)
            cmdHD.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdHD.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo")
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        If QuyenNV = "Admin" Then
            Dim f As New frmMainQL()
            f.Show()
        ElseIf QuyenNV = "NhanVien" Then
            Dim f As New frmMainNV()
            f.Show()
        End If
    End Sub
End Class