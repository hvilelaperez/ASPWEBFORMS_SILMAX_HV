<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteGarantiaLaboral.aspx.vb" Inherits="UI_webForm_frmDetalleExpedienteGarantiaLaboral" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE GARANTIAS</asp:Label></td>
                                    </tr>
                                    
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblTiposGarantia" runat="server" CssClass="TextoEtiqueta" Text="Tipos Garantia :"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlTiposGarantia" runat="server" CssClass="TextoDetalle" Width="80%">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvValidaTiposGarantia" runat="server" ControlToValidate="ddlTiposGarantia">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblNroFianza" runat="server" Text="Nro. Garantia :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtNroFianza" runat="server" CssClass="TextoDetalle" Width="40%"
                                                    MaxLength="20"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvValidaNroFianza" runat="server" ControlToValidate="txtNroFianza">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%; height: 22px;" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblMoneda" runat="server" Text="Moneda :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%; height: 22px;" valign="top" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="true" CssClass="TextoDetalle"
                                                    Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblTipoCambio" runat="server" Text="Tipo Cambio :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlMontoTipoCambio" runat="server" CssClass="TextoDetalle"
                                                    Enabled="False">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblMontoFianza" runat="server" Text="Monto Garantia :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <ewc:NumericBox ID="nbMontoFianza" runat="server" CssClass="TextoDetalle" Width="40%"
                                                    MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" DecimalPlaces="2"></ewc:NumericBox>
                                                <asp:RequiredFieldValidator ID="rfvMontoFianza" runat="server" ControlToValidate="nbMontoFianza">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblFechaVencimientoFianza" runat="server" Text="Fecha Vencimiento :"
                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <dc:DateControl ID="calFechaGarantia" runat="server" MaxLength="10"  CssClass="TextoDetalle"></dc:DateControl>
                                                <asp:RequiredFieldValidator ID="rfvValidaFechaVenciemientoFianza" runat="server"
                                                    ControlToValidate="calFechaGarantia">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblEntidadFinanciera" runat="server" Text="Entidad Financiera :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlEntidadFInanciera" runat="server" CssClass="TextoDetalle"
                                                    Width="80%">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvEntidadFinanciera" runat="server" ControlToValidate="ddlEntidadFInanciera">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%; height: 36px;" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblCondicionFianza" runat="server" Text="Condicion Garantia :" CssClass="TextoEtiqueta"></asp:Label></td>
                                            <td align="left" style="width: 70%; height: 36px;" valign="top" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtCondicionFianza" runat="server" TextMode="MultiLine" CssClass="TextoDetalle"
                                                    Width="80%" MaxLength="2000">
                                                </asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvCondicionFianza" runat="server" ControlToValidate="txtCondicionFianza">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                            </td>
                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                            </td>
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
