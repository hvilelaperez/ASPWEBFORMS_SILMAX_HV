Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_consultas_frmConsultasGenerales
    Inherits WebPaginaBase

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
#End Region

#Region "IPaginaBase"

    Public Sub HistorialWebIrPaginaSiguiente() 'Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() 'Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() 'Implements IPaginaBase.LlenarCombos
        Me.LLenarComboListaConsulta()
        'Me.LlenarComboAreaGestion()
        'Me.LlenarComboEstadoPagoEgreso()
    End Sub

    Public Sub LlenarDatos() 'Implements IPaginaBase.LlenarDatos
        'Me.txtNumeroExpediente.Text = ""
    End Sub

    Public Sub LlenarGrilla() 'Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) 'Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) 'Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() 'Implements IPaginaBase.LlenarJScript
        'Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
        'Me.btnConsultar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), JSbtnConfigurar)
        'Me.btnRegresar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ID))
    End Sub

    Public Sub RegistrarJScript() 'Implements IPaginaBase.RegistrarJScript
        'NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

    'Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros
    '    If Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
    '        NetAjax.JsMensajeAlert(Me.Page, Me.rfvArea.ErrorMessage)
    '        Return False
    '    End If
    '    If Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
    '        NetAjax.JsMensajeAlert(Me.Page, Me.rfvTipoExpediente.ErrorMessage)
    '        Return False
    '    End If

    '    Return True
    'End Function

    Public Sub ConfigurarAccesoControles() 'Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() ' Implements IPaginaBase.HacerControlComandoNetAjax
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnLimpiar)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnConsultar)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnRegresar)
    End Sub

#End Region

