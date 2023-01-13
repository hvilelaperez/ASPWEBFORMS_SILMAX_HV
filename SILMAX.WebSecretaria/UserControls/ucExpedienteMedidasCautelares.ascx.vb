Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteMedidasCautelares
    Inherits System.Web.UI.UserControl


#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Const ColumnaOrdenamiento As String = "eatmc_dFechaMedidaCautelar DESC"

    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Shared ModoPaginaProcesoFraccionamiento As String = ConstantesWeb.VACIO.ToString()

    Private Shared oBEPublic As New System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)

    Private Shared oListItemNumerico As ListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())

#End Region

#Region "Metodos Formulario"

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hCodigo.Value.Length > 0 Then
            Me.Eliminar()
            Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gvMedidasCautelares_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvMedidasCautelares.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub gvMedidasCautelares_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMedidasCautelares.RowDataBound       
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 6, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvMedidasCautelares, e)

            Dim IdMedidaCautelar As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IdMedidaCautelar.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteMedidasCautelares.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ToString() + ConstantesWeb.SignoIGUAL + IdMedidaCautelar.ToString
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString() + ConstantesWeb.SignoIGUAL + Me.HiIdAreaGestionTipoExpedienteMedidaCautelar.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdExpediente.Value
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 550, 450, 50, 200, False, False)

            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        End If
    End Sub

    Protected Sub gvMedidasCautelares_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvMedidasCautelares.RowCommand
        Try
            If Me.hCodigo.Value.ToString().Trim().Length > 0 Then

                Dim lstrCurrentCommand As String = e.CommandName()

                Select Case lstrCurrentCommand
                    Case ConstGrillaEventoModificar
                        ModoPaginaProceso = ConstantesWeb.ModoPagina.Modificar.ToString()                       
                    Case ConstGrillaEventoEliminar
                    Case ConstGrillaEventoMostrarDetalle
                End Select
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Protected Sub gvMedidasCautelares_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvMedidasCautelares.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoMedida_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoMedida.SelectedIndexChanged
        Dim piIdMedidaCautelar As Integer = Convert.ToInt32(Me.ddlTipoMedida.SelectedValue)
        Me.SeleccionarMedidaCautelar(piIdMedidaCautelar)
    End Sub

    Private Sub SeleccionarMedidaCautelar(ByVal piIdMedidaCautelar As Integer)
        Try
            Me.HiIdAreaGestionTipoExpedienteMedidaCautelar.Value = Me.ddlTipoMedida.SelectedValue
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            Me.LlenarJScript()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub
#End Region

