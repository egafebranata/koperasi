
Public Class Form1
   

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label1.Text = TimeOfDay
        Label2.Text = Format(Now, "dddd,dd MMMMM yyyy")
    End Sub

    Private Sub AdminToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdminToolStripMenuItem.Click
        Form2.ShowDialog()
    End Sub

    Private Sub RekapSimpananPerAnggotaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RekapSimpananPerAnggotaToolStripMenuItem.Click
        Form6.ShowDialog()
        con.Close()
    End Sub

    Private Sub LoginToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoginToolStripMenuItem.Click
        If LoginToolStripMenuItem.Text = "Login" Then
            Login.ShowDialog()
            Login.PasswordTextBox.Focus()
        ElseIf MsgBox("Yakin Ingin Logout", MsgBoxStyle.OkCancel, "Logout") = MsgBoxResult.Ok Then
            DataMasterToolStripMenuItem.Enabled = False
            TransaksiToolStripMenuItem.Enabled = False
            LaporanToolStripMenuItem.Enabled = False
            LoginToolStripMenuItem.Text = "Login"
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
     
        DataMasterToolStripMenuItem.Enabled = False
        TransaksiToolStripMenuItem.Enabled = False
        LaporanToolStripMenuItem.Enabled = False
        Login.ShowDialog()
    End Sub

    Private Sub RekapSimpananSeluruhAnggotaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RekapSimpananSeluruhAnggotaToolStripMenuItem.Click
        Form7.ShowDialog()
    End Sub

    Private Sub AngsuranPinjamanAnggotaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AngsuranPinjamanAnggotaToolStripMenuItem.Click
        Form8.ShowDialog()
    End Sub

    Private Sub KeluarToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeluarToolStripMenuItem.Click
        If MsgBox("Yakin Akan Keluar", MsgBoxStyle.OkCancel, "PERHATIAN") = MsgBoxResult.Ok Then
            Me.Close()
        End If
    End Sub

    Private Sub SimpananPokokToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpananPokokToolStripMenuItem.Click
        Form11.ShowDialog()
    End Sub

    Private Sub SimpananWajibToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpananWajibToolStripMenuItem.Click
        Form12.ShowDialog()

    End Sub

    Private Sub SimpananManasukaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpananManasukaToolStripMenuItem.Click
        Form13.ShowDialog()
    End Sub

    Private Sub AngsuranPinjamanAnggotaToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AngsuranPinjamanAnggotaToolStripMenuItem1.Click
        Form9.ShowDialog()
    End Sub

    Private Sub AnggotaToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AnggotaToolStripMenuItem3.Click
        Form4.ShowDialog()
    End Sub

    Private Sub PendaftaranAnggotaToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PendaftaranAnggotaToolStripMenuItem1.Click
        Form3.ShowDialog()
    End Sub

    Private Sub SimpananAnggotaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpananAnggotaToolStripMenuItem.Click
        CetakLaporan.ShowDialog()
        CetakLaporan.RadioButton1.Checked = False
        CetakLaporan.RadioButton2.Checked = False
        CetakLaporan.RadioButton3.Checked = False
    End Sub
End Class