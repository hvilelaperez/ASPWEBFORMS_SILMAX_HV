<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucAreaGEstionTipoEXpedienteEvaluadorl.ascx.vb" Inherits="UserControls_ucAreaGEstionTipoEXpedienteEvaluadorl" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>

<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td style="width: 100%">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    <asp:UpdatePanel ID="UpdatePanelFiltroPrincipal" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="text-align: right; height: 41px;">
                                                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Area</asp:Label></td>
                                                    <td style="height: 41px">
                                                        <asp:DropDownList ID="ddlAreaGestion_Areas" runat="server" CssClass="TextoEstandar"
                                                            AutoPostBack="True" Width="350px" OnSelectedIndexChanged="ddlAreaGestion_Areas_SelectedIndexChanged">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion_TipoArea" runat="server"
                                                            ControlToValidate="ddlAreaGestion_Areas" Width="11px">*</asp:RequiredFieldValidator>&nbsp;
                                                    </td>
                                                    <td style="text-align: right; height: 41px;">
                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Expediente</asp:Label></td>
                                                    <td style="height: 41px"><asp:DropDownList ID="ddlAreaGestion_Expediente" runat="server" CssClass="TextoEstandar"
                                                            AutoPostBack="True" Width="350px">
                                                    </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvAreaGestion_Expediente" runat="server" ControlToValidate="ddlAreaGestion_Expediente"
                                                            Width="11px">*</asp:RequiredFieldValidator></td>
                                                    <td style="height: 41px">
                                                        <asp:Button ID="btnConsultar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Consultar" Width="70px" OnClick="btnConsultar_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel><input id="hiCodEmpresa" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                    <input id="hiArea" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                    <input id="hiTipoExpediente" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" /></td>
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
                            <td align="left">
                                </td>
                        </tr>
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
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                <tr>
                                                                                    <td style="height: 19px">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%">
                                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                            <tr>
                                                                                                <td align="right" style="width: 100%" valign="top">
                                                                                                    <asp:Button ID="btnNuevo" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Nuevo" Width="70px" ToolTip="Nuevo" /></td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="center" style="width: 100%; height: 19px;">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="width: 100%" valign="top">
                                                                                                    <!-- Grilla -->
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                        <tr align="center" valign="top">
                                                                                                            <td>
                                                                                                                <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%" AutoGenerateColumns="False">
                                                                                                                    <FooterStyle CssClass="FooterGrilla" />
                                                                                                                    <Columns>
                                                                                                                        <asp:BoundField HeaderText="NRO">
                                                                                                                            <ItemStyle Width="2%" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField HeaderText="Nombre" DataField="peemc_vNombrePersonaEmpresa">
                                                                                                                            <ItemStyle  Width="14%" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField HeaderText="Tipo Persona" DataField="Tipo_Persona">
                                                                                                                            <ItemStyle Width="13%" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        
                                                                                                                        <asp:BoundField DataField="Nombre_del_AreaGestion" HeaderText="Area" >
                                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                                            <ItemStyle HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                                                                                                                                    
                                                                                                                        <asp:BoundField DataField="Nombre_TipoExpediente" HeaderText="Tipo Expediente" >
                                                                                                                            <ItemStyle HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="Estado" HeaderText="Estado" >
                                                                                                                            <ItemStyle HorizontalAlign="Center" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:TemplateField>
                                                                                                                            <ItemTemplate>
                                                                                                                                <asp:ImageButton ID="imbConsultar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                                                                                    ToolTip="Modificar" />
                                                                                                                            </ItemTemplate>
                                                                                                                        </asp:TemplateField>
                                                                                                                    </Columns>
                                                                                                                    <RowStyle CssClass="ItemGrilla" />
                                                                                                                    <PagerStyle CssClass="PagerGrilla" />
                                                                                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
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
                                                                                                            <td align="center" style="width: 100%">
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
                                    &nbsp;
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
