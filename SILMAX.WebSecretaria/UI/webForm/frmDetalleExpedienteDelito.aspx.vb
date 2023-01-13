Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteDelito
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension DESC"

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
        Me.LlenarCombosTablasTablas()
        Me.LlenarComboTipoPretension()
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

        Me.rfvValidaObservacion.ErrorMessage = "Ingresar la Observacion..."
        Me.rfvValidaObservacion.ToolTip = "Ingresar la Observacion..."
        Me.rfvValidaObservacion.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvMontoPretension.ErrorMessage = "Ingresar el Monto..."
        Me.rfvMontoPretension.ToolTip = "Ingresar el Monto..."
        Me.rfvMontoPretension.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvPretension.ErrorMessage = "Seleccione el Delito..."
        Me.rfvPretension.ToolTip = "Seleccione el Delito..."
        Me.rfvPretension.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()


    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        'Dim strNombreMetodoActualizar As String = Convert.ToString(Me.Page.Request.Params("BtnfuncionControl")) '"ActulizarSeccionListadoSeguimientoExpediente"
        'Dim JsActua As String = "function " + strNombreMetodoActualizar + "()" + ConstantesWeb.SaltoLinea
        'JsActua += "{" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.opener." + strNombreMetodoActualizar + "();" + ConstantesWeb.SaltoLinea
        'JsActua += "  alert('Los datos se grabaron con Exito');" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.close();" + ConstantesWeb.SaltoLinea
        'JsActua += "}" + ConstantesWeb.SaltoLinea
        'HelperWeb.RegistrarJavaScriptEnHead(Me.Page, strNombreMetodoActualizar, JsActua)

        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function



#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As BeExpediente_AreaGestion_TipoExpediente_Pretension
        Dim oEntExpediente_AreaGestion_TipoExpediente_Pretension As Expediente_AreaGestion_TipoExpediente_PretensionBE

        Dim IdExpediente As Integer = Convert.ToInt32(Me.IdExpediente()) 'Convert.ToInt32(Me.hCodigo.Value)
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente()) 'Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)

        Dim IdAreaGestion_TipoExpediente_Pretension As Integer = Convert.ToInt32(Me.ddlPretension.SelectedValue)

        oEntExpediente_AreaGestion_TipoExpediente_Pretension = New Expediente_AreaGestion_TipoExpediente_PretensionBE
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Expec_iIdExpediente = IdExpediente
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Agtpc_iIdAreaGestion_TipoExpediente_Pretension = IdAreaGestion_TipoExpediente_Pretension
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretension = Convert.ToDecimal(Me.nbMontoPretension.Text.Trim)
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlTipoMoneda.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlTipoCambio.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_vObservacionPretension = Me.txtObservacionExcepcion.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession()

        oBeExpediente_AreaGestion_TipoExpediente_Pretension = New BeExpediente_AreaGestion_TipoExpediente_Pretension

        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Pretension.Insertar(oEntExpediente_AreaGestion_TipoExpediente_Pretension)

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
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As BeExpediente_AreaGestion_TipoExpediente_Pretension
        Dim oEntExpediente_AreaGestion_TipoExpediente_PretensionBE As Expediente_AreaGestion_TipoExpediente_PretensionBE

        Dim iIdEAGTEP As Integer = Convert.ToInt32(Me.IdExpedienteDelito())
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.IdExpediente())
        Dim iIdAreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente()) 'Me.hIdAreaGestionTipoExpediente.Value)

        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE = New Expediente_AreaGestion_TipoExpediente_PretensionBE

        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension = iIdEAGTEP
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(Me.ddlPretension.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_nMontoPretension = Convert.ToDecimal(Me.nbMontoPretension.Text.Trim)
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlTipoMoneda.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlTipoCambio.SelectedValue)
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_vObservacionPretension = Me.txtObservacionExcepcion.Text.Trim
        oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_iIdUsuarioModifica = 3 'Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oBeExpediente_AreaGestion_TipoExpediente_Pretension = New BeExpediente_AreaGestion_TipoExpediente_Pretension

        Dim retorno As Integer = 0
        retorno = oBeExpediente_AreaGestion_TipoExpediente_Pretension.Modificar(oEntExpediente_AreaGestion_TipoExpediente_PretensionBE)

        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If (Me.txtObservacionExcepcion.Text.Trim().Length = 0) Then
            HelperWeb.JsMensajeAlert(Me.rfvValidaObservacion.ErrorMessage)
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvValidaObservacion.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlPretension.SelectedIndex = -1) Then
            HelperWeb.JsMensajeAlert(Me.rfvPretension.ErrorMessage)
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvPretension.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False

        End If

        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As New BeExpediente_AreaGestion_TipoExpediente_Pretension
        Dim iIdExpediente_AreaGestion_TipoExpediente_Percepcion As Integer = Convert.ToInt32(IdExpedienteDelito()) 'Convert.ToInt32(Me.hIdEAGTEP.Value)
        Dim oExpediente_AreaGestion_TipoExpediente_PretensionBE As Expediente_AreaGestion_TipoExpediente_PretensionBE = oBeExpediente_AreaGestion_TipoExpediente_Pretension.Detalle(iIdExpediente_AreaGestion_TipoExpediente_Percepcion)
        Dim Fecha As Date = Convert.ToDateTime(Me.dtFechaRegistro()) 'Me.hFechaRegistro.Value)

        If Not (oExpediente_AreaGestion_TipoExpediente_PretensionBE Is Nothing) Then
            Me.ddlPretension.SelectedValue = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Agtpc_iIdAreaGestion_TipoExpediente_Pretension
            Me.ddlTipoMoneda.SelectedValue = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Tablc_iIdCodigoMoneda
            Me.LlenarComboMontoTipoCambioDetalle(Fecha)

            Me.ddlTipoCambio.SelectedValue = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Ticac_iIdTipoCambio
            Me.txtObservacionExcepcion.Text = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_vObservacionPretension
            Me.nbMontoPretension.Text = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_nMontoPretension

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

    Private Sub LlenarComboTipoPretension()
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.IdExpediente()) 'Me.hCodigo.Value)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente()) 'Me.hIdAreaGestionTipoExpediente.Value)
        Dim dt As DataTable

        dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(iIdExpediente, iIdAreaGestionTipoExpediente)
        HelperWeb.LlenarCombo(ddlPretension, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)

    End Sub


    Private Sub LlenarCombosTablasTablas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)

    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlTipoMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())

        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If

    End Sub

    Private Sub LimpiarControlesDetalle()
        Me.txtObservacionExcepcion.Text = ConstantesWeb.VACIO.ToString()
        Me.nbMontoPretension.Text = ConstantesWeb.VACIO.ToString()
        Me.ddlPretension.Items.Clear()
        Me.ddlTipoCambio.Items.Clear()
        Me.ddlTipoMoneda.Items.Clear()

    End Sub

    Protected Sub ddlTipoMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)

    End Sub

#Region "Funciones Recuperan Parametros"

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function IdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        Return Id
    End Function

    Private Function IdExpedienteDelito() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString())
        Return Id
    End Function

    Private Function dtFechaRegistro() As Date
        Dim Id As Date = Convert.ToDateTime(Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_dFechaRegistra.ToString())).Date
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region

End Class

