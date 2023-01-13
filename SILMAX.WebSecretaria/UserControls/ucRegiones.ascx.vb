Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports System.ComponentModel

Partial Class UserControls_ucRegiones
    Inherits System.Web.UI.UserControl


#Region "Propiedades del control"

    Private _SelectValueRegion As String = ""
    Private _SelectValueDepartamento As String = ""
    Private _SelectValueProvincia As String = ""
    Private _SelectValueDistrito As String = ""

    Public ReadOnly Property SelectValueRegion() As String
        Get
            _SelectValueRegion = ""
            If ((Me.ddlRegion.Items.Count > 0) AndAlso (Me.ddlRegion.SelectedIndex > -1)) Then
                _SelectValueRegion = Me.ddlRegion.SelectedValue
            End If
            Return _SelectValueRegion
        End Get
    End Property

    Public ReadOnly Property SelectItemRegion() As ListItem
        Get
            Dim Item As ListItem = Nothing
            If ((Me.ddlRegion.Items.Count > 0) AndAlso (Me.ddlRegion.SelectedIndex > -1)) Then
                Item = Me.ddlRegion.SelectedItem
            End If
            Return Item
        End Get
    End Property

    Public ReadOnly Property SelectValueDepartamento() As String
        Get
            _SelectValueDepartamento = ""
            If ((Me.ddlDepartamento.Items.Count > 0) And (Me.ddlDepartamento.SelectedIndex > -1)) Then
                _SelectValueDepartamento = Me.ddlDepartamento.SelectedValue
            End If
            Return _SelectValueDepartamento
        End Get
    End Property

    Public ReadOnly Property SelectItemDepartamento() As ListItem
        Get
            Dim Item As ListItem = Nothing
            If ((Me.ddlDepartamento.Items.Count > 0) AndAlso (Me.ddlDepartamento.SelectedIndex > -1)) Then
                Item = Me.ddlDepartamento.SelectedItem
            End If
            Return Item
        End Get
    End Property


    Public ReadOnly Property SelectValueProvincia() As String
        Get
            _SelectValueProvincia = ""
            If ((Me.ddlProvincia.Items.Count > 0) And (Me.ddlProvincia.SelectedIndex > -1)) Then
                _SelectValueProvincia = Me.ddlProvincia.SelectedValue
            End If
            Return _SelectValueProvincia
        End Get
    End Property

    Public ReadOnly Property SelectItemProvincia() As ListItem
        Get
            Dim Item As ListItem = Nothing
            If ((Me.ddlProvincia.Items.Count > 0) AndAlso (Me.ddlProvincia.SelectedIndex > -1)) Then
                Item = Me.ddlProvincia.SelectedItem
            End If
            Return Item
        End Get
    End Property

    Public ReadOnly Property SelectValueDistrito() As String
        Get
            _SelectValueDistrito = ""
            If ((Me.ddlDistrito.Items.Count > 0) And (Me.ddlDistrito.SelectedIndex > -1)) Then
                _SelectValueDistrito = Me.ddlDistrito.SelectedValue
            End If
            Return _SelectValueDistrito
        End Get
    End Property

    Public ReadOnly Property SelectItemDistrito() As ListItem
        Get
            Dim Item As ListItem = Nothing
            If ((Me.ddlDistrito.Items.Count > 0) AndAlso (Me.ddlDistrito.SelectedIndex > -1)) Then
                Item = Me.ddlDistrito.SelectedItem
            End If
            Return Item
        End Get
    End Property

#End Region

#Region "Metodos Privados"

    Private Sub CargarComboRegiones()
        Me.ddlRegion.Items.Clear()
        Me.ddlDepartamento.Items.Clear()
        Me.ddlProvincia.Items.Clear()
        Me.ddlDistrito.Items.Clear()

        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarRegiones()
        HelperWeb.LlenarCombo(Me.ddlRegion, Enumeradores.colRegion.regic_vIdRegion.ToString(), Enumeradores.colRegion.regic_vNombre_Region.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlRegion)
    End Sub

    Private Sub CargarComboDepartamento(ByVal pdIdRegion As String)
        Me.ddlDepartamento.Items.Clear()
        Me.ddlProvincia.Items.Clear()
        Me.ddlDistrito.Items.Clear()

        If (Me.ddlRegion.SelectedIndex > -1) AndAlso (pdIdRegion <> ConstantesWeb.ValorConstanteMenosUno.ToString()) Then
            Dim oUbigeo As New BeUbigeo
            Dim dt As DataTable = oUbigeo.ListarDepartamentos(pdIdRegion)
            HelperWeb.LlenarCombo(Me.ddlDepartamento, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlDepartamento)

    End Sub

    Private Sub CargarComboProvincia(ByVal pdIdDepartamento As String)
        Me.ddlProvincia.Items.Clear()
        Me.ddlDistrito.Items.Clear()
        If (Me.ddlDepartamento.SelectedIndex > -1) AndAlso (pdIdDepartamento <> ConstantesWeb.ValorConstanteMenosUno.ToString()) Then
            Dim oUbigeo As New BeUbigeo
            Dim dt As DataTable = oUbigeo.ListarProvincias(pdIdDepartamento)
            HelperWeb.LlenarCombo(Me.ddlProvincia, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlProvincia)

    End Sub

    Private Sub CargarComboDistritos(ByVal pdIdDepartamento As String, ByVal pdIdProvincia As String)
        Me.ddlDistrito.Items.Clear()
        If (Me.ddlProvincia.SelectedIndex > -1) AndAlso (pdIdProvincia <> ConstantesWeb.ValorConstanteMenosUno.ToString()) Then
            Dim oUbigeo As New BeUbigeo
            Dim dt As DataTable = oUbigeo.ListarDistritos(pdIdDepartamento, pdIdProvincia)
            HelperWeb.LlenarCombo(Me.ddlDistrito, Enumeradores.colDistritos.vdisc_vIdDistrito.ToString(), Enumeradores.colDistritos.vdisc_vNombre.ToString(), dt)
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDistrito)

    End Sub

#End Region

#Region "Metodos Públicos"

    Public Sub CargarControl()
        Try
            Me.CargarComboRegiones()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

#End Region

#Region "Metodos del Control de Usuario"

    Protected Sub ddlRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRegion.SelectedIndexChanged
        Try
            Me.CargarComboDepartamento(Me.ddlRegion.SelectedValue)
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message.Substring(1, 512))
        End Try

    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Try
            Me.CargarComboProvincia(Me.ddlDepartamento.SelectedValue)
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message.Substring(1, 512))
        End Try

    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProvincia.SelectedIndexChanged
        Try
            Me.CargarComboDistritos(Me.ddlDepartamento.SelectedValue, Me.ddlProvincia.SelectedValue)
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message.Substring(1, 512))
        End Try

    End Sub

#End Region

End Class
