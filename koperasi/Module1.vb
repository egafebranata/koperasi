Imports System.Data.SqlClient

Module Module1
    Public form As New Windows.Forms.Form
    Public con As New SqlConnection(koperasi.My.Settings.koperasiConnectionString)
    Public com As New SqlCommand
    Public nmUS As String

    Public Sub PerintahSQL(ByRef S As String)

        com = New SqlCommand(S, con)
        com.CommandType = CommandType.Text
        com.ExecuteNonQuery()

    End Sub
End Module
