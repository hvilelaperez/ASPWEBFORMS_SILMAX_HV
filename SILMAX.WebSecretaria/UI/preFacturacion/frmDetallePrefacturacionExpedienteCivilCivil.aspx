<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetallePrefacturacionExpedienteCivilCivil.aspx.vb"
    Inherits="UI_preFacturacion_frmDetallePrefacturacionExpedienteCivilCivil" %>

<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
       
        <table id="TablaAreaTrabajo" cellspacing="0" cellpadding="0" style="width: 100%;
            text-align: center" border="0">
            <tr class="TablaFilaTitulo">
                <td align="center" >
                    <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRAR DETALLE DE PREFACTURA</asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center" >
                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%;">
                        <tr>
                            <td align="right" valign="middle" style="width: 36%" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Width="140px">Nro Paquete :</asp:Label>
                            </td>
                            <td style="width: 85%" valign="middle" align="left" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtNroPaquete" runat="server" CssClass="TextoDetalle" Width="50%"
                                    Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="lblDescricion" runat="server" CssClass="TextoEtiqueta" Width="140px">Fecha de Realizacion :</asp:Label>
                            </td>
                            <td style="width: 85%;" valign="middle" align="left" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtFechaRealizacion" runat="server" CssClass="TextoDetalle" Width="50%"
                                    Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Width="140px">Periodo Comprendido :</asp:Label>
                            </td>
                            <td style="width: 85%;" valign="middle" align="left" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtPeriodoComprendido" runat="server" CssClass="TextoDetalle" Width="90%"
                                    Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Width="140px">Asesor :</asp:Label>
                            </td>
                            <td align="left" style="width: 85%" valign="middle" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtAsesor" runat="server" CssClass="TextoDetalle" Width="90%" Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta" Width="140px">Empresa :</asp:Label>
                            </td>
                            <td align="left" style="width: 85%;" valign="middle" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtEmpresa" runat="server" CssClass="TextoDetalle" Width="90%" Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta" Width="140px">Moneda :</asp:Label>
                            </td>
                            <td align="left" style="width: 85%;" valign="middle" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtMoneda" runat="server" CssClass="TextoDetalle" Width="127px"
                                    Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta" Width="140px">Monto :</asp:Label>
                            </td>
                            <td align="left" style="width: 85%;" valign="middle" class="TablaColumnaDetalle">
                                <asp:TextBox ID="txtMonto" runat="server" CssClass="TextoDetalle" Width="127px" Enabled="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" style="width: 36%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta" Width="140px">Estado :</asp:Label>
                            </td>
                            <td align="left" style="width: 85%;" valign="middle" class="TablaColumnaDetalle">
                                <asp:DropDownList ID="ddlEstadoPrefactura" runat="server" CssClass="TextoDetalle"
                                    Width="50%">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 10px">
                <td >
                </td>
            </tr>
            <tr>
                <td align="center" >
                    <table cellspacing="1" cellpadding="1" width="40%" border="0">
                        <tr>
                            <td align="center" style="width: 50%">
                                <asp:Button CausesValidation="true" ID="ibtnAceptar" runat="server" CssClass="BotonEstandar"
                                    Text="Aceptar" />
                            </td>
                            <td align="center" style="width: 50%">
                                <asp:Button ID="ibtnCancelar" runat="server" Text="Cancelar" CausesValidation="False"
                                    CssClass="BotonEstandar"></asp:Button>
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
