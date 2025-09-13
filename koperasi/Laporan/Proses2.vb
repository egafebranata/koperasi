Imports System.Data.SqlClient
Imports System.Data
Public Class Proses2
    Public Tanggal1, Tanggal2 As String
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reder As SqlClient.SqlDataReader
    Public tabel As New DataTable
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Tanggal1 = Format(DateTimePicker1.Value, "yyyy-MM-dd")
        Tanggal2 = Format(DateTimePicker2.Value, "yyyy-MM-dd")
        MsgBox("Tanggal Yang Anda Ingin Proses Adalah " & Tanggal1 & " s/d " & Tanggal2, MsgBoxStyle.OkOnly)
        LapSimpananManasuka.Show()
    End Sub
End Class