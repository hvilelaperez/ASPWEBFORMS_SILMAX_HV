<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExcepciones.ascx.vb"
    Inherits="UserControls_ucExcepciones" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<asp:UpdatePanel ID="UpTAB" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
            <tr>
                <td align="left" style="height: 28px">
                    <asp:Panel ID="pnControlTAB" runat="server" Width="100%" >
                        <table id="TBMenu" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td colspan="3" style="text-align: center">
                    <input id="hIdAreaGestion" runat="server" name="hIdAreaGestion" type="hidden"
                                                                    style="width: 17px" /></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPrincipal" runat="server" CausesValidation="false" CommandArgument="0"
                                        CssClass="BotonEstandarTabActivo" OnClick="btnPrincipal_Click" Text="Principal"
                                        Width="100px" />
                                </td>
                                <td>
                                    <asp:Button ID="btnSecundario" runat="server" CausesValidation="false" CommandArgument="1"
                                        CssClass="BotonEstandarTabInactivo" OnClick="btnSecundario_Click" Text="Secundario"
                                        Width="100px" /></td>
                                <td>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td style="width: 100%;">
                    <asp:MultiView ID="mvTAB" runat="server" ActiveViewIndex="0">
                        <asp:View ID="vTab1" runat="server">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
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
                                                                            <br />
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                <tr>
                                                                                    <td style="width: 100%; height: 128px;">
                                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                            <tr>
                                                                                                <td align="right" colspan="2" style="width: 25%">
                                                                                                    <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Area de Gestion de Tipo Expediente: </asp:Label></td>
                                                                                                <td style="width: 35%;" align="left">
                                                                                                    <asp:DropDownList ID="ddlAreaGestion_TipoExpediente" runat="server" CssClass="TextoEstandar">
                                                                                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion_TipoExpediente" runat="server" ControlToValidate="ddlAreaGestion_TipoExpediente"
                                                                                                        Width="11px">*</asp:RequiredFieldValidator></td>
                                                                                                <td align="right" style="width: 10%">
                                                                                                    <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                                                <td align="left" colspan="2" style="width: 30%">
                                                                                                    <asp:TextBox ID="txtAsunto" runat="server" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td colspan="6">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="right" colspan="6" style="width: 100%">
                                                                                                                <asp:Button ID="btnConsultar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                                    Text="Consultar" Width="70px" />
                                                                                                                <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                                    Text="Limpiar" Width="70px" />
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
                                                                        <td style="width: 100%">
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
                                                                                <tr>
                                                                                    <td align="center" style="width: 100%; text-align: right" valign="bottom">
                                                                                        <asp:Button ID="btnQuitar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                            Text="Quitar" Width="70px" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="center" style="width: 100%; text-align: right; height: 19px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%" valign="top">
                                                                                        <!-- Grilla -->
                                                                                        <asp:UpdatePanel ID="UpdatePanelGrilla" runat="server" UpdateMode="Conditional">
                                                                                            <ContentTemplate>
                                                                                                <table id="Table3" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                    <tr align="center" valign="top">
                                                                                                        <td align="center" style="width: 100%">
                                                                                                            <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%"
                                                                                                                AutoGenerateColumns="False">
                                                                                                                <FooterStyle CssClass="FooterGrilla" />
                                                                                                                <Columns>
                                                                                                                    <asp:BoundField HeaderText="NRO">
                                                                                                                        <ItemStyle Width="2%" />
                                                                                                                    </asp:BoundField>
                                                                                                                    <asp:BoundField DataField="aatec_iIdAsunto_AreaGestion_TipoExpediente" HeaderText="aatec_iIdAsunto_AreaGestion_TipoExpediente"
                                                                                                                        SortExpression="aatec_iIdAsunto_AreaGestion_TipoExpediente" Visible="False">
                                                                                                                        <ItemStyle Width="10%" />
                                                                                                                    </asp:BoundField>
                                                                                                                    <asp:BoundField DataField="DescripcionAsunto" HeaderText="Asunto" SortExpression="DescripcionAsunto">
                                                                                                                        <ItemStyle HorizontalAlign="Left" Width="85%" />
                                                                                                                    </asp:BoundField>
                                                                                                                </Columns>
                                                                                                                <RowStyle CssClass="ItemGrilla" />
                                                                                                                <PagerStyle CssClass="PagerGrilla" />
                                                                                                                <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                            </asp:GridView>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="right" style="width: 100%; height: 20px">
                                                                                                            &nbsp;<input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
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
                                                                                            </ContentTemplate>
                                                                                            <Triggers>
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnConsultar" />
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnQuitar" />
                                                                                            </Triggers>
                                                                                        </asp:UpdatePanel>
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
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; height: 100%">
                                <tr valign="top">
                                    <td>
                                        <asp:Panel ID="Panel1" runat="server" Height="50px" Visible="False" Width="100%">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <!-- Titulo de la tabla -->
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="lblTituloSecundario" runat="server" CssClass="TextoNormalNegrita"></asp:Label></td>
                                                </tr>
                                                <!-- Seccion de Filtros -->
                                                <tr>
                                                    <td style="height: 5px">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <br />
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td valign="top">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td align="center" colspan="4" valign="top">
                                                                                            <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Asunto: </asp:Label><asp:TextBox
                                                                                                ID="txtAsuntoDescripcion" runat="server" CssClass="TextoDetalle" Width="30%"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="4">
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="right" style="width: 100%;" colspan="4">
                                                                                                        <asp:Button ID="btnConsultar2" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                            Text="Consultar" Width="70px" />
                                                                                            <asp:Button ID="btnLimpiar2" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                            Text="Limpiar" Width="70px" />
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
                                                                            <td align="center" style="width: 100%; text-align: right" valign="bottom">
                                                                                <asp:Button ID="btnAsignarAsunto" runat="server" OnClick="btnAsignarAsunto_Click"
                                                                                    Text="Asignar" CssClass="BotonEstandarPrincipal" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" style="width: 100%; text-align: right; height: 19px;">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 100%">
                                                                                <!-- Grilla -->
                                                                                <asp:UpdatePanel ID="UpdatePanelGrilla2" runat="server" UpdateMode="Conditional">
                                                                                    <ContentTemplate>
                                                                                        <table id="Table1" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                            <tr align="center" valign="top">
                                                                                                <td align="center" style="width: 100%">
                                                                                                    <asp:GridView ID="gridv2" runat="server" AllowSorting="True" Width="100%"
                                                                                                        AutoGenerateColumns="False" DataKeyNames="tablc_iCodigo">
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
                                                                                                                    <asp:CheckBox ID="chkSeleccionarTodos" runat="server" AutoPostBack="True" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" />
                                                                                                                </HeaderTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:BoundField DataField="tablc_iCodigo" HeaderText="tablc_iCodigo" SortExpression="tablc_iCodigo">
                                                                                                                <ItemStyle Width="10%" />
                                                                                                            </asp:BoundField>
                                                                                                            <asp:BoundField DataField="tablc_vDescripcion" HeaderText="Asunto" SortExpression="tablc_vDescripcion">
                                                                                                                <ItemStyle HorizontalAlign="Left" Width="85%" />
                                                                                                            </asp:BoundField>
                                                                                                        </Columns>
                                                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                                                        <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="right" style="width: 100%; height: 20px">
                                                                                                    &nbsp;<input id="hCodigo2" runat="server" name="hCodigo2" style="width: 16px; height: 16px;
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
                                                                                    </ContentTemplate>
                                                                                    <Triggers>
                                                                                        <asp:AsyncPostBackTrigger ControlID="btnConsultar" />
                                                                                        <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                                                                                        <asp:AsyncPostBackTrigger ControlID="btnQuitar" />
                                                                                        <asp:AsyncPostBackTrigger ControlID="btnAsignarAsunto" />
                                                                                    </Triggers>
                                                                                </asp:UpdatePanel>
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
</asp:UpdatePanel>
