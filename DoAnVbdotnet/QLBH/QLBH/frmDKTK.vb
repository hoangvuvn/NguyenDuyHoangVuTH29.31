Imports System.Data.SqlClient

Public Class frmDKTK
    Private Sub btnDK_Click(sender As Object, e As EventArgs) Handles btnDK.Click
        If txtUser.Text = "" Or txtPass.Text = "" Or rdoADMIN.Checked = "" And rdoNV.Checked = "" Then
            MessageBox.Show("Chưa nhập đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim checkCmd As New SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@ten", conn)
            checkCmd.Parameters.AddWithValue("@ten", txtUser.Text)
            Dim count = CInt(checkCmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Tài khoản đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Dim cmd As New SqlCommand("INSERT INTO TaiKhoan(TenDangNhap, MatKhau, Quyen) VALUES(@ten,@mk,@quyen)", conn)
            cmd.Parameters.AddWithValue("@ten", txtUser.Text)
            cmd.Parameters.AddWithValue("@mk", txtPass.Text)
            cmd.Parameters.AddWithValue("@quyen", rdoADMIN.Checked)
            cmd.Parameters.AddWithValue("@quyen", rdoNV.Checked)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Using
    End Sub

    Private Sub btnFDN_Click(sender As Object, e As EventArgs) Handles btnFDN.Click
        frmDN.Show()
        Me.Hide()
    End Sub

    Private Sub frmDKTK_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub TextBox_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUser.KeyDown, txtPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Me.SelectNextControl(ActiveControl, True, True, True, True)
        End If
    End Sub
End Class