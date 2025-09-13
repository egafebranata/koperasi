Public Class Login
    Dim conn As New SqlClient.SqlConnection(koperasi.My.Settings.koperasiConnectionString)
    Dim comm As New SqlClient.SqlCommand
    Public Sub IsiUser()
        con.Open()
        Dim Str As String = "select * from admin where UserName=UserName"
        'SQLConn.Open()
        PerintahSQL(Str)
        Dim bacaan1 As SqlClient.SqlDataReader = com.ExecuteReader(CommandBehavior.CloseConnection)
        Me.ComboBox1.Items.Clear()
        Me.ComboBox1.ResetText()
        Do While bacaan1.Read
            Me.ComboBox1.Items.Add(bacaan1(0))
        Loop
        con.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Close()
        Form2.ShowDialog()
    End Sub

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        If Me.ComboBox1.Text = "" Then
            MessageBox.Show("Nama User belum dipilih...", "Nama User..!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.ComboBox1.Focus()
            Exit Sub
        End If
        If Me.PasswordTextBox.Text = "" Then
            MessageBox.Show("Password Belum Diisi...", "Password..!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.PasswordTextBox.Focus()
            Exit Sub
        End If
        con.Open()
        Dim ss As String = "select * from admin where UserName ='" & Me.ComboBox1.Text & "'"
        PerintahSQL(ss)
        Dim baca As SqlClient.SqlDataReader = com.ExecuteReader(CommandBehavior.CloseConnection)
        If baca.Read Then
            Dim ak As Integer
            ak = 1234
            If (baca("Password")) = Me.PasswordTextBox.Text Then
                Me.Close()
                nmUS = Me.ComboBox1.Text
                con.Close()
            Else
                MessageBox.Show("Password yang Anda masukkan salah...", "Password..!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.PasswordTextBox.Focus()
                Me.PasswordTextBox.SelectAll()
                con.Close()
                Exit Sub
                MessageBox.Show("Anda Berhasil Login", "Konfirmasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            If Form1.LoginToolStripMenuItem.Text = "Login" Then
                Form1.DataMasterToolStripMenuItem.Enabled = True
                Form1.TransaksiToolStripMenuItem.Enabled = True
                Form1.LaporanToolStripMenuItem.Enabled = True
                Me.Close()
                PasswordTextBox.Text = ""
                Form1.LoginToolStripMenuItem.Text = "Logout"
            Else
                Form1.LoginToolStripMenuItem.Text = "Logout"
                If MsgBox("Yakin Ingin Logout", MsgBoxStyle.OkCancel, "Logout") = MsgBoxResult.Ok Then
                    Form1.DataMasterToolStripMenuItem.Enabled = False
                    Form1.TransaksiToolStripMenuItem.Enabled = False
                    Form1.LaporanToolStripMenuItem.Enabled = False
                ElseIf MsgBoxResult.Cancel Then
                    Form1.LoginToolStripMenuItem.Text = "Logout"
                    Form1.DataMasterToolStripMenuItem.Enabled = True
                    Form1.TransaksiToolStripMenuItem.Enabled = True
                    Form1.LaporanToolStripMenuItem.Enabled = True
                End If
            End If
            End If
        con.Close()
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        PasswordTextBox.Text = ""
    End Sub

    Private Sub Login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PasswordTextBox.Focus()
        con = New SqlClient.SqlConnection("Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True")
        Try
            con.Open()
        Catch ex As Exception
            MessageBox.Show("Dicatat bro: " & vbCrLf & ex.Message)
            'MessageBox.Show("Server SQL tidak aktif, atau identitas ditolak..!", "Periksa Koneksi Server...", MessageBoxButtons.OK, MessageBoxIcon.Stop)

            Application.Exit()
            Exit Sub

        Finally
            con.Close()
            'Application.Exit()
        End Try
        IsiUser()
    End Sub
End Class