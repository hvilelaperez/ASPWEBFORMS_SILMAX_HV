Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity


Partial Class UI_webForm_frmAdministrarExpedienteDanosPlanta
    Inherits WebPaginaBase
    Implements IPaginaBase


#Region "Constantes - Variables"

    Private Const ColumnaOrdenamiento As String = "expec_iIdExpediente DESC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"
    Private Const UrlDetalle As String = "frmDetalleExpedienteDanosPlanta.aspx?"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ""

    ' Reemplazar
    'Private Const ConstAreaGestion_TipoExpediente As Integer = 2 'Parametro va ser proporcionado por un combo
    'Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_CIVIL

    Private Const ConstAreaGestion As Integer = -1
    'Parametro va ser proporcionado por un combo
    Private Shared iIdCodigoTipoExpediente As Integer = Enumeradores.TipoExpediente.EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL

    Private Shared oListItemNumerico As ListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
    Private Shared oListItemCadena As ListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString())

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnPasarCivil, Me.chkEliminados, Me.btnNuevo, Me.btnModificar, Me.btnEliminar, Me.btnDesarchivar, Me.hACVerEliminados, Me.hACNuevo, Me.hACModificar, Me.hACEliminar, Me.hACDesarchivar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)

        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnPasarCivil, HelperWeb.AccionesOpcion.VER_ELIMINADOS_EXPEDIENTES, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.lblVerExpedienteEliminados, HelperWeb.AccionesOpcion.VER_ELIMINADOS_EXPEDIENTES, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.chkEliminados, HelperWeb.AccionesOpcion.VER_ELIMINADOS_EXPEDIENTES, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_EXPEDIENTE, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnModificar, HelperWeb.AccionesOpcion.MODIFICAR_EXPEDIENTE, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EXPEDIENTE, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnDesarchivar, HelperWeb.AccionesOpcion.DESARCHIVAR_EXPEDIENTE, dt)

        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACPasarCivil, HelperWeb.AccionesOpcion.VER_ELIMINADOS_EXPEDIENTES, dt)
        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACVerEliminados, HelperWeb.AccionesOpcion.VER_ELIMINADOS_EXPEDIENTES, dt)
        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACNuevo, HelperWeb.AccionesOpcion.NUEVO_EXPEDIENTE, dt)
        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_EXPEDIENTE, dt)
        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EXPEDIENTE, dt)
        'HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACDesarchivar, HelperWeb.AccionesOpcion.DESARCHIVAR_EXPEDIENTE, dt)


    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ddlAreaGestion)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnNuevo)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnBuscar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnEliminar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnModificar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ddlDepartamento)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ddlTipoProceso)

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente
        HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlDepartamento, Me.ddlProvincia, _
                                                        Me.chkEliminados, _
                                                        hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreaGestionPorUsuario()
        Me.LlenarComboTipoAreaGestion_TipoProceso()        
        Me.LlenarComboDepartamentos()

    End Sub

    Public Sub LlenarComboAsesor(ByVal iIdAreaGestion_TipoExpediente As Integer)
        Me.ddlAsesor.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        dt = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.ddlAsesor.DataSource = dt
            Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
            Me.ddlAsesor.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlAsesor.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboSiniestro(ByVal iIdAreaGestion_TipoExpediente As Integer)
        Me.ddlTipoSiniestro.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto
        dt = oCBeAsunto_AreaGestion_TipoExpediente.ListarAsuntoAreaGestionTipoExpediente(iIdAreaGestion_TipoExpediente)
        If Not dt Is Nothing Then
            Me.ddlTipoSiniestro.DataSource = dt
            Me.ddlTipoSiniestro.DataValueField = Enumeradores.colAsunto.tablc_iIdCodigoAsunto.ToString()
            Me.ddlTipoSiniestro.DataTextField = Enumeradores.colAsunto.tablc_vDescripcion.ToString()
            Me.ddlTipoSiniestro.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlTipoSiniestro.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboDepartamentos()
        Me.ddlDepartamento.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())
        If Not dt Is Nothing Then
            Me.ddlDepartamento.DataSource = dt
            Me.ddlDepartamento.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
            Me.ddlDepartamento.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
            Me.ddlDepartamento.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlDepartamento.Items.Insert(0, oListItem)

        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())

        Me.ddlProvincia.Items.Insert(0, oListItem)
        Me.ddlAsesor.Items.Insert(0, oListItem)
        Me.ddlTipoSiniestro.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboProvincias(ByVal vIdDepartamento As String)
        Me.ddlProvincia.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        Dim oListItem As ListItem
        dt = oCBeUbigeo.ListarProvincias(vIdDepartamento)
        Me.ddlProvincia.DataSource = dt
        Me.ddlProvincia.DataValueField = Enumeradores.colProvincias.vproc_vIdProvincia.ToString()
        Me.ddlProvincia.DataTextField = Enumeradores.colProvincias.vproc_vNombre.ToString()
        Me.ddlProvincia.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString())
        Me.ddlProvincia.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboTipoAreaGestion_TipoProceso()
        Me.ddlTipoProceso.Items.Clear()
        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim vTipoExpediente As New StringBuilder()
        vTipoExpediente.Append(Enumeradores.TipoExpediente.EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL)
        vTipoExpediente.Append(ConstantesWeb.SignoCOMA)
        vTipoExpediente.Append(Enumeradores.TipoExpediente.EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL)
        Me.ddlTipoProceso.Items.Clear()
        dt = oBeAreaGestion_TipoExpediente.Listar(Enumeradores.AreaGestion.AREA_CIVIL, vTipoExpediente.ToString())
        If Not dt Is Nothing Then
            Me.ddlTipoProceso.DataSource = dt
            Me.ddlTipoProceso.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Me.ddlTipoProceso.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoProceso.DataBind()
        End If
        Me.ddlTipoProceso.Items.Insert(0, oListItemNumerico)
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento.ToString()
        End If
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla
        Try
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarTablasDatos()
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
            Me.lblTotalBdRegistro.Text = dw.Count.ToString()
            Me.lblResultado.Visible = False
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = ConstGrillaVacia
            Me.lblResultado.Visible = True
            Me.lblTotalBdRegistro.Text = "0"
        End If
        Try
            Me.gridv.DataBind()
            Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
        Me.btnModificar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), JSbtnConfigurar)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ID))

        Me.rfvAreaGestion.ErrorMessage = "Elija el Area Gestion"
        Me.rfvAreaGestion.ToolTip = "Elija el Area Gestion"
        Me.rfvAreaGestion.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoProceso.ErrorMessage = "Elija el Tipo de Proceso"
        Me.rfvTipoProceso.ToolTip = "Elija el Tipo de Proceso"
        Me.rfvTipoProceso.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

    End Sub


    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Privados"

    Private Function IdAreaGestion_TipoExpediente() As Integer
        Dim Id As Integer = HelperWeb.RetornoComboSelectedValue(Me.ddlAreaGestion)
        Return Id
    End Function

    Private Sub LlenarComboAreaGestionPorUsuario()
        Dim retorno = HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion, iIdCodigoTipoExpediente)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)
    End Sub

    Private Sub LimpiarControlesDetalle()
        Me.txtCodigoSIL.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNroExpActual.Text = ConstantesWeb.VACIO.ToString()
        Me.chkEliminados.Checked = False
        Me.ddlAsesor.Items.Clear()
        Me.ddlDepartamento.Items.Clear()
        Me.ddlProvincia.Items.Clear()
    End Sub

    Private Sub ReiniciarControles()
        Me.hCodigo.Value = ConstantesWeb.VACIO
        Me.hCodigoAreaGestionTipoExpediente.Value = ConstantesWeb.VACIO
        Me.hNumeroExpediente.Value = ConstantesWeb.VACIO
        Me.hCodigoExpedienteOrigen.Value = ConstantesWeb.VACIO
    End Sub

    Private Function ListarTablasDatos() As DataTable
        'Dim expec_dFechaNotificacion_inicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        'Dim expec_dFechaNotificacion_fin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        Dim expec_dFechaIngreso_inicio As DateTime
        Dim expec_dFechaIngreso_fin As DateTime
        Dim expec_dFechaNotificacion_inicio As DateTime
        Dim expec_dFechaNotificacion_fin As DateTime

        If Me.calFechaIngresoInicio.SelectedValue.HasValue = False Then
            expec_dFechaIngreso_inicio = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Else
            expec_dFechaIngreso_inicio = Me.calFechaIngresoInicio.SelectedDate
        End If
        If Me.calFechaIngresoFin.SelectedValue.HasValue = False Then
            expec_dFechaIngreso_fin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        Else
            expec_dFechaIngreso_fin = Me.calFechaIngresoFin.SelectedDate
        End If
        If Me.calFechaSiniestroInicio.SelectedValue.HasValue = False Then
            expec_dFechaNotificacion_inicio = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Else
            expec_dFechaNotificacion_inicio = Me.calFechaSiniestroInicio.SelectedDate
        End If
        If Me.calFechaSiniestroFin.SelectedValue.HasValue = False Then
            expec_dFechaNotificacion_fin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        Else
            expec_dFechaNotificacion_fin = Me.calFechaSiniestroFin.SelectedDate
        End If
        'If calFechaInicio.SelectedValue.HasValue Then
        '    expec_dFechaNotificacion_inicio = Me.calFechaInicio.SelectedDate
        'End If
        'If calFechaFin.SelectedValue.HasValue Then
        '    expec_dFechaNotificacion_fin = Me.calFechaFin.SelectedDate
        'End If
        Dim iInd_Estado As Integer = IIf(Me.chkEliminados.Checked, "-1", 1)
        ' FALTA ...
        Dim asesc_iIdAsesor As Integer = -1
        If Me.ddlAsesor.SelectedIndex > 0 Then
            asesc_iIdAsesor = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        End If
        Dim expec_vIdCodigoSilmax As String = Convert.ToString(Me.txtCodigoSIL.Text)
        Dim expec_vNumeroExpediente As String = Convert.ToString(Me.txtNroExpActual.Text)
        Dim ubigc_vIdDepartamento As String = ConstantesWeb.VACIO
        If Me.ddlDepartamento.SelectedIndex > 0 Then
            ubigc_vIdDepartamento = Convert.ToString(Me.ddlDepartamento.SelectedValue)
        End If
        Dim ubigc_vIdProvincia As String = ConstantesWeb.VACIO
        If Me.ddlProvincia.SelectedIndex > 0 Then
            Convert.ToString(Me.ddlProvincia.SelectedValue)
        End If
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Integer = -1
        If Me.ddlTipoSiniestro.SelectedIndex > 0 Then
            aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToString(Me.ddlTipoSiniestro.SelectedValue)
        End If
        Dim pvDescripcion As String = ""
        Dim tablc_iIdCodigoEstadoExpediente As Integer = -1
        Dim atelc_iIdAreaGestion_TipoExpediente_Litigante As Integer = -1
        Dim oCExpediente As New BeExpediente
        Dim Codigo As Integer = 0
        If ddlTipoProceso.SelectedIndex = 1 Then Codigo = 2
        If ddlTipoProceso.SelectedIndex = 2 Then Codigo = 3

        Return oCExpediente.ListarExpediente(Codigo, ConstAreaGestion, expec_vNumeroExpediente, expec_vIdCodigoSilmax, ubigc_vIdDepartamento, ubigc_vIdProvincia, aatec_iIdAsunto_AreaGestion_TipoExpediente, atelc_iIdAreaGestion_TipoExpediente_Litigante, asesc_iIdAsesor, tablc_iIdCodigoEstadoExpediente, iInd_Estado, expec_dFechaNotificacion_inicio, expec_dFechaNotificacion_fin, expec_dFechaIngreso_inicio, expec_dFechaIngreso_fin, pvDescripcion, -1)

        'Return oCExpediente.ListarExpediente(ConstAreaGestion_TipoExpediente, ConstAreaGestion, expec_vNumeroExpediente, expec_vIdCodigoSilmax, ubigc_vIdDepartamento, ubigc_vIdProvincia, aatec_iIdAsunto_AreaGestion_TipoExpediente, atelc_iIdAreaGestion_TipoExpediente_Litigante, asesc_iIdAsesor, tablc_iIdCodigoEstadoExpediente, iInd_Estado, expec_dFechaNotificacion_inicio, expec_dFechaNotificacion_fin, pvDescripcion)

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LimpiarControlesDetalle()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnModificar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModificar.Click

        If Me.hCodigo.Value.Length > 0 And Me.hCodigoAreaGestionTipoExpediente.Value.Length > 0 Then
            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestionTipoExpediente.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_vNumeroExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hNumeroExpediente.Value.ToString()

            HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlDepartamento, Me.ddlProvincia, Me.chkEliminados, hGrillaIndicePagina, hGrillaColumnaOrdenamiento, Me.ddlTipoSiniestro)
            EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
            'EncriptarQuery.RedireccionarPaginaDES(Me, Url)
        Else
            Dim JSbtnConfigurar As String = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro.ToString())
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        If Me.calFechaIngresoInicio.SelectedValue.HasValue = True And Me.calFechaIngresoFin.SelectedValue.HasValue = True Then
            If Me.calFechaIngresoFin.SelectedDate.Date < Me.calFechaIngresoInicio.SelectedDate.Date Then
                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
            End If
        End If
        If Me.calFechaSiniestroInicio.SelectedValue.HasValue = True And Me.calFechaSiniestroFin.SelectedValue.HasValue = True Then
            If Me.calFechaSiniestroFin.SelectedDate.Date < Me.calFechaSiniestroInicio.SelectedDate.Date Then
                NetAjax.JsMensajeAlert(Me.Page, "La fecha del sinistro final debe ser mayor a la fecha de inicio")
            End If
        End If
        Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Me.LlenarComboProvincias(Me.ddlDepartamento.SelectedItem.Value)
        Me.UpdatePanel2.Update()

    End Sub

    Protected Sub btnNuevo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNuevo.Click
        If Me.ddlTipoProceso.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then
            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Nuevo.ToString()
            Url = Url + ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Url = Url + ConstantesWeb.SignoIGUAL + Me.ddlTipoProceso.SelectedValue.ToString()

            HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlDepartamento, Me.ddlProvincia, Me.chkEliminados, hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
            EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
            'EncriptarQuery.RedireccionarPaginaDES(Me, Url)
        Else
            'NetAjax.JsMensajeAlert(Me.Page, "Selecione Tipo de proceso")
            ltlMensaje.Text = HelperWeb.JsMensajeAlert("Selecione Tipo de proceso")

        End If
    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click

        If Me.hCodigo.Value.Length > 0 And Me.hCodigoAreaGestionTipoExpediente.Value.Length > 0 Then
            Dim IdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value.ToString())
            Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestionTipoExpediente.Value.ToString())
            Dim IdUsuarioElimina As Integer = Convert.ToInt32(Me.PAG_IdUsuario_InicioSesion.ToString())
            Try
                Dim oBeExpediente As New BeExpediente
                Dim oNetBeExpediente As New ExpedienteBE
                Dim retorno As Integer = 0
                oNetBeExpediente.Expec_iIdExpediente = IdExpediente
                oNetBeExpediente.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoProceso.SelectedValue)
                oNetBeExpediente.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
                oNetBeExpediente.Tablc_iIdCodigoEstadoRegistro = 2
                oNetBeExpediente.Expec_iIdUsuarioModifica = IdUsuarioElimina
                retorno = oBeExpediente.EliminarExpediente(oNetBeExpediente)

                If retorno = 0 Then
                    NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Else
                    Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
                    NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                End If
            Catch ex As Exception
                NetAjax.JsMensajeAlert(Me.Page, ex.Message, ConstantesWeb.MensajeNombre.ToString())
            End Try
        Else
            Dim JSbtnConfigurar As String = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro.ToString())
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
        Me.LlenarGrilla()
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            'Dim bhk As New System.Web.UI.WebControls.LinkButton
            'bhk = CType(e.Row.FindControl(ControlLinkBoton), LinkButton)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim IdExpediente As Integer = Convert.ToString(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToString(dr(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
            Dim INumeroExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))
            Dim iExpedienteOrigen As String = Convert.ToString(dr("iExpedienteOrigen".ToString()))

            Dim Cadena As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ID, IdExpediente.ToString())
            Cadena += HelperWeb.AsignarDatoControlHtml(Me.hCodigoAreaGestionTipoExpediente.ID, IdAreaGestion_TipoExpediente.ToString())
            Cadena += HelperWeb.AsignarDatoControlHtml(Me.hNumeroExpediente.ID, INumeroExpediente.ToString())
            Cadena += HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteOrigen.ID, iExpedienteOrigen.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, Cadena)

        End If
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub


