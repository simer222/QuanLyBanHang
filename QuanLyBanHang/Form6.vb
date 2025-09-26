Public Class Form6
    Private _DBAccess As New DataBaseAccess()

    ' Hàm thêm sản phẩm
    Private Function InsertProduct() As Boolean
        Dim sqlQuery As String = "INSERT INTO SanPham ([MaSP],[TenSP],[LoaiSP],[DonGia],[SoLuong]) " &
                                 "VALUES('{0}','{1}','{2}','{3}','{4}')"

        sqlQuery = String.Format(sqlQuery, txtMSP.Text, txtTSP.Text, txtLSP.Text, txtDG.Text, txtSL.Text)

        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function

    ' Hàm sửa sản phẩm
    Private Function UpdateProduct() As Boolean
        Dim sqlQuery As String = "UPDATE SanPham SET " &
                             "[TenSP] = N'{0}', " &
                             "[LoaiSP] = N'{1}', " &
                             "[DonGia] = {2}, " &
                             "[SoLuong] = {3} " &
                             "WHERE [MaSP] = '{4}'"

        sqlQuery = String.Format(sqlQuery,
                             txtTSP.Text,
                             txtLSP.Text,
                             txtDG.Text,
                             txtSL.Text,
                             txtMSP.Text)

        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function

    ' Kiểm tra rỗng
    Private Function IsEmpty() As Boolean
        Return String.IsNullOrEmpty(txtMSP.Text) OrElse
               String.IsNullOrEmpty(txtTSP.Text) OrElse
               String.IsNullOrEmpty(txtLSP.Text) OrElse
               String.IsNullOrEmpty(txtDG.Text) OrElse
               String.IsNullOrEmpty(txtSL.Text)
    End Function

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        If IsEmpty() Then
            MessageBox.Show("Hãy nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim isSuccess As Boolean = False

        If Me.Tag IsNot Nothing AndAlso Me.Tag.ToString() = "edit" Then
            ' Gọi hàm Update
            isSuccess = UpdateProduct()
            If isSuccess Then
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi cập nhật sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            ' Gọi hàm Insert
            isSuccess = InsertProduct()
            If isSuccess Then
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi thêm sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

        If isSuccess Then
            Me.DialogResult = DialogResult.Yes
            Me.Close()
        End If
    End Sub


    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
