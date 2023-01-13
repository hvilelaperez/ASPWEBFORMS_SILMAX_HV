Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteProvision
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
    Protected Sub gvProvision_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvProvision.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvProvision_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvProvision.RowDataBound
        If (e.Row.RowType = DataControlRowType.Header) Then
            HelperWeb.ValidarGridViewVisibilidadColum(sender, 10, Me.hACModificar)
        ElseIf ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvProvision, e)

            Dim idPretencion As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString()))


            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleProviciones.aspx", Me.btnActualizarSeccion, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestionTipoExpediente.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString() + ConstantesWeb.SignoIGUAL + idPretencion.ToString()
            strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 200, 50, 200, False, False)
            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hIdEAGTEP.ClientID, idPretencion.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

        End If
    End Sub

    Protected Function DescripcionMoneda(ByVal idCodigoMoneda As Integer) As String
        Dim sMoneda As String = ConstantesWeb.VACIO.ToString()
        Return ""
    End Function

    Protected Sub gvProvision_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvProvision.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()

    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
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
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision As New BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdExpediente_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value)

        Return oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Listar(iIdExpediente)

    End Function

    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible

    End Sub

    Private Sub ReiniciarControles()

    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarSeccion)
    End Sub

    Public Sub CargarFormulario(ByVal piIdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal strNumeroExpediente As String)
        Try
            Me.ConfigurarAccesoControles()
            Me.lblNumeroExpediente.Text = ConstantesWeb.NumeroExpediente + strNumeroExpediente
            Me.CargarFormulario(piIdExpediente, piIdAreaGestion_TipoExpediente)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFormulario(ByVal piIdExpediente As Integer, ByVal piIdAreaGestion_TipoExpediente As Integer)
        Try
            Me.hCodigo.Value = piIdExpediente.ToString()
            Me.hIdAreaGestionTipoExpediente.Value = piIdAreaGestion_TipoExpediente.ToString
            Me.ReiniciarControles()
            Me.LlenarJScript()
            Me.LlenarDatos()
            Me.LlenarGrillaPaginacion(Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub


#End Region

#Region "IPaginaMantenimiento"

    Private Sub CargarModoConsulta()

    End Sub

    Private Sub Eliminar()
        Try
            Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision As BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision
            Dim oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE As Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE

            Dim iIdEAGTEP As Integer = Convert.ToInt32(Me.hIdEAGTEP.Value)

            oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE = New Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE
            oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension = iIdEAGTEP
            oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE.Eappc_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession()

            oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision = New BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eliminar(oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE)

            If (lintResult > 0) Then
                Me.LlenarGrilla()
                ModoPaginaProceso = ConstantesWeb.VACIO.ToString()
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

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
            Me.gvProvision.DataSource = dw
            IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvProvision.PageSize, IndicePagina)
            Me.gvProvision.PageIndex = IndicePagina
            Me.lblResultado.Visible = False
            Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
            Me.VisualizarControles(True)
            HelperWeb.ValidarControlAcccionVisivbilidad(Me.BtnEliminar, Me.hACEliminar)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaProvision, ConstantesWeb.MensajeNombre.ToString())
            Me.BtnEliminar.Visible = False
            Me.gvProvision.DataSource = Nothing
            Me.lblResultado.Text = GRILLAVACIA
            Me.VisualizarControles(False)
        End If
        Try
            Me.gvProvision.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarJScript()

    End Sub

    Private Sub ConfigurarAccesoControles()
        HelperWeb.HacerControlesAccionNoVisibles(Me.hACModificar, Me.hACEliminar, Me.BtnEliminar)
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACModificar, HelperWeb.AccionesOpcion.MODIFICAR_PROVICIONAR, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.hACEliminar, HelperWeb.AccionesOpcion.ELIMINAR_PROVICION, dt)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.BtnEliminar, HelperWeb.AccionesOpcion.ELIMINAR_PROVICION, dt)

    End Sub

#End Region

    Protected Sub btnActualizarSeccion_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.CargarFormulario(Convert.ToInt32(Me.hCodigo.Value), Convert.ToInt32(Me.hIdAreaGestionTipoExpediente.Value))
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub
End Class


