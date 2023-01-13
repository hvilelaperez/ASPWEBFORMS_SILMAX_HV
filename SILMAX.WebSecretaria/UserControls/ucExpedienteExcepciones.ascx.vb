Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteExcepciones
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion DESC"

#End Region

#Region "Metodos Formulario"


    Protected Sub gvExcepcion_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvExcepcion.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvExcepcion_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvExcepcion.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 6, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExcepcion, e)
            Dim IdEAGTEE As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hIdEAGTEE.ClientID, IdEAGTEE.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)


            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteExcepcion.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion.ToString() + ConstantesWeb.SignoIGUAL + IdEAGTEE.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 300, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)


        End If
    End Sub


    Protected Sub gvExcepcion_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvExcepcion.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If Me.hIdEAGTEE.Value.Length > 0 Then
            Me.Eliminar()
            Me.ReiniciarControles()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub
#End Region

#Region "Metodos Publicos"
    Public Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.hCodigo.Value = IdExpediente.ToString()
            Me.hIdAreaGestionTipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString
            Me.CargarFormulario(IdExpediente)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Metodos Privados"
    Private Sub CargarFormulario(ByVal IdExpediente As Integer)
        Try
            Me.LimpiarControlesCarga()
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarDatos()
            Me.LlenarCombos()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarCombos()

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Excepcion As New BeExpediente_AreaGestion_TipoExpediente_Excepcion
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdExpediente_AreaGestion_TipoExpediente_Excepcion As Integer = Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)
        Return oBeExpediente_AreaGestion_TipoExpediente_Excepcion.Listar(iIdExpediente, iIdExpediente_AreaGestion_TipoExpediente_Excepcion)
    End Function

    Private Sub LimpiarControlesCarga()
        Me.pnlGrilla.Visible = True
        Me.gvExcepcion.DataSource = Nothing
        Me.gvExcepcion.DataBind()

    End Sub

    
    Private Sub CargarSeccionFormularioDetalle()
        Me.CargarModoPagina()
        Me.LlenarCombos()
    End Sub

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible

    End Sub

    Private Sub ReiniciarControles()
        Me.hIdEAGTEE.Value = ConstantesWeb.VACIO.ToString()
    End Sub

    Private Function LlenarDatoControlesDetalle() As Integer
        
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
            Dim oBeExpediente_AreaGestion_TipoExpediente_Excepcion As BeExpediente_AreaGestion_TipoExpediente_Excepcion
            Dim oEntExpediente_AreaGestion_TipoExpediente_Excepcion As Expediente_AreaGestion_TipoExpediente_ExcepcionBE

            Dim iIdEAGTEE As Integer = Convert.ToInt32(Me.hIdEAGTEE.Value)
            Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
           
            oEntExpediente_AreaGestion_TipoExpediente_Excepcion = New Expediente_AreaGestion_TipoExpediente_ExcepcionBE

            oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion = iIdEAGTEE
            oEntExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession

            oBeExpediente_AreaGestion_TipoExpediente_Excepcion = New BeExpediente_AreaGestion_TipoExpediente_Excepcion

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_Excepcion.Eliminar(oEntExpediente_AreaGestion_TipoExpediente_Excepcion)

            If (lintResult >= 0) Then
                Me.CargarFormulario(iIdExpediente)
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString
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
        
    End Function


#End Region

#Region "IPaginaBase"

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
        'Me.pnlDetalle.Visible = False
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
            Me.lblResultado.Visible = False
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.btnEliminar, Me.hACEliminar)
        Else
            Me.gvExcepcion.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.VisualizarControles(False)
            Me.btnEliminar.Visible = False
        End If
        Try
            Me.gvExcepcion.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hIdEAGTEE.ClientID)
        Me.btnEliminar.Attributes.Remove(ConstantesWeb.JsEventoOnClick)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteExcepcion.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 300, 50, 200, False, False)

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
        HelperWeb.HacerControlesAccionNoVisibles(Me.btnNuevo, Me.hACModificar, Me.hACEliminar, Me.btnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnNuevo, HelperWeb.AccionesOpcion.NUEVO_EXCEPCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_EXCEPCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EXCEPCION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_EXCEPCION, dt)

    End Sub

#End Region

End Class


