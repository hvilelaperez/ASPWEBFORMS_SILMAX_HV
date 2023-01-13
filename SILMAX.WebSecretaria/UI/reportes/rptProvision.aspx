<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptProvision.aspx.vb"
    Inherits="UI_reportes_rptProvision" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 80px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td id="cCabecera" style="height: 105px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                     <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 424px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE PROVISION</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="70%">
                                                                                </asp:DropDownList>
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="70%">
                                                                                </asp:DropDownList>
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="TablaColumnaDetalle" colspan="6">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Tipo Provision:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:RadioButton ID="rbGenerada" runat="server" CssClass="TextoEstandar" GroupName="GrupoTipoProvision"
                                                                                    Text="Generadas" BorderWidth="0px" AutoPostBack="True" />&nbsp;
                                                                                <asp:RadioButton ID="rbRegistrada" runat="server" CssClass="TextoEstandar" GroupName="GrupoTipoProvision"
                                                                                    Text="Registradas" BorderWidth="0px" AutoPostBack="True" /></td>
                                                                        </tr>
                                                                        <tr id="filaGenerada1" visible="false"  runat="server">
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%;">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:RadioButton ID="rbDetalle" runat="server" CssClass="TextoEstandar" GroupName="Grupo2"
                                                                                    Text="Detalle" BorderWidth="0px" />
                                                                                <asp:RadioButton ID="rbConsolidado" runat="server" CssClass="TextoEstandar" GroupName="Grupo2"
                                                                                    Text="Consolidado" BorderWidth="0px" /></td>
                                                                        </tr>
                                                                        <tr id="filaGenerada2" visible="false"  runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Periodo:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Anio:</asp:Label>
                                                                                <asp:DropDownList ID="ddlPeriodoAnio" runat="server" CssClass="TextoEstandar"
                                                                                    Width="15%">
                                                                                </asp:DropDownList>
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label><asp:DropDownList ID="ddlPeriodoMes" runat="server" CssClass="TextoEstandar"
                                                                                    Width="25%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="filaGenerada3" visible="false"  runat="server">
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Moneda:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoEstandar" Width="70%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="filaGenerada4" visible="false"  runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%; height: 20px;">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="70%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr id="filaRegistrada1" visible="false"  runat="server">
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Tipo Reporte:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlTipoReporteRegistrado" runat="server" CssClass="TextoEstandar" Width="70%">
                                                                                    <asp:ListItem>Rep. Pretensiones Participantes con Monto Dolares</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Pretensiones Participantes con Monto Soles</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Exp. Participantes sin factor mantto para fechas de notif.</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Exp. que Participan y tienen fecha nulo.</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Detalle de Expedientes Participantes</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Detalle de Expedientes que no participan en el Proceso</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Pretensiones Participantes en Exp. en Giro</asp:ListItem>
                                                                                    <asp:ListItem>Rep. Pretensiones Participantes con Exp. Sentenciados</asp:ListItem>
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr  id="filaRegistrada2" visible="false"  runat="server">
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%;">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Anio:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%; height: 20px">
                                                                                <asp:DropDownList ID="ddlAnioRegistrado" runat="server" CssClass="TextoEstandar"
                                                                                    Width="20%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr  id="filaRegistrada3" visible="false"  runat="server">
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="5" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlMesRegistrado" runat="server" CssClass="TextoEstandar"
                                                                                    Width="20%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table><uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 6px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />&nbsp;<asp:Button ID="btnLimpiar" runat="server"
                                                                            CausesValidation="False" CssClass="BotonEstandarPrincipal" Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%; height: 4px;">
                                                                    &nbsp;<rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%">
                                                                    </rsweb:ReportViewer>
                                                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                                        ShowSummary="False" />
                                                                    <!-- Grilla -->
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 60px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td id="cPiePagina">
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
