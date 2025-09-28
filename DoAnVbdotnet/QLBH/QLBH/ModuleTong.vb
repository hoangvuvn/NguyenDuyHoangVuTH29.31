Imports System.Data.SqlClient

Module Tong

    Public ConnectionString As String = "Data Source=LAPTOP-8FU6GQSJ\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True"

    Public QuyenNV As String = ""
    Public TenDN As String = ""

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function
End Module
