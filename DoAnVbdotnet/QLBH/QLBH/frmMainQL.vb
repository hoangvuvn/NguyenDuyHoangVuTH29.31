Public Class frmMainQL
    Public Property QL As String
    Private Sub btnQLKH_Click(sender As Object, e As EventArgs) Handles btnQLKH.Click
        frmQLKH.Show()
        Me.Hide()
    End Sub

    Private Sub btnQLSP_Click(sender As Object, e As EventArgs) Handles btnQLSP.Click
        frmQLSP.Show()
        Me.Hide()
    End Sub

    Private Sub btnQLHD_Click(sender As Object, e As EventArgs) Handles btnQLHD.Click
        frmQLHD.Show()
        Me.Hide()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        frmDN.Show()
        Me.Hide()
    End Sub

    Private Sub btnQLNV_Click(sender As Object, e As EventArgs) Handles btnQLNV.Click
        frmQLNV.Show()
        Me.Hide()
    End Sub

    Private Sub btnQLTK_Click(sender As Object, e As EventArgs) Handles btnQLTK.Click

    End Sub
End Class