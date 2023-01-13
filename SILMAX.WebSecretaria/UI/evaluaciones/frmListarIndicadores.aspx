<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmListarIndicadores.aspx.vb" Inherits="UI_evaluaciones_frmListarIndicadores" %>


<%@ Register Src="../../UserControls/ucComboListaTablas.ascx" TagName="ucComboListaTablas"
    TagPrefix="uc5" %>

<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>

<%@ Register Src="../../UserControls/ucCalendarioTool.ascx" TagName="ucCalendarioTool"
    TagPrefix="uc3" %>

<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>

<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
            text-align: center">
            <tr valign="top">
                <td style="width: 5px">
                </td>
                <td>
                    <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                        text-align: center">
                        <tr style="vertical-align: top">
                            <!--Region de la Cabecera-->
                            <td id="cCabecera">
                                <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                            </td>
                        </tr>
                        <tr style="width: 100%; vertical-align: top">
                            <!--Region de Trabajo del Desarrollador -->
                            <td align="left">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                               <ContentTemplate>
                                                       
                                <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                    height: 400px; text-align: left">
                                    <tr>
                                        <td valign="top">
                                            <table style="width: 100%">
                                                <tr>
                                                    <td align="center" class="TablaFilaTitulo">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal" Text="MODULO DE PROGRAMACION - INDICADORES"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%" class="tablaFiltros">
                                                            <tr>
                                                                <td class="control" style="width: 15%">
                                                                    Area:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <uc5:ucComboListaTablas ID="ucComboArea" runat="server" Combo_Width="90%" Combo_CssClass="TextoEstandar" />
                                                                </td>
                                                                <td class="control" style="width: 15%">
                                                                    Periodo:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <table style="width: 100%">
                                                                        <tr>
                                                                            <td colspan="1">
                                                                                <asp:Label ID="lblPeriodoDes" runat="server" CssClass="TextoNegro"></asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblFIniPeriodo" runat="server" CssClass="TextoNegro"></asp:Label>&nbsp;
                                                                                <asp:Label ID="lblFFinPeriodo" runat="server" CssClass="TextoNegro"></asp:Label></td>
                                                                        </tr>
                                                                    </table>
                                                                </td></tr>
                                                            <tr>
                                                                <td class="control" style="width: 15%">
                                                                    Estado:</td>
                                                                <td class="input" style="width: 35%"><uc5:ucComboListaTablas ID="ucEstadoIndicador" runat="server" Combo_Width="90%" Combo_CssClass="TextoEstandar" /></td>
                                                                <td class="control" style="width: 15%">
                                                                </td>
                                                                <td class="input" style="width: 35%">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" colspan="4">
                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" />&nbsp;<asp:Button ID="btnBuscar" runat="server" CausesValidation="False"
                                                                            CssClass="BotonEstandarPrincipal" Text="Buscar" OnClick="btnBuscar_Click" /></td>
                                                            </tr>
                                                        </table>
                                                         
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <uc4:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="gvBolsaIndicadores" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCommand="gvBolsaIndicadores_RowCommand">
                                                            <RowStyle CssClass="ItemGrilla" />
                                                            <PagerStyle CssClass="PagerGrilla" />
                                                            <HeaderStyle CssClass="GrillaTitulo" />
                                                            <Columns>
                                                               <asp:TemplateField ShowHeader="False">
                                                                    <ItemTemplate>
                                                                        <asp:ImageButton ID="ibtnEditar" runat="server" CausesValidation="false" CommandName="iBtnEditarIndicador" 
                                                                            CommandArgument = '<%# Bind("peatc_iIdPeriodo_AreaGestion_TipoExpediente") %>' ImageUrl="~/Images/imaMant/ic_editar.gif" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle Width="5%" />
                                                                </asp:TemplateField>
                                                                <asp:ButtonField ButtonType="Image" ImageUrl="~/Images/imaMant/ic_delete.gif" Text="Bot&#243;n">
                                                                    <ItemStyle Width="5%" />
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:ButtonField>
                                                                <asp:BoundField HeaderText="Area" DataField="tablc_vDescripcionAreaGestion" 
                                                                        ItemStyle-Width = "30%" ItemStyle-HorizontalAlign="Left" 
                                                                        HeaderStyle-HorizontalAlign="Center"  />
                                                                <asp:BoundField HeaderText="Periodo" DataField="peric_vNombrePeriodo" 
                                                                        ItemStyle-Width = "30%" ItemStyle-HorizontalAlign="Left" 
                                                                        HeaderStyle-HorizontalAlign="Center"  />
                                                                <asp:BoundField HeaderText="Estado" DataField="tablc_vDescripcionPeriodoAreaGestionTipoExpediente" 
                                                                        ItemStyle-Width = "15%" ItemStyle-HorizontalAlign="Center" 
                                                                        HeaderStyle-HorizontalAlign="Center"  />
                                                                <asp:BoundField HeaderText="F de Registro" DataField="peatc_dFechaRegistra" 
                                                                        ItemStyle-Width = "15%" ItemStyle-HorizontalAlign="Center" 
                                                                        HeaderStyle-HorizontalAlign="Center"  />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                    </td>
                                                </tr>
                                            </table>
                                        
                                        </td>
                                    </tr>
                                </table>
                              </ContentTemplate>
                            </asp:UpdatePanel>
                                <input id="txthIdPeriodo" runat="server" type="hidden" /></td>
                        </tr>
                        <tr style="width: 100%; vertical-align: top">
                            <!--Region del Pie de Pagina-->
                            <td id="cPiePagina">
                                <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
