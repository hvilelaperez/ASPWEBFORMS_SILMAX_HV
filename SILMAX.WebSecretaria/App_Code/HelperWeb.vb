Imports System
Imports System.Data
Imports System.IO
Imports System.Text
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports SILMAX.Common
Imports SILMAX.BusinessLayer

Public NotInheritable Class HelperWeb
    Inherits System.Configuration.NameValueSectionHandler

#Region "Helper Inicial"

    Public Shared Sub AbrirDescargarArchivo(ByVal oPage As Page, ByVal Cadena As String)
        oPage.Response.ClearContent()
        oPage.Response.AppendHeader("Content-Disposition", "attachment;filename=ConteoFeedback.txt;")
        oPage.Response.Write(Cadena)
        oPage.Response.End()
    End Sub

    Public Shared Function AsignarDatoControlHtml2(ByVal NombreControlObjetoHtml As String, ByVal ValorAsignar As String) As String
        Return " document.forms[0].elements['" + NombreControlObjetoHtml + "'].value='" + ValorAsignar + "'; "
    End Function

    Public Shared Function SetFocusControlHtml(ByVal NombreControlObjetoHtml As String) As String
        Return " SetFocusControlHtml('" + NombreControlObjetoHtml + "'); "
    End Function

    Public Shared Sub ComboAddItemLibre(ByVal oCombo As DropDownList)
        Dim oItem As New ListItem(ConstantesWeb.TextoLibre, ConstantesWeb.ValorLibre)
        oCombo.Items.Insert(0, oItem)
        oItem = Nothing
    End Sub

    Public Shared Sub ComboAddItemSeleccionar(ByVal oCombo As DropDownList)
        Dim oItem As New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno)
        oCombo.Items.Insert(0, oItem)
        oItem = Nothing
    End Sub

    'Para valor del SelectedValue Vacio
    Public Shared Sub ComboAddItemSeleccionarVacio(ByVal oCombo As DropDownList)
        Dim oItem As New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO)
        oCombo.Items.Insert(0, oItem)
        oItem = Nothing
    End Sub

    Public Shared Sub ComboAddItemTodos(ByVal oCombo As DropDownList)
        Dim oItem As New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorTodos)
        oCombo.Items.Insert(0, oItem)
        oItem = Nothing
    End Sub

    Public Shared Sub ComboAddItemTodos(ByVal oRadio As RadioButtonList)
        Dim oItem As New ListItem(ConstantesWeb.TextoTodosRBL, ConstantesWeb.ValorConstanteMenosUno.ToString())
        oRadio.Items.Insert(0, oItem)
        oItem = Nothing
    End Sub

    Public Shared Sub ComboValidacionSiNo(ByVal oCombo As DropDownList)
        oCombo.Items.Clear()
        Dim item As ListItem = New ListItem("Si", "1")
        oCombo.Items.Add(item)
        item = New ListItem("No", "2")
        oCombo.Items.Add(item)
    End Sub

    Public Shared Sub ComboRemoveItem(ByVal oCombo As DropDownList, ByVal Value As String)
        Dim oItem As ListItem = oCombo.Items.FindByValue(Value)
        If (Not oItem Is Nothing) Then
            oCombo.Items.Remove(oItem)
        End If
        oItem = Nothing
    End Sub

    Public Shared Sub ComboSeleccionarItem(ByVal oCombo As DropDownList, ByVal Value As String)
        Dim oItem As ListItem = oCombo.Items.FindByValue(Value)
        If (Not oItem Is Nothing) Then
            oItem.Selected = True
        End If
        oItem = Nothing
    End Sub

    Public Shared Function ConvertTo_HH_mm_ss(ByVal segundos As Integer) As String
        Dim d As New DateTime(2000, 1, 1, 0, 0, 0)
        Return d.AddSeconds(Convert.ToInt32(segundos)).ToString("HH:mm:ss")
    End Function

    Public Shared Function CriterioOrdenamiento(ByVal criterioOrder As String) As String
        Select Case criterioOrder
            Case "ASC"
                criterioOrder = "DESC"
                Return criterioOrder
            Case "DESC"
                criterioOrder = "ASC"
                Return criterioOrder
        End Select
        criterioOrder = "ASC"
        Return criterioOrder
    End Function

    Public Shared Sub ExportarExcelDataTable(ByVal oPage As Page, ByVal dtExportar As DataTable)
        If (Not dtExportar Is Nothing) Then
            Dim str As New StringBuilder
            str.Append("<table border=1 bordercolor='#000000'>")
            str.Append("<tr>")
            Dim i As Integer
            For i = 0 To dtExportar.Columns.Count - 1
                str.Append("<th style='WIDTH:95px'>")
                str.Append(dtExportar.Columns.Item(i).ColumnName)
                str.Append("</th>")
            Next i
            str.Append("</tr>")
            Dim dr As DataRow
            For Each dr In dtExportar.Rows
                str.Append("<tr>")
                For i = 0 To dtExportar.Columns.Count - 1
                    str.Append("<td style='WIDTH:95px' align='right'>")
                    If Not Convert.IsDBNull(dr.Item(i)) Then
                        str.Append(dr.Item(i).ToString)
                    End If
                    str.Append("</td>")
                Next i
                str.Append("</tr>")
            Next
            str.Append("</table>")
            oPage.Response.ClearHeaders()
            oPage.Response.Buffer = True
            oPage.Response.ContentType = "application/vnd.xls"
            oPage.Response.ContentEncoding = Encoding.GetEncoding("ISO-8859-1")
            oPage.Response.Clear()
            oPage.Response.AppendHeader("content-disposition", "attachment;filename=FileName.xls")
            oPage.Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Dim stringWrite As New StringWriter(str)
            Dim htmlWrite As New HtmlTextWriter(stringWrite)
            oPage.Response.Write(str.ToString)
            oPage.Response.End()
        End If
    End Sub

    Public Shared Sub ExportarXMLDataTable(ByVal oPage As Page, ByVal dtExportar As DataTable)
        If Not (dtExportar Is Nothing) Then
            Dim str As New StringBuilder
            str.Append("<?xml version=""" + "1.0" + """ encoding=""" + "ISO-8859-1" + """ ?>")
            str.Append(Convert.ToChar(13) + Convert.ToChar(10))
            Dim NombreTabla As String = dtExportar.TableName
            str.Append("<" + NombreTabla + ">")
            str.Append(Convert.ToChar(13) + Convert.ToChar(10))

            For Each dr As DataRow In dtExportar.Rows
                str.Append("<RowFilaXml>")

                For i As Integer = 0 To (dtExportar.Columns.Count - 1)
                    Dim NombreColumna As String = dtExportar.Columns(i).ColumnName.Replace(" ", "_").Replace("º", "")
                    Dim ValorCell As String = ""
                    str.Append("<" + NombreColumna + ">")
                    If (Not Convert.IsDBNull(dr(i))) Then
                        ValorCell = Convert.ToString(dr(i))
                    End If
                    str.Append(ValorCell)
                    str.Append("</" + NombreColumna + ">")
                Next

                str.Append("</RowFilaXml>")
                str.Append(Convert.ToChar(13) + Convert.ToChar(10))
            Next

            str.Append(Convert.ToChar(13) + Convert.ToChar(10))
            str.Append("</" + NombreTabla + ">")

            oPage.Response.ClearHeaders()
            oPage.Response.Buffer = True
            oPage.Response.ContentType = "application/vnd.txt"
            oPage.Response.ContentEncoding = Encoding.GetEncoding("ISO-8859-1")
            oPage.Response.Clear()
            oPage.Response.AppendHeader("content-disposition", "attachment;filename=" + NombreTabla + ".XML")
            oPage.Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Dim stringWrite As New StringWriter(str)
            Dim htmlWrite As New HtmlTextWriter(stringWrite)
            oPage.Response.Write(str.ToString)
            oPage.Response.End()

        End If
    End Sub

    Public Shared Sub ExportarExcelGrilla(ByVal oGrid As DataGrid)
        oGrid.Page.Response.Clear()
        oGrid.Page.Response.AddHeader("content-disposition", "attachment;filename=FileName.xls")
        oGrid.Page.Response.Charset = ""
        oGrid.Page.Response.Cache.SetCacheability(HttpCacheability.NoCache)
        oGrid.Page.Response.ContentType = "application/vnd.xls"
        Dim stringWrite As New StringWriter
        Dim htmlWrite As New HtmlTextWriter(stringWrite)
        oGrid.RenderControl(htmlWrite)
        oGrid.Page.Response.Write(stringWrite.ToString)
        oGrid.Page.Response.End()
    End Sub

    Public Shared Function JsConfirmarAccionPaginaWeb(ByVal IdObjetoControl As String, ByVal strMensajeError As String, ByVal strMensajeParaConfirmar As String) As String
        Return String.Concat(New String() {" return ConfimarEliminarRegistro('", IdObjetoControl, "','", strMensajeError, "','", strMensajeParaConfirmar, "'); "})
    End Function

    Public Shared Function JsConfirmarAccionSeleccionar(ByVal IdObjetoControl As String, ByVal strMensajeError As String, ByVal strMensajeParaConfirmar As String) As String
        Return String.Concat(New String() {" return ConfimarSeleccionarRegistro('", IdObjetoControl, "','", strMensajeError, "','", strMensajeParaConfirmar, "'); "})
    End Function

    Public Shared Function JsConfirmarEliminacionRegistro(ByVal IdObjetoControl As String) As String
        Dim sMensajeError As String = "Falta seleccionar el(los) registro(s) en la Lista "
        Dim sMensajeConfirmar As String = System.Convert.ToChar(191) & "Esta seguro de eliminar el(los) registro(s) seleccionado(s)? "
        Return HelperWeb.JsConfirmarAccionPaginaWeb(IdObjetoControl, sMensajeError, sMensajeConfirmar)
    End Function

    Public Shared Function JsConfirmarSeleccionRegistro(ByVal IdObjetoControl As String) As String
        Dim sMensajeError As String = "Falta seleccionar el(los) registro(s) en la Lista "
        Dim sMensajeConfirmar As String = System.Convert.ToChar(191) & "Est" & System.Convert.ToChar(225) & " seguro de asignar el(los) registro(s) seleccionado(s)? "
        Return HelperWeb.JsConfirmarAccionSeleccionar(IdObjetoControl, sMensajeError, sMensajeConfirmar)
    End Function

    Public Shared Function JsMensajeAlert(ByVal mensaje As String) As String
        Return ("alert('" & mensaje & "'); ")
    End Function

    Public Shared Function MensajeError(ByVal ex As Exception) As String
        Return ex.Message.Substring(1, 100)
    End Function

    Public Shared Function MensajeError(ByVal ex As Exception, ByVal CodigoMensaje As String) As String
        If (CodigoMensaje.Trim.Length > 0) Then
            Return "Se produjo un error en el servidor"
        End If
        Return ex.Message.Substring(1, 120)
    End Function



    Public Shared Sub TextBoxAlinearTextoHorizontal(ByVal oText As TextBox, ByVal Alineamiento As HorizontalAlign)
        oText.Style.Add("text-align", Alineamiento.ToString)
    End Sub


    Public Shared Function ValidarValorSeleccionado(ByVal oCombo As DropDownList, ByVal valRetorno As String, ByVal ParamArray valComparacion As String()) As String
        If (oCombo.Items.Count <= 0) Then
            Return valRetorno
        End If
        If ((Not valComparacion Is Nothing) AndAlso (valComparacion.Length > 0)) Then
            Dim val As String
            For Each val In valComparacion
                If (oCombo.SelectedValue = val) Then
                    Return valRetorno
                End If
            Next
        End If
        Return oCombo.SelectedValue
    End Function

    Public Shared Function ValidarValorTodos(ByVal oCombo As DropDownList, ByVal valRetorno As String) As String
        If (oCombo.Items.Count > 0) Then
            If (oCombo.SelectedValue = ConstantesWeb.ValorTodos) Then
                Return valRetorno
            End If
            Return oCombo.SelectedValue
        End If
        Return valRetorno
    End Function

    Public Shared Function RadioButtonHtml(ByVal NombreControl As String, ByVal valor As String, ByVal JsCadenaOnclic As String) As String
        Dim str As String = "<INPUT type=" + ConstantesWeb.SignoCOMILLADOBLE + "radio" + ConstantesWeb.SignoCOMILLADOBLE + " value=" + ConstantesWeb.SignoCOMILLADOBLE + valor + ConstantesWeb.SignoCOMILLADOBLE + " name=" + ConstantesWeb.SignoCOMILLADOBLE + NombreControl + ConstantesWeb.SignoCOMILLADOBLE + " onclick=" + ConstantesWeb.SignoCOMILLADOBLE + JsCadenaOnclic + ConstantesWeb.SignoCOMILLADOBLE + " > "
        Return str
    End Function

    Public Shared Function VerificarSeleccionControl(ByVal IdObjetoControl As String, ByVal Mensaje As String) As String
        Dim str As String = " return VerificarSeleccionControl('" + IdObjetoControl + "','" + Mensaje + "'); "
        Return str
    End Function

    Public Shared Function ListarEnterosPorRango(ByVal valMinimo As Integer, ByVal valMaximo As Integer, ByVal OrdenadoASC As Boolean) As ArrayList
        Dim ArrayEntero As New ArrayList
        If (OrdenadoASC = True) Then
            For i As Integer = valMinimo To valMaximo
                ArrayEntero.Add(i)
            Next
        Else
            For i As Integer = valMaximo To valMinimo Step -1
                ArrayEntero.Add(i)
            Next
        End If
        Return ArrayEntero
    End Function

    Public Shared Function ArchivoRetornarNombreArchivo(ByVal oHtmlInputFile As System.Web.UI.HtmlControls.HtmlInputFile) As String
        Dim strNombreArchivo As String
        strNombreArchivo = System.IO.Path.GetFileName(oHtmlInputFile.PostedFile.FileName)
        Return strNombreArchivo
    End Function

    Public Shared Function ExtensionDocumento(ByVal NombreDocumento As String) As String
        Dim strExt As String = ""
        Dim Extension() As String = NombreDocumento.Split("."c)
        Dim CountElemento As Integer = Extension.Length
        If (CountElemento > 0) Then
            strExt = Extension(CountElemento - 1)
            strExt = "." + strExt
        End If
        Return strExt
    End Function

    Public Shared Function AbrirArchivoServer(ByVal oPage As System.Web.UI.Page, ByVal RutaFileServerNombreArchivo As String, ByVal NombreArchivoMostrar As String) As String
        Dim strReader As New System.IO.StreamReader(RutaFileServerNombreArchivo)
        Dim k As Integer = Convert.ToInt32(strReader.BaseStream.Length)
        Dim myData() As Byte = New Byte(k) {}
        strReader.BaseStream.Read(myData, 0, k)
        oPage.Response.ClearHeaders()
        oPage.Response.Buffer = True
        oPage.Response.Clear()
        oPage.Response.AppendHeader("Content-Disposition", "attachment;filename=" + NombreArchivoMostrar + ";")
        oPage.Response.BinaryWrite(myData)
        oPage.Response.End()
        Return Nothing
    End Function

    Public Shared Function WebConfigObtenerValorPorKey(ByVal Key As String) As String
        Dim valor As String = System.Configuration.ConfigurationManager.AppSettings(Key)
        Return valor
    End Function

    Public Shared Function AbrirVentanaWinPopup(ByVal pagina As String, ByVal namePagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','" & namePagina & "','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=20,left=40'); "
        Cadena = "var ventana = " + Cadena ' + Convert.ToChar(10) + Convert.ToChar(13)
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); return "
        Cadena += "false; "
        Return Cadena
    End Function

    Public Shared Function AbrirVentanaWinPopup2(ByVal pagina As String, ByVal namePagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','" & namePagina & "','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=20,left=40'); "
        Cadena = "var ventana = " + Cadena ' + Convert.ToChar(10) + Convert.ToChar(13)
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); "
        Return Cadena
    End Function

    'Const EXPORTAREXCEL As String = "application/vnd.ms-excel"

    Public Shared Sub ExportaExcel(ByVal Pagina As System.Web.UI.Page)
        Pagina.Response.ContentType = EXPORTAREXCEL
        Pagina.Response.ContentEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1")
        Pagina.Response.AppendHeader("content-disposition", "attachment;   filename=" + Pagina.ClientID.Replace("."c, "") + ".xls")
    End Sub

    Public Shared Function HTMLIframe(ByVal Url As String, ByVal sWidthPx As String, ByVal sHeightPx As String) As String
        Dim str As String = ""
        str += "<iframe src=" + Url + " width='" + sWidthPx + "' "
        str += "height='" + sHeightPx + "' scrolling='auto' frameborder='0' transparency>"
        str += "<p>Texto alternativo para navegadores que no aceptan iframes.</p>"
        str += "</iframe>"
        Return str
    End Function

#End Region

#Region "Mensaje Confirmacion Proceso"
    Public Shared Function JsConfirmarAccionProceso(ByVal MensajeConfir As String) As String
        Return " return ConfirmarAccionProceso('" + MensajeConfir + "'); "
    End Function

    Public Shared Function JsConfirmarAccionEliminar() As String
        Return JsConfirmarAccionProceso("¿Esta seguro que desea eliminar el registro? ")
    End Function

#End Region

#Region "Seguridad"

#End Region


    Const EXPORTAREXCEL As String = "application/vnd.ms-excel"
    Const EXPORTARWORD As String = "application/vnd.ms-word"
    Const BOTONCANCELAR As String = "ibtnCancelar"
    Const BOTONATRAS As String = "ibtnAtras"
    Const STYLEBACKCOLOR As String = "background-color"
    Const COLOR As String = "Transparent"
    Const STYLEBORDER As String = "border-style"
    Const NONE As String = "none"
    Const CALPREFIJOCALENDARIO As String = ":txtFecha"

    Public Shared Function ObtenerIndiceRegistroGrilla(ByVal GridControl As DataGrid, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) As String
        Dim IndiceRegistro As Integer = (GridControl.CurrentPageIndex * GridControl.PageSize) + e.Item.ItemIndex + 1
        Return IndiceRegistro.ToString()
    End Function

    Public Shared Function ObtenerIndiceRegistroGrillaNuevo(ByVal GridControl As DataGrid, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) As String
        Dim IndiceRegistro As Integer = (GridControl.CurrentPageIndex * GridControl.PageSize) + e.Item.ItemIndex + 1
        Return IndiceRegistro.ToString()
    End Function

    Public Shared Function ObtenerIndiceRegistroGrilla(ByVal GridControl As System.Web.UI.WebControls.GridView, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) As String
        Dim IndiceRegistro As Integer = (GridControl.PageIndex * GridControl.PageSize) + e.Row.RowIndex + 1
        Return IndiceRegistro.ToString()
    End Function

    Public Shared Function ObtenerIndiceRegistroGrillaMenos1(ByVal GridControl As DataGrid, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) As String
        Dim IndiceRegistro As Integer = (GridControl.CurrentPageIndex * GridControl.PageSize) + e.Item.ItemIndex
        Return IndiceRegistro.ToString()
    End Function

    Public Shared Sub SeleccionarItemGrillaOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs)
        Dim Cadena As String = ""
        SeleccionarItemGrillaOnClickMoverRaton(e, Cadena)
    End Sub

    ' DataGrid View. Evento
    Public Shared Sub SeleccionarItemGrillaOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Dim Cadena As String = ""
        SeleccionarItemGrillaOnClickMoverRaton(e, Cadena)
    End Sub

    Public Shared Sub SeleccionarItemGrillaPublicoOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs)
        Dim Cadena As String = ""
        SeleccionarItemGrillaPublicoOnClickMoverRaton(e, Cadena)
    End Sub

    Public Shared Sub SeleccionarItemGrillaOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs, ByVal CadenaScriptOnClick As String)
        e.Item.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseover.ToString())
        e.Item.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseout.ToString())
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseover.ToString(), "CambiarColorPasarMouseOver(this); ")
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseout.ToString(), "CambiarColorPasarMouseOut(this); ")
        Dim Cadena As String = ""
        Cadena += "CambiarColorSeleccion(this); "
        Cadena += CadenaScriptOnClick
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), Cadena)
    End Sub

    ' DataGrid View. Evento
    Public Shared Sub SeleccionarItemGrillaOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs, ByVal CadenaScriptOnClick As String)
        e.Row.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseover.ToString())
        e.Row.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseout.ToString())
        e.Row.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseover.ToString(), "CambiarColorPasarMouseOver(this); ")
        e.Row.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseout.ToString(), "CambiarColorPasarMouseOut(this); ")
        Dim Cadena As String = ""
        Cadena += "CambiarColorSeleccion(this); "
        Cadena += CadenaScriptOnClick
        e.Row.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), Cadena)

    End Sub

    Public Shared Sub SeleccionarItemGrillaPublicoOnClickMoverRaton(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs, ByVal CadenaScriptOnClick As String)
        e.Item.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseover.ToString())
        e.Item.Attributes.Remove(ConstantesWeb.EventosJavaScript.OnMouseout.ToString())
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseover.ToString(), "CambiarColorPasarMouseOverPublico(this); ")
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnMouseout.ToString(), "CambiarColorPasarMouseOutPublico(this); ")
        Dim Cadena As String = ""
        Cadena += "CambiarColorSeleccion(this); "
        Cadena += CadenaScriptOnClick
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), Cadena)
    End Sub

    Public Shared Sub SeleccionarItemGrillaEventoOnClick(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs, ByVal CadenaScriptOnClick As String)
        Dim Cadena As String = CadenaScriptOnClick
        e.Item.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), Cadena)
    End Sub

    Public Shared Function CortarTextoDerecha(ByVal tamano As Integer, ByVal texto As String) As String
        Return texto.Substring(texto.Length - tamano, tamano)
    End Function

    Public Shared Sub ReiniciarSession()
        HttpContext.Current.Session(ConstantesWeb.KEYSesionSORT) = Nothing
        HttpContext.Current.Session(ConstantesWeb.KEYSesionDIRECCIONSORT) = Nothing
    End Sub

    Public Shared Function GenerarExpresionOrdenamiento(ByVal ColumnaSort As String, ByVal OrdenamientoASC As Boolean) As String
        Dim direccionSort As String = ConstantesWeb.VACIO

        If HttpContext.Current.Session(ConstantesWeb.KEYSesionSORT) Is Nothing Then
            If OrdenamientoASC = True Then
                direccionSort = ConstantesWeb.OrdenamientoSortASC
            Else
                direccionSort = ConstantesWeb.OrdenamientoSortDESC
            End If
        Else
            If CType(HttpContext.Current.Session(ConstantesWeb.KEYSesionSORT), String) = ColumnaSort Then
                If CType(HttpContext.Current.Session(ConstantesWeb.KEYSesionDIRECCIONSORT), String) = ConstantesWeb.OrdenamientoSortASC Then
                    direccionSort = ConstantesWeb.OrdenamientoSortDESC
                Else
                    direccionSort = ConstantesWeb.OrdenamientoSortASC
                End If
            Else
                direccionSort = ConstantesWeb.OrdenamientoSortASC
            End If
        End If
        HttpContext.Current.Session(ConstantesWeb.KEYSesionSORT) = ColumnaSort
        HttpContext.Current.Session(ConstantesWeb.KEYSesionDIRECCIONSORT) = direccionSort
        ColumnaSort = ColumnaSort + ConstantesWeb.ESPACIO + direccionSort
        Return ColumnaSort
    End Function

    Public Shared Function AsignarDatoControlHtml(ByVal NombreControlObjetoHtml As String, ByVal ValorAsignar As String) As String
        Dim Cadena As String = "MostrarDatosEnCajaTexto('" + NombreControlObjetoHtml + "','" + ValorAsignar + "'); " + ConstantesWeb.ESPACIO
        Return Cadena

    End Function

    Public Shared Function ValidarIndicePaginacionGrilla(ByVal CantidadRegistrosData As Integer, ByVal CantidadRegistrosPorPagina As Integer, ByVal IndiceActualPaginacionGrilla As Integer) As Integer
        Dim retorno As Integer = 0
        retorno = Convert.ToInt32(CantidadRegistrosData / CantidadRegistrosPorPagina)
        If (retorno < IndiceActualPaginacionGrilla) Then
            Return retorno
        Else
            Return IndiceActualPaginacionGrilla
        End If
    End Function

    Public Shared Function BoolInvertirValorBoleano(ByVal Valor As Boolean) As Boolean
        If Valor = True Then
            Return False
        Else
            Return True
        End If
    End Function

    Public Shared Function JavaScriptVerificarSeleccionControl(ByVal IdNombreControlHtml As String, ByVal MensajeMostrar As String) As String
        Dim CadenaJava As String = " return VerificarSeleccionControl('" + IdNombreControlHtml + "','" + MensajeMostrar + "'); " + ConstantesWeb.ESPACIO
        Return CadenaJava
    End Function

    Public Shared Function BooleanCambiarValorBool(ByVal ValorBool As Boolean) As Boolean
        If ValorBool = True Then
            Return False
        Else
            Return True
        End If
    End Function

    Public Shared Function BooleanCambiarValorVisible(ByVal oControl As System.Web.UI.Control) As Boolean
        Return (Not oControl.Visible)
    End Function

    Public Shared Sub SeleccionarItemComboWeb(ByVal ObjetoCombo As System.Web.UI.WebControls.DropDownList, ByVal ValorSelectValue As String)
        Dim Item As New System.Web.UI.WebControls.ListItem
        Item = ObjetoCombo.Items.FindByValue(ValorSelectValue)
        If Not (Item Is Nothing) Then
            Item.Selected = True
        End If
    End Sub

    Public Shared Function JavaScriptConfirmarEliminacionRegistro(ByVal IdObjetoControl As String) As String
        Dim sMensajeError As String = ConstantesWeb.MensajeSeleccioneRegistro.ToString()
        Dim sMensajeConfirmar As String = ConstantesWeb.MensajeConfirmaElimina.ToString()
        Dim sCadena As String = JavaScripConfirmarAccionPaginaWeb(IdObjetoControl, sMensajeError, sMensajeConfirmar)
        Return sCadena
    End Function

    Public Shared Function JavaScriptConfirmarAnulaPrefactura(ByVal IdObjetoControl As String) As String
        Dim sMensajeError As String = ConstantesWeb.MensajeSeleccioneRegistro.ToString()
        Dim sMensajeConfirmar As String = ConstantesWeb.MensajeConfirmaAnulaPrefactura.ToString()
        Dim sCadena As String = JavaScripConfirmarAccionPaginaWeb(IdObjetoControl, sMensajeError, sMensajeConfirmar)
        Return sCadena
    End Function

    Public Shared Function JavaScripConfirmarAccionPaginaWeb(ByVal IdObjetoControl As String, ByVal strMensajeError As String, ByVal strMensajeParaConfirmar As String) As String
        Dim sCadena As String = " return ConfimarEliminarRegistro('" + IdObjetoControl + "','" + strMensajeError + "','" + strMensajeParaConfirmar + "'); "
        Return sCadena

    End Function

    Public Shared Function ConvertToDataTable(ByVal DataViewOrigen As DataView) As DataTable
        If Not (DataViewOrigen Is Nothing) Then
            If (DataViewOrigen.Count > 0) Then
                Dim dt As DataTable = DataViewOrigen.Table.Clone
                Dim drNew As DataRow
                For Each drW As DataRowView In DataViewOrigen
                    drNew = dt.NewRow()
                    For C As Integer = 0 To (dt.Columns.Count - 1)
                        drNew(C) = drW.Row(C)
                    Next
                    dt.Rows.Add(drNew)
                Next
                Return dt
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If
    End Function

    Public Shared Function ConvertToDateTime(ByVal valueFecha As String) As DateTime
        Dim Format As System.IFormatProvider = New System.Globalization.CultureInfo("es-PE", True)
        Dim datFecha As DateTime = Convert.ToDateTime(valueFecha, Format)
        Return datFecha
    End Function

    'Public Shared Function ConvertToDateTime(ByVal ControlCalendario As customCalendar.webCalendar) As DateTime
    '    Dim datFecha As DateTime = ConvertToDateTime(ControlCalendario.Fecha)
    '    Return datFecha
    'End Function

    Public Shared Sub AbrirVentanaWinPopupServidor(ByVal Pagina As Page, ByVal keyPopup As String, ByVal Nombrepagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean, ByVal retur As Boolean)
        Dim Cadena As String
        Cadena = "<script language=JavaScript id='" + keyPopup + "'> "
        Cadena += "window.open('" + Nombrepagina + "','miwin','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=20,left=40'); "
        Cadena += "</script>"
        Pagina.ClientScript.RegisterClientScriptBlock(Pagina.GetType(), keyPopup, Cadena)
    End Sub

    Public Shared Function RecargarFormularioPadreDeUnPopup() As String
        Dim Cadena As String = " window.opener.location.reload(); " + CerrarVentana()
        Return Cadena
    End Function

    Public Shared Function RecargarFormulario() As String
        Dim Cadena As String = " window.opener.document.forms[0].submit();"
        Return Cadena
    End Function

    Public Shared Function CerrarVentana() As String
        Dim Cadena As String
        Cadena = "window.close(); "
        Return Cadena
    End Function

    Public Shared Function PageResponseRedirect(ByVal UrlPagina As String) As String
        Dim cadena As String = "window.location.href='" + UrlPagina + "'; "
        Return cadena
    End Function

    Public Shared Function PageResponseRedirect(ByVal UrlPagina As String, ByVal MensajeAlertPrevio As String) As String
        Dim cadena As String = HelperWeb.JsMensajeAlert(MensajeAlertPrevio) + " window.location.href='" + UrlPagina + "'; "
        Return cadena
    End Function

    Public Shared Function AbrirVentanaWinPopup(ByVal pagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean, ByVal retur As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','miwin','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=20,left=40'); "
        Cadena = "var ventana = " + Cadena
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); return "
        If retur = False Then
            Cadena += "false; "
        Else
            Cadena += "true; "
        End If
        Return Cadena
    End Function

    Public Shared Function AbrirVentanaWinPopup(ByVal pagina As String, ByVal namePagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal Top As Integer, ByVal Left As Integer, ByVal scrollBars As Boolean, ByVal retur As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','" & namePagina & "','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=" + Top.ToString() + ",left=" + Left.ToString() + ",menubar=no'); "
        Cadena = "var ventana = " + Cadena
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); return "
        If retur = False Then
            Cadena += "false; "
        Else
            Cadena += "true; "
        End If
        Return Cadena
    End Function

    Public Shared Function AbrirVentanaWinPopup(ByVal pagina As String, ByVal namePagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean, ByVal retur As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','" & namePagina & "','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=20,left=40'); "
        Cadena = "var ventana = " + Cadena
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); return "
        If retur = False Then
            Cadena += "false; "
        Else
            Cadena += "true; "
        End If
        Return Cadena
    End Function

    Public Shared Function CrearLibroTrabajoExcel(ByVal ds As DataSet) As String
        Dim xmldd As New System.Xml.XmlDataDocument(ds)
        Dim xslt As New System.Xml.Xsl.XslCompiledTransform
        Dim reader As System.IO.StreamReader = New System.IO.StreamReader(GetType(HelperWeb).Assembly.GetManifestResourceStream(GetType(HelperWeb), "Excel.xsl"))
        Dim xmlreader As System.Xml.XmlTextReader = New System.Xml.XmlTextReader(reader)
        xslt.Load(xmlreader, Nothing, Nothing)
        Dim sw As New System.IO.StringWriter
        xslt.Transform(xmldd, Nothing, sw)
        Return sw.ToString()
    End Function

    Public Shared Sub GenerarExcelGeneral(ByVal pagina As Page, ByVal grid As GridView)
        Dim sb As StringBuilder = New StringBuilder()
        Dim SW As System.IO.StringWriter = New System.IO.StringWriter(sb)
        Dim htw As HtmlTextWriter = New HtmlTextWriter(SW)
        Dim Page As Page = New Page()
        Dim form As HtmlForm = New HtmlForm()
        grid.EnableViewState = False
        Page.EnableEventValidation = False
        Page.DesignerInitialize()
        Page.Controls.Add(form)
        form.Controls.Add(grid)
        Page.RenderControl(htw)
        pagina.Response.Clear()
        pagina.Response.Buffer = True
        pagina.Response.ContentType = "application/vnd.ms-excel"
        pagina.Response.AddHeader("Content-Disposition", "attachment;filename=data.xls")
        pagina.Response.Charset = "UTF-8"
        pagina.Response.ContentEncoding = Encoding.Default
        pagina.Response.Write(sb.ToString())
        pagina.Response.End()
    End Sub

    Private Shared Sub ClearControls(ByVal control As Control)
        Dim i As Integer
        For i = control.Controls.Count - 1 To 0 Step -1
            ClearControls(control.Controls(i))
        Next
        If control.GetType() Is GetType(TableCell) Then
            If Not control.GetType().GetProperty(Propiedades.SelectedItem.ToString()) Is Nothing Then
                Dim literal As LiteralControl = New LiteralControl
                control.Parent.Controls.Add(literal)
                Try
                    literal.Text = CType(control.GetType().GetProperty(Propiedades.SelectedItem.ToString()).GetValue(control, Nothing), String)
                Catch
                End Try
                control.Parent.Controls.Remove(control)
            Else
                If Not control.GetType().GetProperty(Propiedades.Text.ToString()) Is Nothing Then
                    Dim literal As LiteralControl = New LiteralControl
                    control.Parent.Controls.Add(literal)
                    literal.Text = CType(control.GetType().GetProperty(Propiedades.Text.ToString()).GetValue(control, Nothing), String)
                    control.Parent.Controls.Remove(control)
                End If
            End If
            Return
        End If
    End Sub

    Private Enum Propiedades
        SelectedItem
        Text
    End Enum

#Region "General"

    Public Shared Function ObtenerUrlEnBaseTipoExpediente(ByVal Agtec_AreaGestion_TipoExpediente As Integer) As String
        Dim url As String = ""
        Select Case Agtec_AreaGestion_TipoExpediente            
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL) : url = "../ui/webform/frmDetalleExpedienteCivil.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL) : url = "../ui/webform/frmDetalleExpedienteDanosPlanta.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL) : url = "../ui/webform/frmDetalleExpedienteDanosPlanta.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION) : url = "../ui/webform/frmDetalleExpedienteConciliacion.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE) : url = "../ui/webform/frmDetalleExpedienteCivilArbitral.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) : url = "../ui/webform/frmDetalleExpedienteAdministrativo.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO) : url = "../ui/webform/frmDetalleExpedienteAdministrativoCoactivo.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../ui/webform/frmDetalleExpedienteAdministrativoCivilContencioso.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL) : url = "../ui/webform/frmDetalleExpedientePenal.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO) : url = "../ui/webform/frmDetalleExpedienteAdministrativoLaboral.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../ui/webform/frmDetalleExpedienteCivilContencioso_Laboral.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO) : url = "../ui/webform/frmDetalleExpedienteCivilLaboralAmparo.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL) : url = "../ui/webform/frmDetalleExpedienteLaboralJudicial.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO) : url = "../ui/webform/frmDetalleExpedienteTelecomunicacionesAdministrativo.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO) : url = "../ui/webform/frmDetalleExpedienteTelecomunicacionesCivilContencioso.aspx?"
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE) : url = "../ui/webform/frmDetalleExpedienteTelecomunicacionesArbitral.aspx?"
        End Select

        Return url
    End Function

    Public Shared Function FormarParametrosUrl(ByVal url As String, ByVal expec_iIdExpediente As Integer, ByVal agtec_iIdAreaGestion_TipoExpediente As Integer, ByVal expec_vNumeroExpediente As String) As String
        Dim ParamUrl As String = ""
        ParamUrl = ParamUrl & ConstantesWeb.KEYMODOPAGINA
        ParamUrl = ParamUrl & "=" & ConstantesWeb.ModoPagina.Modificar.ToString() & "&"
        ParamUrl = ParamUrl & Enumeradores.colExpediente.expec_iIdExpediente.ToString()
        ParamUrl = ParamUrl & "=" & expec_iIdExpediente.ToString() & "&"
        ParamUrl = ParamUrl & Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        ParamUrl = ParamUrl & "=" & agtec_iIdAreaGestion_TipoExpediente.ToString() & "&"
        ParamUrl = ParamUrl & Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()
        ParamUrl = ParamUrl & "=" & expec_vNumeroExpediente
        url = url & ParamUrl
        Return url
    End Function

    Public Shared Sub RegistrarJavaScriptEnHead(ByVal oPage As Page, ByVal NombreBloqueJava As String, ByVal CogidoDelBloqueJavaScript As String)
        Dim JsCadena As String = "<script language=""JavaScript"" type=""text/javascript"">" + Microsoft.VisualBasic.vbCrLf + CogidoDelBloqueJavaScript + Microsoft.VisualBasic.vbCrLf + "</script>"
        If (Not oPage.ClientScript.IsClientScriptBlockRegistered(NombreBloqueJava)) Then
            oPage.ClientScript.RegisterClientScriptBlock(oPage.GetType(), NombreBloqueJava, JsCadena)
        End If
    End Sub

    Public Shared Function ArchivoGrabarServidor(ByVal RutaGrabarNombreArchivo As String, ByVal Buffer As Byte()) As Integer
        Dim newFile As New System.IO.FileStream(RutaGrabarNombreArchivo, FileMode.Create)
        newFile.Write(Buffer, 0, Buffer.Length)
        newFile.Close()

        Return ConstantesWeb.VALORCONFIRMACIONREGISTRO

    End Function

    Public Shared Function ArchivoRetornarExtension(ByVal oHtmlInputFile As System.Web.UI.HtmlControls.HtmlInputFile) As String
        Dim strExtensionArchivo As String
        strExtensionArchivo = System.IO.Path.GetExtension(oHtmlInputFile.PostedFile.FileName)
        Return strExtensionArchivo

    End Function

    Public Shared Function ArchivoRetornarExtension(ByVal oHtmlInputFile As System.Web.UI.WebControls.FileUpload) As String
        Dim strExtensionArchivo As String
        strExtensionArchivo = System.IO.Path.GetExtension(oHtmlInputFile.PostedFile.FileName)
        Return strExtensionArchivo

    End Function

    Public Shared Function ArchivoRetornarNombre(ByVal oHtmlInputFile As System.Web.UI.WebControls.FileUpload) As String
        Dim strNombreArchivo As String
        strNombreArchivo = System.IO.Path.GetFileName(oHtmlInputFile.PostedFile.FileName)
        Return strNombreArchivo

    End Function

    Public Shared Function ArchivoRetornarBuffer(ByVal oHtmlInputFile As System.Web.UI.HtmlControls.HtmlInputFile) As Byte()
        Dim myFile As HttpPostedFile = oHtmlInputFile.PostedFile
        Dim nFileLen As Integer = myFile.ContentLength
        Dim myData() As Byte = New Byte(nFileLen) {}
        myFile.InputStream.Read(myData, 0, nFileLen)

        Return myData

    End Function

    Public Shared Function ArchivoRetornarBuffer(ByVal oHtmlInputFile As System.Web.UI.WebControls.FileUpload) As Byte()
        Dim myFile As HttpPostedFile = oHtmlInputFile.PostedFile
        Dim nFileLen As Integer = myFile.ContentLength
        Dim myData() As Byte = New Byte(nFileLen) {}
        myFile.InputStream.Read(myData, 0, nFileLen)

        Return myData

    End Function


    Public Shared Sub LlenaComboSeleccionItem(ByVal ControlCombo As DropDownList)
        Dim oListItem As New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorSeleccionar)
        ControlCombo.Items.Insert(0, oListItem)
    End Sub


    Public Shared Function RangoNumerosDataTable(ByVal intNumeroInicial As Integer, ByVal intNumeroFinal As Integer) As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdNumero"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "Numero"
        dtNew.Columns.Add(dcNew)

        Dim intNumero As Integer
        For intNumero = intNumeroInicial To intNumeroFinal
            drNew = dtNew.NewRow()
            drNew("IdNumero") = intNumero
            drNew("Numero") = intNumero
            dtNew.Rows.Add(drNew)
        Next
        Return dtNew

    End Function


    Public Shared Sub LlenarDepartamento(ByVal Combo As DropDownList, ByVal pdIdRegion As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDepartamentos(pdIdRegion)
        HelperWeb.LlenarCombo(Combo, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Combo)
    End Sub

    Public Shared Sub LlenarProvincia(ByVal Combo As DropDownList, ByVal pdIdDepartamento As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarProvincias(pdIdDepartamento)
        HelperWeb.LlenarCombo(Combo, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Combo)
    End Sub

    Public Shared Sub LlenarDistritos(ByVal Combo As DropDownList, ByVal pdIdDepartamento As String, ByVal pdIdProvincia As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDistritos(pdIdDepartamento, pdIdProvincia)
        HelperWeb.LlenarCombo(Combo, Enumeradores.colDistritos.vdisc_vIdDistrito.ToString(), Enumeradores.colDistritos.vdisc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Combo)
    End Sub

    Public Shared Sub LlenarRegiones(ByVal Combo As DropDownList)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarRegiones()
        HelperWeb.LlenarCombo(Combo, Enumeradores.colRegion.regic_vIdRegion.ToString(), Enumeradores.colRegion.regic_vNombre_Region.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Combo)
    End Sub

    'Public Shared Sub LlenarComboWebAnosPeriodo(ByVal intAnoInicial As Integer, ByVal intNumeroAnos As Integer, ByVal ControlComboDropDownList As DropDownList)
    '    Dim dt As DataTable = AnosDataTable(intAnoInicial, intNumeroAnos)
    '    Dim oListItem As ListItem
    '    ControlComboDropDownList.DataSource = dt
    '    ControlComboDropDownList.DataValueField = ConstantesWeb.GeneralColumnasTAnos.idAno.ToString()
    '    ControlComboDropDownList.DataTextField = ConstantesWeb.GeneralColumnasTAnos.NombreAno.ToString()
    '    ControlComboDropDownList.DataBind()
    '    oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
    '    ControlComboDropDownList.Items.Insert(0, oListItem)
    'End Sub

    'Public Shared Sub MesesLlenarComboWeb(ByVal ControlComboDropDownList As DropDownList)
    '    LlenarComboWebMesesPeriodo(ControlComboDropDownList)
    'End Sub

    'Public Shared Sub AnosLlenarComboWeb(ByVal intAnoInicial As Integer, ByVal intNumeroAnos As Integer, ByVal ControlComboDropDownList As DropDownList)
    '    LlenarComboWebAnosPeriodo(intAnoInicial, intNumeroAnos, ControlComboDropDownList)
    'End Sub

    Public Shared Function ObtenerFechaSistemaDateTime() As DateTime
        Dim fecha As Date = DateTime.Now
        Return fecha
    End Function

    'Public Shared Function ObtenerFechaSistemaNullableDateTime() As NullableDateTime
    '    Dim fecha As NullableDateTime = NullableDateTime.Parse(DateTime.Now)
    '    Return fecha
    'End Function

    'Public Shared Function LimpiarTexto(ByVal CadenaTexto As String) As String
    '    Return CadenaTexto.Replace("<", "(").ToString().Replace(">", ")").ToString().Replace(Chr(13) + Chr(10), " ").ToString().Replace("'", ",").ToString()
    'End Function

    Public Shared Function LimpiarTextoMantenerSaltoLinea(ByVal CadenaTexto As String) As String
        Return CadenaTexto.Replace("<", "(").ToString().Replace(">", ")").ToString().Replace(Chr(13) + Chr(10), "\r\n").Replace("'", "\'").Replace(Chr(9), "\t").ToString()
    End Function

    Public Shared Function UltimoDiaDelMes(ByVal intMes As Integer, ByVal intAno As Integer) As Integer
        Dim datMesSiguiente As DateTime
        datMesSiguiente = DateAdd("m", 1, DateSerial(intAno, intMes, Convert.ToInt32("01")))
        UltimoDiaDelMes = Day(DateAdd("d", -1, datMesSiguiente))
    End Function


#End Region

#Region "Remover Duplicados de un datatable"
    Public Shared Sub RemoverDuplicados(ByRef dt As DataTable, ByVal KeyColumns As System.Data.DataColumn())
        Dim IndiceFila As Integer = 0
        While IndiceFila < dt.Rows.Count - 1
            Dim FilasDuplicadas As DataRow() = EncontrarDuplicados(dt, IndiceFila, KeyColumns)
            If (FilasDuplicadas.Length > 0) Then
                Dim Fila As DataRow
                For Each Fila In FilasDuplicadas
                    dt.Rows.Remove(Fila)
                Next
            Else
                IndiceFila += 1
            End If
        End While
    End Sub
    Private Shared Function EncontrarDuplicados(ByVal dt As DataTable, ByVal Indice As Integer, ByVal KeyColumns As System.Data.DataColumn()) As DataRow()
        Dim contador As Integer
        Dim retorno As ArrayList = New ArrayList
        Dim FilaFuente As DataRow = dt.Rows(Indice)
        For contador = Indice + 1 To dt.Rows.Count - 1 Step 1
            Dim FilaObjetivo As DataRow = dt.Rows(contador)
            If EsDuplicado(FilaFuente, FilaObjetivo, KeyColumns) Then
                retorno.Add(FilaObjetivo)
            End If
        Next
        Return CType(retorno.ToArray(GetType(DataRow)), DataRow())
    End Function
    Private Shared Function EsDuplicado(ByVal FilaFuente As DataRow, ByVal FilaObjetivo As DataRow, ByVal KeyColumns As System.Data.DataColumn()) As Boolean
        Dim retorno As Boolean = True
        Dim columna As DataColumn
        For Each columna In KeyColumns
            retorno = (retorno And FilaFuente(columna.ColumnName).Equals(FilaObjetivo(columna.ColumnName)))
            If retorno = False Then
                Exit For
            End If
        Next
        Return retorno
    End Function
#End Region


#Region "Funciones Ajax"

    Public Shared Sub Ajax_cargarCombo(ByVal idComboFormulario As String, ByVal nombrePagina As String, ByVal Pagina As System.Web.UI.Page, ByVal nombreMetodoAjax As String, ByVal nombreCampoValue As String, ByVal nombreCampoText As String)
        Dim Salto As String = Microsoft.VisualBasic.vbCrLf
        Dim JsCadena As String ' "function CerrarVentana()" + Salto + "{window.close();}"
        'HelperWeb.RegistrarJavaScriptEnHead(Me, "JsCerraVentana", JsCadena)
        Dim nombreMetodoJavaScript As String = nombreMetodoAjax.ToString().Trim() '"cargarCombo_" + idComboFormulario.ToString()
        JsCadena = ""
        JsCadena += "function " + nombreMetodoJavaScript + "()" + Salto
        JsCadena += "{" + Salto
        JsCadena += nombrePagina.Trim() + "." + nombreMetodoAjax.ToString().Trim() + "(" + nombreMetodoJavaScript + "_callback);" + Salto
        JsCadena += "}" + Salto
        JsCadena += "function " + nombreMetodoJavaScript + "_callback(res)" + Salto
        JsCadena += "{" + Salto
        JsCadena += " for( i=0; i<res.value.Rows.length; i++) " + Salto
        JsCadena += "    {" + Salto
        JsCadena += "    var oOption = document.createElement('OPTION');" + Salto
        JsCadena += "    document.forms[0].elements['" + idComboFormulario + "'].options.add(oOption); " + Salto
        JsCadena += "    oOption.value = res.value.Rows[i]." + nombreCampoValue.Trim() + ";" + Salto
        JsCadena += "    oOption.innerText = res.value.Rows[i]." + nombreCampoText.Trim() + ";" + Salto
        JsCadena += "    }" + Salto
        JsCadena += "}" + Salto
        HelperWeb.RegistrarJavaScriptEnHead(Pagina, "JsAjax", JsCadena)

    End Sub
#End Region

    Public Shared Function ExpedienteCoactivoAsociado(ByVal expec_iIdExpediente As Integer) As String
        Dim oExpediente As New BeExpediente
        Dim NumExpAsoc As String = ""
        NumExpAsoc = oExpediente.DetalleCoactivo(expec_iIdExpediente)
        Return NumExpAsoc
    End Function

    Public Shared Function ChequeandoEstadoAsesores(ByRef dtAsesores As DataTable) As DataTable
        Dim ContFilas As Integer = 1
        Dim dwAsesores As New DataView
        dwAsesores.Table = dtAsesores
        dwAsesores.Sort = Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString() & " Desc"
        dtAsesores = dwAsesores.ToTable
        For Each fila As DataRow In dtAsesores.Rows
            If ContFilas = 1 Then
                fila.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()) = Convert.ToInt32(Enumeradores.TablaEstadoAsesor.AsesorActivo) 'Asesor Activo
            Else
                fila.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()) = Convert.ToInt32(Enumeradores.TablaEstadoAsesor.AsesorCesado) 'Asesor cesado
            End If
            ContFilas += 1
        Next

        Return dtAsesores
    End Function

    Public Shared Function ExisteLitigante(ByVal dtDemandantes As DataTable, ByVal dtDemandados As DataTable, ByVal iIdExpediente As Integer, ByVal iDPersonaEmpleado As Integer) As Boolean
        Dim Filtro As String
        Filtro = Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString() & "='" & iIdExpediente.ToString() & "'"
        Filtro = Filtro & " And "
        Filtro = Filtro & Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & "='" & iDPersonaEmpleado.ToString() & "'"

        Dim Existe As Boolean = False
        Dim RetornoSelect As DataRow()
        If Not (dtDemandantes Is Nothing) Then
            RetornoSelect = dtDemandantes.Select(Filtro)
            If RetornoSelect.Length > 0 Then
                Existe = True
            Else
                'Busca En Demandados
                If Not (dtDemandados Is Nothing) Then
                    RetornoSelect = dtDemandados.Select(Filtro)
                    If RetornoSelect.Length > 0 Then
                        Existe = True
                    End If
                End If
            End If
        End If

        Return Existe
    End Function

    Public Shared Function RutaActualClase(ByVal oPage As Page) As String
        Dim strFisica As String = oPage.Request.PhysicalPath
        Dim NombreClase As String = oPage.AppRelativeVirtualPath.Replace(oPage.AppRelativeTemplateSourceDirectory, "")
        strFisica = strFisica.Replace(NombreClase, "")
        Return strFisica
    End Function

    Public Shared Function AbrirVentanaWinPopup(ByVal pagina As String, ByVal ancho As Integer, ByVal alto As Integer, ByVal scrollBars As Boolean) As String
        Dim Cadena As String = "window.open('" + pagina + "','miwin','Width=" + ancho.ToString() + ",Height=" + alto.ToString() + ",scrollbars="
        If scrollBars = True Then
            Cadena += "yes"
        Else
            Cadena += "no"
        End If
        Cadena += ",screenX=50, screenY=50,top=80,left=90'); "
        Cadena = "var ventana = " + Cadena
        Cadena = Cadena + " ventana.opener=self;  ventana.focus(); return "
        Cadena += "false; "
        Return Cadena
    End Function

    Public Shared Sub ComboLlenarDatosSiNo(ByVal oCombo As DropDownList)
        oCombo.Items.Clear()
        Dim oItem As ListItem
        oItem = New ListItem("SI", "1")
        oCombo.Items.Add(oItem)
        oItem = New ListItem("NO", "2")
        oCombo.Items.Add(oItem)
    End Sub

    Public Shared Sub ComboLlenarDatosNumeroDependencia(ByVal oCombo As DropDownList)
        oCombo.Items.Clear()
        Dim i As Integer = 0
        Dim vItemValor As String = ConstantesWeb.VACIO
        Dim oListItem As ListItem

        For i = 0 To 40
            If i.ToString.Length > 1 Then
                vItemValor = i.ToString()
            Else
                vItemValor = ConstantesWeb.ValorConstanteCero.ToString() + i.ToString()
            End If
            oListItem = New ListItem(vItemValor, vItemValor)
            oCombo.Items.Add(oListItem)
        Next
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString())
        oCombo.Items.Insert(0, oListItem)
    End Sub

    Public Shared Sub ComboLlenarDatosResultadoProcesal(ByVal oCombo As DropDownList)
        oCombo.Items.Clear()
        Dim oListItem As ListItem
        oListItem = New ListItem("POSITIVO", "1")
        oCombo.Items.Add(oListItem)
        oListItem = New ListItem("NEGATIVO", "2")
        oCombo.Items.Add(oListItem)

        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString())
        oCombo.Items.Insert(0, oListItem)
    End Sub

    Public Shared Sub LlenarCombo(ByVal pddlCombo As DropDownList, ByVal pstrCampoValor As String, ByVal pstrCampoMostrar As String, ByVal dt As DataTable)
        pddlCombo.Items.Clear()
        If Not dt Is Nothing Then
            pddlCombo.DataTextField = pstrCampoMostrar
            pddlCombo.DataValueField = pstrCampoValor
            pddlCombo.ToolTip = pstrCampoValor
            pddlCombo.DataSource = dt
        End If
        pddlCombo.DataBind()
    End Sub

    Public Shared Sub LlenarRadioTablaTablas(ByVal Combo As RadioButtonList, ByVal tablc_iIdTablaCodigo As Integer)
        Combo.Items.Clear()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oBeTablaTablas.ListarTablaTablas(tablc_iIdTablaCodigo, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.VACIO.ToString())
        If (Not dt Is Nothing) Then
            Combo.DataSource = dt
            Combo.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
            Combo.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        End If
        Combo.DataBind()
        dt = Nothing
    End Sub

    Public Shared Sub LlenarComboTablaTablas(ByVal Combo As DropDownList, ByVal tablc_iIdTablaCodigo As Integer)
        Combo.Items.Clear()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oBeTablaTablas.ListarTablaTablas(tablc_iIdTablaCodigo, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.VACIO.ToString())
        If (Not dt Is Nothing) Then
            Combo.DataSource = dt
            Combo.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
            Combo.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        End If
        Combo.DataBind()
        dt = Nothing
    End Sub

    Public Shared Function JsAbrirReporteFrameWeb(ByVal UrlPagina As String, ByVal widthRpt As String, ByVal heightRpt As String) As String
        Return "<iframe src='" + UrlPagina + "' width=" + widthRpt + " height=" + heightRpt + " scrolling='no' frameborder='no' style='width:" + widthRpt + " height:" + heightRpt + "'></iframe> <inoframes > </inoframes>"
    End Function

    Public Shared Function Aleatorio() As Integer
        Static iRandom As New System.Random
        Return iRandom.Next(1, 999999999 + 1)
    End Function

    Public Shared Function Aleatorio(ByVal low As Int32, ByVal high As Int32) As Integer
        Static iRandom As New System.Random
        Return iRandom.Next(low, high + 1)
    End Function

#Region "Nuevos Metodos"
    Public Shared Sub RefresRegistrarJS_PaginaPadreComandoBoton(ByVal oBotonRefrescar As System.Web.UI.WebControls.Button)
        oBotonRefrescar.Width = Unit.Pixel(0)
        oBotonRefrescar.Height = Unit.Pixel(0)

        Dim NombreMetodoJsRefrescar As String = oBotonRefrescar.ClientID '"ActulizarSeccionListadoSeguimientoExpediente"
        Dim JsActua As String = "    function " + NombreMetodoJsRefrescar + "()" + ConstantesWeb.SaltoLinea
        JsActua += "    {" + ConstantesWeb.SaltoLinea
        JsActua += "         __doPostBack('" + oBotonRefrescar.UniqueID + "','');" + ConstantesWeb.SaltoLinea
        JsActua += "    }" + ConstantesWeb.SaltoLinea

        HelperWeb.RegistrarJavaScriptEnHead(oBotonRefrescar.Page, NombreMetodoJsRefrescar, JsActua)

    End Sub

    Public Shared Sub RefresRegistrarJS_PaginaPadreComandoBotonAjax(ByVal oBotonRefrescar As System.Web.UI.WebControls.Button)
        oBotonRefrescar.Width = Unit.Pixel(0)
        oBotonRefrescar.Height = Unit.Pixel(0)

        Dim NombreMetodoJsRefrescar As String = oBotonRefrescar.ClientID '"ActulizarSeccionListadoSeguimientoExpediente"
        Dim JsActua As String = "    function " + NombreMetodoJsRefrescar + "()" + ConstantesWeb.SaltoLinea
        JsActua += "    {" + ConstantesWeb.SaltoLinea
        JsActua += "        if(document.getElementById('" + oBotonRefrescar.UniqueID + "'))" + ConstantesWeb.SaltoLinea
        JsActua += "        {" + ConstantesWeb.SaltoLinea
        JsActua += "            __doPostBack('" + oBotonRefrescar.UniqueID + "','');" + ConstantesWeb.SaltoLinea
        JsActua += "        }" + ConstantesWeb.SaltoLinea
        JsActua += "        return false; " + ConstantesWeb.SaltoLinea
        JsActua += "    }" + ConstantesWeb.SaltoLinea

        NetAjax.JsLanzarExecutarScriptRecargarPagina(oBotonRefrescar.Page, NombreMetodoJsRefrescar, JsActua, True)

    End Sub

    Public Shared Sub RefresRegistrarJS_PaginaPopupComandoBoton(ByVal oPage As System.Web.UI.Page)
        RefresRegistrarJS_PaginaPopupComandoBoton(oPage, "Los datos se grabaron con Exito")
    End Sub

    Public Shared Sub RefresRegistrarJS_PaginaPopupComandoBoton(ByVal oPage As System.Web.UI.Page, ByVal MiMensaje As String)
        Dim strNombreMetodoActualizar As String = RefresRetornarJS_FunccionRefresPaginaPadre(oPage) 'Convert.ToString(Me.Page.Request.Params("BtnfuncionControl")) '"ActulizarSeccionListadoSeguimientoExpediente"
        Dim JsActua As String = "function " + strNombreMetodoActualizar.Replace(";", "") + ConstantesWeb.SaltoLinea
        JsActua += "{" + ConstantesWeb.SaltoLinea
        JsActua += "  window.opener." + strNombreMetodoActualizar + ConstantesWeb.SaltoLinea
        If (MiMensaje.Length > 0) Then
            JsActua += "  alert('" + MiMensaje + "');" + ConstantesWeb.SaltoLinea
        End If
        JsActua += "  window.close();" + ConstantesWeb.SaltoLinea
        JsActua += "}" + ConstantesWeb.SaltoLinea
        HelperWeb.RegistrarJavaScriptEnHead(oPage, strNombreMetodoActualizar.Replace(";", ""), JsActua)
    End Sub

    Public Shared Function RefresRetornarUrlParcial_AbrirPaginaPopup(ByVal oPage As System.Web.UI.Page, ByVal RutaNombreFormulario As String, ByVal oBotonRefrescar As System.Web.UI.WebControls.Button, ByVal ModoPagina As ConstantesWeb.ModoPagina) As String
        Dim Url As String = RutaNombreFormulario + ConstantesWeb.SignoINTERROGACION + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ModoPagina.ToString()
        Url += ConstantesWeb.SignoAMPERSON + ConstantesWeb.KeyRefresPaginaParametro + ConstantesWeb.SignoIGUAL + oBotonRefrescar.ClientID

        Return Url

    End Function

    Public Shared Function RefresRetornarJS_FunccionRefresPaginaPadre(ByVal oPage As System.Web.UI.Page) As String
        Dim str As String = ""
        If Not (oPage.Request.Params(ConstantesWeb.KeyRefresPaginaParametro) Is Nothing) Then
            str = Convert.ToString(oPage.Request.Params(ConstantesWeb.KeyRefresPaginaParametro))
            str += "(); "
        End If

        Return str

    End Function

    Public Shared Function AddItemListBoxSeleccionarLocalidad(ByVal oLista As ListBox) As Integer
        Dim Item As ListItem = SessionEnviarItemSeleccionarLocalidad
        Dim retorno As Integer = 0
        If Not (Item Is Nothing) Then
            Dim oListItem As ListItem = oLista.Items.FindByValue(Item.Value)
            If (oListItem Is Nothing) Then
                oLista.Items.Add(Item)
                retorno = 1
            Else
                retorno = -1
            End If
            SessionEnviarItemSeleccionarLocalidad = Nothing
        End If
        Return retorno

    End Function

    Public Shared Property SessionEnviarItemSeleccionarLocalidad() As ListItem
        Get
            Dim Item As ListItem = Nothing
            If Not (HttpContext.Current.Session(ConstantesWeb.KEYSesionSeleccionarRegionDepartProvLocalidad) Is Nothing) Then
                Item = CType(HttpContext.Current.Session(ConstantesWeb.KEYSesionSeleccionarRegionDepartProvLocalidad), ListItem)
            End If
            Return Item
        End Get
        Set(ByVal value As ListItem)
            HttpContext.Current.Session(ConstantesWeb.KEYSesionSeleccionarRegionDepartProvLocalidad) = value
        End Set
    End Property

    Public Shared Property SessionPasarelaObjetoEntreComponentesWebControl() As Object
        Get
            If Not (HttpContext.Current.Session(ConstantesWeb.KEYSesionPasarelaObjetoEntreComponentesWebControl) Is Nothing) Then
                Return HttpContext.Current.Session(ConstantesWeb.KEYSesionPasarelaObjetoEntreComponentesWebControl)
            End If
            Return Nothing
        End Get
        Set(ByVal value As Object)
            HttpContext.Current.Session(ConstantesWeb.KEYSesionPasarelaObjetoEntreComponentesWebControl) = value
        End Set
    End Property


    Private Shared Function ListarPeriodos(ByVal PeriodoInicial As Integer, ByVal PeriodoFinal As Integer, ByVal OrdenadoDecendente As Boolean) As ArrayList
        Dim oList As New ArrayList
        If (OrdenadoDecendente = True) Then
            Do While PeriodoFinal >= PeriodoInicial
                oList.Add(PeriodoFinal)
                PeriodoFinal = PeriodoFinal - 1
            Loop
        Else
            Do While PeriodoFinal >= PeriodoInicial
                oList.Add(PeriodoInicial)
                PeriodoInicial = PeriodoInicial + 1
            Loop
        End If

        Return oList
    End Function

    Public Shared Sub LlenarComboPeriodos(ByVal ControlCombo As DropDownList, ByVal PeriodoInicial As Integer, ByVal PeriodoFinal As Integer, ByVal OrdenadoDecendente As Boolean)
        ControlCombo.DataSource = ListarPeriodos(PeriodoInicial, PeriodoFinal, OrdenadoDecendente)
        ControlCombo.DataBind()

    End Sub

    Public Shared Function MinutosDataTable() As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdMinuto"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "varMinutos"
        dtNew.Columns.Add(dcNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 1
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 2
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "05"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 3
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "10"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 4
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "15"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 5
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "20"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 6
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "25"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 7
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "30"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 8
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "35"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 9
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "40"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 10
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "45"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 11
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "50"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()) = 12
        drNew(ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()) = "55"
        dtNew.Rows.Add(drNew)

        Return dtNew

    End Function

    Public Shared Function HorasDataTable() As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdHora"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "varHora"
        dtNew.Columns.Add(dcNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 24
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "00:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 1
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "01:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 2
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "02:00"
        dtNew.Rows.Add(drNew)
        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 3
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "03:00"
        dtNew.Rows.Add(drNew)
        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 4
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "04:00"
        dtNew.Rows.Add(drNew)
        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 5
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "05:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 6
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "06:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 7
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "07:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 8
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "08:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 9
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "09:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 10
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "10:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 11
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "11:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 12
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "12:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 13
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "13:00"

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 14
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "14:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 15
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "15:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 16
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "16:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 17
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "17:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 18
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "18:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 19
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "19:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 20
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "20:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 21
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "21:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 22
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "22:00"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()) = 23
        drNew(ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()) = "23:00"
        dtNew.Rows.Add(drNew)

        Return dtNew

    End Function

    Public Shared Function MesesDataTable() As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdMes"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "NombreMes"
        dtNew.Columns.Add(dcNew)

        drNew = dtNew.NewRow()

        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 1
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "ENERO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 2
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "FEBRERO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 3
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "MARZO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 4
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "ABRIL"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 5
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "MAYO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 6
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "JUNIO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 7
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "JULIO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 8
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "AGOSTO"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 9
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "SETIEMBRE"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 10
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "OCTUBRE"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 11
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "NOVIEMBRE"
        dtNew.Rows.Add(drNew)

        drNew = dtNew.NewRow()
        drNew(ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()) = 12
        drNew(ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()) = "DICIEMBRE"
        dtNew.Rows.Add(drNew)

        Return dtNew

    End Function

    Public Shared Function DiasDataTable() As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow
        Dim intIndice As Integer
        intIndice = ConstantesWeb.ValorConstanteUno
        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdDia"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "NombreDia"
        dtNew.Columns.Add(dcNew)

        For intIndice = ConstantesWeb.ValorConstanteUno To 31
            drNew = dtNew.NewRow()
            drNew(ConstantesWeb.GeneralColumnasTDias.IdDia.ToString()) = intIndice
            drNew(ConstantesWeb.GeneralColumnasTDias.NombreDia.ToString()) = Convert.ToString(intIndice)
            dtNew.Rows.Add(drNew)
        Next

        Return dtNew

    End Function

    Public Shared Function AnosDataTable(ByVal intAnoInicial As Integer, ByVal intNumeroAnos As Integer) As DataTable

        Dim dtNew As New DataTable("dtNew")
        Dim dcNew As DataColumn
        Dim drNew As DataRow

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.Int32")
        dcNew.ColumnName = "IdAno"
        dtNew.Columns.Add(dcNew)

        dcNew = New DataColumn
        dcNew.DataType = System.Type.GetType("System.String")
        dcNew.ColumnName = "NombreAno"
        dtNew.Columns.Add(dcNew)

        Dim intAno As Integer
        For intAno = intAnoInicial To intAnoInicial + intNumeroAnos
            drNew = dtNew.NewRow()
            drNew(ConstantesWeb.GeneralColumnasTAnos.idAno.ToString()) = intAno
            drNew(ConstantesWeb.GeneralColumnasTAnos.NombreAno.ToString()) = intAno
            dtNew.Rows.Add(drNew)
        Next
        Return dtNew

    End Function

    Public Shared Sub LlenarComboHoras(ByVal ControlComboDropDownList As DropDownList)
        Dim dt As DataTable = HorasDataTable()
        ControlComboDropDownList.DataSource = dt
        ControlComboDropDownList.DataValueField = ConstantesWeb.GeneralColumnasTHoras.IdHora.ToString()
        ControlComboDropDownList.DataTextField = ConstantesWeb.GeneralColumnasTHoras.varHora.ToString()
        ControlComboDropDownList.DataBind()
    End Sub

    Public Shared Sub LlenarComboMinutos(ByVal ControlComboDropDownList As DropDownList)
        Dim dt As DataTable = MinutosDataTable()
        ControlComboDropDownList.DataSource = dt
        ControlComboDropDownList.DataValueField = ConstantesWeb.GeneralColumnasTMinutos.IdMinuto.ToString()
        ControlComboDropDownList.DataTextField = ConstantesWeb.GeneralColumnasTMinutos.varMinutos.ToString()
        ControlComboDropDownList.DataBind()
    End Sub

    Public Shared Sub LlenarComboWebMesesPeriodo(ByVal ControlComboDropDownList As DropDownList)
        Dim dt As DataTable = MesesDataTable()
        ControlComboDropDownList.DataSource = dt
        ControlComboDropDownList.DataValueField = ConstantesWeb.GeneralColumnasTMeses.idMes.ToString()
        ControlComboDropDownList.DataTextField = ConstantesWeb.GeneralColumnasTMeses.NombreMes.ToString()
        ControlComboDropDownList.DataBind()

    End Sub

    Public Shared Sub LlenarComboWebAnosPeriodo(ByVal intAnoInicial As Integer, ByVal intNumeroAnos As Integer, ByVal ControlComboDropDownList As DropDownList)
        Dim dt As DataTable = AnosDataTable(intAnoInicial, intNumeroAnos)
        Dim oListItem As ListItem
        ControlComboDropDownList.DataSource = dt
        ControlComboDropDownList.DataValueField = ConstantesWeb.GeneralColumnasTAnos.idAno.ToString()
        ControlComboDropDownList.DataTextField = ConstantesWeb.GeneralColumnasTAnos.NombreAno.ToString()
        ControlComboDropDownList.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        ControlComboDropDownList.Items.Insert(0, oListItem)
    End Sub

    Public Shared Sub MesesLlenarComboWeb(ByVal ControlComboDropDownList As DropDownList)
        LlenarComboWebMesesPeriodo(ControlComboDropDownList)
    End Sub

    Public Shared Sub AnosLlenarComboWeb(ByVal intAnoInicial As Integer, ByVal intNumeroAnos As Integer, ByVal ControlComboDropDownList As DropDownList)
        LlenarComboWebAnosPeriodo(intAnoInicial, intNumeroAnos, ControlComboDropDownList)
    End Sub

    Public Shared Function CadenaConcatenada(ByVal oLista As ListBox) As String
        Dim Ubigeo As String = Nothing
        Dim cadenasUbigeo As String = Nothing

        If oLista.Items.Count = 0 Then
            Ubigeo = Nothing
        Else
            For i As Integer = 0 To oLista.Items.Count - 1
                Ubigeo += oLista.Items(i).Value + "@"
            Next
            cadenasUbigeo = Mid(Ubigeo, 1, Ubigeo.Length - 1)
        End If

        Return cadenasUbigeo

    End Function

    Public Shared Function CadenaConcatenada(ByVal oLista As ListBox, ByVal strCaracter As String) As String
        Dim Cadena As String = Nothing

        If oLista.Items.Count > 0 Then
            If oLista.Items.Count > 0 Then
                For x As Integer = 0 To oLista.Items.Count - 1
                    Cadena += oLista.Items(x).Text + Space(2) + strCaracter
                Next
                Cadena = Mid(Cadena, 1, Cadena.Length - 1)
            End If
        Else
            Cadena = ConstantesWeb.TextoTodos
        End If

        Return Cadena
    End Function

    Public Shared Function RutaReportService() As String
        Dim strRuta As String = System.Configuration.ConfigurationManager.AppSettings("RutaReportServiceSILMAX").ToString()
        Return strRuta
    End Function

    'Public Shared Sub MostrarMicrosoftReporte(ByVal oReportViewer As Microsoft.Reporting.WebForms.ReportViewer, ByVal NombreReporte As String, ByVal nombreData As String, ByVal dtDataSourceValue As System.Data.DataTable)
    '    oReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
    '    oReportViewer.Reset()
    '    oReportViewer.LocalReport.DataSources.Clear()
    '    Try
    '        Dim strRuta As String = RutaReportService()
    '        'If (strRuta.IndexOf("/") > 0) OrElse (strRuta.IndexOf("\") > 0) Then
    '        'End If
    '        oReportViewer.LocalReport.ReportPath = strRuta + NombreReporte
    '        Dim Newds As New Microsoft.Reporting.WebForms.ReportDataSource(nombreData, dtDataSourceValue)
    '        oReportViewer.LocalReport.DataSources.Add(Newds)
    '        oReportViewer.DataBind()
    '        oReportViewer.LocalReport.Refresh()
    '        oReportViewer.Visible = True

    '    Catch ex As Exception
    '        oReportViewer.Visible = False
    '        Throw ex
    '    End Try

    'End Sub

    Public Shared Sub MostrarMicrosoftReporte(ByVal oReportViewer As Microsoft.Reporting.WebForms.ReportViewer, ByVal NombreReporte As String, ByVal NombreDataSet As String, ByVal ParamArray dtDataSourceValue() As System.Data.DataTable)
        oReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        oReportViewer.Reset()
        oReportViewer.LocalReport.DataSources.Clear()

        Try
            Dim strRuta As String = RutaReportService()
            'If (strRuta.IndexOf("/") > 0) OrElse (strRuta.IndexOf("\") > 0) Then
            'End If
            oReportViewer.LocalReport.ReportPath = strRuta + NombreReporte
            If (Not (dtDataSourceValue Is Nothing)) AndAlso (dtDataSourceValue.Length > 0) Then
                Dim Newds As Microsoft.Reporting.WebForms.ReportDataSource = Nothing
                For Each dt As DataTable In dtDataSourceValue
                    Newds = Nothing
                    If Not (dt Is Nothing) Then
                        Newds = New Microsoft.Reporting.WebForms.ReportDataSource(NombreDataSet + "_" + dt.TableName, dt)
                        oReportViewer.LocalReport.DataSources.Add(Newds)
                    End If
                Next
                oReportViewer.DataBind()
                oReportViewer.LocalReport.Refresh()
                oReportViewer.Visible = True
            Else
                oReportViewer.Visible = False
            End If

        Catch ex As Exception
            oReportViewer.Visible = False
            Throw ex
        End Try
    End Sub

    Public Shared Sub MostrarMensajeErrorAplicacionWeb(ByVal oLiteral As System.Web.UI.WebControls.Literal, ByVal oException As System.Exception)
        Dim CodTipoMensaje As String = System.Configuration.ConfigurationManager.AppSettings("CodigoTipoLanzamientoMensajeErrorWeb").ToString()
        If (CodTipoMensaje = "1") Then
            oLiteral.Text = HelperWeb.JsMensajeAlert("Se produjo un error en el Servidor")
        Else
            Dim strMensaje As String = oException.Message.Replace("'", """")
            If (strMensaje.Length > 512) Then
                strMensaje.Substring(0, 512)
            End If
            oLiteral.Text = HelperWeb.JsMensajeAlert(strMensaje)
        End If
    End Sub

    Public Shared Sub MostrarMensajeErrorAplicacionWeb_Ajax(ByVal oPage As System.Web.UI.Page, ByVal oException As System.Exception)
        Dim CodTipoMensaje As String = System.Configuration.ConfigurationManager.AppSettings("CodigoTipoLanzamientoMensajeErrorWeb").ToString()
        If (CodTipoMensaje = "1") Then
            NetAjax.JsMensajeAlert(oPage, "Se produjo un error en el Servidor", ConstantesWeb.MensajeNombre)
        Else
            Dim strMensaje As String = oException.Message.Replace("'", """")
            If (strMensaje.Length > 512) Then
                strMensaje.Substring(0, 512)
            End If
            NetAjax.JsMensajeAlert(oPage, strMensaje, ConstantesWeb.MensajeNombre)
        End If
    End Sub

#End Region

#Region "Variables de Inicio de Session - SEGURIDAD"
    Public Shared Function CuIdUsuarioInicioSession() As Integer
        Dim oWebPaginaBase As New WebPaginaBase
        Dim IdUsuario As Integer = oWebPaginaBase.PAG_IdUsuario_InicioSesion
        Return IdUsuario
    End Function

    Public Enum AccionesOpcion
        AGREGAR_FRACCIONAMIENTO = 107
        DESARCHIVAR_EXPEDIENTE = 105
        ELIMINAR_DELITO = 143
        ELIMINAR_ACTO_PROCESAL = 137
        ELIMINAR_EGRESO = 134
        ELIMINAR_EXCEPCION = 115
        ELIMINAR_GARANTIA = 111
        ELIMINAR_HONORARIOS_ESPECIALES = 128
        ELIMINAR_INGRESO = 131
        ELIMINAR_INGRESOS_COBROS = 146
        ELIMINAR_MEDIDACAUTELAR = 126
        ELIMINAR_PRETENCION = 121
        ELIMINAR_PROVICION = 119
        ELIMINAR_RESOLUCION = 140
        ELIMINAR_SEGUIMEINTO = 117
        ELIMINAR_EXPEDIENTE = 103
        GRABAR_DATOS_COMUNES = 104
        MODIFICAR_PRETENCION = 122
        MODIFICAR_DELITO = 144
        MODIFICAR_ACTOPROCESAL = 138
        MODIFICAR_EGRESO = 135
        MODIFICAR_EXCEPCION = 114
        MODIFICAR_GARANTIA = 112
        MODIFICAR_HONORARIOS_ESPECIALES = 129
        MODIFICAR_INGRESO = 132
        MODIFICAR_INGRESOS_COBROS = 147
        MODIFICAR_MEDIDA_CAUTELAR = 125
        MODIFICAR_PROVICIONAR = 120
        MODIFICAR_RESOLUCION = 141
        MODIFICAR_SEGUIMIENTO = 118
        MODIFICAR_EXPEDIENTE = 102
        NUEV0_RESOLUCION = 139
        NUEVO_DELITO = 142
        NUEVO_ACTOPROCESAL = 136
        NUEVO_EGRESO = 133
        NUEVO_EXCEPCION = 113
        NUEVO_GARANTIA = 110
        NUEVO_HONORARIOS_ESPECIALES = 127
        NUEVO_INGRESO = 130
        NUEVO_INGRESOS_COBROS = 145
        NUEVO_MEDIDACAUTELAR = 124
        NUEVO_PRETENCION = 123
        NUEVO_SEGUIMIENTO = 116
        NUEVO_EXPEDIENTE = 101
        PasarExpedientea_ExpedienteCivil = 109
        RESOLUCION_ACTOS_PROCESALES = 108
        VER_ELIMINADOS_EXPEDIENTES = 106
    End Enum

    Public Shared Function ListarAccionesPorOpcionPorPerfil(ByVal oPage As System.Web.UI.Page) As DataTable
        Dim strNombrePagina As String = oPage.AppRelativeVirtualPath.Replace(oPage.AppRelativeTemplateSourceDirectory, "")
        Dim IdUsuario As Integer = CuIdUsuarioInicioSession()
        Dim XmlSeg As New xmlSeguridadIntegral
        Dim dt As DataTable = XmlSeg.ListarAccionesPorOpcionPorPerfil(IdUsuario, strNombrePagina)

        Return dt

    End Function

    Public Shared Function ValidarAccionControlPorOpcion(ByVal EnumAccionesOpcion As AccionesOpcion, ByVal dtAccionesPorOpcionPorPerfil As DataTable) As Boolean
        Dim retorno As Boolean = False
        If ((dtAccionesPorOpcionPorPerfil Is Nothing) OrElse (dtAccionesPorOpcionPorPerfil.Rows.Count = 0)) Then
            Return retorno
        End If

        Dim strFiltro As String = "accic_vCodigoAccion = '" + Convert.ToInt32(EnumAccionesOpcion).ToString() + "'"
        Dim dw As DataView = dtAccionesPorOpcionPorPerfil.DefaultView
        dw.RowFilter = strFiltro
        If (dw.Count > 0) Then
            retorno = True
        End If
        dw.RowFilter = ""

        Return retorno

    End Function

    Public Shared Sub ValidarAccionControlPorOpcionEstablecerControl(ByVal oControl As System.Web.UI.Control, ByVal EnumAccionesOpcion As AccionesOpcion, ByVal dtAccionesPorOpcionPorPerfil As DataTable)
        Dim retorno As Boolean = ValidarAccionControlPorOpcion(EnumAccionesOpcion, dtAccionesPorOpcionPorPerfil)
        If (retorno = True) Then
            oControl.Visible = True
        Else
            oControl.Visible = False
        End If
    End Sub

    Public Shared Sub ValidarControlAcccionVisivbilidad(ByVal oControlValidar As System.Web.UI.Control, ByVal oControlReferencia As System.Web.UI.Control)
        oControlValidar.Visible = oControlReferencia.Visible
    End Sub

    Public Shared Sub ValidarGridViewVisibilidadColum(ByVal sender As Object, ByVal IndexColumValidar As Integer, ByVal oControlReferencia As System.Web.UI.Control)
        CType(sender, GridView).Columns(IndexColumValidar).Visible = oControlReferencia.Visible
    End Sub

    Public Shared Sub HacerControlesAccionNoVisibles(ByVal ParamArray oControl() As System.Web.UI.Control)
        If (Not (oControl Is Nothing)) AndAlso (oControl.Length > 0) Then
            For I As Integer = 0 To (oControl.Length - 1)
                oControl(I).Visible = False
            Next
        End If
    End Sub

    Public Shared Function AsignacionLlenarComboAreasGestion(ByVal oCombo As System.Web.UI.WebControls.DropDownList, ByVal iCodigoTipoExpeditente As Integer)
        Dim retorno As Integer = 0
        oCombo.Items.Clear()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.ListarAreaGestion_Por_TipoExpediente(iCodigoTipoExpeditente)
        If Not (dt Is Nothing) Then
            Dim oSG As New xmlSeguridadIntegral
            Dim IdUsuario As Integer = CuIdUsuarioInicioSession()
            Dim dtAsignacion As DataTable = oSG.ListarAreaAsignadasPorUsuario(IdUsuario)

            If Not (dtAsignacion Is Nothing) Then
                Dim oListItemGeneric As New System.Collections.Generic.List(Of ListItem)
                For Each dr As DataRow In dtAsignacion.Rows
                    Dim tablc_iIdCodigoAreaGestion As Integer = Convert.ToInt32(dr("vCodigoSistemaAsignacion"))
                    Dim strFiltro As String = "tablc_iIdCodigoAreaGestion=" + tablc_iIdCodigoAreaGestion.ToString()
                    Dim dw As DataView = dt.DefaultView
                    dw.RowFilter = strFiltro
                    If (dw.Count > 0) Then
                        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(dw(0)("agtec_iIdAreaGestion_TipoExpediente"))
                        Dim vDescripcionArea As String = Convert.ToString(dw(0)("vDescripcionArea"))
                        Dim oItem As New ListItem(vDescripcionArea, agtec_iIdAreaGestion_TipoExpediente.ToString())
                        oListItemGeneric.Add(oItem)
                        oItem = Nothing
                    End If
                    dw.RowFilter = ""
                Next
                If (oListItemGeneric.Count > 0) Then
                    oCombo.Items.AddRange(oListItemGeneric.ToArray())
                End If

            End If

        End If

        retorno = oCombo.Items.Count

        Return retorno

    End Function

    Public Shared Function AsignacionLlenarComboAreasGestion(ByVal oCombo As System.Web.UI.WebControls.DropDownList)
        Dim retorno As Integer = 0
        oCombo.Items.Clear()
        Dim oSG As New xmlSeguridadIntegral
        Dim IdUsuario As Integer = CuIdUsuarioInicioSession()

        Dim dtAsignacion As DataTable = oSG.ListarAreaAsignadasPorUsuario(IdUsuario)
        oCombo.DataSource = dtAsignacion
        oCombo.DataValueField = "vCodigoSistemaAsignacion"
        oCombo.DataTextField = "vDescripcionSistemaAsignacion"
        oCombo.DataBind()
        retorno = oCombo.Items.Count

        Return retorno
    End Function

    Public Shared Function RetornoComboSelectedValue(ByVal oCombo As System.Web.UI.WebControls.DropDownList) As Integer
        If (oCombo.Items.Count > 0) Then
            Dim Id As Integer = Convert.ToInt32(oCombo.SelectedValue)
            Return Id
        Else
            Return ConstantesWeb.ValorConstanteMenosUno
        End If
    End Function

    Public Shared Function RetornoComboSelectedValue(ByVal oCombo As System.Web.UI.WebControls.DropDownList, ByVal RetornoNoValido As String) As String
        If (oCombo.Items.Count > 0) Then
            Dim Id As String = oCombo.SelectedValue
            Return Id
        Else
            Return RetornoNoValido
        End If
    End Function




#End Region

    Public Shared Sub ValidarCantidadItemsCombo(ByVal oCombo As DropDownList, ByVal SelectedIndex As Integer)
        If (oCombo.Items.Count > 0) Then
            oCombo.SelectedIndex = SelectedIndex
        Else
            oCombo.SelectedIndex = -1
        End If
    End Sub

End Class
