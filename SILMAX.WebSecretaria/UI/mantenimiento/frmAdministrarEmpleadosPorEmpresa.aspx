<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarEmpleadosPorEmpresa.aspx.vb" Inherits="UI_mantenimiento_frmAdministrarEmpleadosPorEmpresa" %>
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
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">EMPLEADOS POR EMPRESA</asp:Label></td>
                                                </tr>
                                                
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td style="width: 285px; text-align: right; height: 19px;" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblEmpresa" runat="server" CssClass="TextoEtiqueta" Text="Empresa :"></asp:Label><asp:DropDownList ID="ddlbEmpresas" runat="server" CssClass="TextoEstandar"
                                                                        Width="154px">
                                                                    </asp:DropDownList></td>
                                                                <td class="TablaColumnaDetalle" style="height: 19px">
                                                                    <asp:Button ID="btnEnviar" runat="server" Text="Consultar" CssClass="BotonEstandar"
                                                                        CausesValidation="False"  />
                                                                 <input id="hiCodigoEmpresa" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                                                </td>
                                                                 <td style="height: 19px">
                                                                 </td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td class="TablaColumnaEtiqueta" style="width: 285px">
                                                                    <asp:Label ID="lblNombre" runat="server" CssClass="TextoEtiqueta" Text="Nombre :"></asp:Label><asp:TextBox
                                                                        ID="TextBox1" runat="server"></asp:TextBox></td>
                                                                <td class="TablaColumnaDetalle">
                                                                    </td>
                                                                 
                                                                </tr>
                                                            <tr style="height: 30px">
                                                                <td class="TablaColumnaEtiqueta" style="width: 285px; height: 30px; text-align: right">
                                                                  <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%" AutoGenerateColumns="False">
                                                                                                                    <FooterStyle CssClass="FooterGrilla" />
                                                                                                                    <Columns>
                                                                                                                        <asp:BoundField HeaderText="NRO">
                                                                                                                            <ItemStyle Width="2%" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField HeaderText="Codigo">
                                                                                                                            <ItemStyle Width="10%" />
                                                                                                                        </asp:BoundField>
                                                                                                                    </Columns>
                                                                                                                    <RowStyle CssClass="ItemGrilla" />
                                                                                                                    <PagerStyle CssClass="PagerGrilla" />
                                                                                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                                </asp:GridView>
                                                                    </td>
                                                                <td class="TablaColumnaDetalle" style="height: 30px">
                                                                    </td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td class="TablaColumnaEtiqueta" style="width: 285px; height: 30px; text-align: right">
                                                                    <asp:Button ID="btnAceptar" runat="server" Text="Agregar" CssClass="BotonEstandar"
                                                                        CausesValidation="False"  />
                                                                    <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" CssClass="BotonEstandar"
                                                                        CausesValidation="False"  /></td>
                                                                <td class="TablaColumnaDetalle" style="height: 30px">
                                                                    </td>
                                                            </tr>
                                                        </table>
                                                        &nbsp;&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 250px;">
                                                                    </td>
                                                                <td style="width: 20px">
                                                                </td>
                                                                <td style="text-align: left">
                                                                    &nbsp;</td>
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

