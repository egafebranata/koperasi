Public Class LapSimpananWajib
    Dim rep As New ReportSimpananWajib
    Dim dt As DataTable
    Dim dtSimpananwajib As koperasiDataSet21TableAdapters.totalsimpananTableAdapter
    Private Sub LapSimpananWajib_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtSimpananwajib = New koperasiDataSet21TableAdapters.totalsimpananTableAdapter
        dt = dtSimpananwajib.GetDataSimpananWajibByPeriode1(Proses1.Tanggal1, Proses1.Tanggal2)
        rep.SetDataSource(dt)
        Me.CrystalReportViewer1.ReportSource = rep
    End Sub
End Class