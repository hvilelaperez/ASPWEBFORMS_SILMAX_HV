Imports System

Partial Class UserControls_ucCalendarioTool
    Inherits System.Web.UI.UserControl

    Private _fechaSelect As Nullable(Of Date)
    Private _reqValidacion As Boolean = False
    Private _ErrorMessage As String
    Private _Editable As Boolean = False


    Public Property SelectedDate() As Nullable(Of Date)
        Get
            If (IsDateValida = True) Then
                Me._fechaSelect = Convert.ToDateTime(Me.txtFechaSeleccionada.Text)
            End If
            Return Me._fechaSelect
        End Get
        Set(ByVal value As Nullable(Of Date))
            Me._fechaSelect = value
            If (Me._fechaSelect.HasValue) Then
                Me.txtFechaSeleccionada.Text = Me._fechaSelect.Value.ToString("dd/MM/yyyy")
            End If
        End Set
    End Property

    'Public Property SelectedValue() As Nullable(Of Date)
    '    Get
    '        Return Me._fechaSelect
    '    End Get
    '    Set(ByVal value As Nullable(Of Date))
    '        Me._fechaSelect = value
    '    End Set
    'End Property

    Public Property SelectedValue() As Nullable(Of Date)
        Get
            If (IsDateValida = True) Then
                Me._fechaSelect = Convert.ToDateTime(Me.txtFechaSeleccionada.Text)
            End If
            Return Me._fechaSelect
        End Get
        Set(ByVal value As Nullable(Of Date))
            Me._fechaSelect = value
            If (Me._fechaSelect.HasValue) Then
                Me.txtFechaSeleccionada.Text = Me._fechaSelect.Value.ToString("dd/MM/yyyy")
            End If
        End Set
    End Property

    Public ReadOnly Property IsDateValida() As Boolean
        Get
            Dim val As Boolean = Microsoft.VisualBasic.IsDate(Me.txtFechaSeleccionada.Text)
            Return val
        End Get
    End Property

    Public Property RequiereValidacionSelected() As Boolean
        Get
            Return Me._reqValidacion
        End Get
        Set(ByVal value As Boolean)
            Me._reqValidacion = value
        End Set
    End Property

    Public Property RequiereValidacionErrorMessage() As String
        Get
            Return Me._ErrorMessage
        End Get
        Set(ByVal value As String)
            Me._ErrorMessage = value
        End Set
    End Property

    'Public Property CssClass() As String
    '    Get
    '        Return Me.txtFechaSeleccionada.CssClass
    '    End Get
    '    Set(ByVal value As String)
    '        Me.txtFechaSeleccionada.CssClass = value
    '    End Set
    'End Property

    'Protected Overrides Sub OnPreRender(ByVal e As EventArgs)
    '    Me.txtFechaSeleccionada.CssClass = Me.txtFechaSeleccionada.CssClass
    'End Sub

    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        Me.txtFechaSeleccionada.Text = ""
        If (_fechaSelect.HasValue) Then
            Me.txtFechaSeleccionada.Text = _fechaSelect.Value.ToString("dd/MM/yyyy")
        End If
        'Me.txtFechaSeleccionada.ReadOnly = Not Me._Editable

        If (Me._reqValidacion = True) Then
            Me.rfvFechaSeleccionada.Enabled = True
            Me.rfvFechaSeleccionada.Text = "*"
            Me.rfvFechaSeleccionada.ErrorMessage = _ErrorMessage
        Else
            Me.rfvFechaSeleccionada.Enabled = False
        End If
    End Sub
End Class
