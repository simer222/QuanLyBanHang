
Public Class frmNV
    Private _DBAccess As New DataBaseAccess()
    Private Sub loaddataongridview1()
        Dim sqlQuery As String = "select [MaNV],[TenNV],[CaLam] from  [dbo].[NhanVien]"
        Dim dtable As DataTable = _DBAccess.GetDataTable(sqlQuery)
        Me.dgvNV.DataSource = dtable
        With Me.dgvNV
            .Columns(0).HeaderText = "Mã NV"
            .Columns(1).HeaderText = "Tên NV"
            .Columns(2).HeaderText = "Ca Lam"
            .Columns(2).Width = 300
        End With
    End Sub

    Private Sub frmNV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loaddataongridview1()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim frm As New Form7
        frm.ShowDialog()

        If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
            loaddataongridview1()
        End If
    End Sub

    Private Sub btnTK_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvNV.CurrentRow IsNot Nothing Then
            Dim maSP As String = dgvNV.CurrentRow.Cells(0).Value.ToString()
            Dim result = MessageBox.Show("Bạn có chắc chắn muốn xóa Nhân viên " & maSP & " không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim sqlQuery As String = String.Format("DELETE FROM NhanVien WHERE MaNV = '{0}'", maSP)
                If _DBAccess.ExecuteNoneQuery(sqlQuery) Then
                    MessageBox.Show("Xóa Nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    loaddataongridview1()
                Else
                    MessageBox.Show("Lỗi khi xóa nhân viên !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            MessageBox.Show("Hãy chọn nhân viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        If frmMN IsNot Nothing Then
            frmMN.Show()
            frmMN.Activate()
        End If
        Me.Close()
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dgvNV.CurrentRow IsNot Nothing Then
            Dim frm As New Form7

            ' Gán dữ liệu từ grid sang form6
            frm.txtMNV.Text = dgvNV.CurrentRow.Cells(0).Value.ToString()
            frm.txtTNV.Text = dgvNV.CurrentRow.Cells(1).Value.ToString()
            frm.dtpCL.Value = dgvNV.CurrentRow.Cells(2).Value.ToString()

            frm.Tag = "edit"

            frm.ShowDialog()

            If frm.DialogResult = Windows.Forms.DialogResult.Yes Then
                loaddataongridview1()
            End If
        Else
            MessageBox.Show("Hãy chọn nhân viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub HienThiDanhSach()
        Throw New NotImplementedException()
    End Sub


End Class