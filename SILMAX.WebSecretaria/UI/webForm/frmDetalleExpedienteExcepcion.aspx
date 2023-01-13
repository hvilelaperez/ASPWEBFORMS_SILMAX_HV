<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteExcepcion.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteExcepcion" %>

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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE EXCEPCIONES</asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table style="width: 100%" cellpadding="1" cellspacing="1" border="0">
                                                <tr>
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblTipoExcepcion" runat="server" CssClass="TextoEtiqueta" Text="Tipo Excepcion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlTipoExcepcion" runat="server" CssClass="TextoDetalle" Width="80%">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvTipoExcepcion" runat="server" ControlToValidate="ddlTipoExcepcion">*</asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 30%" align="right" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblFechaExcepcion" CssClass="TextoEtiqueta" runat="server" Text="Fecha Excepcion :"></asp:Label></td>
                                                    <td style="width: 50%" align="left" class="TablaColumnaDetalle">
                                                        <dc:DateControl ID="calFechaExcepcion" runat="server" MaxLength="10" 
                                                            CssClass="TextoDetalle"></dc:DateControl>
                                                        <asp:RequiredFieldValidator ID="rfvFechaExcepcion" runat="server" ControlToValidate="calFechaExcepcion">*</asp:RequiredFieldValidator></td>
                                                </tr>
                                                <tr id="filaFechaAbsolucion" runat="server">
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblFechaAbsolucion" runat="server" CssClass="TextoEtiqueta" Text="Fecha Absolucion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <dc:DateControl ID="calFechaAbsolucion" runat="server" MaxLength="10" 
                                                            CssClass="TextoDetalle"></dc:DateControl></td>
                                                </tr>
                                                <tr id="filaResolucionExcepcion" runat="server">
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblResolucionExcepcion" runat="server" CssClass="TextoEtiqueta" Text="Resolucion Excepcion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlResolucionExcepcion" runat="server" CssClass="TextoDetalle"
                                                            Width="80%">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr id="filaNumeroResolucion" runat="server">
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblNumeroResolucion" runat="server" CssClass="TextoEtiqueta" Text="Nro. Resolucion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:TextBox ID="txtNroResolucion" runat="server" MaxLength="20" CssClass="TextoDetalle"
                                                            Width="30%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblApelacion" runat="server" CssClass="TextoEtiqueta" Text="Apelacion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlApelacion" runat="server" CssClass="TextoDetalle" Width="25%">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr id="filaDefensa" runat="server">
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="LblDefensa" runat="server" CssClass="TextoEtiqueta" Text="Defensa :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlDefensa" runat="server" CssClass="TextoDetalle" Width="25%">
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr id="filaFechaPresenta" runat="server">
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblFechaPresentaDefensa" runat="server" CssClass="TextoEtiqueta" Text="Fecha Presenta Defensa :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <dc:DateControl ID="calFechaPresentaDefensa" runat="server" MaxLength="10" 
                                                            CssClass="TextoDetalle"></dc:DateControl></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblObservacionExcepcion" runat="server" CssClass="TextoEtiqueta" Text="Observacion Excepcion :"></asp:Label></td>
                                                    <td align="left" style="width: 50%" class="TablaColumnaDetalle">
                                                        <asp:TextBox ID="txtObservacionExcepcion" runat="server" MaxLength="2000" TextMode="MultiLine"
                                                            CssClass="TextoDetalle" Width="80%"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvObservacion" runat="server" ControlToValidate="txtObservacionExcepcion">*</asp:RequiredFieldValidator></td>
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
