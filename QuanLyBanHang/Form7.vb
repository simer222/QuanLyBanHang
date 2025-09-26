Imports System.Xml

Public Class Form7
    Private _DBAccess As New DataBaseAccess()
    Private Function InsertProduct() As Boolean
        Dim sqlQuery As String = "INSERT INTO SanPham ([MaNV],[TenNV],[CaLam]) " &
                                 "VALUES('{0}','{1}','{2}')"

        sqlQuery = String.Format(sqlQuery, txtMNV.Text, txtTNV.Text, dtpCL.Value)

        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function
    Private Function UpdateProduct() As Boolean
        Dim sqlQuery As String = "UPDATE SanPham SET " &
                             "[TenSP] = N'{0}', " &
                             "[LoaiSP] = N'{1}', " &
                             "[DonGia] = {2}, " &
                             "[SoLuong] = {3} " &
                             "WHERE [MaSP] = '{4}'"

        sqlQuery = String.Format(sqlQuery,
                             txtTNV.Text,
                             dtpCL.Value,
                             txtMNV.Text)

        Return _DBAccess.ExecuteNoneQuery(sqlQuery)
    End Function
    Private Function IsEmpty() As Boolean
        Return String.IsNullOrEmpty(txtMNV.Text) OrElse
               String.IsNullOrEmpty(txtTNV.Text) OrElse
               String.IsNullOrEmpty(dtpCL.Value)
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
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi cập nhật nhân viên !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            ' Gọi hàm Insert
            isSuccess = InsertProduct()
            If isSuccess Then
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Lỗi khi thêm nhân viên !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

        If isSuccess Then
            Me.DialogResult = DialogResult.Yes
            Me.Close()
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class