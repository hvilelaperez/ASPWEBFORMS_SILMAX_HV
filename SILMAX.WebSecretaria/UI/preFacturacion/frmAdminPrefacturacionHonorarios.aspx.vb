Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmAdminPrefacturacionHonorarios
    Inherits WebPaginaBase

#Region "Constantes - Variables"
#End Region

#Region "Metodos Privados"

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
            Me.ucPreFacturaHonorarioEspecialTabla1.CargarFormularioPagina()
        End If

    End Sub
End Class
