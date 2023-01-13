<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptFichaExpediente.aspx.vb"
    Inherits="UI_reportes_rptFichaExpediente" %>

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
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 360px">
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE FICHA DEL EXPEDIENTE</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 30%">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" CssClass="TextoEstandar" Width="92%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="70%">
                                                                                </asp:DropDownList>
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator>
                                                                                <input id="hCodigoValida" runat="server" name="hCodigoValida" style="width: 16px;
                                                                                    height: 16px; size: 1" type="hidden" />
                                                                                <asp:Button ID="btnActualizarLista" runat="server" Text="List" CausesValidation="False" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 15%">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Nro Expediente:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 30%">
                                                                                <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoDetalle" ReadOnly="True"></asp:TextBox>
                                                                                <asp:RequiredFieldValidator ID="rfvNroExpediente" runat="server" ControlToValidate="ddlArea"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator>
                                                                                <asp:Button ID="btnBuscar" runat="server" Visible="false" CssClass="BotonEstandar"
                                                                                    Text="Buscar" Width="40px" />
                                                                                <asp:Button ID="btnBuscar1" runat="server" Visible="false" CssClass="BotonEstandar"
                                                                                    Text="Buscar" Width="40px" /></td>
                                                                            <td align="right" class="TablaColumnaEtiqueta   " style="width: 10%">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Generar Fichas:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:CheckBox ID="chkDatosComunes" runat="server" CssClass="TextoEtiqueta" Text="Datos Comunes" />
                                                                                <asp:CheckBox ID="chkInstanciasActosProcesales" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Instancias y Actos Procesales" />
                                                                                <asp:CheckBox ID="chkSeguimiento" runat="server" CssClass="TextoEtiqueta" Text="Seguimiento" />
                                                                                <asp:RequiredFieldValidator ID="rfvFicha" runat="server" ControlToValidate="ddlArea"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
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
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; text-align: center;">
                                                        <input id="hIdAreaGestion" runat="server" name="hIdAreaGestion" style="width: 16px;
                                                            height: 16px; size: 1" type="hidden" />
                                                        <input id="hidAreaGestion_TipoExpediente" runat="server" name="hidAreaGestion_TipoExpediente"
                                                            style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                        <input id="hIdExpediente" runat="server" name="hidAreaGestion_TipoExpediente" style="width: 16px;
                                                            height: 16px; size: 1" type="hidden" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" />&nbsp;<asp:Button ID="btnLimpiar" runat="server" CausesValidation="False"
                                                                            CssClass="BotonEstandarPrincipal" Text="Limpiar" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%">
                                                                    <!-- Grilla -->
                                                                    <rsweb:ReportViewer ID="rpv" runat="server" Height="360px" Width="100%">
                                                                    </rsweb:ReportViewer>
                                                                </td>
                                                            </tr>
                                                        </table>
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
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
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
