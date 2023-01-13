
Partial Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (HelperWeb.CuIdUsuarioInicioSession() > 0) Then
            Me.Response.Redirect("~/UI/Default.aspx")
        Else
            Me.Response.Redirect("frmLogin.aspx")
        End If
    End Sub

End Class