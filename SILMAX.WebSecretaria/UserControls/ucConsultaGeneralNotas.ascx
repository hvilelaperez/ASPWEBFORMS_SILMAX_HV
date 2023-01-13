<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucConsultaGeneralNotas.ascx.vb"
    Inherits="UserControls_ucConsultaGeneralNotas" %>
<%@ Register Src="ucRegiones.ascx" TagName="ucRegiones" TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
    <tr valign="top">
        <td>
            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                    <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                        <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvArea" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                    </td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Tipo De Emargo:</asp:Label></td>
                    <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                        <asp:DropDownList ID="ddlTipoEmbargo" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Tipo de Nota:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlTipoNota" runat="server" CssClass="TextoEstandar" Width="55%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Nro. De Expediente:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox></td>
                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Fecha de Emision:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <ewc:CalendarPopup ID="calFechaEmisionInicio" runat="server" ClearDateText="Limpiar Fecha"
                            CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                        </ewc:CalendarPopup>
                        &nbsp;
                        <ewc:CalendarPopup ID="calFechaEmisionFin" runat="server" ClearDateText="Limpiar Fecha"
                            CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                        </ewc:CalendarPopup>
                    </td>
                </tr>
                <tr id="trFila1" runat="server" visible="false">
                    <td align="right" style="width: 15%;" id="TD1" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Centros De Recaudacion:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlCampo1" runat="server" CssClass="TextoEstandar" Width="55%">
                        </asp:DropDownList>
                        <asp:TextBox ID="txtCampo1" runat="server" CssClass="TextoEstandar" Visible="False"
                            Width="55%"></asp:TextBox></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                    </td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                    </td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Demandante:</asp:Label></td>
                    <td class="TablaColumnaDetalle" colspan="2" style="width: 35%">
                        <asp:TextBox ID="txtDemandante" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox>&nbsp;<asp:DropDownList
                            ID="ddlTipoDemandante" runat="server" CssClass="TextoEstandar" Width="40%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Demandado:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlDemandado" runat="server" CssClass="TextoEstandar" Width="90%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Banco:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlBanco" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList>
                        <asp:TextBox ID="txtDocumentoRegistro" runat="server" CssClass="TextoEstandar" Visible="False"
                            Width="55%"></asp:TextBox></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">Nro. De Cuenta:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlCuentaCorriente" runat="server" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList>
                        <asp:TextBox ID="txtMemoInformativo" runat="server" CssClass="TextoEstandar" Visible="False"
                            Width="55%"></asp:TextBox></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Juzgado:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:TextBox ID="txtJuzgado" runat="server" CssClass="TextoEstandar" Width="55%"></asp:TextBox></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta">Estado De Nota:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlEstadoNota" runat="server" CssClass="TextoEstandar" Width="55%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente">*</asp:RequiredFieldValidator></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label16" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="55%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Region:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label17" runat="server" CssClass="TextoEtiqueta">Departamento:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Provincia:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label18" runat="server" CssClass="TextoEtiqueta">Distrito:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2">
                        <asp:DropDownList ID="ddlDistrito" runat="server" CssClass="TextoEstandar" Width="55%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta" valign="top">
                        <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">Estado De Expediente:</asp:Label></td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2" valign="top">
                        <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                            Width="55%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                    </td>
                    <td style="width: 35%;" class="TablaColumnaDetalle" colspan="2" align="right" valign="bottom">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="6" valign="bottom" style="width: 100%">
                                    <asp:Button ID="btnConsultar" runat="server" CssClass="BotonEstandarPrincipal" OnClick="btnConsultar_Click"
                                        Text="Consultar" Width="80px" />
                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                        Text="Limpiar" Width="80px" /></td>
                </tr>
                <tr>
                </tr>
            </table>
        </td>
    </tr>
    <tr valign="top">
        <td>
            <asp:Panel ID="PanelViewNotas" runat="server" Height="200px" ScrollBars="Horizontal"
                Width="100%" HorizontalAlign="Right">
                <table border="0" width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="width: 100%" align="right">
                            <asp:GridView ID="GridViewNotasBanco" runat="server" AutoGenerateColumns="False"
                                AllowPaging="True" Width="100%">
                                <PagerSettings PageButtonCount="15" />
                                <RowStyle CssClass="ItemGrilla" />
                                <PagerStyle CssClass="PagerGrilla" />
                                <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                <Columns>
                                    <asp:BoundField DataField="Area" HeaderText="AREA" />
                                    <asp:BoundField DataField="Expediente" HeaderText="EXPEDIENTE" />
                                    <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="NOMBRE PERSONA / EMPRESA" />
                                    <asp:BoundField DataField="eatmc_vCentroRecaudacion" HeaderText="CENTRO RECAUDACION" />
                                    <asp:BoundField DataField="entic_vNombreEntidadDependencia" HeaderText="ENTIDAD" />
                                    <asp:BoundField DataField="entcc_vNumeroCuenta" HeaderText="NUMERO CUENTA" />
                                    <asp:TemplateField HeaderText="NRO. EXPEDIENTE">
                                        <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                        <ItemTemplate>
                                            <asp:HyperLink ID="LinkVerExpediente" runat="server" Target="_blank"></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="eatmc_vDescripcion" HeaderText="DESCRIPCION" />
                                    <asp:BoundField DataField="eatmc_vNumeroDocumento" HeaderText="NUMERO DOCUMENTO" />
                                    <asp:BoundField DataField="peemc_vDemandante" HeaderText="DEMANDANTE" />
                                    <asp:BoundField DataField="peemc_vDemandado" HeaderText="DEMANDADO" />
                                    <asp:BoundField DataField="eatec_vJuzgado" HeaderText="JUZGADO" />
                                    <asp:BoundField DataField="eatmc_dFechaMedidaCautelar" HeaderText="FECHA MEDIDA CAUTELA" />
                                    <asp:BoundField DataField="eatmc_vMoneda" HeaderText="MONEDA" />
                                    <asp:BoundField DataField="eatmc_nMontoCostas" HeaderText="MONTO COSTAS" />
                                    <asp:BoundField DataField="eatmc_nMontoCostos" HeaderText="MONTO COSTOS" />
                                    <asp:BoundField DataField="eatmc_nMontoIntereses" HeaderText="MONTO INTERESES" />
                                    <asp:BoundField DataField="eatmc_nMontoNoEspecificado" HeaderText="MONTO ESPECIFICADO" />
                                    <asp:BoundField DataField="eatmc_nMontoPrincipal" HeaderText="MONTO PRINCIPAL" />
                                    <asp:BoundField DataField="eatmc_nMontoOrdenado" HeaderText="MONTO ORDENADO" />
                                    <asp:BoundField DataField="eatmc_vTipoNota" HeaderText="TIPO NOTA" />
                                    <asp:BoundField DataField="eatmc_vEstadoNota" HeaderText="ESTADO NOTA" />
                                </Columns>
                            </asp:GridView>
                            <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                size: 1" type="hidden" /><input id="hCodigoAreaGestionTipoExpediente" runat="server"
                                    name="hCodigoAreaGestionTipoExpediente" style="width: 16px; height: 16px; size: 1"
                                    type="hidden" /><input id="hNumeroExpediente" runat="server" name="hNumeroExpediente"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hGrillaIndicePagina"
                                            runat="server" name="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1"
                                            type="hidden" /><input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaColumnaOrdenamiento"
                                                style="width: 16px; height: 16px; size: 1" type="hidden" />
                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                            <tr>
                                <td style="width: 100%" align="center">
                                    <asp:Label ID="lblResultado" CssClass="ResultadoBusqueda" runat="server" Visible="False"></asp:Label>
                                </td>
                            </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
</table>

<script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
</script>

