
Partial Class frmPaginaAccesoNoValida
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Me.Page.IsPostBack) Then
            System.Web.HttpContext.Current.Session.RemoveAll()
            System.Web.Security.FormsAuthentication.SignOut()
        End If
    End Sub

    Protected Sub btnInciarSesion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInciarSesion.Click
        Me.Page.Response.Redirect("~/frmlogin.aspx")
    End Sub

End Class
