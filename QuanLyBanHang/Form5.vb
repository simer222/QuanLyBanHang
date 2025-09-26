Imports System.Data
Imports System.Data.SqlClient
Public Class frmHD

    Private _DBAccess As New DataBaseAccess()
    Private Sub loaddataongridview1()
        Dim sqlQuery As String = "select [MaHoaDon],[TenSanPham],[GiaSanPham],[NgayLap],[TrangThai] from [dbo].[HoaDon]"
        Dim dtable As DataTable = _DBAccess.GetDataTable(sqlQuery)
        Me.dgvHD.DataSource = dtable
        With Me.dgvHD
            .Columns(0).HeaderText = "MaHoaDon"
            .Columns(1).HeaderText = "TenSanPham"
            .Columns(2).HeaderText = "GiaSanPham"
            .Columns(3).HeaderText = "NgayLap"
            .Columns(4).HeaderText = "TrangThai"
        End With
    End Sub


    Private Sub FrmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loaddataongridview1()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click, btnThoat.Click

    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click, btnThem.Click

    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click, btnXoa.Click

    End Sub
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click, btnSua.Click

    End Sub

    Private Sub dtpNL_ValueChanged(sender As Object, e As EventArgs) Handles dtpNL.ValueChanged

    End Sub



End Class