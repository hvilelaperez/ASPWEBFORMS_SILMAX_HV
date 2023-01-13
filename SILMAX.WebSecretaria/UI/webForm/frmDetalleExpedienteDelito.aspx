<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteDelito.aspx.vb" Inherits="UI_webForm_frmDetalleExpedienteDelito" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>

<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE DELITO</asp:Label></td>
                                    </tr>
                                    <tr style="height: 10px">
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                    <table id="tbDetalle" style="width: 100%" border="0">
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblDelito" runat="server" CssClass="TextoEtiqueta" Text="Delito :"></asp:Label></td>
                                            <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlPretension" runat="server" CssClass="TextoDetalle" Width="80%">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvPretension" runat="server" ControlToValidate="ddlPretension">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%; height: 24px;" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblTipoMoneda" runat="server" CssClass="TextoEtiqueta" Text="Tipo Moneda :"></asp:Label></td>
                                            <td align="left" style="width: 50%; height: 24px;" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlTipoMoneda" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                    Width="30%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblTipoCambio" runat="server" CssClass="TextoEtiqueta" Text="Tipo Cambio :"></asp:Label></td>
                                            <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlTipoCambio" runat="server" Enabled="False" CssClass="TextoDetalle"
                                                    Width="30%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblMonto" CssClass="TextoEtiqueta" runat="server" Text="Monto :"></asp:Label></td>
                                            <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                <ewc:NumericBox ID="nbMontoPretension" runat="server" CssClass="TextoDetalle" Width="30%"
                                                    DecimalPlaces="2" MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True"></ewc:NumericBox>
                                                <asp:RequiredFieldValidator ID="rfvMontoPretension" runat="server" ControlToValidate="nbMontoPretension"
                                                    Width="8px">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblObservacion" runat="server" CssClass="TextoEtiqueta" Text="Observacion :"></asp:Label></td>
                                            <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtObservacionExcepcion" runat="server" MaxLength="2000" TextMode="MultiLine"
                                                    CssClass="TextoDetalle" Width="80%"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvValidaObservacion" runat="server" ControlToValidate="txtObservacionExcepcion">*</asp:RequiredFieldValidator></td>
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
                                                            CausesValidation="False"  />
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
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
