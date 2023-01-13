Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteSeguimiento
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO

    Private Const ColumnaOrdenamiento As String = "exsec_iIdExpediente_Seguimiento DESC"

#End Region

#Region "Metodos Formulario"

    Protected Sub btnNuevo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNuevo.Click
        Try
            ModoPaginaProceso = ConstantesWeb.ModoPagina.Nuevo.ToString()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvSeguimiento_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvSeguimiento.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub


    Protected Sub gvSeguimiento_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSeguimiento.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 4, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvSeguimiento, e)
            Dim IdExpediente_Seguimiento As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Seguimiento.exsec_iIdExpediente_Seguimiento.ToString()))

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleSeguimiento.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Seguimiento.exsec_iIdExpediente_Seguimiento.ToString() + ConstantesWeb.SignoIGUAL + IdExpediente_Seguimiento.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 220, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteSeguimiento.ClientID, IdExpediente_Seguimiento.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub


    Protected Sub gvSeguimiento_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvSeguimiento.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hCodigoExpedienteSeguimiento.Value.Length > ConstantesWeb.ValorConstanteCero Then
            Me.Eliminar()
            Me.ReiniciarControles()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub
#End Region

#Region "Metodos Privados"

    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_Seguimiento As New BeExpediente_Seguimiento
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Return oBeExpediente_Seguimiento.Listar(iIdExpediente)

    End Function


    Private Sub LimpiarControlesListado()
        Me.gvSeguimiento.DataSource = Nothing
        Me.gvSeguimiento.DataBind()
    End Sub

    Private Sub LimpiarControlesDetalle()
        Me.ReiniciarControles()
        
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible

    End Sub

    Private Sub ReiniciarControles()
        Me.hCodigoExpedienteSeguimiento.Value = ConstantesWeb.VACIO.ToString()
    End Sub

    Public Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.ConfigurarAccesoControles()
            Me.CargarFormulario(IdExpediente)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFormulario(ByVal IdExpediente As Integer)
        Try
            Me.LimpiarControlesListado()
            Me.LimpiarControlesDetalle()
            Me.hCodigo.Value = IdExpediente.ToString()
            Me.LlenarJScript()
            Me.LlenarDatos()
            Me.LlenarGrillaPaginacion(Me.hGrillaIndicePagina.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_SEGUIMIENTO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_SEGUIMIENTO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_SEGUIMEINTO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_SEGUIMEINTO, dt)

    End Sub

   
#End Region

#Region "IPaginaMantenimiento"

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub


    Private Sub CargarModoConsulta()

    End Sub


    Private Sub Eliminar()
        Try
            Dim oBeExpediente_Seguimiento As BeExpediente_Seguimiento
            Dim oEntExpediente_Seguimiento As Expediente_SeguimientoBE
            Dim IdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)

            oEntExpediente_Seguimiento = New Expediente_SeguimientoBE
            oEntExpediente_Seguimiento.Exsec_iIdExpediente_Seguimiento = Convert.ToInt32(Me.hCodigoExpedienteSeguimiento.Value)
            oEntExpediente_Seguimiento.Exsec_iIdUsuarioElimina = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
            oBeExpediente_Seguimiento = New BeExpediente_Seguimiento

            Dim intResult As Integer = 0
            intResult = oBeExpediente_Seguimiento.Eliminar(oEntExpediente_Seguimiento)

            If (intResult >= 0) Then
                Me.CargarFormulario(IdExpediente)
                ModoPaginaProceso = ConstantesWeb.VACIO
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

#End Region

#Region "IPaginaBase"

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = Convert.ToInt32(ConstantesWeb.ValorConstanteCero) Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = Convert.ToInt32(ConstantesWeb.ValorConstanteCero) Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
    End Sub

    Private Sub LlenarGrilla()
        Me.ReiniciarControles()
        Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub

    Private Sub LlenarGrillaPaginacion(ByVal IndicePagina As Integer)
        Dim dt As DataTable = Me.ListarTablasDatos

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = Convert.ToString(Me.hGrillaColumnaOrdenamiento.Value)
            Me.gvSeguimiento.DataSource = dw
            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvSeguimiento.PageSize, IndicePagina)
            Me.gvSeguimiento.PageIndex = IndicePagina
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
        Else
            Me.gvSeguimiento.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.VisualizarControles(False)
            Me.btnEliminar.Visible = False
        End If
        Try
            Me.gvSeguimiento.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleSeguimiento.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 220, 50, 200, False, False)
        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigoExpedienteSeguimiento.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)
    End Sub


#End Region

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario(Convert.ToInt32(Me.hCodigo.Value))
        Catch ex As Exception
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub


End Class


