
Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteActosProcesales
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()

    Private Const ColumnaOrdenamiento As String = "eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal DESC"

#End Region

#Region "Metodos Eventos"


    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hCodigoExpedienteActoProcesal.Value.Length > 0 And Me.hCodigoActoProcesal.Value.Length > 0 Then
            Me.Eliminar()
            Me.ReiniciarControles()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gvActoProcesal_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvActoProcesal.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvActoProcesal_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvActoProcesal.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 10, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvActoProcesal, e)
            Dim IdAreaGestion_TipoExpediente_ActoProcesal As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString()))
            Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString()))
            Dim iIdInstanciaActual As Integer = Convert.ToInt32(dr("InstanciaActual".ToString()))
            Dim iIdInstanciaNueva As Integer = Convert.ToInt32(dr("InstanciaNueva".ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoActoProcesal.ClientID, IdAreaGestion_TipoExpediente_ActoProcesal.ToString())

            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteActoProcesal.ClientID, iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoInstanciaActual.ClientID, iIdInstanciaActual.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoInstanciaNueva.ClientID, iIdInstanciaNueva.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteActoProcesal.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString() + ConstantesWeb.SignoIGUAL + iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        End If
    End Sub

    Protected Sub gvActoProcesal_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvActoProcesal.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

#End Region

#Region "Metodos Publicos"

    Public Sub CargarFormulario(ByVal iIdExpediente As Integer, ByVal iIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.hCodigo.Value = Convert.ToString(iIdExpediente.ToString())
            Me.hCodigoAreaGestion_TipoExpediente.Value = Convert.ToString(iIdAreaGestion_TipoExpediente.ToString())
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.CargarFormulario(iIdExpediente)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Metodos Privados"

    Private Sub CargarFormulario(ByVal iIdExpediente As Integer)
        Try
            Me.hCodigo.Value = iIdExpediente.ToString()
            Me.LimpiarControlesCargar()
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
            Me.LlenarGrillaPaginacion(Me.hGrillaIndicePagina.Value)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub


    Private Sub LimpiarControles()
      
    End Sub

    Private Sub LimpiarControlesCargar()
        'Me.pnlGrilla.Visible = True
        Me.ReiniciarControles()
        Me.LimpiarControles()
        Me.gvActoProcesal.DataSource = Nothing
        Me.gvActoProcesal.DataBind()
        Me.UcExpedienteActosProcesalesResoluciones1.Visible = False
    End Sub

    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControles()
        Me.LlenarCombos()
        Me.CargarModoPagina()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible
    End Sub

    Private Sub ReiniciarControles()
        'Me.VisualizarControles(False)
        Me.hCodigoExpedienteActoProcesal.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoActoProcesal.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoInstanciaNueva.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoInstanciaActual.Value = ConstantesWeb.VACIO.ToString()
        'Me.btnGrabar.Enabled = False
    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer
        

    End Function
   
#End Region

#Region "Metodos Mantenimiento"

    Private Sub Agregar()
    End Sub

    Private Sub Eliminar()

        Try
            Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
            Dim oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE

            oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
            oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
            oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Convert.ToInt32(Me.hCodigoExpedienteActoProcesal.Value)
            oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioElimina = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
            Dim intResult As Integer = 0
            intResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE)
            If (intResult = 1) Then
                Me.CargarFormulario(Convert.ToInt32(Me.hCodigo.Value))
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

    Private Function ValidarCampos() As Boolean
       
        Return True
    End Function

    Private Sub CargarModoModificar()
        If (Me.LlenarDatoControlesDetalle() > 0) Then
            'Me.pnlGrilla.Visible = False
        End If
    End Sub

    Private Sub CargarModoNuevo()
        'Me.pnlGrilla.Visible = False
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
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, iIdExpediente)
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
                Me.gvActoProcesal.DataSource = dw
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvActoProcesal.PageSize, IndicePagina)
                Me.gvActoProcesal.PageIndex = IndicePagina
                Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                Me.VisualizarControles(True)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
                HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnResolucion, Me.hACResolucion)
                Me.gvActoProcesal.DataBind()
            Else
                Me.gvActoProcesal.DataSource = Nothing
                Me.lblResultado.Text = GRILLAVACIA
                Me.VisualizarControles(False)
                Me.btnEliminar.Visible = False
                Me.btnResolucion.Visible = False
                Me.gvActoProcesal.DataBind()
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigoExpedienteActoProcesal.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteActoProcesal.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)

        Me.btnNuevo.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.RegistrarJScript()

    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.btnResolucion, Me.hACResolucion, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_ACTOPROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnResolucion, HelperWeb.AccionesOpcion.RESOLUCION_ACTOS_PROCESALES, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACResolucion, HelperWeb.AccionesOpcion.RESOLUCION_ACTOS_PROCESALES, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_ACTOPROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_ACTO_PROCESAL, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_ACTO_PROCESAL, dt)

    End Sub

#End Region

    Protected Sub btnResolucion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnResolucion.Click
        If Me.hCodigoExpedienteActoProcesal.Value.Length > 0 And Me.hCodigoActoProcesal.Value.Length > 0 Then
            Me.UcExpedienteActosProcesalesResoluciones1.Visible = True
            Me.UcExpedienteActosProcesalesResoluciones1.CargarFormulario(Me.hCodigo.Value, Me.hCodigoAreaGestion_TipoExpediente.Value, Me.hCodigoExpedienteActoProcesal.Value, Me.hCodigoInstanciaActual.Value, Me.hCodigoInstanciaNueva.Value)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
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





End Class

