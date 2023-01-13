<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteActosProcesalesResoluciones.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteActosProcesalesResoluciones" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                        <tr style="vertical-align: top">
                            <!--Region de Trabajo del Desarrollador -->
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                    <tr class="TablaFilaTitulo">
                                        <td align="center">
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE ACTOS PROCESALES RESOLUCIONES</asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                    <table id="tbDetalle" runat="server" cellpadding="1" cellspacing="1" border="0" style="width: 100%">
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoResolucion" runat="server" CssClass="TextoEtiqueta" Text="Tipo Resolucion :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTipoResolucion" runat="server" CssClass="TextoDetalle" Width="80%"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvTipoResolucion" InitialValue="-1" runat="server"
                                                                    ControlToValidate="ddlTipoResolucion">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaNumeroResolucion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Text="Numero Resolucion :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtNumeroResolucion" runat="server" CssClass="TextoDetalle" Width="20%"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvNumeroResolucion" runat="server" ControlToValidate="txtNumeroResolucion">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaFechaResolucion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaResolucion" runat="server" CssClass="TextoEtiqueta" Text="Fecha Resolucion :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaResolucion" runat="server" MaxLength="10" 
                                                                    CssClass="TextoDetalle"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaFechaNotificacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%;" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaNotificacion" runat="server" CssClass="TextoEtiqueta" Text="Fecha Notificacion :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%;" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaNotificacion" runat="server" MaxLength="10" 
                                                                    CssClass="TextoDetalle"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaResultadoProcesal" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblResultadoProcesal" runat="server" Text="Resultado Procesal :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlResultadoProcesal" runat="server" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvResultadoProcesal" runat="server" ControlToValidate="ddlResultadoProcesal"
                                                                    InitialValue="-1">*
                                                                </asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                        <tr id="filaResultadoReal" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblResultadoReal" runat="server" CssClass="TextoEtiqueta" Text="Resultado Real :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlResultadoReal" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvResultadoReal" runat="server" ControlToValidate="ddlResultadoReal">*
                                                                </asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaMontoSentencia" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMontoSentencia" runat="server" Text="Monto Sentencia :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <ewc:NumericBox ID="nbMontoSentencia" runat="server" MaxLength="20" CssClass="TextoDetalle"
                                                                    Width="20%"></ewc:NumericBox>
                                                                <asp:RequiredFieldValidator ID="rfvMontoSentencia" runat="server" ControlToValidate="nbMontoSentencia"
                                                                    Width="7px">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaMoneda" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMoneda" runat="server" Text="Moneda :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoDetalle" AutoPostBack="true"
                                                                    Width="40%">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr id="filaTipoCambio" runat="server" visible="false">
                                                            <td align="right" style="width: 30%;" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoCambio" runat="server" Text="Tipo de Cambio :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%;" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTipoCambio" runat="server" CssClass="TextoDetalle" Width="40%"
                                                                    Enabled="False">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaMontoCuantificable" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMontoCuantificable" runat="server" CssClass="TextoEtiqueta" Text="Monto Cuantificable :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMontoCuantificable" runat="server" CssClass="TextoDetalle"
                                                                    Width="40%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaResolucionConsentida" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblResolucionConsentida" runat="server" CssClass="TextoEtiqueta" Text="Resolucion Consentida :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlResolucionConsentida" runat="server" CssClass="TextoDetalle"
                                                                    Width="40%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaApelacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblApelacion" runat="server" CssClass="TextoEtiqueta" Text="Apelacion :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlApelacion" runat="server" CssClass="TextoDetalle" Width="40%">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr id="filaFechaApelacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaApelacion" runat="server" Text="Fecha Apelacion :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaApelacion" runat="server" MaxLength="10" 
                                                                    CssClass="TextoDetalle"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaFormaFinalizacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFormaFinalizacion" runat="server" Text="Forma Finalizacion :" CssClass="TextoEtiqueta"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoDetalle"
                                                                    Width="40%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvFormaFinalizacion" runat="server" InitialValue="-1"
                                                                    ControlToValidate="ddlFormaFinalizacion">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaFechaVerificacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaVerificacion" runat="server" Text="Fecha Verificacion :" CssClass="TextoEtiqueta">
                                                                </asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaVerificacion" runat="server" MaxLength="10" 
                                                                    CssClass="TextoDetalle"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaPena" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Text="Valor Pena :"></asp:Label>
                                                            </td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlValorPena" runat="server" CssClass="TextoDetalle" Width="40%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvValorPena" runat="server" ControlToValidate="ddlValorPena">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaFechaArchivamiento" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaArchivamiento" runat="server" Text="Fecha Archivamiento :"
                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaArchivamiento" runat="server" MaxLength="10" 
                                                                    CssClass="TextoDetalle"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaObservacionResolucion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblObservacionResolucion" runat="server" Text="Observacion Resolucion :"
                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtObservacionResolucion" runat="server" CssClass="TextoDetalle"
                                                                    Width="80%" TextMode="MultiLine" MaxLength="20"></asp:TextBox></td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="text-align: right; width: 250px;">
                                                        <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar"
                                                             /></td>
                                                    <td style="width: 20px">
                                                    </td>
                                                    <td style="text-align: left">
                                                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar"
                                                            CausesValidation="False"  /></td>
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
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
