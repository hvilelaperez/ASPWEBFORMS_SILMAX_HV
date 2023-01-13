<%@ Control Language="VB" AutoEventWireup="false" CodeFile="UcAreaGestionTipoExpedienteIndicadorPeriodo.ascx.vb" Inherits="UserControls_UcAreaGestionTipoExpedienteIndicadorPeriodo" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td align="center">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanelFiltroPrincipal" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Tipo Periodo</asp:Label></td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAreaGestion_IndicadorPeriodo" runat="server" CssClass="TextoEstandar" Width="350px">
                                                              
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion_IndicadorPeriodo"
                                                            runat="server" ControlToValidate="ddlAreaGestion_IndicadorPeriodo" Width="11px">*</asp:RequiredFieldValidator></td>
                                                        <td>
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Estado: </asp:Label></td>
                                                        <td>
                                                        <asp:DropDownList ID="ddlAreaGestion_IndicadorEstado" runat="server" CssClass="TextoEstandar" Width="350px">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion_Estado"
                                                            runat="server" ControlToValidate="ddlAreaGestion_IndicadorEstado" Width="11px">*</asp:RequiredFieldValidator></td>   
                                                                        
                                                    <td>
                                                        <asp:Button ID="btnConsultar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Consultar" Width="70px" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                   <input id="hIdAreaGestion" runat="server" name="hIdAreaGestion" style="width: 16px; height: 16px; size: 1" type="hidden" />
                                    <input id="hPeric_iIdPeriodo" runat="server" name="hPeric_iIdPeriodo" style="width: 16px; height: 16px; size: 1" type="hidden" /></td>
                            </tr>
                        </table>
                        <uc1:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td>
            <asp:UpdatePanel ID="UpTAB" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                            <td style="width: 100%">
                                <asp:MultiView ID="mvTAB" runat="server" ActiveViewIndex="0">
                                    <asp:View ID="vTab1" runat="server">
                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                            <tr valign="top">
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                        <tr>
                                                            <td>
                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                    <!-- Titulo de la tabla -->
                                                                    <!-- Seccion de Filtros -->
                                                                    <tr>
                                                                        <td>
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%" id="TABLE2">
                                                                                <tr>
                                                                                    <td style="width: 100%">
                                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                            <tr>
                                                                                                <td style="width: 100%" valign="top">
                                                                                                    <!-- Grilla -->
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                        <tr align="center" valign="top">
                                                                                                            <td align="center" style="width: 100%">
                                                                                                                <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%" AutoGenerateColumns="False">
                                                                                                                    <FooterStyle CssClass="FooterGrilla" />
                                                                                                                    <Columns>
                                                                                                                        <asp:BoundField DataField="peric_iIdPeriodo" HeaderText="ID Periodo" />
                                                                                                                        <asp:BoundField HeaderText="Nombre Periodo" DataField="peric_vNombrePeriodo" />
                                                                                                                        <asp:BoundField HeaderText="Fecha Inicio" DataField="peric_dFechaInicioPeriodo" />
                                                                                                                        <asp:BoundField HeaderText="Fecha Fin" DataField="peric_dFechaFinPeriodo" />
                                                                                                                        <asp:BoundField HeaderText="Tipo Periodo" DataField="DescripcionPeriodo" />
                                                                                                                        <asp:BoundField HeaderText="Estado Periodo" DataField="DescripcionEstado" />
                                                                                                                        <asp:TemplateField HeaderText="Detalle">
                                                                                                                            <ItemTemplate>
                                                                                                                                <asp:ImageButton ID="imgButton" runat="server" ImageUrl="~/Images/imgWeb/ico_check.gif" />
                                                                                                                            </ItemTemplate>
                                                                                                                        </asp:TemplateField>
                                                                                                                    </Columns>
                                                                                                                    <RowStyle CssClass="ItemGrilla" />
                                                                                                                    <PagerStyle CssClass="PagerGrilla" />
                                                                                                                    <HeaderStyle CssClass="GrillaTitulo" />
                                                                                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                                </asp:GridView>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="right" style="width: 100%">
                                                                                                                <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" /><input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina"
                                                                                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hGrillaColumnaOrdenamiento"
                                                                                                                            runat="server" name="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1"
                                                                                                                            type="hidden" /><asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoEtiqueta"
                                                                                                                                Visible="False">TOTAL REGISTROS:&nbsp;</asp:Label><asp:Label ID="lblTotalBdRegistro"
                                                                                                                                    runat="server" CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label></td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="center" style="width: 100%; height: 19px;">
                                                                                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                    <!-- Fin Grilla -->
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
                                    </asp:View>
                                </asp:MultiView>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnConsultar" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>


