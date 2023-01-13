
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteGarantiaLaboral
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
        Me.LlenarComboMonedas()
        Me.LlenarComboEntidadFinanciera()
        Me.LlenarComboMontoTipoCambio()
        Me.LlenarComboTipoGarantia()
    End Sub

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha

        dt = oBeTipoCambio.Listar(dtFecha, ConstantesWeb.ValorConstanteUno, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlMontoTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Private Sub LlenarComboMontoTipoCambio()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim oEntTipoCambio As New TipoCambioBE
        Dim dtFecha As Date = Date.Today
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())

        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio)
        HelperWeb.LlenarCombo(Me.ddlMontoTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)

    End Sub

    Private Sub LlenarComboTipoGarantia()
        Dim dt As New DataTable
        Dim obeAreaGestion_TipoExpediente_Garantia As New BeAreaGestion_TipoExpediente_Garantia
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())

        dt = obeAreaGestion_TipoExpediente_Garantia.Listar(iIdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlTiposGarantia, Enumeradores.colAreaGestion_TipoExpediente_Garantia.ategc_iIdAreaGestion_TipoExpediente_Garantia.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTiposGarantia)

    End Sub

    Private Sub LlenarComboMonedas()
        Dim dt As New DataTable
        Dim oBeTablaTablas As New BeTablaTablas

        dt = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda, Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString), ConstantesWeb.VACIO.ToString())
        HelperWeb.LlenarCombo(Me.ddlMoneda, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)

    End Sub

    Private Sub LlenarComboEntidadFinanciera()
        Dim dt As New DataTable
        Dim oBeTablaTablas As New BeTablaTablas

        dt = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Entidad_Financiera, -1, ConstantesWeb.VACIO.ToString())
        HelperWeb.LlenarCombo(Me.ddlEntidadFInanciera, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEntidadFInanciera)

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

        Me.rfvCondicionFianza.ErrorMessage = "Ingrese condicion fianza..."
        Me.rfvCondicionFianza.ToolTip = "Ingrese condicion fianza..."

        Me.rfvValidaNroFianza.ErrorMessage = "Ingrese nro. de fianza..."
        Me.rfvValidaNroFianza.ToolTip = "Ingrese nro. de fianza..."

        Me.rfvValidaTiposGarantia.ErrorMessage = "Seleccione un tipo de garantia..."
        Me.rfvValidaTiposGarantia.ToolTip = "Seleccione un tipo de garantia..."
        Me.rfvValidaTiposGarantia.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvEntidadFinanciera.ErrorMessage = "Seleccione una entidad financiera..."
        Me.rfvEntidadFinanciera.ToolTip = "Seleccione una entidad financiera..."
        Me.rfvEntidadFinanciera.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvValidaFechaVenciemientoFianza.ErrorMessage = "Ingrese una fecha valida..."
        Me.rfvValidaFechaVenciemientoFianza.ToolTip = "Ingrese una fecha valida..."

        Me.rfvMontoFianza.ErrorMessage = "Ingrese monto de fianza..."
        Me.rfvMontoFianza.ToolTip = "Ingrese monto de fianza..."

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar
        Dim oBeExpediente_AreaGestion_TipoExpediente_Garantia As BeExpediente_AreaGestion_TipoExpediente_Garantia
        Dim oEntExpediente_AreaGestion_TipoExpediente_Garantia As Expediente_AreaGestion_TipoExpediente_GarantiaBE
        'Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        'Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hIdAreaGestion_TipoExpediente.Value)
        Dim iIdTipoGarantia As Integer = Convert.ToInt32(Me.ddlTiposGarantia.SelectedValue)

        oEntExpediente_AreaGestion_TipoExpediente_Garantia = New Expediente_AreaGestion_TipoExpediente_GarantiaBE
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Ategc_iIdAreaGestion_TipoExpediente_Garantia = iIdTipoGarantia
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_vNumeroFianza = Me.txtNroFianza.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianza = Convert.ToDecimal(Me.nbMontoFianza.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_dFechaVencimientoFianza = Convert.ToDateTime(Me.calFechaGarantia.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoEntidadFinanciera = Convert.ToInt32(Me.ddlEntidadFInanciera.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatg_vCondicionFianza = Me.txtCondicionFianza.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
        oBeExpediente_AreaGestion_TipoExpediente_Garantia = New BeExpediente_AreaGestion_TipoExpediente_Garantia
        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Garantia.Insertar(oEntExpediente_AreaGestion_TipoExpediente_Garantia)
        If (retorno > 0) Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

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
        Dim oBeExpediente_AreaGestion_TipoExpediente_Garantia As BeExpediente_AreaGestion_TipoExpediente_Garantia
        Dim oEntExpediente_AreaGestion_TipoExpediente_Garantia As Expediente_AreaGestion_TipoExpediente_GarantiaBE

        'Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        'Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        oEntExpediente_AreaGestion_TipoExpediente_Garantia = New Expediente_AreaGestion_TipoExpediente_GarantiaBE
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia = Convert.ToInt32(IdExpedienteGarantia())
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_vNumeroFianza = Me.txtNroFianza.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianza = Convert.ToDecimal(Me.nbMontoFianza.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_dFechaVencimientoFianza = Convert.ToDateTime(Me.calFechaGarantia.Text)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoEntidadFinanciera = Convert.ToInt32(Me.ddlEntidadFInanciera.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatg_vCondicionFianza = Me.txtCondicionFianza.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        oBeExpediente_AreaGestion_TipoExpediente_Garantia = New BeExpediente_AreaGestion_TipoExpediente_Garantia
        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Garantia.Modificar(oEntExpediente_AreaGestion_TipoExpediente_Garantia)
        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If (Me.txtNroFianza.Text.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvValidaNroFianza.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlTiposGarantia.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvValidaTiposGarantia.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.txtCondicionFianza.Text.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvCondicionFianza.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlEntidadFInanciera.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvEntidadFinanciera.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.calFechaGarantia.Text.ToString.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvValidaFechaVenciemientoFianza.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.nbMontoFianza.Text.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvMontoFianza.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_AreaGestion_TipoExpediente_Garantia As New BeExpediente_AreaGestion_TipoExpediente_Garantia
        Dim oExpediente_AreaGestion_TipoExpediente_GarantiaBE As Expediente_AreaGestion_TipoExpediente_GarantiaBE
        Dim IdExpediente_AreaGestion_TipoExpediente_Garantia As Integer = 0
        Dim dtFecha As DateTime
        IdExpediente_AreaGestion_TipoExpediente_Garantia = Convert.ToInt32(IdExpedienteGarantia())
        oExpediente_AreaGestion_TipoExpediente_GarantiaBE = oBeExpediente_AreaGestion_TipoExpediente_Garantia.Detalle(IdExpediente_AreaGestion_TipoExpediente_Garantia)

        If Not (oExpediente_AreaGestion_TipoExpediente_GarantiaBE Is Nothing) Then
            dtFecha = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_dFechaRegistra.Date()
            Me.txtNroFianza.Text = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_vNumeroFianza.ToString()
            Me.nbMontoFianza.Text = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_nMontoFianza.ToString()
            Me.ddlMoneda.SelectedValue = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Tablc_iIdCodigoMoneda
            Me.calFechaGarantia.Text = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_dFechaVencimientoFianza.Date()
            Me.LlenarComboMontoTipoCambioDetalle(dtFecha)
            Me.ddlEntidadFInanciera.SelectedValue = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Tablc_iIdCodigoEntidadFinanciera
            Me.txtCondicionFianza.Text = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatg_vCondicionFianza.ToString
            Me.ddlMontoTipoCambio.SelectedValue = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Ticac_iIdTipoCambio
            Me.ddlTiposGarantia.SelectedValue = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Ategc_iIdAreaGestion_TipoExpediente_Garantia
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

#Region "Funciones Recuperan Parametros"

    Private Function IdExpedienteGarantia() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia.ToString())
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
