<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarTablaTablas.aspx.vb"
    Inherits="UI_frmAdministrarTablaTablas" %>

<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();" class="body">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 460px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td>
                                                        <!-- Area de trabajo -->
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr valign="top" style="width: 100%;">
                                                                <td align="center" style="width: 100%;">
                                                                    <table id="Table2" cellspacing="0" cellpadding="0" style="width: 100%; text-align: center"
                                                                        border="0">
                                                                        <tr>
                                                                            <td align="right">
                                                                                <table id="Table5" cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                    <tr class="TablaFilaTitulo">
                                                                                        <td align="center">
                                                                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">ADMINISTRACION DEL CATALOGO DE TABLAS</asp:Label></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right">
                                                                                <table id="Table4" cellspacing="1" cellpadding="1" style="width: 100%; border: 1px">
                                                                                    <tr>
                                                                                        <td align="right" style="width: 15%;" valign="middle">
                                                                                            <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Tablas de la Aplicacion:</asp:Label></td>
                                                                                        <td style="width: 35%;" valign="middle" align="left">
                                                                                            <asp:DropDownList ID="ddlbTablas" runat="server" CssClass="TextoDetalle" Width="100%"
                                                                                                AutoPostBack="True">
                                                                                            </asp:DropDownList></td>
                                                                                        <td style="width: 10%;" align="right" valign="middle">
                                                                                            <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Descripcion:</asp:Label></td>
                                                                                        <td style="width: 30%;" valign="middle" align="left">
                                                                                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="TextoDetalle" MaxLength="500"
                                                                                                Width="95%"></asp:TextBox></td>
                                                                                        <td align="right" style="width: 10%;" valign="middle">
                                                                                            <asp:Button ID="ibtnConsultar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                Text="Consultar"  ToolTip="Consultar Registros" /></td>
                                                                                    </tr>
                                                                                </table>
                                                                                <asp:Button ID="btnEliminar" runat="server" CssClass="BotonEstandar" ToolTip="Eliminar registro seleccionado"
                                                                                    Text="Eliminar" ></asp:Button>
                                                                                <asp:Button ID="btnModificar" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                                                    ToolTip="Modificar registro seleccionado"  /><asp:Button ID="btnAgregar"
                                                                                        runat="server" CssClass="BotonEstandar" Text="Agregar" ToolTip="Agregar Nuevo Registro"
                                                                                        ></asp:Button></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top">
                                                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                                                    <ContentTemplate>
                                                                                        <table id="Table3" cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                            <tr align="center" valign="top">
                                                                                                <td style="width: 100%;">
                                                                                                    <asp:GridView ID="gridv" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                                                                                                        PageSize="13" Width="100%" ShowFooter="false">
                                                                                                        <PagerSettings PageButtonCount="15" />
                                                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                                                        <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                        <Columns>
                                                                                                            <asp:BoundField HeaderText="NRO">
                                                                                                                <ItemStyle Width="5%" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField HeaderText="descripcion" SortExpression="tablc_vDescripcion" DataField="tablc_vDescripcion">
                                                                                                                <ItemStyle Width="40%" Height="20px" HorizontalAlign="Left" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="tablc_vDescripcion_Detalle" HeaderText="descripcion corta"
                                                                                                                SortExpression="tablc_vDescripcion_Detalle">
                                                                                                                <ItemStyle Width="60%" Height="20px" HorizontalAlign="Left" />
                                                                                                            </asp:BoundField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>
                                                                                                    <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 100%;" align="right">
                                                                                                    <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                                                                        runat="server" />
                                                                                                    <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                                                                        name="hGrillaIndicePagina" runat="server" />
                                                                                                    <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                                                                        type="hidden" name="hGrillaIndicePagina" runat="server" />
                                                                                                    <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                                                                                                    <asp:Label ID="lblTotalBdRegistro" runat="server" CssClass="TextoDetalle">0.0</asp:Label></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:UpdateProgress ID="upgProcesando" runat="server">
                                                                        <ProgressTemplate>
                                                                            <uc3:ucProgresoProceso ID="ucProgresoProceso1" runat="server" />
                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <!-- Fin Area de trabajo -->
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 50px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td>
                                            <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
