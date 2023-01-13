Imports System.ComponentModel
Imports System.Collections.Generic
''Imports System.Data

Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports SILMAX.Common

''' <summary>
''' Objetivo : UserControl que te permite listar la data de la tabla TablaTablas.
''' Autor : Gustavo Cuentas 
''' Fecha : 18/03/2009
''' </summary>
''' <remarks></remarks>
Partial Class UserControls_ucComboListaTablas
  Inherits System.Web.UI.UserControl

  Public Event Combo_SelectedIndexChanged As EventHandler

#Region "Propiedades"

  ''' <summary>
  ''' Obtiene o establece el ancho del Combo
  ''' </summary>
  ''' <value>System.Web.UI.WebControls.Unit que representa el ancho 
  ''' del control. El valor predeterminado es 
  ''' System.Web.UI.WebControls.Unit.Empty</value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <Browsable(True), Category("Apariencia"), Description("Ancho del Combo"), _
  Localizable(True), PersistenceMode(PersistenceMode.InnerDefaultProperty)> _
  Public Overridable Property Combo_Width() As System.Web.UI.WebControls.Unit
    Get
      Return ddlListaTablas.Width
    End Get
    Set(ByVal value As System.Web.UI.WebControls.Unit)
      ddlListaTablas.Width = value
    End Set
  End Property
  ''' <summary>
  ''' Obtiene o establece la clase hoja de estilo en 
  ''' cascada (CSS) presentada por el control de servidor Web en el cliente.
  ''' </summary>
  ''' <value>
  ''' Clase CSS presentada por el control de servidor Web en el cliente. 
  ''' El valor predeterminado es System.String.Empty.
  ''' </value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <Browsable(True), Category("Apariencia"), Description("Clase del Combo"), _
    Localizable(True), PersistenceMode(PersistenceMode.InnerDefaultProperty)> _
  Public Overridable Property [Combo_CssClass]() As String
    Get
      Return ddlListaTablas.CssClass
    End Get
    Set(ByVal value As String)
      ddlListaTablas.CssClass = value
    End Set
  End Property
  ''' <summary>
  ''' Obtiene el valor del elemento seleccionado en el control de 
  ''' lista o selecciona el elemento en el control de lista que 
  ''' contiene el valor especificado
  ''' </summary>
  ''' <value>
  ''' Valor del elemento seleccionado en el control de lista. 
  ''' El valor predeterminado es una cadena vacía ("")
  ''' </value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Combo_SelectedValue() As String
    Get
      Return ddlListaTablas.SelectedValue
    End Get
    Set(ByVal value As String)
      ddlListaTablas.SelectedValue = value
    End Set
  End Property
  ''' <summary>
  ''' Obtiene o establece el índice del elemento seleccionado del control 
  ''' System.Web.UI.WebControls.DropDownList.
  ''' </summary>
  ''' <value>
  ''' Índice del elemento seleccionado del control System.Web.UI.WebControls.DropDownList. 
  ''' El valor predeterminado es 0, 
  ''' que selecciona el primer elemento de la lista.
  ''' </value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Combo_SelectedIndex() As Integer
    Get
      Return ddlListaTablas.SelectedIndex
    End Get
    Set(ByVal value As Integer)
      ddlListaTablas.SelectedIndex = value
    End Set
  End Property
  ''' <summary>
  ''' Obtiene o establece un valor que indica si se producirá una devolución de exposición automática al servidor cuando el usuario cambie la selección de la lista.
  ''' </summary>
  ''' <value></value>
  ''' <returns>true si se produce una devolución de exposición automática cuando el usuario cambia la selección de la lista; de lo contrario, false. El valor predeterminado es false.</returns>
  ''' <remarks></remarks>
  <Browsable(True), Category("Comportamiento"), Description("Devolución automatica de datos al servidor despues de cambiar la seleción"), _
    Localizable(True), PersistenceMode(PersistenceMode.InnerDefaultProperty)> _
    Public Overridable Property Combo_AutoPostBack() As Boolean
    Get
      Return ddlListaTablas.AutoPostBack
    End Get
    Set(ByVal value As Boolean)
      ddlListaTablas.AutoPostBack = value
    End Set
  End Property

