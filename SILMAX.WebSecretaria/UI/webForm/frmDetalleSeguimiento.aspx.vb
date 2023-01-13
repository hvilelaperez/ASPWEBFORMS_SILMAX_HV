Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleSeguimiento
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
        Me.rfvValidaDescripcion.ErrorMessage = "Ingresar la Descripcion..."
        Me.rfvValidaDescripcion.ToolTip = Me.rfvValidaDescripcion.ErrorMessage

        Me.rfvFechaSeguimiento.ErrorMessage = "Ingresar la Fecha..."
        Me.rfvFechaSeguimiento.ToolTip = Me.rfvFechaSeguimiento.ErrorMessage

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar
        Dim oBeExpediente_Seguimiento As BeExpediente_Seguimiento
        Dim oEntExpediente_Seguimiento As Expediente_SeguimientoBE
        Dim IdExpediente As Integer = Me.IdExpediente()

        oEntExpediente_Seguimiento = New Expediente_SeguimientoBE
        oEntExpediente_Seguimiento.Exsec_vDescripcionSeguimiento = Me.txDescripcion.Text
        oEntExpediente_Seguimiento.Exsec_dFechaSeguimiento = Convert.ToDateTime(Me.calFechaSeguimiento.Text)
        oEntExpediente_Seguimiento.Tablc_iIdCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
        oEntExpediente_Seguimiento.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oEntExpediente_Seguimiento.Exsec_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
        oEntExpediente_Seguimiento.Expec_iIdExpediente = IdExpediente

        oBeExpediente_Seguimiento = New BeExpediente_Seguimiento

        Dim retorno As Integer = 0
        retorno = oBeExpediente_Seguimiento.Insertar(oEntExpediente_Seguimiento)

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
        Dim oBeExpediente_Seguimiento As BeExpediente_Seguimiento
        Dim oEntExpediente_Seguimiento As Expediente_SeguimientoBE
        Dim IdExpediente As Integer = Me.IdExpediente()

        oEntExpediente_Seguimiento = New Expediente_SeguimientoBE
        oEntExpediente_Seguimiento.Exsec_iIdExpediente_Seguimiento = Me.IdExpedienteSeguimiento
        oEntExpediente_Seguimiento.Exsec_vDescripcionSeguimiento = Me.txDescripcion.Text.Trim()
        oEntExpediente_Seguimiento.Exsec_dFechaSeguimiento = Convert.ToDateTime(Me.calFechaSeguimiento.Text)
        oEntExpediente_Seguimiento.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(ConstantesWeb.ValorConstanteUno)
        oEntExpediente_Seguimiento.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(ConstantesWeb.ValorConstanteUno)
        oEntExpediente_Seguimiento.Exsec_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oBeExpediente_Seguimiento = New BeExpediente_Seguimiento
        Dim retorno As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteCero)
        retorno = oBeExpediente_Seguimiento.Modificar(oEntExpediente_Seguimiento)
        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If Me.txDescripcion.Text.Trim().Length = 0 Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvValidaDescripcion.Text)
            Return False
        End If
        If (Me.calFechaSeguimiento.Text.ToString.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvFechaSeguimiento.ErrorMessage)
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Metodos Privados"
    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_Seguimiento As New BeExpediente_Seguimiento
        Dim IdExpedienteSeguimiento As Integer = Me.IdExpedienteSeguimiento
        Dim oExpediente_SeguimientoBE As Expediente_SeguimientoBE = oBeExpediente_Seguimiento.Detalle(IdExpedienteSeguimiento)

        If Not (oExpediente_SeguimientoBE Is Nothing) Then
            Me.txDescripcion.Text = oExpediente_SeguimientoBE.Exsec_vDescripcionSeguimiento
            Me.calFechaSeguimiento.Text = oExpediente_SeguimientoBE.Exsec_dFechaSeguimiento.ToString(ConstantesWeb.FormatoFecha1)
            Return 1
        End If

        Return 0

    End Function

    Private Function IdExpedienteSeguimiento() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Seguimiento.exsec_iIdExpediente_Seguimiento.ToString())
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function


#End Region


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
End Class
