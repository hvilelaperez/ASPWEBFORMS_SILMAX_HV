<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmIndicadoresConfiguracion.aspx.vb"
    Inherits="UI_indicadores_frmIndicadoresConfiguracion" %>

<%@ Register Src="../../UserControls/ucCalendarioTool.ascx" TagName="ucCalendarioTool"
    TagPrefix="uc5" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body"onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
            text-align: center">
            <tr valign="top">
                <td style="width: 5px">
                </td>
                <td>
                    <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                        text-align: center">
                        <tr style="vertical-align: top">
                            <!--Region de la Cabecera-->
                            <td style="height: 90px">
                                <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                            </td>
                        </tr>
                        <tr style="width: 100%; height: 450px ; vertical-align: top">
                            <!--Region de Trabajo del Desarrollador -->
                            <td>
                                <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                    text-align: left">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <!-- Titulo de la tabla -->
                                                <tr>
                                                    <td>
                                                        <table class="TablaFilaTitulo" style="width: 100%">
                                                            <tr>
                                                                <td align="left">
                                                                    <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">CONFIGURACION DE INDICADORES</asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <!-- Seccion de Filtros -->
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td style="width: 100%">
                                                                    <table class="tablaFiltros" border="0" style="width: 100%">
                                                                        <tr>
                                                                            <td class="control" style="width: 15%">
                                                                            </td>
                                                                            <td class="input" style="width: 35%">
                                                                            </td>
                                                                            <td class="control" style="width: 15%">
                                                                            </td>
                                                                            <td class="input" style="width: 35%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="input" colspan="4">
                                                                    <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" style="width: 100%; text-align: right">
                                                                                <uc4:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" style="text-align: right; width: 100%; height: 19px;"><asp:Button ID="btnTMando" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                    Text=">>Tabla Mando" Visible="False" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" style="width: 100%; height: 322px;">
                                                                                <!-- Grilla -->
                                                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                                                    <ContentTemplate>
                                                                                        <table id="tbGridv" cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                            <tr align="center" valign="top">
                                                                                                <td style="width: 100%;">
                                                                                                    <asp:GridView ID="gridv" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                                                                                                        Width="97%" DataKeyNames="indic_iIdIndicador,tablc_iIdCodigoEstadoRegistro">
                                                                                                        <PagerSettings PageButtonCount="15" />
                                                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                                                        <HeaderStyle CssClass="GrillaTitulo" />
                                                                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                        <Columns>
                                                                                                            <asp:BoundField HeaderText="NRO">
                                                                                                                <ItemStyle Width="2%" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="indic_vNombreIndicador" HeaderText="INDICADOR" SortExpression="indic_vNombreIndicador">
                                                                                                                <ItemStyle Width="18%" HorizontalAlign="Left" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField HeaderText="DESCRIPCION" SortExpression="atipc_vDescripcionEvaluacion"
                                                                                                                DataField="atipc_vDescripcionEvaluacion">
                                                                                                                <ItemStyle Width="25%" HorizontalAlign="Left" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField HeaderText="OBJETIVO" >
                                                                                                                <ItemStyle Width="10%" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="Menor" HeaderText="MENOR"
                                                                                                                SortExpression="Menor" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                                                                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField HeaderText="MAYOR" DataField="Mayor" SortExpression="Mayor" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                                                                                <ItemStyle Width="10%" HorizontalAlign="Center" />
                                                                                                                <ControlStyle Font-Size="XX-Small" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:TemplateField HeaderText="ACT">
                                                                                                                <EditItemTemplate>
                                                                                                                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                                                                                                </EditItemTemplate>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:CheckBox ID="chkSeleccionar" runat="server" AutoPostBack="True" />
                                                                                                                </ItemTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:BoundField DataField="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo"
                                                                                                                HeaderText="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo" Visible="False" />
                                                                                                            <asp:BoundField DataField="tablc_iIdCodigoEstadoRegistro" HeaderText="tablc_iIdCodigoEstadoRegistro"
                                                                                                                Visible="False" />
                                                                                                            <asp:BoundField DataField="indic_iIdIndicador" HeaderText="indic_iIdIndicador" Visible="False" />
                                                                                                        </Columns>
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 100%;" align="right">
                                                                                                    <input id="hCodigo" style="width: 10px; height: 10px; size: 1" type="hidden" name="hCodigo"
                                                                                                        runat="server" />
                                                                                                    <input id="hCodigoAreaGestionTipoExpediente" style="width: 10px; height: 10px; size: 1"
                                                                                                        type="hidden" name="hCodigoAreaGestionTipoExpediente" runat="server" />
                                                                                                    <input id="hNumeroExpediente" style="width: 10px; height: 10px; size: 1" type="hidden"
                                                                                                        name="hNumeroExpediente" runat="server" />
                                                                                                    <input id="hGrillaIndicePagina" style="width: 10px; height: 10px; size: 1" type="hidden"
                                                                                                        name="hGrillaIndicePagina" runat="server" />
                                                                                                    <input id="hGrillaColumnaOrdenamiento" style="width: 10px; height: 10px; size: 1"
                                                                                                        type="hidden" name="hGrillaIndicePagina" runat="server" />&nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="center">
                                                                                                    <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                                <!-- Fin Grilla -->
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 100%" valign="top">
                                                                                <asp:Button ID="btnGrabar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                    Text="Grabar" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="height: 83px">
                                                                                <!--  Progress -->
                                                                                <asp:UpdateProgress ID="upgProcesando" runat="server">
                                                                                    <ProgressTemplate>
                                                                                        <uc3:ucProgresoProceso ID="ucProgresoProceso1" runat="server" />
                                                                                    </ProgressTemplate>
                                                                                </asp:UpdateProgress>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%">
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="width: 100%; vertical-align: top">
                            <!--Region del Pie de Pagina-->
                            <td>
                                <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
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
