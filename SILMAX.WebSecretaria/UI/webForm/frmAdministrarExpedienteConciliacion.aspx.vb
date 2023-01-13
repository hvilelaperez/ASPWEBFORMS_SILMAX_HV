Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity


Partial Class UI_webForm_frmAdministrarExpedienteConciliacion
    Inherits WebPaginaBase
    Implements IPaginaBase


#Region "Constantes - Variables"

    Private Const ColumnaOrdenamiento As String = "expec_iIdExpediente DESC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"
    Private Const UrlDetalle As String = "frmDetalleExpedienteConciliacion.aspx?"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ConstCodigoTipoExpediente As Integer = Enumeradores.TipoExpediente.EXPEDIENTE_DE_CONCILIACION
    Private Const ConstAreaGestion As Integer = -1

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

    Protected Sub btnModificar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModificar.Click
        If Me.hCodigo.Value.Length > 0 And Me.hCodigoAreaGestionTipoExpediente.Value.Length > 0 Then
            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestionTipoExpediente.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_vNumeroExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hNumeroExpediente.Value.ToString()

            HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlAsunto, Me.ddlDepartamento, Me.ddlEstado, Me.ddlProvincia, Me.rblTipoCompetencia, Me.chkEliminados, Me.calFechaFin, Me.calFechaInicio, hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
            EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
            'EncriptarQuery.RedireccionarPaginaDES(Me, Url)
        Else
            Dim JSbtnConfigurar As String = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro.ToString())
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If

    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        If Me.calFechaInicio.SelectedValue.HasValue = True And Me.calFechaFin.SelectedValue.HasValue = True Then
            If Me.calFechaFin.SelectedDate.Date < Me.calFechaInicio.SelectedDate.Date Then
                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
            End If
        End If
        Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Me.LlenarComboProvincia(Me.ddlDepartamento.SelectedItem.Value)
        Me.UpdatePanel2.Update()

    End Sub

    Protected Sub btnNuevo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNuevo.Click
        Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Nuevo.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.IdAreaGestion_TipoExpediente().ToString()

        HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlAsunto, Me.ddlDepartamento, Me.ddlEstado, Me.ddlProvincia, Me.rblTipoCompetencia, Me.chkEliminados, Me.calFechaFin, Me.calFechaInicio, hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
        EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
        'EncriptarQuery.RedireccionarPaginaDES(Me, Url)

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
                oNetBeExpediente.Agtec_iIdAreaGestion_TipoExpediente = Me.IdAreaGestion_TipoExpediente()
                oNetBeExpediente.Tablc_iIdTablaCodigoEstadoRegistro = 1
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

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente
        HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlAsesor, Me.ddlAsunto, Me.ddlDepartamento, _
                                                        Me.ddlEstado, Me.ddlProvincia, Me.rblTipoCompetencia, _
                                                        Me.chkEliminados, Me.calFechaFin, Me.calFechaInicio, _
                                                        hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub
    Private Sub LlenarComboAreaGestionPorUsuario()
        Dim retorno = HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion, ConstCodigoTipoExpediente)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)
    End Sub
    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreaGestionPorUsuario()
        Me.LlenarComboAsesor()
        Me.LlenarComboAsunto()
        Me.LlenarComboCompetencias()
        Me.LlenarComboDepartamentos()
        Me.LlenarComboProvincia(Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString()))
        Me.LlenarComboTipoPersona()
        Me.LlenarComboEstado()
        Me.llenarComboCentroConciliacion()

    End Sub

    Public Sub llenarComboCentroConciliacion()
        Me.ddlCentroConciliacion.Items.Clear()
        Dim dt As DataTable
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente


        dt = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, 4, -1)
        HelperWeb.LlenarCombo(Me.ddlCentroConciliacion, Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString(), Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString(), dt)


        HelperWeb.ComboAddItemTodos(Me.ddlCentroConciliacion)
        Me.ddlCentroConciliacion.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())
    End Sub

    Public Sub LlenarComboAsesor()
        Me.ddlAsesor.Items.Clear()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente

        dt = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, Me.IdAreaGestion_TipoExpediente(), ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlAsesor.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboAsunto()
        Dim IdAreaGestion_TipoExpediente As Integer = Me.IdAreaGestion_TipoExpediente()
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)


    End Sub

    Public Sub LlenarComboDepartamentos()
        Me.ddlDepartamento.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        Dim oListItem As ListItem

        dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())

        HelperWeb.LlenarCombo(Me.ddlDepartamento, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlDepartamento.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboCompetencias()
        Me.rblTipoCompetencia.Items.Clear()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oCBeCompetencia As New BeCompetencia

        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(Me.IdAreaGestion_TipoExpediente())
        Me.rblTipoCompetencia.DataSource = dt
        Me.rblTipoCompetencia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()
        Me.rblTipoCompetencia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.rblTipoCompetencia.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodosRBL, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.rblTipoCompetencia.Items.Insert(0, oListItem)
        Me.rblTipoCompetencia.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())

    End Sub

    Public Sub LlenarComboEstado()
        Me.ddlEstado.Items.Clear()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlEstado, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlEstado.Items.Insert(0, oListItem)
    End Sub

    Private Sub LlenarComboProvincia(ByVal psIdDepartamento As String)
        Me.ddlProvincia.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        Dim oListItem As ListItem

        dt = oCBeUbigeo.ListarProvincias(psIdDepartamento)

        HelperWeb.LlenarCombo(Me.ddlProvincia, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlProvincia.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboTipoPersona()
        Me.ddlTipoPersona.Items.Clear()
        Dim dt As New DataTable
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoPersona, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlTipoPersona.Items.Insert(0, oListItem)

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

    Private Sub LimpiarControlesDetalle()
        Me.txtCodigoSIL.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNombre.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNroExpActual.Text = ConstantesWeb.VACIO.ToString()
        Me.chkEliminados.Checked = False
        Me.ddlAsesor.Items.Clear()
        Me.ddlAsunto.Items.Clear()
        Me.ddlDepartamento.Items.Clear()
        Me.ddlEstado.Items.Clear()
        Me.ddlProvincia.Items.Clear()
        Me.rblTipoCompetencia.Items.Clear()
        Me.calFechaInicio.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaFin.Text = ConstantesWeb.VACIO.ToString()
    End Sub

    Private Sub ReiniciarControles()
        Me.hCodigo.Value = ConstantesWeb.VACIO
        Me.hCodigoExpedienteOrigen.Value = ConstantesWeb.VACIO
        Me.hCodigoAreaGestionTipoExpediente.Value = ConstantesWeb.VACIO
        Me.hNumeroExpediente.Value = ConstantesWeb.VACIO

    End Sub

    Private Function ListarTablasDatos() As DataTable

        Dim expec_dFechaNotificacion_inicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Dim expec_dFechaNotificacion_fin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())

        If calFechaInicio.SelectedValue.HasValue Then
            expec_dFechaNotificacion_inicio = Me.calFechaInicio.SelectedDate
        End If

        If calFechaFin.SelectedValue.HasValue Then
            expec_dFechaNotificacion_fin = Me.calFechaFin.SelectedDate
        End If

        Dim iInd_Estado As Integer = IIf(Me.chkEliminados.Checked, "-1", 1)

        Dim asesc_iIdAsesor As Integer = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        Dim expec_vIdCodigoSilmax As String = Convert.ToString(Me.txtCodigoSIL.Text)
        Dim expec_vNumeroExpediente As String = Convert.ToString(Me.txtNroExpActual.Text)
        Dim tablc_iIdCodigoEstadoExpediente As String = Convert.ToString(Me.ddlEstado.SelectedValue)
        Dim ubigc_vIdDepartamento As String = Convert.ToString(Me.ddlDepartamento.SelectedValue)
        Dim ubigc_vIdProvincia As String = Convert.ToString(Me.ddlProvincia.SelectedValue)
        Dim atelc_iIdAreaGestion_TipoExpediente_Litigante As Integer = Convert.ToInt32(Me.rblTipoCompetencia.SelectedValue)
        Dim pvDescripcion As String = Convert.ToString(Me.txtNombre.Text)
        Dim oCExpediente As New BeExpediente
        Dim expec_iIdTipoCompetencia As Integer = Convert.ToInt32(Me.rblTipoCompetencia.SelectedValue)
        Dim expec_iIdTipoDependencia As Integer = Convert.ToInt32(Me.ddlTipoPersona.SelectedValue)
        Dim expec_iIdEntidadDependencia As Integer = Convert.ToInt32(Me.ddlCentroConciliacion.SelectedValue)


        Return oCExpediente.ListarExpediente(Me.IdAreaGestion_TipoExpediente(), ConstAreaGestion, expec_vNumeroExpediente, expec_vIdCodigoSilmax, ubigc_vIdDepartamento, ubigc_vIdProvincia, aatec_iIdAsunto_AreaGestion_TipoExpediente, atelc_iIdAreaGestion_TipoExpediente_Litigante, asesc_iIdAsesor, tablc_iIdCodigoEstadoExpediente, iInd_Estado, expec_dFechaNotificacion_inicio, expec_dFechaNotificacion_fin, "01/01/1901", "01/01/3000", pvDescripcion, -1, expec_iIdTipoCompetencia, expec_iIdTipoDependencia, expec_iIdEntidadDependencia, "")

    End Function

