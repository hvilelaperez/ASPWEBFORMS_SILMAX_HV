Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_UcPeriodo
    Inherits System.Web.UI.UserControl



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            LlenarJScript()
            Me.ListarPeriodos()
        End If

    End Sub
    Private Sub ListarPeriodos()
        Dim dt As DataTable = Me.LlenarGrillaPeriodo()

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            Me.gridv.DataSource = dw
        End If
        Try
            Me.gridv.DataBind()
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub
    Private Function LlenarGrillaPeriodo() As DataTable
        Dim oBePeriodo As New BePeriodo
        Return oBePeriodo.Listar_Todos()
        
    End Function
    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hiPeriodo.Value().Length() > 0 Then
            Me.EliminarPeriodo()
            ListarPeriodos()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If



    End Sub
    Private Sub EliminarPeriodo()
        Try
            Dim oBePeriodo As BePeriodo
            Dim iIdPeriodo As Integer = Convert.ToInt32(Me.hiPeriodo.Value().ToString())
            Dim iIdUsuarioElimina As Integer = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)
            Dim oPeriodoBe As PeriodoBE

            oPeriodoBe = New PeriodoBE
            oPeriodoBe.Peric_iIdPeriodo = iIdPeriodo
            oPeriodoBe.Peric_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession
            oBePeriodo = New BePeriodo
            Dim lintResult As Integer = 0
            lintResult = oBePeriodo.Eliminar(oPeriodoBe)

            If (lintResult >= 0) Then
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    



    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            Dim iIdPeriodo As String = Nothing
            Dim iIdUsuarioEliminar As String = Nothing

            iIdPeriodo = dr("peric_iIdPeriodo").ToString
            ' iIdUsuarioEliminar = dr("peric_iIdUsuarioElimina").ToString
            Me.hiPeriodo.Value() = Convert.ToInt32(iIdPeriodo)
            Me.hiUsuarioElimina.Value() = HelperWeb.CuIdUsuarioInicioSession

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hiPeriodo.ClientID, iIdPeriodo.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
            'Dim imgBtn As ImageButton = CType(e.Row.FindControl("imbConsultar"), ImageButton)

            'Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmAdministrarAreaGestionEvaluador.aspx", Me.btnConsultar, ConstantesWeb.ModoPagina.Modificar)
            'strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            'strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoAreaGestion.ToString() + ConstantesWeb.SignoIGUAL + Me.hiArea.Value()
            'strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoTipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hiTipoExpediente.Value()
            'strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString() + ConstantesWeb.SignoIGUAL + Me.hiCodEmpresa.Value()

            'strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 490, 300, 50, 200, False, False)
            'imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        End If

    End Sub
    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hiPeriodo.ClientID)  '(Me.hCodigoExpedienteActoProcesal.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)
    End Sub



End Class
