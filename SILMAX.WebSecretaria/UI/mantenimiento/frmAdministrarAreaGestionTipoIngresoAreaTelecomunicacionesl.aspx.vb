Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmAdministrarAreaGestionTipoIngresoAreaTelecomunicacionesl
    Inherits System.Web.UI.Page
#Region "Constantes - Variables"
    Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_TELECOMUNICACIONES
#End Region

#Region "Metodos Privados"

    Public Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub
    Private Sub LlenarDatos()
        'Me.UcAreaGestionTipoExpedientePretension1.CargarControlUsuario(ConstAreaGestion)
        Me.ucAreaGestionTipoIngreso1.CargarControlUsuario(ConstAreaGestion)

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


