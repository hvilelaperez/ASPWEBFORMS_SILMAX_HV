<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarAreaGestionEvaluador.aspx.vb" Inherits="UI_mantenimiento_frmAdministrarAreaGestionEvaluador" %>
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
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                <tr class="TablaFilaTitulo">
                                                    <td align="center" style="height: 24px">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE EVALUADOR</asp:Label></td>
                                                </tr>
                                                
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td style="width: 167px; text-align: right" class="TablaColumnaEtiqueta">
                                                                    </td>
                                                                <td class="TablaColumnaDetalle">
                                                                    </td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td style="width: 167px; text-align: right" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblEvaluador" CssClass="TextoEtiqueta" runat="server" Text="Evaluador :"></asp:Label></td>
                                                                <td class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtEvaluador" runat="server" CssClass="textoDetalle"></asp:TextBox>
                                                                    <asp:ImageButton ID="imgbBuscarEmpleado" runat="server" Height="15px" Width="17px" ImageUrl="~/Images/body/icons/insertar.gif" ToolTip="Buscar" />
                                                                    <input id="hiCodigoArea" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                                                    <input id="hiTIpoEXpediente" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                                                    <input id="hiCodigoEmpresa" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" /></td>
                                                                </tr>
                                                            <tr>
                                                                <td class="TablaColumnaEtiqueta" style="width: 167px; height: 30px; text-align: right">
                                                                    <asp:Label ID="lblArea" CssClass="TextoEtiqueta" runat="server" Text="Area :"></asp:Label></td>
                                                                <td class="TablaColumnaDetalle" style="height: 30px">
                                                                    <asp:DropDownList ID="ddlbArea" runat="server" CssClass="TextoEstandar">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="TablaColumnaEtiqueta" style="width: 167px; height: 30px; text-align: right">
                                                                    <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta" Text="Tipo Expediente :"></asp:Label></td>
                                                                <td class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlbTipoExpediente" runat="server" CssClass="TextoEstandar">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                        </table>
                                                        </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 250px;">
                                                                    &nbsp;<asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar"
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
