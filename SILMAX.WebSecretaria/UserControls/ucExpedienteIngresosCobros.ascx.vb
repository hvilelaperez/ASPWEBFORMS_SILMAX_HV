Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteIngresosCobros
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ColumnaOrdenamiento As String = "ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros DESC"

#End Region

#Region "Metodos Formulario"

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hCodigo.Value.Length > 0 Then
            Me.Eliminar()
            Me.UpdatePanel1.Update()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 8, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)

            Dim ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString()))
            Dim dtFechaRegistro As Date = Convert.ToDateTime(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaRegistra.ToString())).Date

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hFechaRegistro.ClientID, dtFechaRegistro.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteIngresosCobros.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString() + ConstantesWeb.SignoIGUAL + ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString() + ConstantesWeb.SignoIGUAL + Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaRegistra.ToString() + ConstantesWeb.SignoIGUAL + dtFechaRegistro.ToString
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 270, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        End If
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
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

    Public Sub CargarFormulario(ByVal Codigo_Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As Integer)
        Try
            Me.ConfigurarAccesoControles()
            hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value = Convert.ToInt32(Codigo_Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarDatos()
            Me.LlenarCombos()
            Me.LimpiarControlesCargar()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


#End Region

#Region "Metodos Privados"

    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControles()
        Me.LlenarCombos()
        Me.CargarModoPagina()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = blnEsVisible
        Me.lblTotalRegistros.Visible = Not blnEsVisible
    End Sub

    Private Sub ReiniciarControles()
        'Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()
        Me.VisualizarControles(False)
    End Sub

    Private Sub LimpiarControlesCargar()
        Me.LimpiarControles()
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()
    End Sub

    Private Sub LimpiarControles()
        'Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()
    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer

    End Function

#End Region

#Region "Metodos Mantenimiento"


    Private Sub Eliminar()
        Try
            Dim oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE
            'LINEAS COMENTADO POR FALLA DE LA CLASE
            'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
            Dim oBeAsunto_AreaGestion_TipoExpediente As BeAsunto_AreaGestion_TipoExpediente

            Dim ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As Integer = Convert.ToInt32(Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value)

            'oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
            oBeAsunto_AreaGestion_TipoExpediente = New BeAsunto_AreaGestion_TipoExpediente

            oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE

            oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Convert.ToInt32(hCodigo.Value)
            oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdUsuarioElimina = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

            Dim lintResult As Integer = 0
            'intResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
            lintResult = oBeAsunto_AreaGestion_TipoExpediente.Eliminar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)

            If (lintResult >= 0) Then
                Me.CargarFormulario(Convert.ToInt32(Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value))
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString()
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

    End Function

    Private Sub CargarModoModificar()
      
    End Sub

    Private Sub CargarModoNuevo()

    End Sub

    Private Sub CargarModoPagina()

    End Sub

    Private Sub CargarModoConsulta()

    End Sub

#End Region

#Region "IPaginaBase"

    Private Function ListarTablasDatos() As DataTable
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Return oBeAsunto_AreaGestion_TipoExpediente.Listar1(Convert.ToInt32(Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value))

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
                Me.gridv.DataSource = dw
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gridv.PageSize, IndicePagina)
                Me.gridv.PageIndex = IndicePagina
                Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                Me.VisualizarControles(False)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnNuevo, Me.hACNuevo)
                Me.gridv.DataBind()
            Else
                Me.gridv.DataSource = Nothing
                Me.lblResultado.Text = GRILLAVACIA
                Me.VisualizarControles(True)
                Me.btnEliminar.Visible = False
                Me.gridv.DataBind()
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.Value) '(Me.hIdEAGTEP.ClientID) '(Me.hCodigoExpedienteActoProcesal.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteIngresosCobros.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString() + ConstantesWeb.SignoIGUAL + Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaRegistra.ToString() + ConstantesWeb.SignoIGUAL + Me.hFechaRegistro.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 270, 50, 200, False, False)
        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        Me.RegistrarJScript()
    End Sub

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario(Me.hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Value)
        Catch ex As Exception
        Finally
            Me.UpdatePanel1.Update()
        End Try

    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

    Private Sub ConfigurarAccesoControles()
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_INGRESOS_COBROS, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACNuevo, HelperWeb.AccionesOpcion.NUEVO_INGRESOS_COBROS, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_INGRESOS_COBROS, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_INGRESOS_COBROS, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_INGRESOS_COBROS, dt)

    End Sub

#End Region

End Class

