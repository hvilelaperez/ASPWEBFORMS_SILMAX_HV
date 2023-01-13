Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedientePretension
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ColumnaOrdenamiento As String = "eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension DESC"
#End Region

#Region "Metodos Formulario"

   

    Protected Sub gvSeguimiento_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvExcepcion.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvSeguimiento_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvExcepcion.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 6, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExcepcion, e)

            Dim IdEAGTEP As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString()))
            Dim dtFechaRegistro As Date = Convert.ToDateTime(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_dFechaRegistra.ToString())).Date
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hIdEAGTEP.ClientID, IdEAGTEP.ToString())

            strJs += HelperWeb.AsignarDatoControlHtml(Me.hFechaRegistro.ClientID, dtFechaRegistro.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)


            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedientePretensiones.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString() + ConstantesWeb.SignoIGUAL + IdEAGTEP.ToString()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_dFechaRegistra.ToString() + ConstantesWeb.SignoIGUAL + dtFechaRegistro.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 200, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        End If
    End Sub

    Protected Sub gvSeguimiento_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvExcepcion.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()

    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hIdEAGTEP.Value.Length > 0 Then
            Me.Eliminar()
            Me.ReiniciarControles()

        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If

    End Sub


#End Region

#Region "Metodos Privados"


    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As New BeExpediente_AreaGestion_TipoExpediente_Pretension
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdExpediente_AreaGestion_TipoExpediente_Percepcion As Integer = Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)

        Return oBeExpediente_AreaGestion_TipoExpediente_Pretension.Listar(iIdExpediente, iIdExpediente_AreaGestion_TipoExpediente_Percepcion)

    End Function

    Private Sub LimpiarControlesDetalle()
       
    End Sub

    Private Sub LimpiarControlesCargar()
        'Me.pnlDetalle.Visible = False
        Me.pnlGrilla.Visible = True
        Me.gvExcepcion.DataSource = Nothing
        Me.gvExcepcion.DataBind()
        Me.LimpiarControlesDetalle()

    End Sub

    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControlesDetalle()
        Me.CargarModoPagina()
        'Me.LlenarCombos()

    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible

    End Sub

    Private Sub ReiniciarControles()
        Me.hIdEAGTEP.Value = ConstantesWeb.VACIO.ToString()
        'Me.btnGrabar.Enabled = False

    End Sub

    Public Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.hCodigo.Value = IdExpediente.ToString()
            Me.hIdAreaGestionTipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString

            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.CargarFormulario(IdExpediente, piIdAreaGestion_TipoExpediente)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer)
        Try
            Me.hCodigo.Value = IdExpediente.ToString()
            Me.hIdAreaGestionTipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString

            Me.LimpiarControlesDetalle()
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarDatos()
            'Me.LlenarCombos()
            Me.LimpiarControlesCargar()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Agregar()
       

    End Sub

    Private Sub CargarModoConsulta()

    End Sub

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

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As BeExpediente_AreaGestion_TipoExpediente_Pretension
            Dim oEntExpediente_AreaGestion_TipoExpediente_PretensionBE As Expediente_AreaGestion_TipoExpediente_PretensionBE

            Dim iIdEAGTEP As Integer = Convert.ToInt32(Me.hIdEAGTEP.Value)
            Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
            Dim iIdAreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)

            oEntExpediente_AreaGestion_TipoExpediente_PretensionBE = New Expediente_AreaGestion_TipoExpediente_PretensionBE

            oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension = iIdEAGTEP
            oEntExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession()
            oBeExpediente_AreaGestion_TipoExpediente_Pretension = New BeExpediente_AreaGestion_TipoExpediente_Pretension

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_Pretension.Eliminar(oEntExpediente_AreaGestion_TipoExpediente_PretensionBE)

            If (lintResult > 0) Then
                Me.CargarFormulario(iIdExpediente, iIdAreaGestion_TipoExpediente_Excepcion)
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString()
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Else
                NetAjax.JsMensajeAlert(Me.Page, "El registro no se puede Eliminar por tiene Proviciones asociadas")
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

#End Region

#Region "IPaginaBase"

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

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
            dw.Sort = Convert.ToString(Me.hGrillaColumnaOrdenamiento.Value)
            Me.gvExcepcion.DataSource = dw
            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvExcepcion.PageSize, IndicePagina)
            Me.gvExcepcion.PageIndex = IndicePagina
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
        Else
            Me.btnEliminar.Visible = False
            Me.gvExcepcion.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.VisualizarControles(False)
        End If
        Try
            Me.gvExcepcion.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hIdEAGTEP.ClientID) '(Me.hCodigoExpedienteActoProcesal.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedientePretensiones.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 200, 50, 200, False, False)
        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        Me.RegistrarJScript()
    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_PRETENCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_PRETENCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_PRETENCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_PRETENCION, dt)

    End Sub

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario(Convert.ToInt32(Me.hCodigo.Value), Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value))
        Catch ex As Exception
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

#End Region

End Class





