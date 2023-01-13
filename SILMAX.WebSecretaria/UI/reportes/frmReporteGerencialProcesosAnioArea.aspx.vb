Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_frmReporteGerencialProcesosAnioArea
    Inherits System.Web.UI.Page

    Private Sub LlenarComboAnio()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioInicio)
        Me.ddlAnioInicio.Items.RemoveAt(0)

        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioFin)
        Me.ddlAnioFin.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa.DataSource = dt

        Me.ddlEmpresa.Items.Clear()

        Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)
    End Sub

    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlArea)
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

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
        Me.LlenarComboAnio()
        Me.LlenarComboEmpresa()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAnioFin, Date.Today.Year.ToString)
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

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpediente()
            Me.ReportViewer1.Visible = False
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim oBeReporteGerenciales As New BeReporteGerenciales

            Dim Area As Integer = Me.ddlArea.SelectedItem.Value
            Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
            Dim AnioInicio As Integer = Me.ddlAnioInicio.SelectedItem.Value
            Dim AnioFin As Integer = Me.ddlAnioFin.SelectedItem.Value
            Dim Empresa As Integer = Me.ddlEmpresa.SelectedItem.Value

            Dim Dt As DataTable = oBeReporteGerenciales.Reporte_Procesos_Area_Anio(Area, TipoExp, AnioInicio, AnioFin, Empresa)
            If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
                Dt.TableName = "DtProcesosAreaAnio"
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptGerencialProcesosAreaAnio.rdlc", "dsGerencialProcesosAnio", Dt)
                Me.ReportViewer1.Visible = True
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No hay datos para mostrar.")
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

End Class
