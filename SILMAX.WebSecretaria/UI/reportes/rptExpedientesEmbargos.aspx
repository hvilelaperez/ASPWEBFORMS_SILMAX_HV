<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptExpedientesEmbargos.aspx.vb"
    Inherits="UI_reportes_rptExpedientesEmbargos" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">

<html>
<head id="head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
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
                                                    <td style="width: 100%; height: 4px;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 1px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE EMBARGOS</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta">Area Gestion:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="94%">
                                                                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="94%">
                                                                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server"
                                                                                    ControlToValidate="ddlTipoExpediente" ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6" style="height: 28px">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                                <asp:Label ID="Label22" runat="server" CssClass="TextoEtiqueta">Resultado:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlResultado" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                    <asp:ListItem Value="1">Consolidado</asp:ListItem>
                                                                                    <asp:ListItem Value="2">Detalle del Expediente</asp:ListItem>
                                                                                    <asp:ListItem Value="3">Listado del Expediente</asp:ListItem>
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                            </td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Tipo De Emargo:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                                                                                <asp:DropDownList ID="ddlTipoEmbargo" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Tipo de Nota:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlTipoNota" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Nro. De Expediente:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox></td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Fecha de Emision:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:Label ID="Label20" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>
                                                                                <ewc:calendarpopup id="calFechaEmisionInicio" runat="server" cleardatetext="Limpiar Fecha"
                                                                                    cssclass="TextoDetalleSinBorde" gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                                                                                    showcleardate="True" showgototoday="True" width="75px">
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:calendarpopup>
                                                                                &nbsp;
                                                                                <asp:Label ID="Label21" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label>
                                                                                <ewc:calendarpopup id="calFechaEmisionFin" runat="server" cleardatetext="Limpiar Fecha"
                                                                                    cssclass="TextoDetalleSinBorde" gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                                                                                    showcleardate="True" showgototoday="True" width="75px">
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:calendarpopup>
                                                                                </td>
                                                                        </tr>
                                                                        <tr id="trFila1" runat="server" visible="false">
                                                                            <td align="right" style="width: 15%;" id="TD1" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Centros De Recaudacion:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2"><asp:DropDownList ID="ddlCampo1" runat="server" CssClass="TextoEstandar"
                                                                                    Width="94%">
                                                                            </asp:DropDownList>
                                                                                <asp:TextBox ID="txtCampo1" runat="server" CssClass="TextoEstandar" Visible="False"
                                                                                    Width="55%"></asp:TextBox></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 21px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Demandante:</asp:Label></td>
                                                                            <td class="TablaColumnaDetalle" colspan="2" style="width: 35%; height: 21px;">
                                                                                <asp:TextBox ID="txtDemandante" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox>&nbsp;<asp:DropDownList ID="ddlTipoDemandante" runat="server" CssClass="TextoEstandar"
                                                                                    Width="38%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%; height: 21px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Demandado:</asp:Label></td>
                                                                            <td style="width: 35%; height: 21px;" class="TablaColumnaDetalle" colspan="2"><asp:DropDownList ID="ddlDemandado" runat="server" CssClass="TextoEstandar"
                                                                                    Width="94%">
                                                                            </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Banco:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2"><asp:DropDownList ID="ddlBanco" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                            </asp:DropDownList>
                                                                                <asp:TextBox ID="txtDocumentoRegistro" runat="server" CssClass="TextoEstandar" Visible="False"
                                                                                    Width="55%"></asp:TextBox></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">Nro. De Cuenta:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2"><asp:DropDownList ID="ddlCuentaCorriente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                            </asp:DropDownList>
                                                                                <asp:TextBox ID="txtMemoInformativo" runat="server" CssClass="TextoEstandar" Visible="False"
                                                                                    Width="55%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Juzgado:</asp:Label></td>
                                                                            <td style="width: 35%; height: 20px;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:TextBox ID="txtJuzgado" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox></td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta">Estado De Nota:</asp:Label></td>
                                                                            <td style="width: 35%; height: 20px;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlEstadoNota" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                </td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label16" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Region:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label17" runat="server" CssClass="TextoEtiqueta">Departamento:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Provincia:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label18" runat="server" CssClass="TextoEtiqueta">Distrito:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlDistrito" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">Estado De Expediente:</asp:Label></td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                                                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="55%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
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
                                                    <td style="width: 100%" align="center">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 4px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />
                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" Width="121px" /></td>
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
                                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                            ShowSummary="False" />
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