#End Region

#Region "Metodos Formulario"
    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
        Me.LlenarGrilla()

    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim IdExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim IdAreaGestion_TipoExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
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
    Private Sub LimpiarControlesFiltro()
        txtNroExpActual.Text = ConstantesWeb.VACIO.ToString()
        HelperWeb.ValidarCantidadItemsCombo(ddlCentroConciliacion, 0)
        HelperWeb.ValidarCantidadItemsCombo(ddlDepartamento, 0)
        HelperWeb.ValidarCantidadItemsCombo(ddlProvincia, 0)
        txtNombre.Text = ConstantesWeb.VACIO.ToString()
        HelperWeb.ValidarCantidadItemsCombo(ddlTipoPersona, 0)
        rblTipoCompetencia.SelectedIndex = 0
        HelperWeb.ValidarCantidadItemsCombo(ddlAsunto, 0)
        HelperWeb.ValidarCantidadItemsCombo(ddlEstado, 0)
        txtCodigoSIL.Text = ConstantesWeb.VACIO.ToString()
        calFechaInicio.Clear()
        calFechaFin.Clear()
        chkEliminados.Checked = False
        HelperWeb.ValidarCantidadItemsCombo(ddlAsesor, 0)

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Me.LimpiarControlesFiltro()
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()
    End Sub

