Imports System.Data.SqlClient
Imports System.Data

Public Class Form4
    Public koneksi, sql As String
    Public conn As New SqlConnection(koperasi.My.Settings.koperasiConnectionString)
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public ds As DataSet
    Public tabelanggota As New DataTable
    Public simpanan As New DataTable
    Public cari, keyword As String

    Sub bersih()
        TextBox1.Text = ""
    End Sub
    Sub daftar()
        sql = "select * from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelanggota.Clear()
        adapter.Fill(tabelanggota)
        DataGridView1.DataSource = tabelanggota
        Label6.Text = DataGridView1.Rows.Count
    End Sub
    
    Private Sub dgklik()
        Try
            Me.nip.Text = Me.DataGridView1.Item(0, DataGridView1.CurrentRow.Index).Value
            Me.nama.Text = Me.DataGridView1.Item(1, DataGridView1.CurrentRow.Index).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
#Region "metode Form Load"
    Private Sub Form4_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Focus()
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("No. Anggota")
        ComboBox1.Items.Add("Nama")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()
        bersih()
        con.Close()
        'Label6.Text = DataGridView1.Rows.Count
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False

    End Sub
#End Region


#Region "Metode Tambah Anggota"
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If MessageBox.Show("Apakah Anda Ingin Menambah Data Anggota ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            Exit Sub
        End If
        con.Close()
        Form3.ShowDialog()
    End Sub
#End Region


#Region "Metode pencarian"

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        con.Open()
        If ComboBox1.Text = "No. Anggota" Then
            sql = "select * from anggota where No_anggota like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            DataGridView1.DataSource = tabelanggota
            con.Close()
            TextBox1.Focus()
            con.Close()
        ElseIf ComboBox1.Text = "Nama" Then
            sql = "select * from anggota where Nama like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            DataGridView1.DataSource = tabelanggota
            TextBox1.Focus()
            con.Close()
        End If
        con.Close()
    End Sub
#End Region


#Region "Metode Update"
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If MessageBox.Show("Apakah Anda Ingin Mengubah Data Anda ?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
            Exit Sub
        End If
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        con.Close()
        Form10.Show()

        Form10.nip.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(1).Value.ToString()
        Form10.nama.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(2).Value.ToString()
        Form10.cbjenisKelamin.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(3).Value.ToString()
        Form10.jabatan.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(4).Value.ToString()
        Form10.alamat.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(5).Value.ToString()
        Form10.telp.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(6).Value.ToString()
        Form10.hp.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(7).Value.ToString()
        Form10.DateTimePicker1.Text = DataGridView1.CurrentRow.Cells(8).Value.ToString
        Form10.nama.Focus()
    End Sub
#End Region


#Region "Metode Batal"
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        TextBox1.Focus()
    End Sub
#End Region


#Region "Metode Datagridview"
    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        dgklik()

        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
    End Sub
#End Region


#Region "Combobox"
    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        TextBox1.Focus()
        TextBox1.Clear()
    End Sub
#End Region


#Region "Metode Delete"
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        con.Open()
        If MsgBox("Apakah Anda Ingin Mengapus Data sbb : ====================================================  ID Anggota   : " & nip.Text & "                                                                                                                  No Anggota : " & nama.Text & " ==================================================== Jika Ingin Menghapusnya Tekan * Yes * | Jika Tidak Tekan * No * ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            sql = "delete from anggota where ID='" & nip.Text & "'"
            com = New SqlClient.SqlCommand(sql, con)
            com.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Data Dengan | | ID Anggota : " & nip.Text & " | | No Anggota : " & nama.Text & " | | Berhasil Dihapus")
            com.Dispose()
            bersih()
            daftar()
            Button4.Enabled = False
            Button3.Enabled = False
            Button5.Enabled = False
            con.Close()
        ElseIf MsgBoxResult.No Then
            Button4.Enabled = False
            Button3.Enabled = False
            Button5.Enabled = False
            Try
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Information)
            End Try
            con.Close()
        End If
        con.Close()
    End Sub
#End Region

End Class