#End Region

#Region "Metodos"

  ''' <summary>
  ''' Lista el combo.
  ''' </summary>
  ''' <param name="TipoTabla">Tipo de tabla</param>
  ''' <remarks></remarks>
  Public Sub Bind(ByVal TipoTabla As Enumeradores.TablasCabecera)

    Dim oListaE As New List(Of TABLA_TABLASBE)

    Try
      Using objBL As New BeTablaTablas
        oListaE = objBL.ListarTablaTablasColeccion(TipoTabla, -1)
      End Using
      If oListaE.Count > 0 And Not oListaE Is Nothing Then
        For Each oEntidad As TABLA_TABLASBE In oListaE
          Dim oItem As New ListItem
          oItem.Value = oEntidad.Tablc_iCodigo
          oItem.Text = oEntidad.Tablc_vDescripcion
          ddlListaTablas.Items.Add(oItem)
        Next
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Sub

  ''' <summary>
  ''' Lista el Combo
  ''' </summary>
  ''' <param name="TipoTabla">Tipo de tabla</param>
  ''' <param name="TipoCombo">Tipo de Combo; TODOS, SELECCIONAR </param>
  ''' <remarks></remarks>
  Public Sub Bind(ByVal TipoTabla As Enumeradores.TablasCabecera, ByVal TipoCombo As Enumeradores.TipoCombo)

    Dim oListaE As New List(Of TABLA_TABLASBE)
    Dim strDescripcionTipoCombo As String = ""

    If TipoCombo.ComboSeleccion = Enumeradores.TipoCombo.ComboSeleccion Then
      strDescripcionTipoCombo = ConstantesWeb.TextoSeleccionar
    ElseIf TipoCombo.ComboTodos = Enumeradores.TipoCombo.ComboTodos Then
      strDescripcionTipoCombo = ConstantesWeb.TextoTodos
    End If

    Try
      Using objBL As New BeTablaTablas
        oListaE = objBL.ListarTablaTablasColeccion(TipoTabla, -1)
      End Using

      If oListaE.Count > 0 And Not oListaE Is Nothing Then
        ddlListaTablas.Items.Add(New ListItem(strDescripcionTipoCombo, -1))
        For Each oEntidad As TABLA_TABLASBE In oListaE
          Dim oItem As New ListItem
          oItem.Value = oEntidad.Tablc_iCodigo
          oItem.Text = oEntidad.Tablc_vDescripcion
          ddlListaTablas.Items.Add(oItem)
        Next
      End If

    Catch ex As Exception
      Throw ex
    End Try

  End Sub

  ''' <summary>
  ''' Vacía la selección de la lista y establece la propiedad 
  ''' System.Web.UI.WebControls.ListItem.Selected de todos los elementos en falso.
  ''' </summary>
  ''' <remarks></remarks>
  Public Sub Combo_ClearSeleccion()
    ddlListaTablas.ClearSelection()
  End Sub

  ''' <summary>
  ''' Quita el System.Web.UI.WebControls.ListItem especificado de la colección.
  ''' </summary>
  ''' <param name="Item">
  ''' item: System.Web.UI.WebControls.ListItem que se va a quitar de la colección. 
  ''' </param>
  ''' <remarks></remarks>
  Public Sub Combo_Item_Remove(ByVal Item As ListItem)
    ddlListaTablas.Items.Remove(Item)
  End Sub
  ''' <summary>
  ''' Agrega un atributo al objeto 
  ''' System.Web.UI.AttributeCollection de un control de servidor.
  ''' </summary>
  ''' <param name="key">Atributo que se almacenará en la colección.</param>
  ''' <param name="value">Índice asignado al nuevo atributo de la colección.</param>
  ''' <remarks></remarks>
  Public Sub Combo_AddAtributtes(ByVal key As String, ByVal value As String)
    ddlListaTablas.Attributes.Add(key, value)
  End Sub





#End Region

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

  End Sub

  Protected Sub ddlListaTablas_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlListaTablas.SelectedIndexChanged
    RaiseEvent Combo_SelectedIndexChanged(sender, e)
  End Sub
End Class
