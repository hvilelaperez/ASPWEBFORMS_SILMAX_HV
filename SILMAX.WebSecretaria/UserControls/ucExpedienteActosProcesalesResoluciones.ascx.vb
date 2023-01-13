
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteActosProcesalesResoluciones
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ColumnaOrdenamiento As String = "atarc_dFechaResolucion DESC"

#End Region

#Region "Metodos Formulario"

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hCodigoActoProcesalResolucion.Value.Length > 0 Then
            Me.Eliminar()
            'Me.UpdatePanel1.Update()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gvActoProcesalResolucion_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvActoProcesalResolucion.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 6, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvActoProcesalResolucion, e)

            Dim iIdActoProcesalResolucion As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.ToString()))
            Dim iIdCodigoTipoResolucion As Integer = Convert.ToInt32(dr(Enumeradores.colAreagestion_Tipoexpediente_TipoResolucion.tablc_iIdCodigoTipoResolucion.ToString()))

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoActoProcesalResolucion.ClientID, iIdActoProcesalResolucion.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoTipoResolucion.ClientID, iIdCodigoTipoResolucion.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteActosProcesalesResoluciones.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.ToString() + ConstantesWeb.SignoIGUAL + iIdActoProcesalResolucion.ToString
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value 'iIdCodigoTipoResolucion.ToString
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreagestion_Tipoexpediente_TipoResolucion.tablc_iIdCodigoTipoResolucion.ToString() + ConstantesWeb.SignoIGUAL + iIdCodigoTipoResolucion.ToString
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        End If
    End Sub

    Protected Sub gvActoProcesalResolucion_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvActoProcesalResolucion.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub gvActoProcesalResolucion_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvActoProcesalResolucion.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarGrilla()
        Me.ReiniciarControles()
        Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub

#End Region

#Region "Metodos Publicos"

    Public Sub CargarFormulario(ByVal piIdExpediente As Integer, ByVal pidAreaGestion_TipoExpediente As Integer, _
    ByVal pIdActoProcesal As Integer, ByVal pIdInstanciaActual As Integer, ByVal pIdInstanciaNueva As Integer)
        Try
            Me.hCodigo.Value = Convert.ToString(pIdActoProcesal.ToString())
            Me.hCodigoExpediente.Value = Convert.ToString(piIdExpediente)
            Me.hCodigoAreaGestion_TipoExpediente.Value = Convert.ToString(pidAreaGestion_TipoExpediente.ToString())
            Me.hCodigoInstanciaActual.Value = Convert.ToString(pIdInstanciaActual)
            Me.hCodigoInstanciaNueva.Value = Convert.ToString(pIdInstanciaNueva)

            Me.CargarFormulario(Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value))
            Me.LlenarJScript()

            Me.btnNuevo.Visible = True
            Me.LlenarCombos()
            Me.LlenarDatos()
            Me.LimpiarControlesCargar()
            'Me.MostrarCamposUCControl(ConstantesWeb.ValorConstanteUno)
            Me.LlenarGrillaPaginacion(Me.hGrillaIndicePagina.Value)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Metodos Privados"

    Private Sub CargarFormulario(ByVal pidAreaGestion_TipoExpediente As Integer)
        Try
            Me.LlenarJScript()
            'Me.hCodigo.Value = Convert.ToString(pIdActoProcesal.ToString())
            Me.hCodigoAreaGestion_TipoExpediente.Value = Convert.ToString(pidAreaGestion_TipoExpediente.ToString())
            Me.btnNuevo.Visible = True
            Me.LlenarCombos()
            Me.LlenarDatos()
            'Me.MostrarCamposUCControl(ConstantesWeb.ValorConstanteUno)
            Me.LlenarGrillaPaginacion(Me.hGrillaIndicePagina.Value)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControles()
        'Me.LlenarCombos()
        Me.CargarModoPagina()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = blnEsVisible
        Me.lblTotalRegistros.Visible = Not blnEsVisible
    End Sub

    Private Sub ReiniciarControles()
        Me.VisualizarControles(False)
        Me.hCodigoActoProcesalResolucion.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoTipoResolucion.Value = ConstantesWeb.VACIO.ToString()
        'Me.MostrarCamposUCControl(Me.ddlTipoResolucion.SelectedValue)
        'Me.hCodigoActoProcesalResolucion.Value = ConstantesWeb.VACIO.ToString()
        'Me.btnGrabar.Enabled = False
    End Sub

    Private Sub LimpiarControlesCargar()
        Me.LimpiarControles()
        Me.gvActoProcesalResolucion.DataSource = Nothing
        Me.gvActoProcesalResolucion.DataBind()
    End Sub
    Private Sub LimpiarControles()

    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer

    End Function

#End Region

#Region "Metodos Mantenimiento"

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
            Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
            Dim iIdActoProcesal As Integer = Me.hCodigo.Value
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = Convert.ToInt32(Me.hCodigoActoProcesalResolucion.Value)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioElimina = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
            oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Eliminar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE)

            If (lintResult >= 0) Then
                Me.CargarFormulario(Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value))
                ModoPaginaProceso = ""
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

    Private Sub Modificar()

    End Sub

    Private Sub Agregar()

    End Sub

    Private Function ValidarCampos() As Boolean
        Return True
    End Function

    Private Sub CargarModoModificar()
        If (Me.LlenarDatoControlesDetalle() > 0) Then
        End If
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

    Private Sub CargarModoConsulta()

    End Sub

#End Region

#Region "IPaginaBase"
    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        Dim iIdActoProcesal As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdActoProcesal)
    End Function

    Private Sub LlenarCombos()
    End Sub

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
    End Sub

    Private Sub LlenarGrillaPaginacion(ByVal IndicePagina As Integer)

        Try
            Dim dt As DataTable = Me.ListarTablasDatos
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Dim dw As DataView = dt.DefaultView
                dw.Sort = Convert.ToString(Me.hGrillaColumnaOrdenamiento.Value)
                Me.gvActoProcesalResolucion.DataSource = dw
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvActoProcesalResolucion.PageSize, IndicePagina)
                Me.gvActoProcesalResolucion.PageIndex = IndicePagina
                Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                Me.VisualizarControles(False)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnNuevo, Me.hACNuevo)
                Me.gvActoProcesalResolucion.DataBind()
            Else
                Me.gvActoProcesalResolucion.DataSource = Nothing
                Me.lblResultado.Text = GRILLAVACIA
                Me.VisualizarControles(True)
                Me.btnEliminar.Visible = False
                Me.gvActoProcesalResolucion.DataBind()
            End If
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigoActoProcesalResolucion.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteActosProcesalesResoluciones.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoExpediente.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoInstanciaActual.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoInstanciaNueva.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreagestion_Tipoexpediente_TipoResolucion.tablc_iIdCodigoTipoResolucion.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoTipoResolucion.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)

        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.RegistrarJScript()
    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_ACTOPROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_ACTOPROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_ACTO_PROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_ACTO_PROCESAL, dt)

    End Sub


#End Region

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario(Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value))
            'Me.Visible = False
        Catch ex As Exception
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

End Class

