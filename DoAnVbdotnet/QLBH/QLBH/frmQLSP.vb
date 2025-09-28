Imports System.Data.SqlClient
Public Class frmQLSP
    Private Sub frmQLSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSanPham()
        LoadComboBox()
    End Sub

    Private Sub LoadSanPham()
        Using conn As New SqlConnection(ConnectionString)
            Dim da As New SqlDataAdapter("SELECT * FROM SanPham", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub LoadComboBox()
        Using conn As New SqlConnection(ConnectionString)
            Dim da As New SqlDataAdapter("SELECT MaSP FROM SanPham", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            cboTimKiem.Items.Clear()
            cboTimKiem.Items.Add("Tất cả")
            For Each row As DataRow In dt.Rows
                cboTimKiem.Items.Add(row("MaSP").ToString())
            Next
            cboTimKiem.SelectedIndex = 0
        End Using
    End Sub

    Private Function KiemTraMaSP(maSP As String) As Boolean
        Using conn As New SqlConnection(ConnectionString)
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM SanPham WHERE MaSP=@ma"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", maSP)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maSP As String = txtMaSP.Text.Trim()
        Dim tenSP As String = txtTenSP.Text.Trim()
        Dim soLuong As String = txtSL.Text.Trim()
        Dim donGia As String = txtDG.Text.Trim()
        If maSP = "" Or tenSP = "" Or soLuong = "" Or donGia = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If KiemTraMaSP(maSP) Then
            MessageBox.Show("Mã sản phẩm đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Using conn As New SqlConnection(ConnectionString)
            conn.Open()
            Dim sql As String = "INSERT INTO SanPham (MaSP, TenSP, HangTonKho, DonGia) VALUES (@ma, @ten, @sl, @gia)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", maSP)
            cmd.Parameters.AddWithValue("@ten", tenSP)
            cmd.Parameters.AddWithValue("@sl", soLuong)
            cmd.Parameters.AddWithValue("@gia", donGia)
            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo")
        LoadSanPham()
        LoadComboBox()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dgvHienThi.CurrentRow IsNot Nothing Then
            Dim maSP As String = dgvHienThi.CurrentRow.Cells("MaSP").Value.ToString()
            Dim tenSP As String = txtTenSP.Text.Trim()
            Dim soLuong As String = txtSL.Text.Trim()
            Dim donGia As String = txtDG.Text.Trim()
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "UPDATE SanPham SET TenSP=@ten, HangTonKho=@sl, DonGia=@gia WHERE MaSP=@ma"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ma", maSP)
                cmd.Parameters.AddWithValue("@ten", tenSP)
                cmd.Parameters.AddWithValue("@sl", soLuong)
                cmd.Parameters.AddWithValue("@gia", donGia)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo")
            LoadSanPham()
            LoadComboBox()
        End If
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvHienThi.CurrentRow IsNot Nothing Then
            Dim maSP As String = dgvHienThi.CurrentRow.Cells("MaSP").Value.ToString()
            If MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Using conn As New SqlConnection(ConnectionString)
                    conn.Open()
                    Dim sql As String = "DELETE FROM SanPham WHERE MaSP=@ma"
                    Dim cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@ma", maSP)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo")
                LoadSanPham()
                LoadComboBox()
            End If
        End If
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim maSP As String = cboTimKiem.SelectedItem.ToString()
        Using conn As New SqlConnection(ConnectionString)
            Dim sql As String
            If maSP = "Tất cả" Then
                sql = "SELECT * FROM SanPham"
            Else
                sql = "SELECT * FROM SanPham WHERE MaSP=@ma"
            End If
            Dim da As New SqlDataAdapter(sql, conn)
            If maSP <> "Tất cả" Then
                da.SelectCommand.Parameters.AddWithValue("@ma", maSP)
            End If
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub dgvHienThi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHienThi.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHienThi.Rows(e.RowIndex)
            txtMaSP.Text = row.Cells("MaSP").Value.ToString()
            txtTenSP.Text = row.Cells("TenSP").Value.ToString()
            txtSL.Text = row.Cells("HangTonKho").Value.ToString()
            txtDG.Text = row.Cells("DonGia").Value.ToString()
        End If
    End Sub

    Private Sub TextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMaSP.KeyDown, txtTenSP.KeyDown, txtDG.KeyDown, txtSL.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Me.SelectNextControl(ActiveControl, True, True, True, True)
        End If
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