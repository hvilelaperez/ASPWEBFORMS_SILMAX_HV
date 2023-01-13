<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmBuscarExpediente.aspx.vb"
    Inherits="UI_reportes_frmBuscarExpediente" %>

<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js">
    </script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr style="width: 100%; vertical-align: top">
                <!--Region de Trabajo del Desarrollador -->
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                            <td style="width: 100%;">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                <tr>
                                                    <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 14px">
                                                        <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">BUSCAR EXPEDIENTE</asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                    <td align="left" colspan="3">
                                                        <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                            Width="100%" Enabled="False">
                                                        </asp:DropDownList></td>
                                                    <td style="width: 30%; height: 20px;" class="TablaColumnaDetalle">
                                                        &nbsp;&nbsp;
                                                        <asp:Button ID="btnBuscar" runat="server" CssClass="BotonEstandar" Text="Buscar"
                                                            Width="58px" /></td>
                                                    <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                    <td align="right" colspan="3">
                                                        <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                            Width="100%" Enabled="False">
                                                        </asp:DropDownList></td>
                                                    <td style="width: 30%; height: 20px;" class="TablaColumnaDetalle">
                                                    </td>
                                                    <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="6" style="height: 20px" class="TablaColumnaDetalle">
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%; height: 19px;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Nro Expediente:</asp:Label></td>
                                                    <td style="width: 30%; height: 19px;" class="TablaColumnaDetalle">
                                                        <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoDetalle" Width="100%"></asp:TextBox></td>
                                                    <td style="width: 5%; height: 19px;" class="TablaColumnaDetalle">
                                                    </td>
                                                    <td align="right" style="width: 10%; height: 19px;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                    <td style="width: 30%; height: 19px;" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="100%">
                                                        </asp:DropDownList></td>
                                                    <td style="width: 5%; height: 19px;" class="TablaColumnaDetalle">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                    </td>
                                                    <td style="width: 30%;" class="TablaColumnaDetalle">
                                                        <asp:RadioButton ID="rbDemandante" runat="server" Text="Demandante" CssClass="TextoEtiqueta"
                                                            GroupName="Grupo" Checked="True" />
                                                        &nbsp;
                                                        <asp:RadioButton ID="rbDemandado" runat="server" Text="Demandado" CssClass="TextoEtiqueta"
                                                            GroupName="Grupo" /></td>
                                                    <td style="width: 5%" class="TablaColumnaDetalle">
                                                    </td>
                                                    <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                    </td>
                                                    <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                    </td>
                                                    <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%; height: 20px" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                    <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="100%">
                                                        </asp:DropDownList></td>
                                                    <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                    </td>
                                                    <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                                    <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                        </td>
                                                    <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%; height: 27px;" class="TablaColumnaEtiqueta   ">
                                                    </td>
                                                    <td style="width: 30%; height: 27px;" class="TablaColumnaDetalle">
                                                        <asp:ListBox ID="ListEmpresa" runat="server" Width="100%" CssClass="TextoEstandar"
                                                            Height="100%"></asp:ListBox></td>
                                                    <td style="width: 5%; height: 27px;" align="right" valign="top" class="TablaColumnaDetalle">
                                                        <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar"
                                                            Text="+" Width="20px" /><br />
                                                        <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar"
                                                            Text="-" Width="20px" />
                                                    </td>
                                                    <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                        <asp:Button ID="btnActualizarLista1" runat="server" Text="List" Width="26px" /></td>
                                                    <td style="width: 30%; height: 27px" class="TablaColumnaDetalle">
                                                        <asp:ListBox ID="ListLocalidad" runat="server" Width="100%" CssClass="TextoEstandar"
                                                            Height="100%"></asp:ListBox></td>
                                                    <td style="width: 5%; height: 27px" align="right" class="TablaColumnaDetalle">
                                                        <asp:Button ID="btnAdicionarLocalidad" runat="server" CssClass="BotonEstandar"
                                                            Text="+" Width="20px" /><br />
                                                        <asp:Button ID="btnQuitarLocalidad" runat="server" CssClass="BotonEstandar"
                                                            Text="-" Width="20px" /></td>
                                                </tr>
                                                <tr>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%; height: 74px;" align="center">
                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                    <tr>
                                        <td align="center" style="height: 6px">
                                            <asp:GridView ID="gridv" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                PageSize="6" Width="100%">
                                                <RowStyle CssClass="ItemGrilla" />
                                                <PagerStyle CssClass="PagerGrilla" />
                                                <HeaderStyle CssClass="GrillaTituloInterior" />
                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                <Columns>
                                                    <asp:BoundField HeaderText="NRO." />
                                                    <asp:BoundField DataField="expec_iIdExpediente" HeaderText="expec_iIdExpediente"
                                                        SortExpression="expec_iIdExpediente" Visible="False" />
                                                    <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="Empresa" SortExpression="peemc_vNombrePersonaEmpresa" />
                                                    <asp:BoundField DataField="vLocalidad" HeaderText="Localidad" SortExpression="vLocalidad" />
                                                    <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="Nro Expediente" SortExpression="expec_vNumeroExpediente" />
                                                    <asp:BoundField DataField="tablc_vDescripcion_Asunto" HeaderText="Asunto" SortExpression="tablc_vDescripcion_Asunto" />
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 100%; text-align: right;">
                                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoEtiqueta" Visible="False">Cantidad Registros:</asp:Label><asp:Label
                                                ID="lblTotalBdRegistro" runat="server" CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="width: 100%; height: 2px;" align="center">
                                            <asp:Button ID="btnAceptar" runat="server" CssClass="BotonEstandar"
                                                Text="Agregar" Width="90px" />
                                            &nbsp;&nbsp;
                                            <asp:Button ID="btnCancelar" runat="server" CssClass="BotonEstandar" Text="Cerrar"
                                                Width="90px" CausesValidation="False" /><!-- Grilla --></td>
                                    </tr>
                                </table>
                                <input id="hExpediente" runat="server" name="hCodigo_expec_vNumeroExpediente" style="width: 16px;
                                    height: 16px; size: 1" type="hidden" />
                                <input id="hNroExpediente" runat="server" name="hCodigo_expec_vNumeroExpediente" style="width: 16px;
                                    height: 16px; size: 1" type="hidden" />
                                <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina" style="width: 16px;
                                    height: 16px; size: 1" type="hidden" /><input id="hGrillaColumnaOrdenamiento" runat="server"
                                        name="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden" /></td>
                        </tr>
                    </table>
                    <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
