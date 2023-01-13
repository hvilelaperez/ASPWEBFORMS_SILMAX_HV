Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_mantenimiento_frmAdministrarAreaGestionViaProcedimental
    Inherits WebPaginaBase
#Region "Metodos Privados"


    Private Sub LlenarDatos()
        Me.ucAreaGestionTipoExpedienteViaProcedimental1.CargarControlUsuario()
    End Sub

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarDatos()
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
