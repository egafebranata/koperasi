Imports System.Data.SqlClient
Imports System.Data
Public Class dataadmin
    Public adapter As SqlClient.SqlDataAdapter
    Dim edit As Boolean
    Dim Us As String
    Dim tabel As New DataTable
    Dim sql As String
    Sub daftar()
        sql = "select * from admin"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        DataGridView1.DataSource = tabel
    End Sub

    Private Sub dataadmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'KoperasiDataSet1.admin' table. You can move, or remove it, as needed.
        'Me.AdminTableAdapter1.Fill(Me.KoperasiDataSet1.admin)
        'TODO: This line of code loads data into the 'KoperasiDataSet.admin' table. You can move, or remove it, as needed.
        Me.AdminTableAdapter.Fill(Me.KoperasiDataSet.admin)
        con = New SqlClient.SqlConnection("Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True")
        username.Focus()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        con.Close()
        con.Open()
        Dim ss As String = "select * from admin where Password ='" & Me.pass.Text & "'"
        PerintahSQL(ss)
        Dim baca As SqlClient.SqlDataReader = com.ExecuteReader(CommandBehavior.CloseConnection)
        If baca.Read Then
            MsgBox("Password Sudah Ada")
            Return
        End If

        con.Close()
        con.Open()
        Dim s As String
        If edit Then
            s = "update  admin " & _
                "set UserName='" & Me.username.Text & "'," & _
                "Password='" & Me.pass.Text & "' where ((UserName) ='" & Us & "')"
        Else
            s = "insert into admin([UserName], Password)" & _
                        "values('" & Me.username.Text & "','" & Me.pass.Text & "')"
            If Me.username.Text = "" Or Me.pass.Text = "" Then Exit Sub
            If Me.pass.Text <> Me.ulangi.Text Then
                MessageBox.Show("Password yang Anda masukkan tidak sama..!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
                daftar()
                con.Close()
                PerintahSQL(s)
                'DataGridView1.DataSource = tabel
                con.Close()
            End If
        End If
    End Sub
End Class