#Region "Metodos Privados"

    'Private Sub VisualizarControlesEgresos(ByVal blnEsVisible As Boolean)
    '    Me.lblResultado.Visible = Not blnEsVisible
    '    Me.lblTotalRegistros.Visible = blnEsVisible
    'End Sub

    'Private Function ListarConsultaEgresos() As DataTable
    '    Dim dt As DataTable
    '    Dim oBeConsultasGenerales As New BeConsultasGenerales
    '    Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Me.ddlTipoExpediente.SelectedValue
    '    Dim tablc_iIdCodigoModalidadEgreso As Integer = Me.ddlModalidad.SelectedValue
    '    Dim tablc_iIdCodigoTipoEgreso As Integer = Me.ddlTipo.SelectedValue
    '    Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Integer = Me.ddlAsunto.SelectedValue
    '    Dim expec_vNumeroExpediente As String = Me.txtNumeroExpediente.Text
    '    Dim tablc_iIdCodigoEstadoPago As Integer = Me.ddlEstado.SelectedValue
    '    Dim eamec_dFechaRegistra_inicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    '    Dim eamec_dFechaRegistra_fin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    '    If Me.calFechaInicio.SelectedValue.HasValue Then
    '        eamec_dFechaRegistra_inicio = Me.calFechaInicio.SelectedValue.Value
    '    End If
    '    If calFechaFin.SelectedValue.HasValue Then
    '        eamec_dFechaRegistra_fin = Me.calFechaFin.SelectedValue.Value
    '    End If

    '    dt = oBeConsultasGenerales.ListarConsultaEgresos(agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoModalidadEgreso, tablc_iIdCodigoTipoEgreso, aatec_iIdAsunto_AreaGestion_TipoExpediente, expec_vNumeroExpediente, tablc_iIdCodigoEstadoPago, eamec_dFechaRegistra_inicio, eamec_dFechaRegistra_fin)
    '    Return dt
    'End Function

    Private Sub LLenarComboListaConsulta()
        HelperWeb.LlenarComboTablaTablas(Me.ddlConsulta, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Consultas_Generales))
        HelperWeb.ComboAddItemSeleccionar(Me.ddlConsulta)
    End Sub

    'Private Sub LlenarComboEstadoPagoEgreso()
    '    HelperWeb.LlenarComboTablaTablas(Me.ddlEstado, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Pago))
    '    HelperWeb.ComboAddItemTodos(Me.ddlEstado)
    'End Sub

    'Private Sub LlenarComboAreaGestion()
    '    HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion))
    '    HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    '    Me.LLenarComboTipoExpediente()
    '    Me.LlenarComboAsunto()
    'End Sub

    'Private Sub LLenarComboTipoExpediente()
    '    Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
    '    Dim IdAreaSeleccionada As Integer = 0
    '    If Me.ddlArea.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdAreaSeleccionada = Me.ddlArea.SelectedValue
    '    Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IdAreaSeleccionada, ConstantesWeb.VACIO)

    '    HelperWeb.LlenarCombo(Me.ddlTipoExpediente, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
    '    HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)

    '    Me.LLenarComboModalidad()
    'End Sub

    'Private Sub LlenarMensajeValidadores()
    '    Me.rfvArea.ErrorMessage = "Falta Area de Gestion"
    '    Me.rfvArea.ToolTip = Me.rfvArea.ErrorMessage
    '    Me.rfvArea.InitialValue = ConstantesWeb.ValorConstanteMenosUno

    '    Me.rfvTipoExpediente.ErrorMessage = "Falta Tipo de Expediente"
    '    Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
    '    Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno
    'End Sub

    'Private Sub LlenarCombosConsultaEgresos()
    '    Me.LlenarComboAreaGestion()
    'End Sub

    'Private Sub LlenarComboAsunto()
    '    Dim IdMateria As Integer = 0
    '    If Me.ddlTipoExpediente.SelectedValue <> ConstantesWeb.ValorConstanteCero Then IdMateria = Me.ddlTipoExpediente.SelectedValue
    '    Dim IdAreaGestion_TipoExpediente As Integer = IdMateria
    '    Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
    '    Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
    '    HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
    '    HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    'End Sub

    'Private Sub LLenarComboModalidad()
    '    Dim IdMateria As Integer = 0
    '    If Me.ddlTipoExpediente.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdMateria = Me.ddlTipoExpediente.SelectedValue
    '    Dim dt As New DataTable
    '    Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
    '    dt = oBeAreaGestion_TipoExpediente_ModalidadEgreso.Listar(IdMateria)
    '    HelperWeb.LlenarCombo(Me.ddlModalidad, Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
    '    HelperWeb.ComboAddItemTodos(Me.ddlModalidad)
    '    Me.LLenarComboTipo()
    'End Sub

    'Private Sub LLenarComboTipo()
    '    Dim IdModalidad As Integer = 0
    '    If Me.ddlModalidad.SelectedValue <> ConstantesWeb.ValorConstanteCero Then IdModalidad = Me.ddlModalidad.SelectedValue
    '    Dim dt As New DataTable
    '    Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
    '    dt = oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(Convert.ToInt32(IdModalidad))
    '    HelperWeb.LlenarCombo(Me.ddlTipo, Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
    '    HelperWeb.ComboAddItemTodos(Me.ddlTipo)
    'End Sub

    'Private Sub LlenarGrillaEgresos(ByVal IndicePagina As Integer)
    '    Try
    '        Dim dt As DataTable = Me.ListarConsultaEgresos
    '        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
    '            Me.gridConsultaEgresos.DataSource = dt
    '            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gridConsultaEgresos.PageSize, IndicePagina)
    '            Me.gridConsultaEgresos.PageIndex = IndicePagina
    '            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
    '            Me.VisualizarControlesEgresos(True)
    '            Me.gridConsultaEgresos.DataBind()
    '        Else
    '            Me.gridConsultaEgresos.DataSource = Nothing
    '            Me.lblResultado.Text = GRILLAVACIA
    '            Me.VisualizarControlesEgresos(False)
    '            Me.gridConsultaEgresos.DataBind()
    '        End If

    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
    '    End Try
    'End Sub

    'Private Function ObtenerUrlEnBaseTipoExpediente(ByVal Agtec_AreaGestion_TipoExpediente As Integer) As String
    '    Dim url As String = ""
    '    Select Case Agtec_AreaGestion_TipoExpediente
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL) : url = "../webform/frmDetalleExpedienteCivil.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL) : url = "../webform/frmDetalleExpedienteDanosPlanta.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL) : url = "../webform/frmDetalleExpedienteDanosPlanta.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION) : url = "../webform/frmDetalleExpedienteConciliacion.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE) : url = "../webform/frmDetalleExpedienteCivilArbitral.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) : url = "../webform/frmDetalleExpedienteAdministrativo.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO) : url = "../webform/frmDetalleExpedienteAdministrativoCoactivo.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../webform/frmDetalleExpedienteAdministrativoCivilContencioso.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL) : url = "../webform/frmDetalleExpedientePenal.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO) : url = "../webform/frmDetalleExpedienteAdministrativoLaboral.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../webform/frmDetalleExpedienteCivilContencioso_Laboral.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO) : url = "../webform/frmDetalleExpedienteCivilLaboralAmparo.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL) : url = "../webform/frmDetalleExpedienteLaboralJudicial.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO) : url = "../webform/frmDetalleExpedienteTelecomunicacionesAdministrativo.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../webform/frmDetalleExpedienteTelecomunicacionesCivilContencioso.aspx?"
    '        Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE) : url = "../webform/frmDetalleExpedienteTelecomunicacionesArbitral.aspx?"
    '    End Select

    '    Return url
    'End Function

    'Private Function FormarParametrosUrl(ByVal url As String, ByVal expec_iIdExpediente As Integer, ByVal agtec_iIdAreaGestion_TipoExpediente As Integer, ByVal expec_vNumeroExpediente As String) As String
    '    '?Modo=Modificar&
    '    'expec_iIdExpediente=166&
    '    'agtec_iIdAreaGestion_TipoExpediente=1&
    '    'expec_vNumeroExpediente = 555 - 666
    '    Dim ParamUrl As String = ""
    '    ParamUrl = ParamUrl & ConstantesWeb.KEYMODOPAGINA
    '    ParamUrl = ParamUrl & "=" & ConstantesWeb.ModoPagina.Modificar.ToString() & "&"
    '    ParamUrl = ParamUrl & Enumeradores.colExpediente.expec_iIdExpediente.ToString()
    '    ParamUrl = ParamUrl & "=" & expec_iIdExpediente.ToString() & "&"
    '    ParamUrl = ParamUrl & Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
    '    ParamUrl = ParamUrl & "=" & agtec_iIdAreaGestion_TipoExpediente.ToString() & "&"
    '    ParamUrl = ParamUrl & Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()
    '    ParamUrl = ParamUrl & "=" & expec_vNumeroExpediente
    '    url = url & ParamUrl
    '    Return url
    'End Function

