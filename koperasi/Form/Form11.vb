Imports System.Data.SqlClient
Imports System.Data

Public Class Form11
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public tabelsimpananpoko, tabelanggota As New DataTable
    Sub bersih()
        NIP.Text = ""
        Nama.Text = ""
        Jabatan.Text = ""
       
        Label4.Text = "0"
        Label16.Text = "0"
        TextBox1.Text = ""
        setoran.Text = ""
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        setoran.Enabled = False
        penarikan.Text = ""
        
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("No Anggota")
        ComboBox1.Items.Add("Nama")
    End Sub
    Sub daftar()
        sql = "select No_Anggota,Nama,Jabatan from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelanggota.Clear()
        adapter.Fill(tabelanggota)
        dgv1.DataSource = tabelanggota
    End Sub
    Sub daftar1()
        sql = "select * from simpananpoko"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelsimpananpoko.Clear()
        adapter.Fill(tabelsimpananpoko)
        dgvsimpanan.DataSource = tabelsimpananpoko
        dgvdatapoko.DataSource = tabelsimpananpoko
    End Sub
    Sub saldo(ByVal satu As String)
        con.Open()
        sql = "select SUM(Simpanan) AS setsu, SUM(Penarikan) AS pen  from simpananpoko where No_Anggota = '" & satu & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            Label16.Text = reader(0) - reader(1)
        Else
            Label16.Text = "0"
        End If
        con.Close()
        reader.Close()
    End Sub
    Private Sub klik()
        Try
            Me.NIP.Text = Me.dgv1.Item(0, dgv1.CurrentRow.Index).Value
            Me.Nama.Text = Me.dgv1.Item(1, dgv1.CurrentRow.Index).Value
            Me.Jabatan.Text = Me.dgv1.Item(2, dgv1.CurrentRow.Index).Value
            saldo(NIP.Text)

        Catch ex As Exception
            
        End Try
        setoran.Focus()
    End Sub

    Private Sub Form11_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        setoran.Enabled = False
        penarikan.Enabled = False
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        Button4.Enabled = False
        TextBox2.Enabled = False
        TabControl1.DeselectTab(1)

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("No Anggota")
        ComboBox1.Items.Add("Nama")
        TextBox1.Focus()
        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        daftar()
        daftar1()
        bersih()
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        con.Open()
        If ComboBox1.Text = "No Anggota" Then
            sql = "select * from anggota where No_Anggota like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            dgv1.DataSource = tabelanggota
            con.Close()
            TextBox1.Focus()
            con.Close()
        ElseIf ComboBox1.Text = "Nama" Then
            sql = "select * from anggota where Nama like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            dgv1.DataSource = tabelanggota
            TextBox1.Focus()
            con.Close()
        End If
        con.Close()
    End Sub

    Private Sub dgv1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgv1.CellContentClick
        klik()
        con.Close()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click

        If NIP.Text = "" Then
            MessageBox.Show("NIP Masih Kosong", "NIP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf Nama.Text = "" Then
            MessageBox.Show("Nama Masih Kosong", "Nama", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        con.Close()
        con.Open()
        sql = "insert into simpananpoko (No_Anggota,Nama,Jabatan,Tanggal,Simpanan,Penarikan) values('" & NIP.Text & "','" & Nama.Text & "','" & Jabatan.Text & "','" & Format(tanggal.Value, "yyyy-MM-dd") & "','" & setoran.Text & "','" & penarikan.Text & "')"

        If MsgBox("Yakin Data Anda Sudah Benar", MsgBoxStyle.YesNo, "PERHATIAN") = MsgBoxResult.No Then
            NIP.Focus()
            Return
        Else
            If MsgBoxResult.Yes Then
                com = New SqlClient.SqlCommand(sql, con)
                com.ExecuteNonQuery()
                daftar1()
                bersih()
            End If
            con.Close()
        End If
        con.Close()
    End Sub

    Private Sub penarikan_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles penarikan.KeyUp
        Label4.Text = Val(Label16.Text) - Val(penarikan.Text) + Val(setoran.Text)
    End Sub


    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        TextBox1.Focus()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        bersih()
        Label16.Text = "0"
        Button4.Enabled = False
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
        setoran.Enabled = False
        penarikan.Enabled = False
        Button4.Enabled = False
        bersih()
        Label16.Text = 0
        RadioButton3.Checked = False
        RadioButton3.Checked = False
        TextBox2.Enabled = False

    End Sub

    Private Sub setoran_KeyUp(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles setoran.KeyUp
        Label4.Text = Val(Label16.Text) + Val(setoran.Text) - Val(penarikan.Text)
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            Label16.Text = Label16.Text
            setoran.Enabled = True
            Button4.Enabled = True
            penarikan.Text = ""
            setoran.Focus()
        Else
            If RadioButton1.Checked = False Then
                setoran.Enabled = False
                setoran.Text = ""
                Button4.Enabled = False
            End If
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            penarikan.Enabled = True
            Button4.Enabled = True
            setoran.Text = ""
            penarikan.Focus()
        Else
            If RadioButton2.Checked = False Then
                penarikan.Enabled = False
                setoran.Text = ""
                Button4.Enabled = False
            End If
        End If

        If Label16.Text = "0" Then
            MsgBox("Anda Belum Memiliki Saldo")
            Label16.Text = ""
            RadioButton2.Checked = False
            penarikan.ReadOnly = True
            Return
        ElseIf Label16.Text = Label16.Text Then
            penarikan.ReadOnly = False
        End If
    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked = True Then
            TextBox2.Enabled = True
            TextBox2.Text = ""
            TextBox2.Focus()
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked = True Then
            TextBox2.Enabled = True
            TextBox2.Text = ""
            TextBox2.Focus()
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Me.Close()
        RadioButton3.Checked = False
        RadioButton4.Checked = False
        TextBox2.Text = ""
        TextBox2.Enabled = False
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged
        con.Open()
        If RadioButton3.Checked = True Then
            sql = "select * from simpananpoko where No_Anggota like '%" & TextBox2.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelsimpananpoko.Clear()
            adapter.Fill(tabelsimpananpoko)
            dgvdatapoko.DataSource = tabelsimpananpoko
            con.Close()
        ElseIf RadioButton4.Checked = True Then
            sql = "select * from simpananpoko where Nama like '%" & TextBox2.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelsimpananpoko.Clear()
            adapter.Fill(tabelsimpananpoko)
            dgvdatapoko.DataSource = tabelsimpananpoko
        End If
        con.Close()
        con.Close()
    End Sub
End Class