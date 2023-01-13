
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteExcepcion
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboApelacion()
        Me.LlenarComboDefensa()
        Me.LlenarComboResolucionExcepcion()
        Me.LlenarComboTipoExcepcion()
    End Sub

    Private Sub LlenarComboTipoExcepcion()
        Dim oBeAreaGestion_TipoExpediente_Excepcion As New BeAreaGestion_TipoExpediente_Excepcion
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        Dim dt As DataTable

        dt = oBeAreaGestion_TipoExpediente_Excepcion.Listar(iIdAreaGestionTipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlTipoExcepcion, Enumeradores.colAreaGestion_TipoExpediente_Excepcion.ateec_iIdAreaGestion_TipoExpediente_Excepcion.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExcepcion)

    End Sub

    Private Sub LlenarComboApelacion()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlApelacion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlApelacion)
    End Sub

    Private Sub LlenarComboDefensa()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlDefensa)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDefensa)
    End Sub

    Private Sub LlenarComboResolucionExcepcion()
        HelperWeb.LlenarComboTablaTablas(Me.ddlResolucionExcepcion, Enumeradores.Cabecera_Tabla_Tablas.Resolucion_Excepcion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlResolucionExcepcion)
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        '*********************************
        '*********************************
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
        'Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " ActualizarFormulario();")

        'Me.rfvApelacion.ErrorMessage = "Activar Apelacion"
        'Me.rfvApelacion.ToolTip = "Activar Apelacion"
        'Me.rfvApelacion.InitialValue = ConstantesWeb.VACIO.ToString()

        'Me.rfvFechaAbsolucion.ErrorMessage = "Seleccionar una fecha"
        'Me.rfvFechaAbsolucion.ToolTip = "Seleccionar una fecha"
        'Me.rfvFechaAbsolucion.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvFechaExcepcion.ErrorMessage = "Seleccionar una fecha"
        Me.rfvFechaExcepcion.ToolTip = "Seleccionar una fecha"
        Me.rfvFechaExcepcion.InitialValue = ConstantesWeb.VACIO.ToString()

        'Me.rfvNroResolucion.ErrorMessage = "Ingrese nro. de resolucion"
        'Me.rfvNroResolucion.ToolTip = "Ingrese nro. de resolucion"
        'Me.rfvNroResolucion.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvObservacion.ErrorMessage = "Ingrese una observacion"
        Me.rfvObservacion.ToolTip = "Ingrese una observacion"
        Me.rfvObservacion.InitialValue = ConstantesWeb.VACIO.ToString()

        'Me.rfvResolucionExcepcion.ErrorMessage = "Seleccione una resolucion"
        'Me.rfvResolucionExcepcion.ToolTip = "Seleccione una resolucion"
        'Me.rfvResolucionExcepcion.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExcepcion.ErrorMessage = "Seleccione un tipo de excepcion"
        Me.rfvTipoExcepcion.ToolTip = "Seleccione un tipo de excepcion"
        Me.rfvTipoExcepcion.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar
        Dim oBeExpediente_AreaGestion_TipoExpediente_Excepcion As BeExpediente_AreaGestion_TipoExpediente_Excepcion
        Dim oEntExpediente_AreaGestion_TipoExpediente_Excepcion As Expediente_AreaGestion_TipoExpediente_ExcepcionBE
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        Dim iIdAreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(Me.ddlTipoExcepcion.SelectedValue)

        oEntExpediente_AreaGestion_TipoExpediente_Excepcion = New Expediente_AreaGestion_TipoExpediente_ExcepcionBE
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Ateec_iIdAreaGestion_TipoExpediente_Excepcion = iIdAreaGestion_TipoExpediente_Excepcion
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Expec_iIdExpediente = iIdExpediente
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion = Convert.ToDateTime(Me.calFechaExcepcion.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaAbsolucion = Types.ConvertNullDateTime(Me.calFechaAbsolucion.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdCodigoResolucionExcepcion = Types.ConvertNullInt32(Me.ddlResolucionExcepcion.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vNumeroResolucion = Types.ConvertNullString(Me.txtNroResolucion.Text.Trim)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaApelacion = Types.ConvertNullInt32(Me.ddlApelacion.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaDefensa = Types.ConvertNullInt32(Me.ddlDefensa.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaPresentaDefensa = Types.ConvertNullDateTime(Me.calFechaPresentaDefensa.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vObservacionExcepcion = Convert.ToString(Me.txtObservacionExcepcion.Text.Trim)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession()

        oBeExpediente_AreaGestion_TipoExpediente_Excepcion = New BeExpediente_AreaGestion_TipoExpediente_Excepcion

        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Excepcion.Insertar(oEntExpediente_AreaGestion_TipoExpediente_Excepcion)
        If (retorno > 0) Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.MostrarFilas(IdAreaGestionTipoExpediente())
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        Me.MostrarFilas(IdAreaGestionTipoExpediente())
    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Dim oBeExpediente_AreaGestion_TipoExpediente_Excepcion As BeExpediente_AreaGestion_TipoExpediente_Excepcion
        Dim oEntExpediente_AreaGestion_TipoExpediente_Excepcion As Expediente_AreaGestion_TipoExpediente_ExcepcionBE

        Dim iIdEAGTEE As Integer = Convert.ToInt32(IdExpedienteExcepcion())
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        Dim iIdAreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())

        oEntExpediente_AreaGestion_TipoExpediente_Excepcion = New Expediente_AreaGestion_TipoExpediente_ExcepcionBE
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion = iIdEAGTEE
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion = Convert.ToDateTime(Me.calFechaExcepcion.Text)

        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion = Convert.ToDateTime(Me.calFechaExcepcion.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaAbsolucion = Types.ConvertNullDateTime(Me.calFechaAbsolucion.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdCodigoResolucionExcepcion = Types.ConvertNullInt32(Me.ddlResolucionExcepcion.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vNumeroResolucion = Types.ConvertNullString(Me.txtNroResolucion.Text.Trim)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaApelacion = Types.ConvertNullInt32(Me.ddlApelacion.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaDefensa = Types.ConvertNullInt32(Me.ddlDefensa.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaPresentaDefensa = Types.ConvertNullDateTime(Me.calFechaPresentaDefensa.Text)

        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vObservacionExcepcion = Me.txtObservacionExcepcion.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession()
        oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Ateec_iIdAreaGestion_TipoExpediente_Excepcion = Convert.ToInt32(Me.ddlTipoExcepcion.SelectedValue)

        oBeExpediente_AreaGestion_TipoExpediente_Excepcion = New BeExpediente_AreaGestion_TipoExpediente_Excepcion
        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Excepcion.Modificar(oEntExpediente_AreaGestion_TipoExpediente_Excepcion)
        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        'If (Me.ddlApelacion.SelectedIndex = -1) Then
        '    Me.ltlMensaje.Text = Me.rfvApelacion.ErrorMessage.ToString()
        '    Return False
        'End If

        If (Me.calFechaExcepcion.Text.ToString.Trim().Length = 0) Then
            Me.ltlMensaje.Text = Me.rfvFechaExcepcion.ErrorMessage.ToString()
            Return False
        End If

        'If (Me.txtNroResolucion.Text.ToString.Trim().Length = 0) Then
        '    Me.ltlMensaje.Text = Me.rfvNroResolucion.ErrorMessage.ToString()
        '    Return False
        'End If

        If (Me.txtObservacionExcepcion.Text.ToString.Trim().Length = 0) Then
            Me.ltlMensaje.Text = Me.rfvObservacion.ErrorMessage.ToString()
            Return False
        End If

        'If (Me.ddlResolucionExcepcion.SelectedIndex = -1) Then
        '    Me.ltlMensaje.Text = Me.rfvResolucionExcepcion.ErrorMessage.ToString()
        '    Return False
        'End If
        If (Me.ddlTipoExcepcion.SelectedIndex = -1) Then
            Me.ltlMensaje.Text = Me.rfvTipoExcepcion.ErrorMessage.ToString()
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_AreaGestion_TipoExpediente_Excepcion As New BeExpediente_AreaGestion_TipoExpediente_Excepcion
        Dim iIdExpediente_AreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(IdExpedienteExcepcion())
        Dim oExpediente_AreaGestion_TipoExpediente_ExcepcionBE As Expediente_AreaGestion_TipoExpediente_ExcepcionBE = oBeExpediente_AreaGestion_TipoExpediente_Excepcion.Detalle(iIdExpediente_AreaGestion_TipoExpediente_Excepcion)
        If Not (oExpediente_AreaGestion_TipoExpediente_ExcepcionBE Is Nothing) Then
            Me.ddlTipoExcepcion.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdAreaGestion_TipoExpediente_Excepcion
            Me.calFechaExcepcion.Text = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaExcepcion

            If oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaAbsolucion.HasValue Then
                Me.calFechaAbsolucion.Text = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaAbsolucion
            End If
            If oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Tablc_iIdCodigoResolucionExcepcion.HasValue Then
                Me.ddlResolucionExcepcion.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Tablc_iIdCodigoResolucionExcepcion
            End If
            If IsDBNull(oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_vNumeroResolucion) = False Then
                Me.txtNroResolucion.Text = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_vNumeroResolucion
            End If
            If oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_iIndPresentaApelacion.HasValue Then
                Me.ddlApelacion.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_iIndPresentaApelacion
            End If
            If oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_iIndPresentaDefensa.HasValue Then
                Me.ddlDefensa.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_iIndPresentaDefensa
            End If
            If oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaPresentaDefensa.HasValue Then
                Me.calFechaPresentaDefensa.Text = Convert.ToDateTime(oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaPresentaDefensa).Date 'IIf(IsDBNull(oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaPresentaDefensa) = ConstantesWeb.VALORFALSO, oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_dFechaPresentaDefensa, ConstantesWeb.VACIO)
            End If
            Me.txtObservacionExcepcion.Text = oExpediente_AreaGestion_TipoExpediente_ExcepcionBE.Eatec_vObservacionExcepcion
            Return 1
        End If
        Return 0
    End Function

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
                Me.CargarModoPagina()
                ' Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            If Me.IsValid Then
                If Me.ValidarCampos() Then
                    Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                    Select Case ModoPagina
                        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                            Me.Agregar()
                        Case ConstantesWeb.ModoPagina.Modificar.ToString()
                            Me.Modificar()
                    End Select
                End If
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Private Sub MostrarFilas(ByVal iIdAreaGestionTipoExpediente As Integer)
        Select Case iIdAreaGestionTipoExpediente
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE
                Me.filaDefensa.Visible = False
                Me.filaFechaAbsolucion.Visible = False
                Me.filaFechaPresenta.Visible = False
                Me.filaNumeroResolucion.Visible = False
                Me.filaResolucionExcepcion.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL
                Me.filaDefensa.Visible = False
                Me.filaFechaAbsolucion.Visible = False
                Me.filaFechaPresenta.Visible = False
                Me.filaNumeroResolucion.Visible = False
                Me.filaResolucionExcepcion.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL
                Me.filaDefensa.Visible = False
                Me.filaFechaAbsolucion.Visible = False
                Me.filaFechaPresenta.Visible = False
                Me.filaNumeroResolucion.Visible = False
                Me.filaResolucionExcepcion.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE
                Me.filaDefensa.Visible = True
                Me.filaFechaAbsolucion.Visible = True
                Me.filaFechaPresenta.Visible = True
                Me.filaNumeroResolucion.Visible = True
                Me.filaResolucionExcepcion.Visible = True
        End Select

    End Sub


#Region "Funciones Recuperan Parametros"

    Private Function IdExpedienteExcepcion() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion.ToString())
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function IdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region


End Class
