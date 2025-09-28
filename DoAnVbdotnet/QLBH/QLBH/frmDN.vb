Imports System.Data.SqlClient

Public Class frmDN
    Private Sub frmDN_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTenDN()
    End Sub

    Private Sub LoadTenDN()
        Using conn As SqlConnection = GetConnection()
            Dim da As New SqlDataAdapter("SELECT TenDangNhap FROM TaiKhoan", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            cboUser.DataSource = dt
            cboUser.DisplayMember = "TenDangNhap"
            cboUser.ValueMember = "TenDangNhap"
        End Using
    End Sub

    Private Sub btnDN_Click(sender As Object, e As EventArgs) Handles btnDN.Click
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim cmd As New SqlCommand("SELECT Quyen FROM TaiKhoan WHERE TenDangNhap=@ten AND MatKhau=@mk", conn)
            cmd.Parameters.AddWithValue("@ten", cboUser.SelectedValue.ToString())
            cmd.Parameters.AddWithValue("@mk", txtPass.Text)

            Dim quyen = cmd.ExecuteScalar()
            If quyen IsNot Nothing Then
                QuyenNV = quyen.ToString()
                TenDN = cboUser.SelectedValue.ToString()

                MessageBox.Show("Đăng nhập thành công với quyền: " & TenDN)

                Me.Hide()
                If QuyenNV = "Admin" Then
                    Dim f As New frmMainQL
                    f.Show()
                Else
                    Dim f As New frmMainNV()
                    f.Show()
                End If
                Me.Hide()
            Else
                MessageBox.Show("Sai mật khẩu!")
            End If
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnDK_Click(sender As Object, e As EventArgs) Handles btnDK.Click
        frmDKTK.Show()
        Me.Hide()
    End Sub

    Private Sub btnQLTK_Click(sender As Object, e As EventArgs)
        frmQLTK.Show()
        Me.Hide()
    End Sub
End Class