#End Region

    Protected Sub btnPasarCivil_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPasarCivil.Click
        If Me.hCodigo.Value.Length > 0 AndAlso Me.hCodigoAreaGestionTipoExpediente.Value.Length > 0 AndAlso Me.hCodigoExpedienteOrigen.Value.Length > 0 Then
            If Convert.ToInt32(Me.hCodigoExpedienteOrigen.Value) = 0 Then
                Dim aux As New BeExpediente
                Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
                Dim iIdAreaGestion_TipoExpediente_Origen As Integer = Convert.ToInt32(Me.hCodigoAreaGestionTipoExpediente.Value)
                Dim iIdAreaGestion_TipoExpediente_Destino As Integer = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL)
                Dim iIdUsuarioRegistra As Integer = Me.PAG_IdUsuario_InicioSesion
                Dim retorno As String = ConstantesWeb.VACIO
                retorno = aux.GenerarExpedienteJudicial(iIdExpediente, iIdAreaGestion_TipoExpediente_Origen, iIdAreaGestion_TipoExpediente_Destino, iIdUsuarioRegistra)
                If retorno.Length > 0 Then
                    Dim vMensaje As String = "Se genero el Expediente con codigo SILMAX: " + retorno
                    NetAjax.JsMensajeAlert(Me.Page, vMensaje, ConstantesWeb.MensajeNombre)
                End If
            Else
                NetAjax.JsMensajeAlert(Me.Page, "El Expediente ya ha sido generado...", ConstantesWeb.MensajeNombre)
            End If
        Else
            Dim JSbtnConfigurar As String = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro)
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.LimpiarControlesFiltro()
            Me.gridv.DataSource = Nothing
            Me.gridv.DataBind()

            Me.LlenarComboAsesor()
            Me.LlenarComboAsunto()
            Me.LlenarComboCompetencias()
            Me.LlenarComboDepartamentos()
            Me.LlenarComboProvincia(Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString()))
            Me.LlenarComboTipoPersona()
            Me.LlenarComboEstado()
            Me.llenarComboCentroConciliacion()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        End Try
    End Sub

End Class

