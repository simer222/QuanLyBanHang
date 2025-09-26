Public Class frmDN
    Private Const correctUsername As String = "admin"
    Private Const correctPassword As String = "123456"
    Public Property frmMN As Object

    Private Sub btnDN_Click(sender As Object, e As EventArgs) Handles btnDN.Click, btnDN.Click
        Dim username As String = txtTDN.Text.Trim()
        Dim password As String = txtMK.Text

        If username = correctUsername AndAlso password = correctPassword Then
            ' Đăng nhập thành công, mở Form2
            Dim frmMN As New frmMN()
            frmMN.Show()
            Me.Hide()
        Else
            ' Sai thông tin, hiển thị thông báo
            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu. Vui lòng thử lại.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtMK.Clear()
            txtMK.Focus()
        End If
    End Sub
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click, btnThoat.Click
        Application.Exit()
    End Sub
End Class
