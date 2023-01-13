Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmAdministrarPrefacturacion
    Inherits WebPaginaBase

#Region "Constantes - Variables"
    Private Const ConstAreaGestion_TipoExpediente As Integer = 1 'Enumeradores.AreaGestionTipoExpediente.AREA_CIVILEXPEDIENTE_CIVIL
    Private Const ConstAreaGestion As Integer = 1
#End Region






#Region "Metodos Privados"

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
            'Me.UcPreFacturaHonoracionTarifadosTabla1.CargarControlUsuario(1, 1)
        End If

    End Sub
End Class
