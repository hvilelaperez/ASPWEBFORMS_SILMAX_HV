Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucConsultaGeneralEmbargos
    Inherits System.Web.UI.UserControl

#Region "Constantes y Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Shared dtFormaFinalizacion As DataTable
#End Region

#Region "Métodos privados"

    Private Sub LlenarComboTipoEmbargo()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoEmbargo, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Embargo))
        HelperWeb.ComboAddItemTodos(Me.ddlTipoEmbargo)        
    End Sub

    Private Sub LLenarComboTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim IdAreaSeleccionada As Integer = 0
        If Me.ddlArea.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdAreaSeleccionada = Me.ddlArea.SelectedValue
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IdAreaSeleccionada, ConstantesWeb.VACIO)

        HelperWeb.LlenarCombo(Me.ddlTipoExpediente, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboAreaGestion()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion))
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
        Me.LLenarComboTipoExpediente()
    End Sub

    Private Sub CargarPrincipal()
        Me.LlenarComboAreaGestion()
        Me.LlenarComboTipoEmbargo()
        Me.UcRegiones1.CargarControl()
    End Sub

    Private Sub LlenarComboAsesores()
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsesor_AreaGestion_TipoExpediente.Listar(-1, Me.ddlTipoExpediente.SelectedValue, -1)

        HelperWeb.LlenarCombo(Me.ddlAsesor, Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString(), Enumeradores.colAsesor.asesc_vNombreAsesor.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub MostrarOcultarFilas_TipoEmbargo(ByVal TipoEmbargo As String)
        Select Case TipoEmbargo
            Case Enumeradores.TipoDeEmbargos.Bancos.ToString(), Enumeradores.TipoDeEmbargos.CentrosDeRecaudacion.ToString()
                Me.MostrarOcultarBancos()
            Case Enumeradores.TipoDeEmbargos.Clientes.ToString(), Enumeradores.TipoDeEmbargos.MontosDuplicados.ToString()
                Me.MostrarOcultarClientes()
        End Select
    End Sub

    Private Sub MostrarOcultarBancos()
        Me.trSituacion.Visible = False
        Me.trDocumentoRegistro.Visible = False
        Me.trMemoRegistro.Visible = False

        Me.trTipoNota.Visible = True
        Me.trBancoNumeroCuenta.Visible = True
    End Sub

    Private Sub MostrarOcultarClientes()
        Me.trTipoNota.Visible = False
        Me.trBancoNumeroCuenta.Visible = False

        Me.trSituacion.Visible = True
        Me.trDocumentoRegistro.Visible = True
        Me.trMemoRegistro.Visible = True
    End Sub

    Private Sub LLenarComboEstado()
        Dim oTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente, -1, "")
        HelperWeb.LlenarCombo(Me.ddlEstadoExpediente, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoExpediente)
    End Sub

    Private Sub LlenarComboEntidadAdministrativa()
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, Me.ddlTipoExpediente.SelectedValue, -1)

        HelperWeb.LlenarCombo(Me.ddlJuzgado, Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString(), Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlJuzgado)
    End Sub

#End Region

#Region "Métodos de Formulario"

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LLenarComboTipoExpediente()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboAsesores()
            Me.LLenarComboEstado()
            Me.LlenarComboEntidadAdministrativa()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoEmbargo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoEmbargo.SelectedIndexChanged
        Me.MostrarOcultarFilas_TipoEmbargo(Me.ddlTipoEmbargo.SelectedItem.Text)
    End Sub

#End Region

#Region "Métodos públicos"

    Public Sub CargarFormulario()
        Try
            'Me.LlenarMensajeValidadores()
            'Me.LlenarJScript()
            Me.CargarPrincipal()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region


    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click

    End Sub
End Class
