<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmReporteUltimaActuacionExpedienteMateria.aspx.vb" Inherits="UI_reportes_frmReporteUltimaActuacionExpedienteMateria" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">

<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 1002px; text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 350px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" class="TablaFilaTitulo">
                                                                    <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE ULTIMA ACTUACION DE EXPEDIENTES POR MATERIA</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="6" class="TablaColumnaDetalle">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP Demandado:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="btnActualizarLista" runat="server" Text="List" /></td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListEmpresa" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100px"></asp:ListBox>
                                                                            </td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                                <table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                                Width="20px" CausesValidation="False" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                                Width="20px" CausesValidation="False" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListLocalidad" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100px"></asp:ListBox>
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                                <table border="0" cellpadding="0" cellspacing="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnAdicionarLocalidad" runat="server" CssClass="BotonEstandar" Text="+"
                                                                                                Width="20px" CausesValidation="False" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnQuitarLocalidad" runat="server" CssClass="BotonEstandar" Text="-"
                                                                                                Width="20px" CausesValidation="False" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Estado del Expediente:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="50%">
                                                                                </asp:DropDownList></td>
                                                                            <td id="Td1" runat="server" align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td id="Td2" runat="server" align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td id="Td3" runat="server" style="width: 33%" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td id="Td4" runat="server" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Agrupar Por:</asp:Label></td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAgrupar" runat="server" CssClass="TextoEstandar" Width="50%">
                                                                                    <asp:ListItem Value="1">Provincia</asp:ListItem>
                                                                                    <asp:ListItem Value="2">Instancia</asp:ListItem>
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 33%" class="TablaColumnaDetalle">
                                                                                &nbsp;</td>
                                                                            <td class="TablaColumnaDetalle" style="width: 2%">
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr style="height: 5px">
                                                    <td align="center">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />
                                                        <asp:Button ID="btnLimpiar" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" Width="121px" CausesValidation="False" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; text-align: center;">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td style="height: 20px">
                                                                    </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%">
                                                                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px">
                                                                    </rsweb:ReportViewer>
                                                                    <!-- Grilla -->
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                            ShowSummary="False" />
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