#End Region

#Region "Eventos Formulario"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                'Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub ddlConsulta_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlConsulta.SelectedIndexChanged
        Try
            Dim ItemIndex As Integer = Me.ddlConsulta.SelectedValue
            Select Case ItemIndex
                Case 1
                    'Me.LlenarMensajeValidadores()
                    'Me.LlenarCombosConsultaEgresos()
                    Me.UcConsultaGeneralEgresos1.CargarFormulario()
                    Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                Case 2 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                    Me.UcConsultaGeneralExpedientes1.CargarFormulario()
                Case 3 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                    Me.UcConsultaGeneralEmbargos1.CargarFormulario()
                Case 4 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                    Me.UcConsultaGeneralNotas1.CargarFormulario()
                Case 5 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                    Me.UcConsultaGeneralPrefactura1.CargarControlUsuario(0, 0)
                Case 6 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
                Case 7 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
            End Select
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
        End Try
    End Sub

    'Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        If Me.ValidarFiltros Then
    '            'Buscar en la BD.
    '            Me.hGrillaIndicePagina.Value = "0"
    '            Me.LlenarGrillaEgresos(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    '        End If
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
    '        'Finally
    '        '    Me.UpdatePanelEgresos.Update()
    '    End Try
    'End Sub

    'Protected Sub ddlModalidad_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Me.LLenarComboTipo()
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
    '    End Try
    'End Sub

    'Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Me.LLenarComboTipoExpediente()
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
    '    End Try
    'End Sub

    'Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Me.LLenarComboModalidad()
    '        Me.LlenarComboAsunto()
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
    '    End Try
    'End Sub

    'Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Me.LlenarCombos()
    '        Me.LlenarDatos()
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException)
    '    End Try
    'End Sub

    'Protected Sub btnRegresar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    HistorialWeb.HistorialWebIrPaginaAnterior(Me.Page)
    'End Sub

    'Protected Sub gridConsultaEgresos_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
    '    Try
    '        Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
    '        Me.LlenarGrillaEgresos(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    '    Catch ex As Exception
    '        NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
    '    End Try
    'End Sub

    'Protected Sub gridConsultaEgresos_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    '    If (e.Row.RowType = DataControlRowType.DataRow) Then
    '        Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
    '        Dim dr As DataRow = drw.Row
    '        e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridConsultaEgresos, e)
    '        Dim IdExpediente As Integer = Convert.ToString(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
    '        Dim NumExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))
    '        Dim link As HyperLink = CType(e.Row.FindControl("LinkVerExpediente"), HyperLink)
    '        link.Text = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))
    '        Dim url As String = HelperWeb.ObtenerUrlEnBaseTipoExpediente(Me.ddlTipoExpediente.SelectedValue)
    '        url = HelperWeb.FormarParametrosUrl(url, IdExpediente, Me.ddlTipoExpediente.SelectedValue, NumExpediente)
    '        link.NavigateUrl = url
    '        link.Target = "_Blank"
    '    End If
    'End Sub

#End Region

End Class
