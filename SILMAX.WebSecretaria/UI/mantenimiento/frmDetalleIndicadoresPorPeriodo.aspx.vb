
Partial Class UI_mantenimiento_frmDetalleIndicadoresPorPeriodo
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Label1.Text = Request.QueryString("agtec_iIdAreaGestion_TipoExpediente")
        Me.Label2.Text = Request.QueryString("peatc_iIdPeriodo_AreaGestion_TipoExpediente")
    End Sub
End Class
