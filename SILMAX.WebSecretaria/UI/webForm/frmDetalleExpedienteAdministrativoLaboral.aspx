<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteAdministrativoLaboral.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteAdministrativoLaboral" EnableEventValidation="true" %>

<%@ Register Src="../../UserControls/ucExpedienteDatosComunesAdministrativoLaboral.ascx"
    TagName="ucExpedienteDatosComunesAdministrativoLaboral" TagPrefix="uc11" %>
<%@ Register Src="../../UserControls/ucExpedienteDatosComunes.ascx" TagName="ucExpedienteDatosComunes"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucExpedienteActosProcesales.ascx" TagName="ucExpedienteActosProcesales"
    TagPrefix="uc7" %>
<%@ Register Src="../../UserControls/ucExpedienteGarantiasLaboral.ascx" TagName="ucExpedienteGarantias"
    TagPrefix="uc8" %>
<%@ Register Src="../../UserControls/ucExpedienteHonorariosEspeciales.ascx" TagName="ucExpedienteHonorariosEspeciales"
    TagPrefix="uc14" %>
<%@ Register Src="../../UserControls/ucExpedientePretension.ascx" TagName="ucExpedientePretension"
    TagPrefix="uc12" %>
<%@ Register Src="../../UserControls/ucExpedienteProvision.ascx" TagName="ucExpedienteProvision"
    TagPrefix="uc13" %>
<%@ Register Src="../../UserControls/ucExpedienteSeguimiento.ascx" TagName="ucExpedienteSeguimiento"
    TagPrefix="uc5" %>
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
<body onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();"
    class="body">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            height: 610px; text-align: center">
            <tr style="vertical-align: top">
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 110px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td id="cCabecera">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left;">
                                                <tr valign="top">
                                                    <td>
                                                        <!-- Area de trabajo -->
                                                        <table id="TablaAreaTrabajo" cellspacing="0" cellpadding="0" style="width: 100%;
                                                            text-align: center" border="0">
                                                            <tr class="TablaFilaTitulo">
                                                                <td align="center">
                                                                    <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">DETALLE AREA LABORAL  -  EXPEDIENTE ADMINISTRATIVO</asp:Label></td>
                                                            </tr>
                                                            <tr align="left">
                                                                <td style="width: 100%" align="left">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:UpdatePanel ID="UpTAB" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                             <tr id="FilaMenuTab" class="TablaFilaEtiqueta" runat="Server">
                                                                                    <td align="left">
                                                                                        <asp:Panel ID="pnControlTAB" runat="server" Width="100%">
                                                                                            <table id="TBMenu" cellpadding="0" style="width: 770px" cellspacing="0" border="0">
                                                                                                <tr valign="top">
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnDatosComunes" Text="Datos Comunes" CausesValidation="false" CssClass="BotonEstandarTabActivo"
                                                                                                            runat="server" CommandArgument="0" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnActosProcesales" Text="Actos Procesales" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="1" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnHonorariosEspeciales" Text="Honorarios Especiales" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="2" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnPretensiones" Text="Pretensiones" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="3" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnProvisiones" Text="Provisiones" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="4" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnSeguimiento" Text="Seguimiento" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="5" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnExcepcionesGarantias" Text="Garantias" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="6" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%">
                                                                                        <asp:MultiView ID="mvTAB" runat="server" ActiveViewIndex="0">
                                                                                            <asp:View ID="vTab1" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc11:ucExpedienteDatosComunesAdministrativoLaboral ID="UcExpedienteDatosComunesAdministrativoLaboral1"
                                                                                                                runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab2" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc7:ucExpedienteActosProcesales ID="UcExpedienteActosProcesales1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab3" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr>
                                                                                                        <td valign="top">
                                                                                                            <uc14:ucExpedienteHonorariosEspeciales ID="ucExpedienteHonorariosEspeciales1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab4" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc12:ucExpedientePretension ID="UcExpedientePretension1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab5" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc13:ucExpedienteProvision ID="UcExpedienteProvision1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab6" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc5:ucExpedienteSeguimiento ID="UcExpedienteSeguimiento1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab7" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc8:ucExpedienteGarantias ID="UcExpedienteGarantias1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                        </asp:MultiView>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                            <tr align="center">
                                                                <td style="height: 20px">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowSummary="False"
                                                                        ShowMessageBox="True"></asp:ValidationSummary>
                                                                </td>
                                                            </tr>
                                                            <tr align="center">
                                                                <td>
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
