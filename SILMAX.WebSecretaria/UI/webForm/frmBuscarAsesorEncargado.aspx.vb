Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmBuscarAsesorEncargado
    Inherits WebPaginaBasePopup
    Implements IPaginaBase

#Region "Constantes - Variables"
    Private Shared dtAsesores As DataTable = Nothing
#End Region

#Region "IPaginaBase"
    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboFormaPagoAsesores()
        Me.LlenarComboAsesores()
        Me.LLenarComboEstadoAsesor()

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
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page, "")
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region


#Region "MetodosPrivados"

    Private Function IdAreaGestion_TipoExpediente() As Integer
        Dim IdAreaExpe As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Return IdAreaExpe
    End Function

    Private Sub LlenarComboFormaPagoAsesores()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.VACIO)
        HelperWeb.LlenarCombo(Me.ddlFormaPagoAsesor, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
    End Sub

    Private Sub LlenarComboAsesores()
        Dim dtAsesor As DataTable
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        dtAsesor = oBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dtAsesor

        HelperWeb.LlenarCombo(Me.ddlAsesor, Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString(), Enumeradores.colAsesor.asesc_vNombreAsesor.ToString(), dtAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)
    End Sub

    Private Sub LLenarComboEstadoAsesor()
        Dim dtEstadoAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtEstadoAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor, -1, "")
        Me.ddlEstadoAsesor.DataSource = dtEstadoAsesor
        HelperWeb.LlenarCombo(Me.ddlEstadoAsesor, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtEstadoAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEstadoAsesor)
    End Sub

    Private Function ValidarCamposAsesores() As Boolean

        Me.lblFaltaFormaPago.Visible = ConstantesWeb.VALORFALSO
        Me.lblFaltaAsesor.Visible = ConstantesWeb.VALORFALSO
        'Me.lblFaltaEstadoAsesor.Visible = ConstantesWeb.VALORFALSO
        'Me.lblFaltaFechaEncargo.Visible = ConstantesWeb.VALORFALSO

        If Me.ddlFormaPagoAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaFormaPago.Visible = ConstantesWeb.VALORVERDADERO
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Seleccione Forma de Pago")
            Return False
        End If

        If Me.ddlAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaAsesor.Visible = ConstantesWeb.VALORVERDADERO
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneAsesor)
            Return False
        End If

        'If Me.ddlEstadoAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
        '    Me.lblFaltaEstadoAsesor.Visible = ConstantesWeb.VALORVERDADERO
        '    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneEstadoAsesor)
        '    Return False
        'End If

        'If Me.calFechaEncargo.SelectedDate.ToString.Trim() = ConstantesWeb.VACIO Then
        '    Me.lblFaltaFechaEncargo.Visible = ConstantesWeb.VALORVERDADERO
        '    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneFechaEncargo)
        '    Return False
        'End If

        Return True

    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Return Id
    End Function

    Private Sub CrearColumnas()
        'Zona Asesores
        dtAsesores = New DataTable()

        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString())
        dtAsesores.Columns.Add(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString())
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString())

        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString()) 'DESCRIPCION FORMA PAGO ASESOR
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()) 'Tabla Cabecera FORMA PAGO ASESOR
        dtAsesores.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()) 'Codigo FORMA PAGO ASESOR


    End Sub

    Private Sub AgregarAsesor()
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        Me.CrearColumnas()
        Dim eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente As Integer = (Convert.ToInt32(Helper.MateObtenerNumerosRando(6)) * -1)
        'If dtAsesores.Rows.Count > 0 Then
        '    Dim eaatc_dFechaEncargoAsesor As Date = dtAsesores.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
        '    If eaatc_dFechaEncargoAsesor > Convert.ToDateTime(Me.calFechaEncargo.SelectedDate) Then
        '        NetAjax.JsMensajeAlert(Me.Page, "La fecha de encargo no puede ser menor a la ultima encargada.")
        '        Exit Sub
        '    End If
        'End If

        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = IdExpediente()
        Dim iIdAsesor As Integer = Convert.ToInt32(Me.ddlAsesor.SelectedValue)

        NuevaFila = dtAsesores.NewRow()

        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()) = eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente '(dtAsesores.Rows.Count + 1) * -1
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString()) = iIdExpediente
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()) = iIdAsesor
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString()) = Me.txtAbogado.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString()) = ConstantesWeb.ValorConstanteUno 'Me.ddlTipoAsesor.SelectedItem.Value
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()) = Me.ddlEstadoAsesor.SelectedItem.Value
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString()) = Me.calFechaEncargo.SelectedValue.Value
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
        NuevaFila(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()) = Me.ddlAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString()) = Me.ddlEstadoAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString()) = Me.ddlFormaPagoAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()) = Me.ddlFormaPagoAsesor.SelectedItem.Value

        dtAsesores.Rows.Add(NuevaFila)

        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = dtAsesores.Copy()
        dtAsesores = Nothing
        Me.ltlMensaje.Text = HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)

    End Sub

#End Region



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                'Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGrabarAsesores_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabarAsesores.Click
        Try
            If (Me.ValidarCamposAsesores()) Then
                Me.AgregarAsesor()
            End If
            'If (Me.ValidarCamposAsesores()) Then
            'Dim strModoPagina As String = ModoPaginaProcesoAsesor
            'Select Case strModoPagina
            'Case ConstantesWeb.ModoPagina.Nuevo.ToString()
            'If Me.btnNuevoAsesor.Enabled Then
            'Me.AgregarAsesor()
            'Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
            'ModoPaginaProceso = ModoPagina
            'Select Case ModoPagina
            '    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
            'End Select
            'End If
            'Case ConstantesWeb.ModoPagina.Modificar.ToString()
            '    Me.ModificarAsesor()
            'End Select
            'End If
        Catch ex As Exception
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
