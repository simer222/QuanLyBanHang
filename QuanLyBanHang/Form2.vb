Public Class frmMN
    Private Sub btnTSP_Click(sender As Object, e As EventArgs) Handles btnTSP.Click
        Dim frmSP As New frmSP
        frmSP.Show()
    End Sub

    Private Sub btnHD_Click(sender As Object, e As EventArgs) Handles btnHD.Click
        Dim frmHD As New frmHD()
        frmHD.Show()
    End Sub

    Private Sub btnDX_Click(sender As Object, e As EventArgs) Handles btnDX.Click
        Me.Hide()
        Dim frmDN As New frmDN()
        frmDN.Show()
    End Sub

    Private Sub btnNV_Click(sender As Object, e As EventArgs) Handles btnNV.Click
        Dim frmNV As New frmNV()
        frmNV.Show()
    End Sub
End Class