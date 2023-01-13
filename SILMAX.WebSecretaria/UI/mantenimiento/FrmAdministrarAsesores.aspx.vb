
Partial Class UI_mantenimiento_FrmAdministrarAsesores
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If Not Page.IsPostBack Then
        '    Me.UcRegiones1.CargarControl()
        'End If
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click

        'Dim ddlRegion As DropDownList = CType(Me.UcRegiones1.FindControl("ddlRegion"), DropDownList)
        'Dim ddlDepartamento As DropDownList = CType(Me.UcRegiones1.FindControl("ddlDepartamento"), DropDownList)
        'Dim ddlProvincia As DropDownList = CType(Me.UcRegiones1.FindControl("ddlProvincia"), DropDownList)
        'Dim ddlDistrito As DropDownList = CType(Me.UcRegiones1.FindControl("ddlDistrito"), DropDownList)

        'Dim items As String = ddlRegion.SelectedValue & " - " & ddlDepartamento.SelectedValue & " - "
        'items = items & ddlProvincia.SelectedValue & " - " & ddlDistrito.SelectedValue

        'Me.TextBox1.Text = items
        'Me.TextBox2.Text = Me.UcRegiones1.SelectItemRegion

    End Sub

End Class