#Region "Metodos Privados"
    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID) '(Me.hCodigoExpedienteActoProcesal.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteMedidasCautelares.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        'strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.ToString()
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString() + ConstantesWeb.SignoIGUAL + Me.HiIdAreaGestionTipoExpedienteMedidaCautelar.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdExpediente.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 550, 450, 50, 200, False, False)

        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.RegistrarJScript()

    End Sub
    Private Sub ReiniciarControles()
        Me.VisualizarControles(False)
        Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()

    End Sub

    Public Sub CargarFormulario(ByVal pIdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.hIdExpediente.Value = pIdExpediente.ToString()
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.hidAreaGestion_TipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString()
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
            If Me.ddlTipoMedida.SelectedValue.Length > 0 Then
                Me.HiIdAreaGestionTipoExpedienteMedidaCautelar.Value = Me.ddlTipoMedida.SelectedValue
                Me.LlenarJScript()
            End If
            Me.CargarFormulario()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub LlenarCombos(ByVal piIdAreaGestion_TipoExpediente_MedidaCautelar As Integer)
        Dim pIdExpediente As Integer = Me.hIdExpediente.Value
        Me.LlenarCombo_TipoMedidaCautelar_Expediente(pIdExpediente)
        HelperWeb.SeleccionarItemComboWeb(Me.ddlTipoMedida, piIdAreaGestion_TipoExpediente_MedidaCautelar.ToString())
        'ddlTipoMedida.SelectedValue = piIdAreaGestion_TipoExpediente_MedidaCautelar

    End Sub

    Private Sub CargarFormulario()
        Try
            Me.LlenarJScript()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim liIdAreaGestion_TipoExpediente_MedidaCautelar As Integer = Convert.ToInt32(Me.ddlTipoMedida.SelectedValue)
        If (liIdAreaGestion_TipoExpediente_MedidaCautelar <= 0) Then
            Me.btnNuevo.Enabled = False
            Me.btnEliminar.Enabled = False
        Else
            Me.btnNuevo.Enabled = True
            Me.btnEliminar.Enabled = True
        End If
        Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value)
        Return oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Listar(liIdAreaGestion_TipoExpediente_MedidaCautelar, iIdExpediente)
    End Function

    Private Sub LimpiarControlesCargar()        
        Me.pnlGrilla.Visible = True
        Me.gvMedidasCautelares.DataSource = Nothing
        Me.gvMedidasCautelares.DataBind()
    End Sub

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanel1.Update()
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
            Dim IdMedidaCautelar As Integer = Me.hCodigo.Value
            Dim IdExpediente As Integer = Me.hIdExpediente.Value
            Dim IdAreaGestion_TipoExpediente_MedidaCautelar As Integer = Me.ddlTipoMedida.SelectedValue

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Eliminar(IdMedidaCautelar, Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession()))
            If (lintResult >= 0) Then
                Me.CargarFormulario()
                ModoPaginaProceso = ConstantesWeb.VACIO
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Private Function ValidarCampos() As Boolean      

        Return True
    End Function

    Private Sub CargarModoModificar()
       
    End Sub

    Private Sub CargarModoNuevo()
        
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

#End Region

#Region "IPaginaBase"

    Private Sub LlenarDatos()

        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If

        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If

        Me.pnlGrilla.Visible = True

    End Sub

    Private Sub LlenarGrilla()
        Me.ReiniciarControles()
        Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))

    End Sub

    Private Sub LlenarGrillaPaginacion(ByVal IndicePagina As Integer)
        Dim dt As DataTable = Me.ListarTablasDatos

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = Me.hGrillaColumnaOrdenamiento.Value
            Me.gvMedidasCautelares.DataSource = dw
            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvMedidasCautelares.PageSize, IndicePagina)
            Me.gvMedidasCautelares.PageIndex = IndicePagina
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
            Me.btnActualizarGrilla.Visible = True

        Else
            Me.gvMedidasCautelares.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.lblTotalRegistros.Visible = False
            Me.VisualizarControles(False)
            Me.btnEliminar.Visible = False
            Me.btnActualizarGrilla.Visible = False
        End If
        Try
            Me.gvMedidasCautelares.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Private Sub LlenarCombos()
        Me.LlenarCombo_TipoMedidaCautelar_Expediente(Me.hIdExpediente.Value)
    End Sub

    Public Sub LlenarCombo_TipoMedidaCautelar_Expediente(ByVal pIdExpediente As Integer)
        Dim dt As New DataTable
        Dim oCBeAreaGestion_TipoExpediente_MedidaCautelar As New BeAreaGestion_TipoExpediente_MedidaCautelar
        Me.ddlTipoMedida.Items.Clear()
        If Not dt Is Nothing Then
            dt = oCBeAreaGestion_TipoExpediente_MedidaCautelar.Listar(Me.hidAreaGestion_TipoExpediente.Value, ConstantesWeb.ValorConstanteMenosUno.ToString())
            Me.ddlTipoMedida.DataSource = dt
            Me.ddlTipoMedida.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString()
            Me.ddlTipoMedida.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoMedida.DataBind()
        End If
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoMedida)
    End Sub


    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_MEDIDACAUTELAR, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_MEDIDA_CAUTELAR, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_MEDIDACAUTELAR, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_MEDIDACAUTELAR, dt)

    End Sub

#End Region
    

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
End Class


