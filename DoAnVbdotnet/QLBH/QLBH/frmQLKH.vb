Imports System.Data.SqlClient
Public Class frmQLKH
    Private Sub frmQLKH_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadKhachHang()
        LoadComboBox()
    End Sub

    Private Sub LoadKhachHang()
        Using conn As New SqlConnection(ConnectionString)
            Dim da As New SqlDataAdapter("SELECT * FROM KhachHang", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub LoadComboBox()
        Using conn As New SqlConnection(ConnectionString)
            Dim da As New SqlDataAdapter("SELECT TenKH FROM KhachHang", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cboTimKiem.Items.Clear()
            cboTimKiem.Items.Add("Tất cả")
            For Each row As DataRow In dt.Rows
                cboTimKiem.Items.Add(row("TenKH").ToString())
            Next
            cboTimKiem.SelectedIndex = 0
        End Using
    End Sub

    Private Function KiemTraMaKH(maKH As String) As Boolean
        Using conn As New SqlConnection(ConnectionString)
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM KhachHang WHERE MaKH=@ma"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", maKH)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maKH As String = txtMaKH.Text.Trim()
        Dim tenKH As String = txtTenKH.Text.Trim()
        Dim diachi As String = txtDiaChi.Text.Trim()
        Dim sdt As String = txtSDT.Text.Trim()

        If maKH = "" Or tenKH = "" Or diachi = "" Or sdt = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If KiemTraMaKH(maKH) Then
            MessageBox.Show("Mã khách hàng đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Using conn As New SqlConnection(ConnectionString)
            conn.Open()
            Dim sql As String = "INSERT INTO KhachHang (MaKH, TenKH, DiaChi, SDT) VALUES (@ma, @ten, @diachi, @sdt)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@ma", maKH)
            cmd.Parameters.AddWithValue("@ten", tenKH)
            cmd.Parameters.AddWithValue("@diachi", diachi)
            cmd.Parameters.AddWithValue("@sdt", sdt)
            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Thêm khách hàng thành công!", "Thông báo")
        LoadKhachHang()
        LoadComboBox()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dgvHienThi.CurrentRow IsNot Nothing Then
            Dim maKH As String = dgvHienThi.CurrentRow.Cells("MaKH").Value.ToString()
            Dim tenKH As String = txtTenKH.Text.Trim()
            Dim diachi As String = txtDiaChi.Text.Trim()
            Dim sdt As String = txtSDT.Text.Trim()

            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "UPDATE KhachHang SET TenKH=@ten, DiaChi=@diachi, SDT=@sdt WHERE MaKH=@ma"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ma", maKH)
                cmd.Parameters.AddWithValue("@ten", tenKH)
                cmd.Parameters.AddWithValue("@diachi", diachi)
                cmd.Parameters.AddWithValue("@sdt", sdt)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Sửa khách hàng thành công!", "Thông báo")
            LoadKhachHang()
            LoadComboBox()
        End If
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvHienThi.CurrentRow IsNot Nothing Then
            Dim maKH As String = dgvHienThi.CurrentRow.Cells("MaKH").Value.ToString()

            If MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Using conn As New SqlConnection(ConnectionString)
                    conn.Open()
                    Dim sql As String = "DELETE FROM KhachHang WHERE MaKH=@ma"
                    Dim cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@ma", maKH)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo")
                LoadKhachHang()
                LoadComboBox()
            End If
        End If
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim MaKH As String = cboTimKiem.SelectedItem.ToString()
        Using conn As New SqlConnection(ConnectionString)
            Dim sql As String
            If MaKH = "Tất cả" Then
                sql = "SELECT * FROM KhachHang"
            Else
                sql = "SELECT * FROM KhachHang WHERE MaKH=@ma"
            End If
            Dim da As New SqlDataAdapter(sql, conn)
            If MaKH <> "Tất cả" Then
                da.SelectCommand.Parameters.AddWithValue("@ma", MaKH)
            End If
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHienThi.DataSource = dt
        End Using
    End Sub

    Private Sub dgvHienThi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHienThi.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHienThi.Rows(e.RowIndex)
            txtMaKH.Text = row.Cells("MaKH").Value.ToString()
            txtTenKH.Text = row.Cells("TenKH").Value.ToString()
            txtDiaChi.Text = row.Cells("DiaChi").Value.ToString()
            txtSDT.Text = row.Cells("SDT").Value.ToString()
        End If
    End Sub

    Private Sub TextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMaKH.KeyDown, txtTenKH.KeyDown, txtDiaChi.KeyDown, txtSDT.KeyDown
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