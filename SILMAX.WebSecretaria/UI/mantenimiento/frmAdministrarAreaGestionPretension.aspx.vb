Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmAdministrarAreaGestionPretension
    Inherits System.Web.UI.Page



#Region "Metodos Privados"

    Private Sub LlenarDatos()
        ' Me.UcAreaGestionTipoExpedientePretension1.CargarControlUsuario()
        'me.UcAreaGestionTipoExpedientePretension1.
        Me.UcAreaGestionTipoExpedientePretension1.CargarControlUsuario()
    End Sub
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                'Me.HistorialWebRestablecerPagina()
                Me.LlenarDatos()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

End Class
