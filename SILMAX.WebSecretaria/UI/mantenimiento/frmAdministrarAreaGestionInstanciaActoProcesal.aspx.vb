Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmAdministrarAreaGestionInstanciaActoProcesal
    Inherits WebPaginaBase



#Region "Metodos Privados"


    Private Sub LlenarDatos()

        Me.UcAreaGestionTipoExpedienteInstanciaActoProcesal1.CargarControlUsuario(15)

    End Sub
#End Region

#Region "Load"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarDatos()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub
#End Region

End Class
