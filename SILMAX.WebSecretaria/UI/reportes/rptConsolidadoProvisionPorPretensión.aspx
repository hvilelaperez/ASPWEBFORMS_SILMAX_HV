<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptConsolidadoProvisionPorPretensión.aspx.vb"
    Inherits="UI_reportes_rptConsolidadoProvisionPorPretensión" %>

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
<body class="body">
    <form id="form1" runat="server">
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
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%; height: 4px;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="5" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE CONSOLIDADO DE PROVISION POR PRETENSION</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="5">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Año:</asp:Label></td>
                                                                            <td style="width: 35%;">
                                                                                <asp:DropDownList ID="ddlAño" runat="server" CssClass="TextoEstandar" Width="50%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;">
                                                                                <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label></td>
                                                                            <td style="width: 30%;">
                                                                                <asp:DropDownList ID="ddlMes" runat="server" CssClass="TextoEstandar" Width="50%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 21px">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 35%; height: 21px">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" CssClass="TextoEstandar" Width="89%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" rowspan="5" style="width: 15%" valign="middle">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                                                            <td rowspan="5" style="width: 30%">
                                                                                <asp:ListBox ID="lbLocalidad" runat="server" Width="95%">
                                                                                    <asp:ListItem Value="01,0001,010100,01010101">Lima,Lima,Lima,San Juan de Miraflores</asp:ListItem>
                                                                                    <asp:ListItem Value="01,0001">Lima,Lima</asp:ListItem>
                                                                                    <asp:ListItem Value="02">Arequipa</asp:ListItem>
                                                                                    <asp:ListItem Value="03,0003,000303">Ica,Ica,Ica</asp:ListItem>
                                                                                </asp:ListBox></td>
                                                                            <td style="width: 5%; height: 21px">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 19px">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 35%; height: 19px">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="89%" AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 19px">
                                                                                <asp:Button ID="Button2" runat="server" CssClass="BotonEstandarPrincipal" Text="+"
                                                                                    Width="31px" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Pretensión:</asp:Label></td>
                                                                            <td style="width: 35%">
                                                                                <asp:DropDownList ID="ddlPretension" runat="server" CssClass="TextoEstandar" Width="89%">
                                                                                </asp:DropDownList></td>
                                                                            <td rowspan="3" style="width: 5%">
                                                                                <asp:Button ID="Button1" runat="server" CssClass="BotonEstandarPrincipal" Text="-"
                                                                                    Width="31px" /><br />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 19%" rowspan="2">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Prescripción:</asp:Label></td>
                                                                            <td style="width: 35%" rowspan="2">
                                                                                <asp:DropDownList ID="ddlPrescipcion" runat="server" CssClass="TextoEstandar" Width="89%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%;">
                                                                    <!-- Grilla -->
                                                                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="400px" Width="100%">
                                                                    </rsweb:ReportViewer>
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
