Imports System.Nullable
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmDetallePrefacturacionExpedienteCivilCivil_HE
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"

#End Region

#Region "Constantes"
#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.HacerControlComandoNetAjax()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                'HelperWeb.ReiniciarSession()
                'Me.LlenarJScript()
                Me.LlenarCombos()
                'Me.LlenarDatos()
                Me.CargarModoPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.jsMensajeAlert(ex.Message)
        End Try
    End Sub


#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        'Me.lblTitulo.Text = "REGISTRAR NUEVO DETALLE DE TABLA DE APLICACION"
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
        'Dim oBePreFacturada As New BePreFacturada
        'Dim oPrefacturaBE As New PrefacturaBE

        'Dim prefc_iIdPrefactura As Integer = Me.Page.Request.Params(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())

        'oPrefacturaBE.Prefc_iIdPrefactura = prefc_iIdPrefactura
        'oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(Me.ddlEstadoPrefactura.SelectedValue)
        'oPrefacturaBE.Prefc_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession

        'Dim retorno As Integer = 0
        'retorno = oBePreFacturada.Modificar(oPrefacturaBE)

        'If (retorno > 0) Then
        '    NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "JsTerminoTransaccion", HistorialWeb.MensajeAlerHistorialWebIrPaginaAnterior("Se actualizo correctamente el Registro..."), True)
        'End If

    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If (Me.txtNroFactura.Text).Length = 0 Then
            NetAjax.JsMensajeAlert(Me.Page, "Debe ingresar la Descripcion...", "ValidaCampo")
            Return False
        End If
        Return True
    End Function



#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ibtnCancelar)
        'Me.Header1.RegistrarBotonAtrasAsigcAjax(Me.ScriptManager1)
    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        'HelperWeb.LlenarComboTablaTablas(Me.ddlbEditable)
        HelperWeb.LlenarComboTablaTablas(Me.ddlFormaPago, Enumeradores.Cabecera_Tabla_Tablas.Forma_Pago)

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

        'Me.rfvValidaDescripcion.ErrorMessage = "Debe ingresar la Descripcion..."
        'Me.rfvValidaDescripcion.ToolTip = "Debe ingresar la Descripcion..."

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

    Private Sub ibtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnAceptar.Click
        Try
            If Me.IsValid Then
                If Me.ValidarCampos() Then
                    Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                    Select Case ModoPagina
                        Case ConstantesWeb.ModoPagina.Modificar.ToString()
                            Me.Modificar()
                    End Select
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message, ex.Message)
        End Try
    End Sub

    Private Sub LlenarControlesFormulario()
        'Dim oBePreFacturada As New BePreFacturada
        'Dim oPrefacturaBE As New PrefacturaBE

        'Dim TipoPrefactura As Integer = Me.Page.Request.Params(Enumeradores.colPrefactura.TipoPrefactura.ToString())
        'Dim prefc_iIdPrefactura As Integer = Me.Page.Request.Params(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())

        'oPrefacturaBE = CType(oBePreFacturada.Detalle(TipoPrefactura, prefc_iIdPrefactura), PrefacturaBE)

        ''oPrefacturaBE = oBePreFacturada.ListarDetalle(TipoPrefactura, prefc_iIdPrefactura)
        'If Not (oPrefacturaBE Is Nothing) Then
        '    Me.txtNroPaquete.Text = oPrefacturaBE.Prefc_iPaquetePrefactura.ToString()
        '    Me.txtFechaRealizacion.Text = Mid(oPrefacturaBE.Prefc_dFechaPrefactura.ToString(), 1, 10)
        '    Me.txtPeriodoComprendido.Text = Mid(oPrefacturaBE.Peric_dFechaInicioPeriodo.ToString(), 1, 10) + " - " + Mid(oPrefacturaBE.Peric_dFechaFinPeriodo.ToString(), 1, 10)
        '    Me.txtAsesor.Text = oPrefacturaBE.Asesc_vNombreAsesor.ToString()
        '    Me.txtEmpresa.Text = oPrefacturaBE.Peemc_vNombrePersonaEmpresa.ToString()
        '    Me.txtMoneda.Text = oPrefacturaBE.AbreviaturaMoneda.ToString()
        '    Me.txtMonto.Text = oPrefacturaBE.Prefc_nMontoPrefatura.ToString()
        '    Me.ddlEstadoPrefactura.SelectedValue = oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura.ToString()
        'End If
    End Sub

    Private Sub ibtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnCancelar.Click
        HistorialWeb.HistorialWebIrPaginaAnterior(Me.Page)
    End Sub
#End Region


End Class