<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucPreFacturaHonoracionTarifadosTabla.ascx.vb"
    Inherits="UserControls_ucPreFacturaHonoracionTarifadosTabla" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <!-- Titulo de la tabla -->
                <tr>
                    <td align="center">
                    </td>
                </tr>
                <!-- Seccion de Filtros -->
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td style="width: 100%">
                                    <asp:UpdatePanel ID="UpdatePanelFiltros" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                <tr>
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                        <asp:Label ID="lblAreaGestion" runat="server" CssClass="TextoEtiqueta">Area de Gestión:</asp:Label></td>
                                                    <td class="TablaColumnaDetalle" style="width: 35%">
                                                        <asp:DropDownList ID="ddlAreaGestion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                            Width="300px">
                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server"
                                                            ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                        <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo de Expediente:</asp:Label></td>
                                                    <td class="TablaColumnaDetalle" style="width: 35%">
                                                        <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                            Width="300px" OnSelectedIndexChanged="ddlTipoExpediente_SelectedIndexChanged">
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                    <td style="width: 35%;" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="300px">
                                                        </asp:DropDownList></td>
                                                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                    <td style="width: 35%;" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="300px">
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Tipo de Prefactura:</asp:Label></td>
                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlTipoPrefactura" runat="server" CssClass="TextoEstandar"
                                                            Width="300px">
                                                        </asp:DropDownList></td>
                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Empresa:</asp:Label></td>
                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="300px">
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Periodo:</asp:Label></td>
                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>
                                                        <ewc:CalendarPopup ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px" CssClass="TextoDetalleSinBorde">
                                                            <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                        <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label>
                                                        <ewc:CalendarPopup ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px" CssClass="TextoDetalleSinBorde">
                                                            <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                    </td>
                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                        <input id="hidAreaGestion_TipoExpediente"
                                                                style="width: 16px; height: 16px; size: 1" type="hidden" name="hidAreaGestion_TipoExpediente"
                                                                runat="server" />
                                                    </td>
                                                    <td style="width: 35%; text-align: right">
                                                        <asp:Button ID="btnBuscar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Buscar" />
                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Limpiar" /></td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <uc1:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100%">
                                    <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                        <tr>
                                            <td align="center" style="width: 100%; text-align: right;">
                                                <asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="False" Text="Refrescar" /><asp:Button
                                                    ID="btnGenerar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                    Text="Generar" /><asp:Button ID="btnEliminar" runat="server" CausesValidation="False"
                                                        CssClass="BotonEstandar" Text="Anular Prefacturacion" Width="140" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" style="width: 100%">
                                                <!-- Grilla -->
                                                <asp:UpdatePanel ID="UpdatePanelGrilla" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table id="Table3" cellspacing="0" cellpadding="0" border="0" style="width: 100%">
                                                            <tr align="center" valign="top">
                                                                <td style="width: 100%;" align="center">
                                                                    <asp:GridView ID="gridv" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                                                                        Width="100%" DataKeyNames="idPrefacturaTipo,peatc_iIdPeriodo_AreaGestion_TipoExpediente,tablc_iIdCodigoMoneda,TipoPrefactura,prefc_iIdPrefactura"
                                                                        AllowPaging="True">
                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                        <FooterStyle CssClass="FooterGrilla" />
                                                                        <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                        <Columns>
                                                                            <asp:TemplateField>
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="chkSeleccionar" runat="server" />
                                                                                </ItemTemplate>
                                                                                <HeaderTemplate>
                                                                                    <asp:CheckBox ID="chkSeleccionarTodos" runat="server" AutoPostBack="True" OnCheckedChanged="chkSeleccionarTodos_CheckedChanged" />
                                                                                </HeaderTemplate>
                                                                                <ItemStyle Width="2%" />
                                                                            </asp:TemplateField>
                                                                            <asp:BoundField HeaderText="NRO">
                                                                                <ItemStyle Width="2%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="idPrefacturaTipo" HeaderText="idPrefacturaTipo" Visible="False"
                                                                                SortExpression="idPrefacturaTipo">
                                                                                <ItemStyle Width="5%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="peatc_iIdPeriodo_AreaGestion_TipoExpediente" HeaderText="peatc_iIdPeriodo_AreaGestion_TipoExpediente"
                                                                                Visible="False" SortExpression="peatc_iIdPeriodo_AreaGestion_TipoExpediente">
                                                                                <ItemStyle Width="0%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="prefc_iPaquetePrefactura" HeaderText="Nro Paquete" SortExpression="prefc_iPaquetePrefactura">
                                                                                <ItemStyle Width="8%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="prefc_dFechaPrefactura" HeaderText="Fecha PreFactura"
                                                                                ApplyFormatInEditMode="True" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False"
                                                                                SortExpression="prefc_dFechaPrefactura">
                                                                                <ItemStyle Width="13%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="PeriodoComprendido" HeaderText="Periodo" SortExpression="PeriodoComprendido">
                                                                                <ItemStyle Width="13%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="asesc_iIdAsesor" HeaderText="asesc_iIdAsesor" Visible="False"
                                                                                SortExpression="asesc_iIdAsesor">
                                                                                <ItemStyle Width="0px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="Asesor" SortExpression="asesc_vNombreAsesor">
                                                                                <ItemStyle HorizontalAlign="Left" Width="18%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="peemc_iIdPersonaEmpresa" HeaderText="peemc_iIdPersonaEmpresa"
                                                                                Visible="False" SortExpression="peemc_iIdPersonaEmpresa">
                                                                                <ItemStyle Width="0px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="Empresa" SortExpression="peemc_vNombrePersonaEmpresa">
                                                                                <ItemStyle HorizontalAlign="Left" Width="18%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="tablc_iIdTablaCodigoMoneda" HeaderText="tablc_iIdTablaCodigoMoneda"
                                                                                Visible="False" SortExpression="tablc_iIdTablaCodigoMoneda">
                                                                                <ItemStyle Width="0px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="tablc_iIdCodigoMoneda" HeaderText="tablc_iIdCodigoMoneda"
                                                                                Visible="False" SortExpression="tablc_iIdCodigoMoneda">
                                                                                <ItemStyle Width="0px" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="AbreviaturaMoneda" HeaderText="Moneda" SortExpression="AbreviaturaMoneda">
                                                                                <ItemStyle Width="5%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="MontoPrefactura" HeaderText="Monto" ApplyFormatInEditMode="True"
                                                                                DataFormatString="{0:###,###,###.00}" HtmlEncode="False" SortExpression="MontoPrefactura">
                                                                                <ItemStyle HorizontalAlign="Right" Width="7%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="TipoPrefactura" HeaderText="TipoPrefactura" SortExpression="TipoPrefactura"
                                                                                Visible="False" />
                                                                            <asp:BoundField DataField="prefc_iIdPreFactura" HeaderText="prefc_iIdPreFactura"
                                                                                SortExpression="prefc_iIdPreFactura" Visible="False" />
                                                                            <asp:BoundField DataField="DescripcionEstadoPrefactura" HeaderText="Estado" SortExpression="DescripcionEstadoPrefactura">
                                                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="expec_iIdExpediente" HeaderText="expec_iIdExpediente"
                                                                                Visible="False" />
                                                                            <asp:BoundField DataField="agtec_iIdAreaGestion_TipoExpediente" HeaderText="agtec_iIdAreaGestion_TipoExpediente"
                                                                                Visible="False" />
                                                                            <asp:TemplateField HeaderText="MOD.">
                                                                                <ItemTemplate>
                                                                                    <asp:ImageButton ID="imgBtnModificar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                                        ToolTip="Modificar el registro" />
                                                                                </ItemTemplate>
                                                                                <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%" align="right">
                                                                    <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                                        runat="server" /><input id="hGrillaIndicePagina" style="width: 16px; height: 16px;
                                                                            size: 1" type="hidden" name="hGrillaIndicePagina" runat="server" /><input id="hGrillaColumnaOrdenamiento"
                                                                                style="width: 16px; height: 16px; size: 1" type="hidden" name="hGrillaIndicePagina"
                                                                                runat="server" /><asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoEtiqueta"
                                                                                    Visible="False">MONTO TOTAL:</asp:Label><asp:Label ID="lblTotalBdRegistro" runat="server"
                                                                                        CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%;" align="center">
                                                                    <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="btnBuscar" />
                                                        <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                                                        <asp:AsyncPostBackTrigger ControlID="btnGenerar" />
                                                        <asp:AsyncPostBackTrigger ControlID="btnEliminar" />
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
