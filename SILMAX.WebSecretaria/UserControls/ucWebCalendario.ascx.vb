Imports System.ComponentModel

Partial Class UserControls_ucWebCalendario
    Inherits System.Web.UI.UserControl

    Private _fechaSelect As Nullable(Of Date)
    Private _reqValidacion As Boolean
    Private _ErrorMessage As String
    Private _oEditable As Boolean
    Private _fechaServerPagina As Boolean
    Private _rutaJS As String = "../../Script/popCalendar.js"

    Public WriteOnly Property SelectedDate() As Nullable(Of Date)
        'Get
        '    If (IsDateValida = True) Then
        '        Me._fechaSelect = Convert.ToDateTime(Me.txtFechaSeleccionada.Text)
        '    End If
        '    Return Me._fechaSelect
        'End Get
        Set(ByVal value As Nullable(Of Date))
            Me._fechaSelect = value
            If (Me._fechaSelect.HasValue) Then
                Me.txtFechaSeleccionada.Text = Me._fechaSelect.Value.ToString("dd/MM/yyyy")
            End If
        End Set
    End Property

    Public ReadOnly Property SelectedValue() As Nullable(Of Date)
        Get
            If (IsDateValida = True) Then
                Me._fechaSelect = Convert.ToDateTime(Me.txtFechaSeleccionada.Text)
            End If
            Return Me._fechaSelect
        End Get
        'Set(ByVal value As Nullable(Of Date))
        '    Me._fechaSelect = value
        '    If (Me._fechaSelect.HasValue) Then
        '        Me.txtFechaSeleccionada.Text = Me._fechaSelect.Value.ToString("dd/MM/yyyy")
        '    End If
        'End Set
    End Property

    ''public override System.Web.UI.WebControls.Unit Width

    Public Overridable Property Width() As System.Web.UI.WebControls.Unit
        Get
            EnsureChildControls()
            Return Me.txtFechaSeleccionada.Width
        End Get
        Set(ByVal value As System.Web.UI.WebControls.Unit)
            EnsureChildControls()
            Me.txtFechaSeleccionada.Width = value
        End Set
    End Property

    Public Overridable Property CssClass() As String
        Get
            EnsureChildControls()
            Return Me.txtFechaSeleccionada.CssClass
        End Get
        Set(ByVal value As String)
            EnsureChildControls()
            Me.txtFechaSeleccionada.CssClass = value
        End Set
    End Property

    Public ReadOnly Property IsDateValida() As Boolean
        Get
            Dim val As Boolean = Microsoft.VisualBasic.IsDate(Me.txtFechaSeleccionada.Text)
            Return val
        End Get
    End Property

    <DefaultValue(False)> _
    Public Overridable Property RequiereValidacionSelected() As Boolean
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


    Public Overridable Property FechaServerPagina() As Boolean
        Get
            Return Me._fechaServerPagina
        End Get
        Set(ByVal value As Boolean)
            Me._fechaServerPagina = value
        End Set

    End Property

    <DefaultValue(False)> _
    Public Overridable Property Editable() As Boolean
        Get
            Return Me._oEditable
        End Get
        Set(ByVal value As Boolean)
            Me._oEditable = value
        End Set
    End Property


    Private Sub TextBoxEditable(ByVal oEditable As Boolean)
        If (oEditable = False) Then
            Me.txtFechaSeleccionada.Attributes.Remove("onFocus")
        Else
            Me.txtFechaSeleccionada.Attributes.Remove("onFocus")
            Me.txtFechaSeleccionada.Attributes.Add("onFocus", "javascript:this.blur();")
        End If
    End Sub

    Private Sub CalFechaServerPagina()
        If (Me._fechaServerPagina = True) Then
            Dim jsNombre As String = Me.txtFechaSeleccionada.ClientID
            If (Me.Page.ClientScript.IsClientScriptBlockRegistered(Me.Page.GetType(), jsNombre)) Then
                Dim d As Integer = DateTime.Now.Day
                Dim m As Integer = DateTime.Now.Month
                Dim y As Integer = DateTime.Now.Year

                Dim strJs As String = "<script language=" + """ javascript """ + ">" + Convert.ToChar(13)
                strJs += "   CalEstablecerFechaSistema(" + d.ToString() + "," + (m - 1).ToString() + "," + y.ToString() + "); " + Convert.ToChar(13)
                strJs += "</script>" + Convert.ToChar(13)

            End If
        End If
    End Sub

    Protected Overridable Sub EstablecerConfigControles()
        Me.ImagenCalendar.Width = System.Web.UI.WebControls.Unit.Pixel(16)
        Me.ImagenCalendar.Height = System.Web.UI.WebControls.Unit.Pixel(16)
        Me.ImagenCalendar.Attributes.Add("style", "cursor:hand;")

        Me.txtFechaSeleccionada.Text = ""
        If (_fechaSelect.HasValue) Then
            Me.txtFechaSeleccionada.Text = _fechaSelect.Value.ToString("dd/MM/yyyy")
        End If

        If (Me._reqValidacion = True) Then
            Me.rfvFechaSeleccionada.Enabled = True
            Me.rfvFechaSeleccionada.Text = "*"
            Me.rfvFechaSeleccionada.ErrorMessage = _ErrorMessage
        Else
            Me.rfvFechaSeleccionada.Enabled = False
        End If

    End Sub


    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        If (Not Me.Page.ClientScript.IsClientScriptBlockRegistered("jsCalendarSource")) Then
            '' Registra el trozo de codigo necesario para que funcione el Calendario
            Me.Page.ClientScript.RegisterClientScriptBlock(Me.Page.GetType(), "jsCalendarSource", "<script type=""text/javascript"" src=""" + _rutaJS + """></script>")
        End If

        Me.TextBoxEditable(_oEditable)
        Me.EstablecerConfigControles()
        Me.ImagenCalendar.Attributes.Add("onClick", "javascript:popUpCalendar(this,document.getElementById(""" + Me.txtFechaSeleccionada.ClientID + """), ""dd/mm/yyyy"");")
        Me.CalFechaServerPagina()

    End Sub

End Class
