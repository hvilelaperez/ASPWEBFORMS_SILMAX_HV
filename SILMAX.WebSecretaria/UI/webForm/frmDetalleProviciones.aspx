<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleProviciones.aspx.vb"
    Inherits="UI_webForm_frmDetalleProviciones" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body>
    <form id="form1" runat="server">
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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE PROVISIONES</asp:Label></td>
                                    </tr>
                                    <tr style="height: 15px">
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr style="height: 25px">
                                                                <td align="right">
                                                                    <asp:Label ID="lblPretencion" runat="server" CssClass="TextoEtiqueta" Text="Pretension :"></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblPretensionD" runat="server" CssClass="TextoDetalle" Text="-" Width="300px"></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr style="height: 25px">
                                                                <td align="right" style="width: 78px">
                                                                    <asp:Label ID="lblFecha" runat="server" CssClass="TextoEtiqueta" Text="Fecha Pret. :"></asp:Label></td>
                                                                <td style="width: 90px">
                                                                    <asp:Label ID="lblFechaP" runat="server" CssClass="TextoDetalle" Text="-" ></asp:Label>
                                                                </td>
                                                                <td align="right" style="width: 80px">
                                                                    <asp:Label ID="lblMoneda" runat="server" CssClass="TextoEtiqueta" Text="Moneda :"></asp:Label></td>
                                                                <td align="left" style="width: 90px">
                                                                    <asp:Label ID="lblMonedaD" runat="server" CssClass="TextoDetalle" Text="-" ></asp:Label></td>
                                                                <td align="right" style="width: 110px">
                                                                    <asp:Label ID="lblEMontoPretension" runat="server" Text="Monto Pretension :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblMontoPretension" runat="server" Text="0.0" CssClass="TextoDetalle"
                                                                        ></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                            <tr style="height: 25px">
                                                                <td style="width: 190px; text-align:right">
                                                                    <input id="hiIdCodigoMoneda" runat="server" name="hiIdCodigoMoneda" style="width: 14px;
                                                                        height: 14px;" type="hidden" /><input id="hMontoPretension" runat="server" name="hMontoPretension" style="width: 14px;
                                                                        height: 14px;" type="hidden" /><asp:Label ID="lblPosible" runat="server" CssClass="TextoEtiqueta" Text="Posible :"></asp:Label></td>
                                                                <td>
                                                                    <ewc:NumericBox ID="nbPosible" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"
                                                                        MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="130px"></ewc:NumericBox><asp:RequiredFieldValidator ID="rfvPosible" runat="server" ControlToValidate="nbPosible">*</asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr style="height: 25px">
                                                                <td style="width: 190px; text-align:right">
                                                                    <asp:Label ID="lblProbable" runat="server" CssClass="TextoEtiqueta" Text="Probable :"></asp:Label></td>
                                                                <td>
                                                                    <ewc:NumericBox ID="nbProbable" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"
                                                                        MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="130px"></ewc:NumericBox><asp:RequiredFieldValidator ID="rfvProbable" runat="server" ControlToValidate="nbProbable">*</asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr style="height: 25px">
                                                                <td style="width: 190px; text-align:right">
                                                                    <asp:Label ID="lblRemoto" runat="server" CssClass="TextoEtiqueta" Text="Remoto :"></asp:Label></td>
                                                                <td>
                                                                    <ewc:NumericBox ID="nbRemoto" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"
                                                                        MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="130px"></ewc:NumericBox><asp:RequiredFieldValidator ID="rfvRemoto" runat="server" ControlToValidate="nbRemoto">*</asp:RequiredFieldValidator></td>
                                                            </tr>
                                                        </table>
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
                                                    </td>
                                                </tr>
                                            </table>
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
