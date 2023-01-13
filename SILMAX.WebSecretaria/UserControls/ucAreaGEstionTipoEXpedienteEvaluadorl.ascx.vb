Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_ucAreaGEstionTipoEXpedienteEvaluadorl
    Inherits System.Web.UI.UserControl

#Region "Metodos Publicos"
    Public Sub CargarControlUsuario()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
    End Sub
#End Region
#Region "Metodos Privados"
    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(ddlAreaGestion_Areas, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlAreaGestion_Areas)
    End Sub
    Private Sub LlenarComboTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Convert.ToInt32(Me.ddlAreaGestion_Areas.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlAreaGestion_Areas.SelectedValue)), Nothing)

        Me.ddlAreaGestion_Expediente.Items.Clear()
        Me.ddlAreaGestion_Expediente.DataSource = dt
        Me.ddlAreaGestion_Expediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlAreaGestion_Expediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAreaGestion_Expediente.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAreaGestion_Expediente)
    End Sub
#End Region
#Region "Eventos Controles"
    Protected Sub ddlAreaGestion_Areas_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            hiTipoExpediente.Value = Convert.ToInt32(Me.ddlAreaGestion_Areas.SelectedValue)
            Me.LlenarComboTipoExpediente()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try

    End Sub

    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        'Me.hiArea.Value() = Me.ddlAreaGestion_Areas.SelectedValue()
        'Me.hiTipoExpediente.Value() = Me.ddlAreaGestion_Expediente.SelectedValue()

        ListarGrilla()
    End Sub
    Private Sub ListarGrilla()
        Dim dt As DataTable = llenarGRilla()
        If Not (dt Is Nothing) Then
            Dim dw As DataView = dt.DefaultView
            Me.gridv.DataSource = dw
            gridv.DataBind()
        End If

    End Sub
    Public Function llenarGRilla() As DataTable
        Dim tablc_iIdCodigoAreaGestion As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoTipoExpediente As Nullable(Of Integer) = Nothing

        If Me.ddlAreaGestion_Areas.SelectedValue <> "-1" Then
            tablc_iIdCodigoAreaGestion = Convert.ToInt32(Me.ddlAreaGestion_Areas.SelectedValue().Trim().ToString())
        End If
        If Me.ddlAreaGestion_Expediente.SelectedValue <> "-1" Then
            tablc_iIdCodigoTipoExpediente = Convert.ToInt32(Me.ddlAreaGestion_Expediente.SelectedValue().Trim().ToString())
        End If
        Dim oBeAreaGestion_TipoExpediente_Evaluador As New BeAreaGestion_TipoExpediente_Evaluador
        Return oBeAreaGestion_TipoExpediente_Evaluador.Listar(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente)

    End Function
#End Region

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            Dim iIdArea As String = Nothing
            Dim iIdTipoExpediente As String = Nothing
            Dim iIdCodigoEmpresa As String = Nothing
            iIdArea = dr("AreaGestion").ToString
            iIdTipoExpediente = dr("TipoExpediente").ToString
            iIdCodigoEmpresa = dr("peemc_iIdPersonaEmpresa").ToString
            Me.hiArea.Value() = iIdArea
            Me.hiTipoExpediente.Value() = iIdTipoExpediente
            Me.hiCodEmpresa.Value() = iIdCodigoEmpresa

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imbConsultar"), ImageButton)

            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmAdministrarAreaGestionEvaluador.aspx", Me.btnConsultar, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoAreaGestion.ToString() + ConstantesWeb.SignoIGUAL + Me.hiArea.Value()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoTipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hiTipoExpediente.Value()
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString() + ConstantesWeb.SignoIGUAL + Me.hiCodEmpresa.Value()

            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 490, 300, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
        End If
    End Sub
End Class
