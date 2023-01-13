Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptConsolidadoProvisionPorPretensión
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"
#End Region

#Region "Constantes"
    Dim pInfo As ReportParameterInfoCollection
    Dim paramList As New Generic.List(Of ReportParameter)
#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar

    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina

    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar

    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos

    End Function

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
    
    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        LlenarComboAños()
        LlenarComboMeses()
        LlenarComboAreas()
        'LlenarComboTipoExpedientes()
        'LlenarComboTipoPretensiones()
        LlenarComboPrescripcion()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal columnaOrdenar As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion
        
    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
       
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.ddlTipoExpediente.Items.Clear()
            LlenarComboTipoExpedientes(Me.ddlArea.SelectedValue)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.ddlPretension.Items.Clear()
            Me.LlenarComboTipoPretensiones(Me.ddlTipoExpediente.SelectedValue)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try

    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim Ubigeo As String = ""
            Dim cadena As String = ""
            Dim cadenaUbigeo As String = ""

            For i As Integer = 0 To Me.lbLocalidad.Items.Count - 1
                cadena = Me.lbLocalidad.Items(i).Value + "@"
                cadenaUbigeo += cadena
            Next
            Ubigeo = Mid(cadenaUbigeo, 1, cadenaUbigeo.Length - 1)

            Dim dt As DataTable = Me.ListarTablasDatos(Ubigeo)
            dt.TableName = "Dt"

            'paramList.Clear()
            Me.ReportViewer1.ProcessingMode = ProcessingMode.Local
            Me.ReportViewer1.Reset()
            Me.ReportViewer1.LocalReport.DataSources.Clear()
            Me.ReportViewer1.LocalReport.ReportPath = "D:\Software Desarrollado\TdP.SILMAX.SecretariaGeneral\SILMAX.WebSecretaria\UI\reportes\Reporte\RptConsolidadoProvinsionPretension.rdlc"
            Dim newds As New Microsoft.Reporting.WebForms.ReportDataSource("dsConsolidadoProvisionPretension_Dt", dt)
            Me.ReportViewer1.LocalReport.DataSources.Add(newds)
            Me.ReportViewer1.DataBind()
            Me.ReportViewer1.LocalReport.Refresh()
            Me.ReportViewer1.Visible = True

            'paramList.Add(New ReportParameter("AÑO", Me.ddlAño.SelectedItem.Text, True))
            'paramList.Add(New ReportParameter("MES", Me.ddlMes.SelectedItem.Text, True))
            ''ReportViewer1.ServerReport.SetParameters(paramList)
            ''pInfo = ReportViewer1.ServerReport.GetParameters()
            'ReportViewer1.LocalReport.SetParameters(paramList)
            'pInfo = ReportViewer1.LocalReport.GetParameters()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try

    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub LlenarComboAños()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAño)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMes)
        HelperWeb.ComboAddItemTodos(Me.ddlMes)
    End Sub

    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes(ByVal IdArea As Integer)
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(Convert.ToInt32(IdArea), Nothing)

        Me.ddlTipoExpediente.DataSource = dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboTipoPretensiones(ByVal IdTipoExpediente As Integer)
        'Método en observacion : cristian poma lo va chekar: ya q solo debería recibir 1 parametro no 2

        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim iIdExpediente As Integer = 1 'Convert.ToInt32(Me.IdExpediente())
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(IdTipoExpediente)
        Dim dt As DataTable

        dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(iIdExpediente, iIdAreaGestionTipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlPretension, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlPretension)
    End Sub

    Private Sub LlenarComboPrescripcion()
        HelperWeb.ComboValidacionSiNo(Me.ddlPrescipcion)
        HelperWeb.ComboAddItemTodos(Me.ddlPrescipcion)
    End Sub

    Private Function ListarTablasDatos(ByVal Ubigeo As String) As DataTable
        Dim peric_anio As Nullable(Of Integer) = Nothing
        Dim peric_mes As Nullable(Of Integer) = Nothing
        Dim agtpc_iIdAreaGestion_TipoExpediente_Pretension As Nullable(Of Integer) = Nothing
        Dim prescripcion As Nullable(Of Integer) = Nothing
        Dim localizacion As String = ""

        peric_anio = Convert.ToInt32(Me.ddlAño.SelectedValue)
        peric_mes = Convert.ToInt32(Me.ddlMes.SelectedValue)
        agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(Me.ddlArea.SelectedValue)
        prescripcion = Convert.ToInt32(Me.ddlPrescipcion.SelectedValue)
        localizacion = Ubigeo

        Dim oBeReporteGeneral As New BeReporteGeneral
        'corrige huevon- bruto'
        Return oBeReporteGeneral.Reporte_Consolidado_Provision_Pretension(peric_anio, peric_mes, agtpc_iIdAreaGestion_TipoExpediente_Pretension, prescripcion, localizacion, 1)

    End Function

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarCombos()
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub


End Class