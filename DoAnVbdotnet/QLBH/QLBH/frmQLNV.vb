Imports System.Data.SqlClient

Public Class frmQLNV
    Private Sub frmQLNV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Using conn As SqlConnection = GetConnection()
            Dim da As New SqlDataAdapter("SELECT * FROM NhanVien", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If txtMaNV.Text = "" Or txtTenNV.Text = "" Or txtChucVu.Text = "" Or txtLuong.Text = "" Then
            MessageBox.Show("Vui lòng nhập đủ thông tin!", "Thông báo")
            Exit Sub
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "INSERT INTO NhanVien(MaNV, TenNV, ChucVu, Luong) VALUES(@MaNV,@TenNV,@ChucVu,@Luong)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.Parameters.AddWithValue("@Luong", CInt(txtLuong.Text))
            cmd.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo")
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If txtMaNV.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên để sửa!", "Thông báo")
            Exit Sub
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "UPDATE NhanVien SET TenNV=@TenNV, ChucVu=@ChucVu, Luong=@Luong WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.Parameters.AddWithValue("@Luong", CInt(txtLuong.Text))
            cmd.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Sửa nhân viên thành công!", "Thông báo")
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaNV.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên để xóa!", "Thông báo")
            Exit Sub
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim sql As String = "DELETE FROM NhanVien WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.ExecuteNonQuery()
        End Using
        LoadData()
        MessageBox.Show("Xóa nhân viên thành công!", "Thông báo")
    End Sub

    Private Sub dgvHienThi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHienThi.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHienThi.Rows(e.RowIndex)
            txtMaNV.Text = row.Cells("MaNV").Value.ToString()
            txtTenNV.Text = row.Cells("TenNV").Value.ToString()
            txtChucVu.Text = row.Cells("ChucVu").Value.ToString()
            txtLuong.Text = row.Cells("Luong").Value.ToString()
        End If
    End Sub

    Private Sub TextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMaNV.KeyDown, txtTenNV.KeyDown, txtChucVu.KeyDown, txtLuong.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Me.SelectNextControl(ActiveControl, True, True, True, True)
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        frmMainQL.Show()
        Me.Hide()
    End Sub
End Class
