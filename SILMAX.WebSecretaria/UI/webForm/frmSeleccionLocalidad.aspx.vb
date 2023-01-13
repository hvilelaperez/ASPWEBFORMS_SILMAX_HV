
Partial Class UI_webForm_frmSeleccionLocalidad
    Inherits WebPaginaBasePopup

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.RegistrarJScript()
            If Not (Me.Page.IsPostBack) Then
                Me.LlenarJScript()
                Me.UcRegiones1.CargarControl()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message.Substring(1, 512))
        End Try
    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page, "")
    End Sub

    Private Sub LlenarJScript()
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
        HelperWeb.SessionEnviarItemSeleccionarLocalidad = Nothing
    End Sub

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

    Private Sub Aceptar()
        Dim strValue As String = ""
        Dim strText As String = ""
        Dim item As ListItem = Nothing
        Dim codRegion As String = Me.UcRegiones1.SelectValueRegion
        Dim codDepartamento As String = Me.UcRegiones1.SelectValueDepartamento
        Dim codProvincia As String = Me.UcRegiones1.SelectValueProvincia
        Dim codDistrito As String = Me.UcRegiones1.SelectValueDistrito

        If (codDistrito.Trim().Length > 0) AndAlso (codDistrito <> ConstantesWeb.ValorConstanteMenosUno) Then
            strValue = codRegion + codDistrito
            strText = Me.UcRegiones1.SelectItemRegion.Text + " - " + Me.UcRegiones1.SelectItemDepartamento.Text + " - " + Me.UcRegiones1.SelectItemProvincia.Text + " - " + Me.UcRegiones1.SelectItemDistrito.Text
            item = New ListItem(strText, strValue)
        ElseIf (codProvincia.Trim().Length > 0) AndAlso (codProvincia <> ConstantesWeb.ValorConstanteMenosUno) Then
            strValue = codRegion + codProvincia
            strText = Me.UcRegiones1.SelectItemRegion.Text + " - " + Me.UcRegiones1.SelectItemDepartamento.Text + " - " + Me.UcRegiones1.SelectItemProvincia.Text
            item = New ListItem(strText, strValue)
        ElseIf (codDepartamento.Trim().Length > 0) AndAlso (codDepartamento <> ConstantesWeb.ValorConstanteMenosUno) Then
            strValue = codRegion + codDepartamento
            strText = Me.UcRegiones1.SelectItemRegion.Text + " - " + Me.UcRegiones1.SelectItemDepartamento.Text
            item = New ListItem(strText, strValue)
        ElseIf (codRegion.Trim().Length > 0) AndAlso (codRegion <> ConstantesWeb.ValorConstanteMenosUno) Then
            strValue = codRegion
            strText = Me.UcRegiones1.SelectItemRegion.Text
            item = New ListItem(strText, strValue)
        End If

        HelperWeb.SessionEnviarItemSeleccionarLocalidad = item

        Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()

    End Sub

    Protected Sub btnAceptar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
        Me.Aceptar()
    End Sub
End Class
