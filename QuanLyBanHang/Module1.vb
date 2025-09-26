Imports System.Data.SqlClient

Module Module1
    Public Sub XoaNhanVien(maNV As String)
        Using conn As New SqlConnection(ConnectionString)
            Using cmd As New SqlCommand("DELETE FROM NhanVien WHERE MaNV = @MaNV", conn)
                cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar, 50).Value = maNV
                conn.Open()
                Dim affected As Integer = cmd.ExecuteNonQuery()
                If affected = 0 Then
                    Throw New Exception("Không tìm thấy Mã NV cần xóa.")
                End If
            End Using
        End Using
    End Sub

    Private Function ConnectionString() As String
        Throw New NotImplementedException()
    End Function

    ' Các hàm khác (ví dụ GetNhanVienAll, ThemNhanVien, CapNhatNhanVien, ...)
    ' ...
End Module
