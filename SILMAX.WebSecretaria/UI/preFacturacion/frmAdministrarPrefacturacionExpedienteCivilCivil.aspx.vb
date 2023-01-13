Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmAdministrarPrefacturacionExpedienteCivilCivil
    Inherits WebPaginaBase    

#Region "Constantes - Variables"
    Private Const Const_CodigoTipoExpediente As Integer = Enumeradores.TipoExpediente.EXPEDIENTE_CIVIL

#End Region

#Region "Metodos Privados"

    Public Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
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

    Private Sub LlenarDatos()
        Me.UcPreFacturaHonoracionTarifadosTabla1.CargarControlUsuario()
    End Sub
End Class
