<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucAreaGestionTipoExpedienteInstancia.ascx.vb" Inherits="UserControls_ucAreaGestionTipoExpedienteInstancia" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>

<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td style="width: 100%">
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
                                                    <td style="text-align: right; height: 24px;">
                                                        </td>
                                                    <td style="height: 24px">
                                                        </td>
                                                    <td style="text-align: right; height: 24px;">
                                                        </td>
                                                    <td style="height: 24px">
                                                        </td>
                                                    <td style="height: 24px">
                                                        &nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Area Gestión :</asp:Label></td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAreaGestion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                            OnSelectedIndexChanged="ddlAreaGestion_SelectedIndexChanged" Width="350px">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server"
                                                            ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                                                    <td style="text-align: right">
                                                    </td>
                                                    <td>
                                                    </td>
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Tipo Expediente: </asp:Label></td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAreaGestion_Instancia" runat="server" CssClass="TextoEstandar"
                                                            AutoPostBack="True" Width="350px" OnSelectedIndexChanged="ddlAreaGestion_Instancia_SelectedIndexChanged1">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion_Instancia"
                                                            runat="server" ControlToValidate="ddlAreaGestion_Instancia" Width="11px">*</asp:RequiredFieldValidator></td>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Tipo Instancia:</asp:Label></td>
                                                    <td>
                                                        <asp:TextBox ID="txtInstancia" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                            Width="250px"></asp:TextBox></td>
                                                    <td>
                                                        <asp:Button ID="btnConsultar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Consultar" Width="70px" /></td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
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
                                <asp:Panel ID="pnControlTAB" runat="server" Width="100%">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 220px">
                                        <tr>
                                            <td colspan="3" style="text-align: center">
                                                <input id="hIdAreaGestion" runat="server" name="hIdAreaGestion" type="hidden" style="width: 17px" /></td>
                                        </tr>
                                        <tr>
                                            <td style="height: 24px">
                                                <asp:Button ID="btnPrincipal" runat="server" CausesValidation="false" CommandArgument="0"
                                                    CssClass="BotonEstandarTabActivo" Text="Principal"
                                                    Width="100px" />
                                            </td>
                                            <td style="height: 24px">
                                                <asp:Button ID="btnSecundario" runat="server" CausesValidation="false" CommandArgument="1"
                                                    CssClass="BotonEstandarTabInactivo" Text="Secundario"
                                                    Width="100px" /></td>
                                            <td style="width: 70%; height: 24px;">
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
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
                                                                        <td style="height: 5px">
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                <tr>
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%">
                                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                            <tr>
                                                                                                <td align="right" style="width: 100%" valign="top">
                                                                                                    <asp:Button ID="btnQuitar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                        Text="Quitar" Width="70px" /></td>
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
                                                                                                            <td align="center" style="width: 100%">
                                                                                                                <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%" AutoGenerateColumns="False">
                                                                                                                    <FooterStyle CssClass="FooterGrilla" />
                                                                                                                    <Columns>
                                                                                                                        <asp:BoundField HeaderText="NRO">
                                                                                                                            <ItemStyle Width="2%" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="ateic_iIdAreaGestion_TipoExpediente_Instancia" HeaderText="Codigo"
                                                                                                                            SortExpression="ateic_iIdAreaGestion_TipoExpediente_Instancia" Visible="False">
                                                                                                                            <ItemStyle Width="10%" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="vInstancia" HeaderText="Instancia" SortExpression="vInstancia">
                                                                                                                            <ItemStyle HorizontalAlign="Left" Width="85%" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="NivelInstancia" HeaderText="Nivel Instancia" />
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
                                    <asp:View ID="vTab2" runat="server">
                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr valign="top">
                                                <td>
                                                    <asp:Panel ID="Panel1" runat="server" Visible="False" Width="100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <!-- Titulo de la tabla -->
                                                            <tr>
                                                                <td align="center">
                                                                    <asp:Label ID="lblTituloSecundario" runat="server" CssClass="TextoNormalNegrita"></asp:Label></td>
                                                            </tr>
                                                            <!-- Seccion de Filtros -->
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td>
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td valign="top">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                <tr>
                                                                                                    <td align="right" style="width: 30%">
                                                                                                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Instancia: </asp:Label>
                                                                                                    </td>
                                                                                                    <td align="left">
                                                                                                        <asp:TextBox ID="txtInstanciaDescripcion" runat="server" CssClass="TextoDetalle" Width="100%"></asp:TextBox></td>
                                                                                                    <td align="right" style="width: 30%">
                                                                                                        <asp:Button ID="btnConsultar2" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                            Text="Consultar"/>
                                                                                                        <asp:Button ID="btnAsignarInstancia" runat="server" Text="Asignar" CssClass="BotonEstandar" CausesValidation="False" OnClick="btnAsignarInstancia_Click"   />
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                            <uc1:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 100%">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td style="width: 100%">
                                                                                            <!-- Grilla -->
                                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                <tr align="center" valign="top">
                                                                                                    <td align="center" style="width: 100%">
                                                                                                        <asp:GridView ID="gridv2" runat="server" AllowSorting="True" Width="100%" AutoGenerateColumns="False"
                                                                                                            DataKeyNames="tablc_iCodigo">
                                                                                                            <FooterStyle CssClass="FooterGrilla" />
                                                                                                            <Columns>
                                                                                                                <asp:BoundField HeaderText="NRO">
                                                                                                                    <ItemStyle Width="2%" />
                                                                                                                </asp:BoundField>
                                                                                                                <asp:TemplateField>
                                                                                                                    <ItemTemplate>
                                                                                                                        <asp:CheckBox ID="chkSeleccionar" runat="server" />
                                                                                                                    </ItemTemplate>
                                                                                                                    <HeaderTemplate>
                                                                                                                        <asp:CheckBox ID="chkSeleccionarTodos" runat="server" AutoPostBack="True" Visible="False" />
                                                                                                                    </HeaderTemplate>
                                                                                                                </asp:TemplateField>
                                                                                                                <asp:BoundField DataField="tablc_iCodigo" HeaderText="tablc_iCodigo" SortExpression="tablc_iCodigo"
                                                                                                                    Visible="False">
                                                                                                                    <ItemStyle Width="10%" />
                                                                                                                </asp:BoundField>
                                                                                                                <asp:BoundField DataField="tablc_vDescripcion" HeaderText="Instancia" SortExpression="tablc_vDescripcion">
                                                                                                                    <ItemStyle HorizontalAlign="Left" Width="85%" />
                                                                                                                </asp:BoundField>
                                                                                                                <asp:TemplateField HeaderText="Nivel Instancia">
                                                                                                                    <ItemTemplate>
                                                                                                                        <asp:CheckBox ID="ChkNivelInstancia" runat="server" />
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
                                                                                                        <input id="hCodigo2" runat="server" name="hCodigo2" style="width: 16px; height: 16px;
                                                                                                            size: 1" type="hidden" /><input id="hGrillaIndicePagina2" runat="server" name="hGrillaIndicePagina2"
                                                                                                                style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hGrillaColumnaOrdenamiento2"
                                                                                                                    runat="server" name="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1"
                                                                                                                    type="hidden" /><asp:Label ID="lblTotalRegistros2" runat="server" CssClass="TextoEtiqueta"
                                                                                                                        Visible="False">TOTAL REGISTROS:&nbsp;</asp:Label><asp:Label ID="lblTotalBdRegistro2"
                                                                                                                            runat="server" CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label></td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td align="center" style="width: 100%">
                                                                                                        <asp:Label ID="lblResultado2" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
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
                                                    </asp:Panel>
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


