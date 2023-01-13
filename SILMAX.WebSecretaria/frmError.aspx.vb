
Partial Class frmError
    Inherits System.Web.UI.Page

    Private Const KEYQCNroError As String = "CNroError"
    'CNroError : KEY PARAMETRO DEVUELTO CUANDO SE
    'PRODUCE UNA VIOLACION AL QueryString de la Pagina.
    Private Const KMensaje As String = "Error de violacion del URL de la Web"

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not (Page.IsPostBack) Then
            'If Not (Me.Page.Request.Params(Utilitario.Constantes.KEYQMENSAJEPAGINAERRROR) Is Nothing) Then
            '    Me.lblErrorMensaje.Text = Me.Page.Request.Params(Utilitario.Constantes.KEYQMENSAJEPAGINAERRROR).ToString()
            'End If
            If Not (Me.Page.Request.Params(KEYQCNroError) Is Nothing) Then
                Me.lblErrorMensaje.Text = KMensaje
            End If
        End If
    End Sub



End Class
