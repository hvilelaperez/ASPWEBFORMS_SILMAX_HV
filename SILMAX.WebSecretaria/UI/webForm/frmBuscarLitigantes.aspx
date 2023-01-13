<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmBuscarLitigantes.aspx.vb"
    Inherits="UI_webForm_frmBuscarLitigantes" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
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
                                                    <td align="center">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">[Titulo del Formulario]</asp:Label></td>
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
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td align="left" style="width: 100%;" valign="top">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td style="width: 130px" align="right">
                                                                                            <asp:Label ID="lblTipo" runat="server" Text="Tipo:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlTipoPersona" runat="server" Width="51%" CssClass="TextoDetalle"
                                                                                                AutoPostBack="True">
                                                                                            </asp:DropDownList></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 130px" align="right">
                                                                                            <asp:Label ID="lblNumeroDocumento" runat="server" Text="Nro. Documento:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtNumeroDocumento" runat="server" MaxLength="20" Width="50%" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 130px" align="right">
                                                                                            <asp:Label ID="lblPaternoEmpleadoGrupoTelefonica" runat="server" Text="Apellidos y Nombres:"
                                                                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtApellidosNombresEmpleadoGrupoTelefonica" runat="server" MaxLength="200"
                                                                                                Width="50%" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 130px" align="right">
                                                                                            <asp:Label ID="lblCIPEmpleadoGrupoTelefonica" runat="server" Text="C.I.P:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtCIPEmpleadoGrupoTelefonica" runat="server" MaxLength="20" Width="50%"
                                                                                                CssClass="TextoDetalle"></asp:TextBox>
                                                                                            <asp:Button ID="btnBuscarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Buscar"  CausesValidation="False" /></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right">
                                                                                <asp:Button ID="btnNuevoEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                    Text="Nuevo"  CausesValidation="False" />&nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <asp:GridView ID="gvEmpleadoGrupoTelefonica" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                                    PageSize="6" Width="100%">
                                                                                    <Columns>
                                                                                        <asp:BoundField HeaderText="NRO.">
                                                                                            <ItemStyle Width="10%" />
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="PERSONA/EMPRESA">
                                                                                            <ItemStyle Width="90%" HorizontalAlign="Left" />
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                        </asp:BoundField>
                                                                                    </Columns>
                                                                                    <RowStyle CssClass="ItemGrilla" />
                                                                                    <HeaderStyle CssClass="GrillaTituloInterior" />
                                                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                    <PagerStyle CssClass="PagerGrilla" />
                                                                                </asp:GridView>
                                                                                <asp:Label ID="lblResultadoPersonaEmpresa" runat="server" CssClass="ResultadoBusqueda"
                                                                                    Visible="False"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="height: 23px"><input id="hTipoPersonaEmpresa"
                                                                                        runat="server" name="hTipoPersonaEmpresa" style="width: 15px; height: 15px;"
                                                                                        type="hidden" />
                                                                                <input id="hNombrePersonaEmpresa"
                                                                                        runat="server" name="hNombrePersonaEmpresa" style="width: 15px; height: 15px;"
                                                                                        type="hidden" />
                                                                                <input id="hGrillaIndicePaginaPersonaEmpresa" runat="server" name="hGrillaIndicePaginaPersonaEmpresa"
                                                                                    style="width: 15px; height: 15px;" type="hidden" /><input id="hCodigoPersonaEmpresa"
                                                                                        runat="server" name="hCodigoPersonaEmpresa" style="width: 15px; height: 15px;"
                                                                                        type="hidden" /><asp:Label ID="lblTotalRegistrosPersonaEmpresa" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <table id="Table1" border="0" cellpadding="0" cellspacing="0" style="width: 100%"
                                                                                    runat="server" visible="false">
                                                                                    <tr>
                                                                                        <td>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkTerceroResponsable" runat="server" Text="Tercero civilmente responsable"
                                                                                                CssClass="TextoDetalle" TextAlign="Left" /></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="right">
                                                                                            <asp:Label ID="lblContrata" runat="server" Text="Contrata:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddlEmpresaContrata" runat="server" Width="70%" CssClass="TextoDetalle">
                                                                                            </asp:DropDownList></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td align="right">
                                                                                            <asp:Button ID="btnGrabarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Agregar"  CausesValidation="False" /></td>
                                                                                        <td align="center" style="width: 20px">
                                                                                        </td>
                                                                                        <td align="left">
                                                                                            <asp:Button ID="btnCancelar" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Cerrar"  CausesValidation="False" /></td>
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
