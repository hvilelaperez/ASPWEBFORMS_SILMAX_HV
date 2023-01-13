Imports SILMAX.Common

Partial Class frmEncriptar
    Inherits System.Web.UI.Page

    Protected Sub btnEncriptar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEncriptar.Click
        Try
            If (Me.IsValid) AndAlso (Me.ValidarCampos()) Then
                Me.Encriptar()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
        End Try

    End Sub

    Private Sub Encriptar()
        Dim sTexto As String = Encript.EncriptarCadena(Me.txtTexto.Text)
        Me.txtResultado.Text = sTexto
    End Sub

    Private Sub LlenarJScriptSeccionDetalle()
        Me.rfvTexto.ErrorMessage = "Falta especificar texto de encriptación"
        Me.rfvTexto.ToolTip = Me.rfvTexto.ErrorMessage
    End Sub

    Private Sub LimpiarControles()
        Me.txtTexto.Text = ""
        Me.txtResultado.Text = ""
    End Sub

    Private Function ValidarCampos() As Boolean
        If (Me.txtTexto.Text.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvTexto.ErrorMessage)
            Return False
        End If
        Return True
    End Function

    Protected Sub btnCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        Me.LimpiarControles()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Not Me.IsPostBack) Then
                Me.LlenarJScriptSeccionDetalle()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
        End Try
    End Sub

End Class
