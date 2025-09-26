Public Class frmSP
    Private _DBAccess As New DataBaseAccess()

    ' Load danh sách sản phẩm
    Private Sub loaddataongridview()
        Dim sqlQuery As String = "SELECT [MaSP],[TenSP],[LoaiSP],[DonGia],[SoLuong] FROM [dbo].[SanPham]"
        Dim dtable As DataTable = _DBAccess.GetDataTable(sqlQuery)
        Me.dgvTK.DataSource = dtable

        With Me.dgvTK
            .Columns(0).HeaderText = "Mã SP"
            .Columns(1).HeaderText = "Tên SP"
            .Columns(2).HeaderText = "Loại SP"
            .Columns(3).HeaderText = "Đơn giá"
            .Columns(4).HeaderText = "Số lượng"
        End With
    End Sub

    Private Sub frmSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loaddataongridview()
    End Sub

    ' Nút Thêm
    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim frm As New Form6
        frm.ShowDialog()

        If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
            loaddataongridview()
        End If
    End Sub

    ' Nút Sửa
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dgvTK.CurrentRow IsNot Nothing Then
            Dim frm As New Form6

            ' Gán dữ liệu từ grid sang form6
            frm.txtMSP.Text = dgvTK.CurrentRow.Cells(0).Value.ToString()
            frm.txtTSP.Text = dgvTK.CurrentRow.Cells(1).Value.ToString()
            frm.txtLSP.Text = dgvTK.CurrentRow.Cells(2).Value.ToString()
            frm.txtDG.Text = dgvTK.CurrentRow.Cells(3).Value.ToString()
            frm.txtSL.Text = dgvTK.CurrentRow.Cells(4).Value.ToString()

            frm.Tag = "edit"

            frm.ShowDialog()

            If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
                loaddataongridview()
            End If
        Else
            MessageBox.Show("Hãy chọn sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Nút Xóa
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvTK.CurrentRow IsNot Nothing Then
            Dim maSP As String = dgvTK.CurrentRow.Cells(0).Value.ToString()
            Dim result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm " & maSP & " không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim sqlQuery As String = String.Format("DELETE FROM SanPham WHERE MaSP = '{0}'", maSP)
                If _DBAccess.ExecuteNoneQuery(sqlQuery) Then
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    loaddataongridview()
                Else
                    MessageBox.Show("Lỗi khi xóa sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Hãy chọn sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        If frmMN IsNot Nothing Then
            frmMN.Show()
            frmMN.Activate()
        End If
        Me.Close()
    End Sub


End Class
