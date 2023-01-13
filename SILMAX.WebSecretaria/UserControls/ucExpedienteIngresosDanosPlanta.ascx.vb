
Imports System
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteIngresosDanosPlanta
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso DESC"

#End Region

#Region "Metodos Eventos"

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hEAAGTETI.Value.Length > 0 Then
            Me.Eliminar()
            Me.ReiniciarControles()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gvIngreso_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvIngreso.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvIngreso_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvIngreso.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 8, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvIngreso, e)
            Dim piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hEAAGTETI.ClientID, piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteIngresos.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString() + ConstantesWeb.SignoIGUAL + piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        End If
    End Sub

    Protected Sub gvIngreso_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvIngreso.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()

    End Sub

#End Region

#Region "Metodos Publicos"

    Public Sub CargarFormulario(ByVal piIdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.hCodigo.Value = piIdExpediente.ToString()
            Me.hCodigoAreaGestion.Value = piIdAreaGestion_TipoExpediente.ToString()
            Me.CargarFormulario(piIdExpediente)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Metodos Privados"

    Private Sub CargarFormulario(ByVal piIdExpediente As Integer)
        Try
            Me.hCodigo.Value = piIdExpediente.ToString()
            Me.LimpiarControlesCargar()
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LimpiarControlesDetalle()

    End Sub

    Private Sub LimpiarControlesCargar()
        Me.pnlGrilla.Visible = True
        Me.gvIngreso.DataSource = Nothing
        Me.gvIngreso.DataBind()
        Me.LimpiarControlesDetalle()
        Me.UcExpedienteIngresosCobros1.Visible = False
    End Sub

    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControlesDetalle()
        Me.LlenarCombos()
        Me.CargarModoPagina()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible
    End Sub

    Private Sub ReiniciarControles()
        Me.hEAAGTETI.Value = ConstantesWeb.VACIO.ToString
        'Me.btnGrabar.Enabled = False
    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer
        Return 0
    End Function

#End Region

#Region "Metodos Mantenimiento"

    Private Sub Agregar()

    End Sub

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
            Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
            Dim piIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
            Dim pidAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion.Value)

            oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = Convert.ToInt32(Me.hEAAGTETI.Value)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession
            oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
            Dim intResult As Integer = 0
            intResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Eliminar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)
            If (intResult = 1) Then
                Me.CargarFormulario(piIdExpediente)
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString()
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Else
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanel1.Update()
        End Try
    End Sub

    Private Sub Modificar()

    End Sub

    Private Function ValidarCampos() As Boolean

    End Function

    Private Sub CargarModoModificar()
        If (Me.LlenarDatoControlesDetalle() > 0) Then
            Me.pnlGrilla.Visible = False

        End If
    End Sub

    Private Sub CargarModoNuevo()
        Me.pnlGrilla.Visible = False

    End Sub

    Private Sub CargarModoPagina()
        Dim strModoPagina As String = ModoPaginaProceso
        Select Case ModoPaginaProceso
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
        End Select
    End Sub

    Private Sub CargarModoConsulta()

    End Sub

#End Region

#Region "IPaginaBase"

    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdExpediente, ConstantesWeb.ValorConstanteMenosUno)

    End Function

    Private Sub LlenarCombos()

    End Sub

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = ConstantesWeb.VALORCERO.ToString Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = ConstantesWeb.VALORCERO.ToString Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
        Me.pnlGrilla.Visible = True
    End Sub

    Private Sub LlenarGrilla()
        Me.ReiniciarControles()
        Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))

    End Sub

    Private Sub LlenarGrillaPaginacion(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarTablasDatos
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Dim dw As DataView = dt.DefaultView
                dw.Sort = Convert.ToString(Me.hGrillaColumnaOrdenamiento.Value)
                Me.gvIngreso.DataSource = dw
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvIngreso.PageSize, IndicePagina)
                Me.gvIngreso.PageIndex = IndicePagina
                Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                Me.VisualizarControles(True)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnCobros, Me.hACEliminar)

                Me.gvIngreso.DataBind()
            Else
                Me.gvIngreso.DataSource = Nothing
                Me.lblResultado.Text = GRILLAVACIA
                Me.VisualizarControles(False)
                Me.btnEliminar.Visible = False
                Me.btnCobros.Visible = False
                Me.gvIngreso.DataBind()
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hEAAGTETI.ClientID)
        Me.btnEliminar.Attributes.Remove(ConstantesWeb.JsEventoOnClick)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteIngresos.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)

        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.RegistrarJScript()

    End Sub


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

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar, Me.hACCobros, Me.btnCobros)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_INGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_INGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_INGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_INGRESO, dt)

        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACCobros, HelperWeb.AccionesOpcion.ELIMINAR_INGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnCobros, HelperWeb.AccionesOpcion.ELIMINAR_INGRESO, dt)

    End Sub

#End Region

    Protected Sub btnCobros_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCobros.Click
        If Me.hEAAGTETI.Value.Length() > 0 Then
            Me.UcExpedienteIngresosCobros1.Visible = True
            Me.UcExpedienteIngresosCobros1.CargarFormulario(Convert.ToInt32(Me.hEAAGTETI.Value))
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub
End Class
