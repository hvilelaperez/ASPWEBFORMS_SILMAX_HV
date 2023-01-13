Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmAdministrarEmpleadosPorEmpresa
    Inherits System.Web.UI.Page
    Private CodEmpresa As Integer = 0

   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Me.hiCodigoEmpresa.Value() = Request.QueryString("peemc_iIdPersonaEmpresa")
            'ListarListEmpleado()
            LlenarComboEmpresa()
        End If

    End Sub
    Private Sub ListarListEmpleado()
        Dim dt As DataTable = LlenarListEmpleado()
        If Not (dt Is Nothing) Then
            'Dim dw As DataView = dt.DefaultView
            'Me.LbEmpleados.Items.Clear()
            'Me.LbEmpleados.DataSource = dt
            'Me.LbEmpleados.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresaEmpleado.ToString()
            'Me.LbEmpleados.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
            'Me.LbEmpleados.DataBind()
        End If
    End Sub
    Private Function LlenarListEmpleado() As DataTable
        Dim peemc_iIdPersonaEmpresa As Integer
        peemc_iIdPersonaEmpresa = Convert.ToInt32(Me.hiCodigoEmpresa.Value().ToString())
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Return oBePersonaEmpresa.ListarEmpleadoPorEmpresa(CodEmpresa)
    End Function

    Private Sub LlenarComboEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlbEmpresas.DataSource = dt

        Me.ddlbEmpresas.Items.Clear()

        Me.ddlbEmpresas.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlbEmpresas.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlbEmpresas.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlbEmpresas)
    End Sub




    Protected Sub ddlbEmpresas_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbEmpresas.SelectedIndexChanged

        CodEmpresa = Convert.ToInt32(Me.ddlbEmpresas.SelectedValue().ToString())
        ListarListEmpleado()
    End Sub


    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

    Protected Sub btnAceptar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
        'Dim indice As Integer
        'indice = Me.LbEmpleados.SelectedIndex()
        'Dim NombreTrabajador As String = Convert.ToString(Me.LbEmpleados.SelectedItem.Text(indice))
        'Dim CodTRabajadorEmpresa As Integer = Convert.ToString(Me.LbEmpleados.SelectedValue().ToString())
        'HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = NombreTrabajador & "/" & CodTRabajadorEmpresa
        'Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()

    End Sub

    'Protected Sub LbEmpleados_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles LbEmpleados.SelectedIndexChanged
    '    'Dim indice As Integer
    '    'indice = Me.LbEmpleados.SelectedIndex()
    '    'Dim oNombreTrabajador As String = Convert.ToString(Me.LbEmpleados.SelectedItem.Text(indice))
    'End Sub

    Protected Sub btnEnviar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEnviar.Click

    End Sub
End Class
