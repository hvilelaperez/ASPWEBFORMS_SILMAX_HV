Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_ucAreaGestionTipoExpedienteInstanciaActoProcesal
    Inherits System.Web.UI.UserControl

    Public Sub CargarControlUsuario(ByVal ateic_iIdAreaTipoExpediente_Intancia As Integer)
        Try
            Me.hIdAreaTipoExpediente_Intancia.Value = ateic_iIdAreaTipoExpediente_Intancia.ToString()
            Me.CargarFormulario(ateic_iIdAreaTipoExpediente_Intancia)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFormulario(ByVal ateic_iIdAreaGestion_TipoExpediente_Instancia As Integer)
        Try
            Me.hIdAreaTipoExpediente_Intancia.Value() = ateic_iIdAreaGestion_TipoExpediente_Instancia
            Me.LlenarJScript()
            Me.ListarDatos()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hiInstancia_ActoProcesal.ClientID)
        Me.BtnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)
    End Sub
    Private Sub ListarDatos()
        Me.ReiniciarCotroles()
        Dim dt As DataTable = Me.LlenarAreaGestionTipoExpedienteActoProcesal()
        Me.lblResultado.Visible = False

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            Me.gvAreaGestionTipoExpedienteInstanciaActoProcesal.DataSource = dw
            Me.gvAreaGestionTipoExpedienteInstanciaActoProcesal.DataBind()
        End If

    End Sub
    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub
    Private Function LlenarAreaGestionTipoExpedienteActoProcesal() As DataTable
        Dim ateic_iIdAreaGestion_TipoExpediente_Instancia As Nullable(Of Integer) = Convert.ToInt32(Me.hIdAreaTipoExpediente_Intancia.Value().ToString())
        Dim oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal
        Return oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.listar_ActosProcesales(ateic_iIdAreaGestion_TipoExpediente_Instancia)
    End Function
    Public Sub ReiniciarCotroles()
        Me.gvAreaGestionTipoExpedienteInstanciaActoProcesal.DataSource = Nothing
        Me.gvAreaGestionTipoExpedienteInstanciaActoProcesal.DataBind()
    End Sub

    Protected Sub gvAreaGestionTipoExpedienteInstanciaActoProcesal_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvAreaGestionTipoExpedienteInstanciaActoProcesal.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            Me.hiInstancia_ActoProcesal.Value() = Convert.ToString(dr("atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal"))
            Me.hIdAreaTipoExpediente_Intancia.Value() = Convert.ToString(dr("ateic_iIdAreaGestion_TipoExpediente_Instancia"))
            Me.HivCodigoActoProcesal.Value() = Convert.ToString(dr("tablc_iIdCodigoActoProcesal"))
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvAreaGestionTipoExpedienteInstanciaActoProcesal, e)
            Dim CodAreaGestionTipoExpedienteInstanciaProcesal As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString())))
            Dim CodAreaGEstionTipoExpedienteInstancia As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString())))
            Dim codActoProcesal As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdCodigoActoProcesal.ToString())))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hiInstancia_ActoProcesal.ClientID, CodAreaGestionTipoExpedienteInstanciaProcesal.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hIdAreaTipoExpediente_Intancia.ClientID, CodAreaGEstionTipoExpedienteInstancia.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.HivCodigoActoProcesal.ClientID, codActoProcesal)
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmActualizarAreaGestionTipoExpedienteActoProcesal.aspx", Me.btnActualizarGRilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString() + ConstantesWeb.SignoIGUAL + Me.hiInstancia_ActoProcesal.Value()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaTipoExpediente_Intancia.Value()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdCodigoActoProcesal.ToString() + ConstantesWeb.SignoIGUAL + Me.HivCodigoActoProcesal.Value()
            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

            RegistrarJScript()
        End If
    End Sub

    Protected Sub BtnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            If Len(Trim(Me.hiInstancia_ActoProcesal.Value)) > 0 Then
                Me.EliminarAreaGestionTipoExpedienteIntanciaActoProcesal()
            Else
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)

        End Try
    End Sub

    Private Sub EliminarAreaGestionTipoExpedienteIntanciaActoProcesal()
        Dim oAreaGestion_TipoExpediente_Instancia_ACtoProcesalBE As New AreaGestion_TipoExpediente_Instancia_ActoProcesalBE
        Dim oBeAreaGestion_TipoExpediente_Instancia_ACtoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal
        oAreaGestion_TipoExpediente_Instancia_ACtoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(Trim(Me.hiInstancia_ActoProcesal.Value()))
        oAreaGestion_TipoExpediente_Instancia_ACtoProcesalBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = Convert.ToInt32(Trim(Me.hIdAreaTipoExpediente_Intancia.Value()))
        oAreaGestion_TipoExpediente_Instancia_ACtoProcesalBE.Atapc_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession()

        Dim retorno As Integer = oBeAreaGestion_TipoExpediente_Instancia_ACtoProcesal.Eliminar(oAreaGestion_TipoExpediente_Instancia_ACtoProcesalBE)
        Select Case retorno
            Case Is < 0
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo Eliminar el Asunto por estar asociado a un Expediente")
            Case Is >= 1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Me.ListarDatos()
        End Select
        Me.ListarDatos()
    End Sub

    Protected Sub btnActualizarSeccion_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregar.Click

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub
End Class
