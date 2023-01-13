Imports System.Nullable
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmDetallePrefacturacionExpedienteCivilCivil
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"
#End Region

#Region "Constantes"
#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        
    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Estado_Prefactura)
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
        Me.ibtnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Dim oBePreFacturada As New BePreFacturada
        Dim oPrefacturaBE As New PrefacturaBE

        Dim prefc_iIdPrefactura As Integer = Me.Page.Request.Params(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())

        oPrefacturaBE.Prefc_iIdPrefactura = prefc_iIdPrefactura
        oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(Me.ddlEstadoPrefactura.SelectedValue)
        oPrefacturaBE.Prefc_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession

        Dim retorno As Integer = 0
        retorno = oBePreFacturada.Modificar(oPrefacturaBE)
        If retorno > 0 Then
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

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub ibtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnAceptar.Click
        Try
            If Me.IsValid Then
                Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                Select Case ModoPagina
                    Case ConstantesWeb.ModoPagina.Modificar.ToString()
                        Me.Modificar()
                End Select
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message, ex.Message)
        End Try
    End Sub

    Private Sub LlenarControlesFormulario()
        Dim oBePreFacturada As New BePreFacturada
        Dim oPrefacturaBE As New PrefacturaBE

        oPrefacturaBE = CType(oBePreFacturada.Detalle(Convert.ToInt32(Me.IdPrefc_iIdPrefactura())), PrefacturaBE)

        If Not (oPrefacturaBE Is Nothing) Then
            Me.txtNroPaquete.Text = oPrefacturaBE.Prefc_iPaquetePrefactura.ToString()
            Me.txtFechaRealizacion.Text = Mid(oPrefacturaBE.Prefc_dFechaPrefactura.ToString(), 1, 10)
            Me.txtPeriodoComprendido.Text = Mid(oPrefacturaBE.Peric_dFechaInicioPeriodo.ToString(), 1, 10) + " - " + Mid(oPrefacturaBE.Peric_dFechaFinPeriodo.ToString(), 1, 10)
            Me.txtAsesor.Text = oPrefacturaBE.Asesc_vNombreAsesor.ToString()
            Me.txtEmpresa.Text = oPrefacturaBE.Peemc_vNombrePersonaEmpresa.ToString()
            Me.txtMoneda.Text = oPrefacturaBE.AbreviaturaMoneda.ToString()
            Me.txtMonto.Text = oPrefacturaBE.Prefc_nMontoPrefatura.ToString(ConstantesWeb.FormatoNumerico3)
            Me.ddlEstadoPrefactura.SelectedValue = oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura.ToString()
        End If
    End Sub

    'Private Sub ibtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnCancelar.Click
    '    HistorialWeb.HistorialWebIrPaginaAnterior(Me)
    'End Sub

#End Region

#Region "Funciones Recuperan Parametros"

    Private Function IdPrefc_iIdPrefactura() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()                         
                Me.LlenarCombos()
                Me.CargarModoPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

End Class
