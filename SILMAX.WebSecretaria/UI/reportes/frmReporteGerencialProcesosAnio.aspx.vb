Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_frmReporteGerencialProcesosAnio
    Inherits System.Web.UI.Page

    Private Function DtProcesosAnio() As DataTable
        Dim oBeReporteGerenciales As New BeReporteGerenciales

        Dim Area As Integer = Me.ddlArea.SelectedItem.Value
        Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
        Dim AnioCurso As Integer = Me.ddlanio.SelectedItem.Value
        Dim MesInicio As Integer = Me.ddlMesInicio.SelectedItem.Value
        Dim MesFin As Integer = Me.ddlMesFin.SelectedItem.Value

        Dim Dt As DataTable = oBeReporteGerenciales.Reporte_Procesos_Anio(Area, TipoExp, AnioCurso, MesInicio, MesFin)
        If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
            Dt.TableName = "DtProcesosAnio"
        End If
        Return Dt
    End Function

    Private Sub LlenarComboAnio()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlanio)
        Me.ddlanio.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicio)
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesFin)
        Me.ddlMesFin.SelectedIndex = 11
    End Sub

    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlArea)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
        Me.LlenarComboAnio()
        Me.LlenarComboMeses()        
        HelperWeb.SeleccionarItemComboWeb(Me.ddlanio, Date.Today.Year.ToString)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarCombos()
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try

    End Sub

    Private Sub SubreportProcessingEventHandler(ByVal sender As Object, ByVal e As SubreportProcessingEventArgs)
        Dim oBeReporteGerenciales As New BeReporteGerenciales

        Dim Area As Integer = Me.ddlArea.SelectedItem.Value
        Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
        Dim AnioCurso As Integer = Me.ddlanio.SelectedItem.Value
        Dim MesInicio As Integer = Me.ddlMesInicio.SelectedItem.Value
        Dim MesFin As Integer = Me.ddlMesFin.SelectedItem.Value

        Dim Dt1 As DataTable = oBeReporteGerenciales.Reporte_Procesos_Anio_AreaGestion(Area, TipoExp, AnioCurso, MesInicio, MesFin)
        If (Not (Dt1 Is Nothing)) And (Dt1.Rows.Count > 0) Then
            Dt1.TableName = "DtProcesosAnioAreaGestion"
            e.DataSources.Add(New ReportDataSource("dsGerencialProcesosAnio" + "_" + Dt1.TableName, Dt1))
        End If
    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpediente()
            Me.ReportViewer1.Visible = False
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Private Sub LlenarComboTipoExpediente()
        Me.ddlTipoExpediente.Items.Clear()

        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)), Nothing)

        Me.ddlTipoExpediente.DataSource = Dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoTipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoExpediente)
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim oBeReporteGerenciales As New BeReporteGerenciales

            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
            Me.ReportViewer1.Reset()

            Dim Dt As DataTable = DtProcesosAnio()
            If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
                Me.ReportViewer1.LocalReport.ReportPath = HelperWeb.RutaReportService() + "RptGerencialProcesosAnio.rdlc"

                Dim myReportDataSource As ReportDataSource = New ReportDataSource("dsGerencialProcesosAnio" + "_" + Dt.TableName, Dt)
                Me.ReportViewer1.LocalReport.DataSources.Add(myReportDataSource)

                AddHandler Me.ReportViewer1.LocalReport.SubreportProcessing, AddressOf SubreportProcessingEventHandler
                Me.ReportViewer1.LocalReport.Refresh()
                Me.ReportViewer1.Visible = True
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No hay datos para mostrar.")
                Me.ReportViewer1.Visible = False
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
    End Sub

    Protected Sub ddlanio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlanio.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
    End Sub

    Protected Sub ddlMesInicio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMesInicio.SelectedIndexChanged, ddlMesFin.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
    End Sub
End Class
