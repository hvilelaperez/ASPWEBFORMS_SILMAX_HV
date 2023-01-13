Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmActualizarAreaGestionTipoExpedienteActoProcesal
    Inherits WebPaginaBase
     

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.CapturarParametrosHidden()
        Me.LlenarCombos()
    End Sub
    Private Sub LlenarCombos()
        HelperWeb.LlenarComboTablaTablas(Me.ddlbActoProcesal, 8)
        HelperWeb.LlenarComboTablaTablas(Me.ddlbTipoActoProcesal, 13)
        Me.ddlbActoProcesal.SelectedValue() = Me.HiCodigoActoProcesal.Value()
        Me.ddlbTipoActoProcesal.SelectedValue() = Me.HiCodigoActoProcesal.Value()
    End Sub
    Private Sub CapturarParametrosHidden()
        Me.hiInstancia_ActoProcesal.Value() = Request.QueryString("atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal")
        Me.hiInstancia.Value() = Request.QueryString("ateic_iIdAreaGestion_TipoExpediente_Instancia")
        Me.HiCodigoActoProcesal.Value() = Request.QueryString("tablc_iIdCodigoActoProcesal")
    End Sub
  
End Class
