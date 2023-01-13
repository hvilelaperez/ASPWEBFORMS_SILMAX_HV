Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_preFacturacion_frmAdminPreFacturacionAreaLaboralExpLaboralJudicial
    Inherits WebPaginaBase

#Region "Constantes - Variables"
    Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_LABORAL
    Private Const ConstAreaGestion_TipoExpediente As Integer = Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO 'AREA LABORAL - PRE FACTURACION - EXPEDIENTE LABORAL JUDICIAL
#End Region

#Region "Metodos Privados"

    Public Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)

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

    Private Sub LlenarDatos()
        'Me.UcPreFacturaHonoracionTarifadosTabla1.CargarControlUsuario(ConstAreaGestion, ConstAreaGestion_TipoExpediente)
    End Sub

End Class
