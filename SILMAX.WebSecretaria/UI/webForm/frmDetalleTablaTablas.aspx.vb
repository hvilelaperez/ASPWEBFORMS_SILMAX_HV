Imports System.Nullable
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleTablaTablas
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
                HelperWeb.ReiniciarSession()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.CargarModoPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.jsMensajeAlert(ex.Message)
        End Try
    End Sub

    'Me.PAG_IdUsuario_InicioSesion.ToString()
    'helperweb.CuIdUsuarioInicioSession

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oTABLA_TABLASBE As New TABLA_TABLASBE

        Dim oBeTablaTablas As New BeTablaTablas

        oTABLA_TABLASBE.Tablc_iIdTablaCodigo = Me.Page.Request.Params(Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString())
        'oTABLA_TABLASBE.tablc_iCodigo	   =   
        oTABLA_TABLASBE.Tablc_vDescripcion = Convert.ToString(Me.txtDescripcion.Text)
        oTABLA_TABLASBE.Tablc_vDescripcion_Detalle = Convert.ToString(Me.txtDescripcionDetallada.Text)
        oTABLA_TABLASBE.Tablc_vAbreviatura1 = Types.ConvertNullString(Me.txtAbreviatura1.Text)
        oTABLA_TABLASBE.Tablc_vAbreviatura2 = Types.ConvertNullString(Me.txtAbreviatura2.Text)
        oTABLA_TABLASBE.Tablc_nValor1 = Types.ConvertNullDecimal(Me.nbValor1.Text)
        oTABLA_TABLASBE.Tablc_nValor2 = Types.ConvertNullDecimal(Me.nbValor2.Text)
        oTABLA_TABLASBE.Tablc_iOrden = Types.ConvertNullInt32(Me.nbOrden.Text)
        oTABLA_TABLASBE.Tablc_iEstado = 1
        oTABLA_TABLASBE.Tablc_iEditable = Convert.ToInt32(Me.ddlbEditable.SelectedValue)
        oTABLA_TABLASBE.Tablc_iIdUsuarioRegistra = Me.PAG_IdUsuario_InicioSesion()

        Dim retorno As Integer = 0
        retorno = oBeTablaTablas.Insertar(oTABLA_TABLASBE)
        If (retorno > 0) Then
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "JsTerminoTransaccion", HistorialWeb.MensajeAlerHistorialWebIrPaginaAnterior("Se registro correctamente..."), True)
        End If
    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        Me.lblTitulo.Text = "REGISTRAR NUEVO DETALLE DE TABLA DE APLICACION"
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
        Dim oTABLA_TABLASBE As New TABLA_TABLASBE

        Dim oBeTablaTablas As New BeTablaTablas

        oTABLA_TABLASBE.Tablc_iIdTablaCodigo = Me.Page.Request.Params(Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString())
        oTABLA_TABLASBE.Tablc_iCodigo = Me.Page.Request.Params(Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString())
        oTABLA_TABLASBE.Tablc_vDescripcion = Convert.ToString(Me.txtDescripcion.Text)
        oTABLA_TABLASBE.Tablc_vDescripcion_Detalle = Convert.ToString(Me.txtDescripcionDetallada.Text)
        oTABLA_TABLASBE.Tablc_vAbreviatura1 = Types.ConvertNullString(Me.txtAbreviatura1.Text)
        oTABLA_TABLASBE.Tablc_vAbreviatura2 = Types.ConvertNullString(Me.txtAbreviatura2.Text)

        oTABLA_TABLASBE.Tablc_nValor1 = Types.ConvertNullDecimal(Me.nbValor2.Text)

        oTABLA_TABLASBE.Tablc_nValor2 = Types.ConvertNullDecimal(Me.nbValor2.Text)
        oTABLA_TABLASBE.Tablc_iOrden = Types.ConvertNullInt32(Me.nbOrden.Text)
        oTABLA_TABLASBE.Tablc_iEstado = 1
        oTABLA_TABLASBE.Tablc_iEditable = Convert.ToInt32(Me.ddlbEditable.SelectedValue)
        oTABLA_TABLASBE.Tablc_iIdUsuarioModifica = Me.PAG_IdUsuario_InicioSesion()

        Dim retorno As Integer = 0
        retorno = oBeTablaTablas.Modificar(oTABLA_TABLASBE)

        If (retorno > 0) Then
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "JsTerminoTransaccion", HistorialWeb.MensajeAlerHistorialWebIrPaginaAnterior("Se actualizo correctamente el Registro..."), True)
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If Me.txtDescripcion.Text.Trim().Length = 0 Then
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
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlbEditable)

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

        Me.rfvValidaDescripcion.ErrorMessage = "Debe ingresar la Descripcion..."
        Me.rfvValidaDescripcion.ToolTip = "Debe ingresar la Descripcion..."

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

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
                        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                            Me.Agregar()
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

        Dim oBeTablaTablas As New BeTablaTablas
        Dim oTABLA_TABLASBE As New TABLA_TABLASBE

        Dim Tablc_iIdTablaCodigo As Integer = Me.Page.Request.Params(Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString())
        Dim Tablc_iCodigo As Integer = Me.Page.Request.Params(Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString())


        oTABLA_TABLASBE = CType(oBeTablaTablas.ListarTablaTablasDetalle(Tablc_iIdTablaCodigo, Tablc_iCodigo, ""), TABLA_TABLASBE)

        If Not (oTABLA_TABLASBE Is Nothing) Then
            Me.txtDescripcion.Text = oTABLA_TABLASBE.Tablc_vDescripcion.ToString()
            Me.txtDescripcionDetallada.Text = oTABLA_TABLASBE.Tablc_vDescripcion_Detalle.ToString()
            Me.txtAbreviatura1.Text = oTABLA_TABLASBE.Tablc_vAbreviatura1.ToString()
            Me.txtAbreviatura2.Text = oTABLA_TABLASBE.Tablc_vAbreviatura2.ToString()
            Me.nbValor1.Text = oTABLA_TABLASBE.Tablc_nValor1.ToString()
            Me.nbValor2.Text = oTABLA_TABLASBE.Tablc_nValor2.ToString()
            Me.nbOrden.Text = oTABLA_TABLASBE.Tablc_iOrden.ToString()
            Me.ddlbEditable.SelectedValue = oTABLA_TABLASBE.Tablc_iEditable.ToString()

        End If
    End Sub

    Private Sub ibtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnCancelar.Click
        HistorialWeb.HistorialWebIrPaginaAnterior(Me)
    End Sub
#End Region


End Class