#End Region

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion.SelectedIndexChanged
        Try
            Me.LimpiarControlesFiltro()
            Me.gridv.DataSource = Nothing
            Me.gridv.DataBind()
            Me.LlenarComboTipoAreaGestion_TipoProceso()
            Me.LlenarComboDepartamentos()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        End Try
    End Sub
    Private Sub LimpiarControlesFiltro()
        Me.txtNroExpActual.Text = ConstantesWeb.VACIO
        Me.calFechaSiniestroInicio.Clear()
        Me.calFechaSiniestroFin.Clear()
        Me.calFechaIngresoInicio.Clear()
        Me.calFechaIngresoFin.Clear()
        Me.chkEliminados.Checked = False
        Me.txtCodigoSIL.Text = ConstantesWeb.VACIO
        Me.txtNroSiniestro.Text = ConstantesWeb.VACIO

        HelperWeb.ValidarCantidadItemsCombo(Me.ddlTipoProceso, -1)
        HelperWeb.ValidarCantidadItemsCombo(Me.ddlTipoSiniestro, -1)
        HelperWeb.ValidarCantidadItemsCombo(Me.ddlDepartamento, -1)
        HelperWeb.ValidarCantidadItemsCombo(Me.ddlProvincia, -1)
        HelperWeb.ValidarCantidadItemsCombo(Me.ddlAsesor, -1)

    End Sub
    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Me.LimpiarControlesFiltro()

    End Sub

    Protected Sub ddlTipoProceso_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoProceso.SelectedIndexChanged
        'Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlTipoProceso.SelectedValue)
        'iIdCodigoTipoExpediente = Convert.ToInt32(Me.ddlTipoProceso.SelectedValue)
        Me.LlenarComboAsesor(Me.IdAreaGestion_TipoExpediente())
        Me.LlenarComboSiniestro(Me.IdAreaGestion_TipoExpediente())
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()
        Me.UpdatePanel1.Update()
        Me.UpdatePanel3.Update()
        Me.UpdatePanel4.Update()
    End Sub

    Protected Sub btnPasarCivil_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPasarCivil.Click
        If Me.hCodigo.Value.Length > 0 AndAlso Me.hCodigoAreaGestionTipoExpediente.Value.Length > 0 AndAlso Me.hCodigoExpedienteOrigen.Value.Length > 0 Then
            If Me.ddlTipoProceso.SelectedValue = Convert.ToString(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL) Then
                If Convert.ToInt32(Me.hCodigoExpedienteOrigen.Value) = 0 Then
                    Dim aux As New BeExpediente
                    Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
                    Dim iIdAreaGestion_TipoExpediente_Origen As Integer = Convert.ToInt32(Me.hCodigoAreaGestionTipoExpediente.Value)
                    Dim iIdAreaGestion_TipoExpediente_Destino As Integer = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO)
                    Dim iIdUsuarioRegistra As Integer = Me.PAG_IdUsuario_InicioSesion
                    Dim retorno As String = ConstantesWeb.VACIO
                    retorno = aux.GenerarExpedienteJudicial(iIdExpediente, iIdAreaGestion_TipoExpediente_Origen, iIdAreaGestion_TipoExpediente_Destino, iIdUsuarioRegistra)
                    If retorno.Length > 0 Then
                        Dim vMensaje As String = "Se genero el Expediente con codigo SILMAX: " + retorno
                        NetAjax.JsMensajeAlert(Me.Page, vMensaje)
                        Me.LlenarGrilla()
                        Me.ReiniciarControles()
                    End If
                Else
                    Me.ReiniciarControles()
                    NetAjax.JsMensajeAlert(Me.Page, "El Expediente ya ha sido generado...")
                End If
            End If
            Me.ReiniciarControles()
            NetAjax.JsMensajeAlert(Me.Page, "El Expediente no puede generar un expediente civil...")
        Else
            Dim JSbtnConfigurar As String = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro)
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub
End Class