<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmBuscarExpedientes.aspx.vb"
    Inherits="UI_webForm_frmBuscarExpedientes" %>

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
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">BUSCAR EXPEDIENTES</asp:Label></td>
                                                </tr>
                                                <tr style="height: 15px">
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td style="width: 120px" align="right">
                                                                    <asp:Label ID="lblMateria" runat="server" CssClass="TextoEtiqueta" Text="Materia:"></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblDescripcionMateria" runat="server" CssClass="TextoEtiqueta" Text="Administrativo"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 120px" align="right">
                                                                    <asp:Label ID="lblTipo" runat="server" CssClass="TextoEtiqueta" Text="Entidad Administrativa:"></asp:Label></td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" Width="300px" CssClass="TextoDetalle">
                                                                    </asp:DropDownList>
                                                                    <asp:Button ID="btnBuscarExpedientesRelacionados" runat="server" CssClass="BotonEstandar"
                                                                        Text="Buscar" Width="90px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 120px" align="right">
                                                                    <asp:Label ID="lblNumeroExpediente" runat="server" CssClass="TextoEtiqueta" Text="Nro. Expediente:"></asp:Label></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                                                        Width="295px"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 120px" align="right">
                                                                    <asp:Label ID="lblPaternoEmpleadoGrupoTelefonica" runat="server" CssClass="TextoEtiqueta"
                                                                        Text="Involucrado:"></asp:Label></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtLitiganteInvolucrado" runat="server" CssClass="TextoDetalle"
                                                                        MaxLength="100" Width="295px"></asp:TextBox>
                                                                    <asp:DropDownList ID="ddlTipoLitiganteInvolucrado" runat="server" Width="200px" CssClass="TextoDetalle">
                                                                    </asp:DropDownList><br />
                                                                </td>
                                                            </tr>
                                                            <tr style="height: 15px">
                                                                <td style="width: 120px">
                                                                </td>
                                                                <td>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" colspan="2">
                                                                    <asp:GridView ID="gvExpedientesAdministrativosEncontrados" runat="server" AllowPaging="True"
                                                                        AutoGenerateColumns="False" PageSize="6" Width="100%">
                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                        <Columns>
                                                                            <asp:BoundField HeaderText="NRO.">
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle Width="10%" VerticalAlign="Top" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="NUM. EXPEDIENTE">
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle Width="5%" VerticalAlign="Top" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="ASUNTO" DataField="tablc_vDescripcion">
                                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="25%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="DEMANDANTE" DataField="peemc_vNombrePersonaEmpresaE">
                                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="10%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="JUZGADO" DataField="entic_vNombreEntidadDependencia">
                                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="20%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="DEMANDADO" DataField="peemc_vNombrePersonaEmpresaO">
                                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="10%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField HeaderText="EXP. ADMIN. ASOC." DataField="expec_vNumeroExpedientes">
                                                                                <ItemStyle VerticalAlign="Top" Width="20%" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                        <HeaderStyle CssClass="GrillaTituloInterior" />
                                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                    </asp:GridView>
                                                                    <asp:Label ID="lblResultadoExpedientesRelacionadosEncontrados" runat="server" CssClass="ResultadoBusqueda"
                                                                        Visible="False"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" colspan="2" style="width: 100%"><input id="hCodigo_expec_vNumeroExpediente"
                                                                            runat="server" name="hCodigo_expec_vNumeroExpediente" style="width: 16px;
                                                                            height: 16px; size: 1" type="hidden" />
                                                                    <input id="hCodigo_tablc_vDescripcion"
                                                                            runat="server" name="hCodigo_tablc_vDescripcion" style="width: 16px;
                                                                            height: 16px; size: 1" type="hidden" />
                                                                    <input id="hCodigo_expec_vIdCodigoSilmax"
                                                                            runat="server" name="hCodigo_expec_vIdCodigoSilmax" style="width: 16px;
                                                                            height: 16px; size: 1" type="hidden" />
                                                                    <input id="hGrillaIndicePaginaExpedienteRelacionadoEncontrado" runat="server" name="hGrillaIndicePaginaExpedienteRelacionadoEncontrado"
                                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hCodigoExpedienteRelacionadoEncontrado"
                                                                            runat="server" name="hCodigoExpedienteRelacionadoEncontrado" style="width: 16px;
                                                                            height: 16px; size: 1" type="hidden" /><asp:Label ID="lblTotalRegistrosExpedientesRelacionadosEncontrados"
                                                                                runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" colspan="2">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td style="text-align: right">
                                                                                <asp:Button ID="btnGrabarExpedienteRelacionado" runat="server" CssClass="BotonEstandar"
                                                                                    Text="Agregar" Width="90px" /></td>
                                                                            <td style="width: 20px">
                                                                            </td>
                                                                            <td style="text-align: left">
                                                                                <asp:Button ID="btnCancelar" runat="server" CssClass="BotonEstandar"
                                                                                    Text="Cerrar" Width="90px" /></td>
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
