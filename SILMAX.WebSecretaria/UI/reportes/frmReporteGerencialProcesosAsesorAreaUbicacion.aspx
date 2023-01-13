<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmReporteGerencialProcesosAsesorAreaUbicacion.aspx.vb" Inherits="UI_reportes_frmReporteGerencialProcesosAsesorAreaUbicacion" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>  
</head>
<body class="body">
    <form id="form2" runat="server">
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;text-align: center">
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
                                                    <td style="width: 100%;" valign="top">                                                        
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE PROCESOS DISTRIBUIDOS POR ASESOR EXTERNO Y POR AREAS</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="6" style="height: 20px">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAnio" runat="server" CssClass="TextoEtiqueta">Año:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlAnio" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 35%; height: 20px;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblMes" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label></td>
                                                                            <td style="width: 35%; height: 20px;" class="TablaColumnaDetalle" colspan="2"><asp:DropDownList ID="ddlMes" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                            </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                            </td>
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
                                                                <td align="center" style="height: 6px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right; height: 20px;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%;">
                                                                    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%">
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
