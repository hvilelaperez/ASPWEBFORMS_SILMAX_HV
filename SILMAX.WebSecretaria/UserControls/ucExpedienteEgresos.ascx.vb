Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteEgresos
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ColumnaOrdenamiento As String = "eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso DESC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"

    Private dtFechaTipoCambio As Date

#End Region

#Region "Metodos Formulario"


    Protected Sub gvEgresos_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvEgresos.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
        End Try
    End Sub


    Protected Sub gvEgresos_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEgresos.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 8, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvEgresos, e)
            Dim IdEAGTEMETE As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hiIdEAGTEMETE.ClientID, IdEAGTEMETE.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteEgresos.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString() + ConstantesWeb.SignoIGUAL + IdEAGTEMETE.ToString()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoModalidadEgreso.Value

            strUrl += ConstantesWeb.SignoAMPERSON + "vModalidadEgreso".ToString() + ConstantesWeb.SignoIGUAL + Me.hTextoModalidadEgreso.Value
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 600, 350, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        End If
    End Sub

    Protected Sub gvEgresos_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvEgresos.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hiIdEAGTEMETE.Value <> ConstantesWeb.VACIO.ToString() Then
            Me.Eliminar()
            Me.ReiniciarControles()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
        End If
    End Sub

    Protected Sub ddlModalidad_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlModalidad.SelectedIndexChanged
        If Me.ddlModalidad.SelectedValue.Length() > 0 Then
            Dim piIdModalidadEgreso As Integer = Convert.ToInt32(Me.ddlModalidad.SelectedValue)
            Dim pvModalidadEgreso As String = Convert.ToString(Me.ddlModalidad.SelectedItem.Text)
            AsignarValorModalidadEgreso(piIdModalidadEgreso, pvModalidadEgreso)
        Else
            Me.hCodigoModalidadEgreso.Value = ConstantesWeb.VACIO
            Me.hTextoModalidadEgreso.Value = ConstantesWeb.VACIO
        End If
    End Sub

    Private Sub AsignarValorModalidadEgreso(ByVal piIdModalidadEgreso As Integer, ByVal pvModalidadEgreso As String)
        If pvModalidadEgreso.Replace(ConstantesWeb.ESPACIO, ConstantesWeb.SignoGUIONBAJO) = ConstantesWeb.ME_ActuacionesPrefacturadas Then
            Me.btnNuevo.Visible = False
        Else
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnNuevo, Me.hACNuevo)
        End If
        Me.hCodigoModalidadEgreso.Value = piIdModalidadEgreso
        Me.hTextoModalidadEgreso.Value = pvModalidadEgreso.Replace(ConstantesWeb.ESPACIO, ConstantesWeb.SignoGUIONBAJO)
        Me.LlenarJScript()
        Me.LlenarGrilla()
    End Sub

#End Region

#Region "Metodos Privados"
    
    Private Sub LlenarComboModalidadEgreso()
        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        Dim oEntAreaGetion_TipoExpediente_ModalidadEgresoBE As New AreaGetion_TipoExpediente_ModalidadEgresoBE
        dt = oBeAreaGestion_TipoExpediente_ModalidadEgreso.Listar(Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value))
        HelperWeb.LlenarCombo(ddlModalidad, Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        'HelperWeb.ComboAddItemSeleccionarVacio(Me.ddlModalidad)
        'HelperWeb.LlenaComboSeleccionItem(Me.ddlModalidad)
    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As New BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        If Me.ddlModalidad.SelectedIndex > 0 Then
            Dim iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Integer = Convert.ToInt32(Me.ddlModalidad.SelectedValue)
            Return oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(iIdExpediente, iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        Else
            Return Nothing
        End If
    End Function

    Private Sub LimpiarControlesCargar()
        Me.pnlGrilla.Visible = True
        Me.gvEgresos.DataSource = Nothing
        Me.gvEgresos.DataBind()
    End Sub

    Private Sub CargarSeccionFormularioDetalle()
        Me.LlenarCombos()
        Me.CargarModoPagina()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible
    End Sub

    Private Sub ReiniciarControles()
        Me.hiIdEAGTEMETE.Value = ConstantesWeb.VACIO.ToString
    End Sub

    Public Sub CargarFormulario(ByVal piIdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.lblnumeroexpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.hCodigo.Value = piIdExpediente.ToString()
            Me.hIdAreaGestionTipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString()
            Me.LlenarCombos()
            Me.CargarFormulario(piIdExpediente)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFormulario(ByVal piIdExpediente As Integer)
        Try
            Me.LimpiarControlesCargar()
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarDatos()
            If Me.ddlModalidad.SelectedValue.Length() > 0 Then
                Dim piidModalidadEgreso As Integer = Convert.ToInt32(Me.ddlModalidad.SelectedValue)
                Dim pvModalidadEgreso As String = Me.ddlModalidad.SelectedItem.Text
               
                Me.AsignarValorModalidadEgreso(piidModalidadEgreso, pvModalidadEgreso)
            End If
            'Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer

        Return 1
    End Function

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Agregar()
        
    End Sub

    Private Sub CargarModoConsulta()

    End Sub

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

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
            Dim piIdEAGTEMETE As Integer = Convert.ToInt32(Me.hiIdEAGTEMETE.Value)
            Dim piIdUsuarioElimina As Integer = 0
            Dim idExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
            Dim idAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)

            piIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession
            oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = New BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eliminar(piIdEAGTEMETE, piIdUsuarioElimina)

            If (lintResult = 1) Then
                Me.CargarFormulario(idExpediente)
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString()
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString())
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

    Private Sub Modificar()

    End Sub

#End Region

#Region "IPaginaMantenimiento"
    Private Function ValidarCampos() As Boolean

    End Function

    Private Sub HacerControlComandoNetAjax()

    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()

    End Sub

    Private Sub HistorialWebRestablecerPagina()

    End Sub
#End Region

#Region "IPaginaBase"

    Private Sub LlenarCombos()
        Me.LlenarComboModalidadEgreso()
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
        Dim dt As DataTable = Me.ListarTablasDatos()
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = Convert.ToString(Me.hGrillaColumnaOrdenamiento.Value)
            Me.gvEgresos.DataSource = dw
            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvEgresos.PageSize, IndicePagina)
            Me.gvEgresos.PageIndex = IndicePagina
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
        Else
            Me.gvEgresos.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.VisualizarControles(False)
            Me.btnEliminar.Visible = False
        End If
        Try
            Me.gvEgresos.DataBind()
        Catch ex As Exception
            Me.gvEgresos.PageIndex = 0
            Me.gvEgresos.DataSource = Nothing
            Me.gvEgresos.DataBind()
            Me.VisualizarControles(False)
            Throw ex
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Function ValidarFiltros() As Boolean

    End Function

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hiIdEAGTEMETE.ClientID)
        Me.btnEliminar.Attributes.Remove(ConstantesWeb.JsEventoOnClick)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteEgresos.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoModalidadEgreso.Value

        strUrl += ConstantesWeb.SignoAMPERSON + "vModalidadEgreso".ToString() + ConstantesWeb.SignoIGUAL + Me.hTextoModalidadEgreso.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 600, 350, 50, 200, False, False)

        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        Me.RegistrarJScript()
    End Sub


    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario(Convert.ToInt32(Me.hCodigo.Value))
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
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
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_EGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACNuevo, HelperWeb.AccionesOpcion.NUEVO_EGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_EGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EGRESO, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EGRESO, dt)

    End Sub

#End Region

End Class
