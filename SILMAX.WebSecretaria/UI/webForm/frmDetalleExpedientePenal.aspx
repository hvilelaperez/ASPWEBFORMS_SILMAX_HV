<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedientePenal.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedientePenal" EnableEventValidation="true" %>

<%@ Register Src="../../UserControls/ucExpedienteDatosComunesPenal.ascx" TagName="ucExpedienteDatosComunesPenal"
    TagPrefix="uc16" %>
<%@ Register Src="../../UserControls/ucExpedienteDelito.ascx" TagName="ucExpedienteDelito"
    TagPrefix="uc11" %>
<%@ Register Src="../../UserControls/ucExpedienteIngresos.ascx" TagName="ucExpedienteIngresos"
    TagPrefix="uc15" %>
<%@ Register Src="../../UserControls/ucExpedienteMedidasCautelares.ascx" TagName="ucExpedienteMedidasCautelares"
    TagPrefix="uc6" %>
<%@ Register Src="../../UserControls/ucExpedienteDatosComunes.ascx" TagName="ucExpedienteDatosComunes"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucExpedienteActosProcesales.ascx" TagName="ucExpedienteActosProcesales"
    TagPrefix="uc7" %>
<%@ Register Src="../../UserControls/ucExpedienteGarantias.ascx" TagName="ucExpedienteGarantias"
    TagPrefix="uc8" %>
<%@ Register Src="../../UserControls/ucExpedienteExcepciones.ascx" TagName="ucExpedienteExcepciones"
    TagPrefix="uc9" %>
<%@ Register Src="../../UserControls/ucExpedienteHonorariosEspeciales.ascx" TagName="ucExpedienteHonorariosEspeciales"
    TagPrefix="uc14" %>
<%@ Register Src="../../UserControls/ucExpedienteEgresos.ascx" TagName="ucExpedienteEgresos"
    TagPrefix="uc10" %>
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
<html >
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
            text-align: center; vertical-align: top">
            <tr style="vertical-align: top">
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center; vertical-align: text-top">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center; vertical-align: top">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; vertical-align: top">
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
                                                                    <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">DETALLE DE EXPEDIENTE</asp:Label></td>
                                                            </tr>
                                                            <tr align="left">
                                                                <td style="width: 100%" align="left">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" valign="top">
                                                                    <asp:UpdatePanel ID="UpTAB" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 0px;
                                                                                vertical-align: top">
                                                                             <tr id="FilaMenuTab" class="TablaFilaEtiqueta" runat="Server">
                                                                                    <td align="left">
                                                                                        <asp:Panel ID="pnControlTAB" runat="server" Width="100%">
                                                                                            <table id="TBMenu" cellpadding="0" style="width: 880px" cellspacing="0" border="0">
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
                                                                                                        <asp:Button ID="btnIngresosEgresos" Text="Ingresos y Egresos" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="2" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnHonorariosEspeciales" Text="Honorarios Especiales" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="3" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnMedidasCautelares" Text="Medidas Cautelares" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="4" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnPretensiones" Text="Delito" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="5" />
                                                                                                    </td>
                                                                                                    <%--<td>
                                                                                                        <asp:Button ID="btnProvisiones" Text="Provisiones" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="6" />
                                                                                                    </td>--%>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnSeguimiento" Text="Seguimiento" CausesValidation="false" CssClass="BotonEstandarTabInactivo"
                                                                                                            runat="server" CommandArgument="6" />
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <asp:Button ID="btnExcepcionesGarantias" Text="Excepciones y Garantias" CausesValidation="false"
                                                                                                            CssClass="BotonEstandarTabInactivo" runat="server" CommandArgument="7" />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%; vertical-align: top">
                                                                                        <asp:MultiView ID="mvTAB" runat="server" ActiveViewIndex="0">
                                                                                            <asp:View ID="vTab1" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc16:ucExpedienteDatosComunesPenal ID="UcExpedienteDatosComunesPenal1" runat="server">
                                                                                                            </uc16:ucExpedienteDatosComunesPenal>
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
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc10:ucExpedienteEgresos ID="UcExpedienteEgresos1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc15:ucExpedienteIngresos ID="UcExpedienteIngresos1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab4" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr>
                                                                                                        <td valign="top">
                                                                                                            <uc14:ucExpedienteHonorariosEspeciales ID="ucExpedienteHonorariosEspeciales1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab5" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc6:ucExpedienteMedidasCautelares ID="UcExpedienteMedidasCautelares1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab6" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc11:ucExpedienteDelito ID="UcExpedienteDelito1" runat="server" />
                                                                                                            <a href="../../UserControls/ucExpedienteDelito.ascx.vb"></a>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <%--<asp:View ID="vTab7" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 1px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc13:ucExpedienteProvision ID="UcExpedienteProvision1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>--%>
                                                                                            <asp:View ID="vTab8" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc5:ucExpedienteSeguimiento ID="UcExpedienteSeguimiento1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:View>
                                                                                            <asp:View ID="vTab9" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%; height: 350px">
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc8:ucExpedienteGarantias ID="UcExpedienteGarantias1" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr valign="top">
                                                                                                        <td>
                                                                                                            <uc9:ucExpedienteExcepciones ID="UcExpedienteExcepciones1" runat="server" />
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
