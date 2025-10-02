Friend Class MySqlCommand
    Private query As String
    Private conn As MySqlConnection

    Public Sub New(query As String, conn As MySqlConnection)
        Me.query = query
        Me.conn = conn
    End Sub

    Friend Function Parameters() As Object
        Throw New NotImplementedException()
    End Function

    Friend Function ExecuteNonQuery() As Integer
        Throw New NotImplementedException()
    End Function
End Class
