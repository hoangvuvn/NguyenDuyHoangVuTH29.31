Public Class frmMainNV
    Public Property NV As String
    Private Sub btnQLKH_Click(sender As Object, e As EventArgs) Handles btnQLKH.Click
        frmQLKH.Show()
    End Sub

    Private Sub btnQLSP_Click(sender As Object, e As EventArgs) Handles btnQLSP.Click
        frmQLSP.Show()
    End Sub

    Private Sub btnQLHD_Click(sender As Object, e As EventArgs) Handles btnQLHD.Click
        frmQLHD.Show()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        frmDN.Show()
        Me.Hide()
    End Sub
End Class