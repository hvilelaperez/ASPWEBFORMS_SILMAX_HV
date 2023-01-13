<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucConsultaGeneralPrefactura.ascx.vb"
    Inherits="UserControls_ucConsultaGeneralPrefactura" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <!-- Titulo de la tabla -->
                <tr>
                    <td style="height: 14px" align="center">
                        <input id="hIdAreaGestion" style="width: 16px; height: 16px; size: 1" type="hidden"
                            name="hIdAreaGestion" runat="server" /><input id="hidAreaGestion_TipoExpediente"
                                style="width: 16px; height: 16px; size: 1" type="hidden" name="hidAreaGestion_TipoExpediente"
                                runat="server" /></td>
                </tr>
                <!-- Seccion de Filtros -->
                <tr>
                    <td align="center" valign="bottom">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td align="right" style="width: 15%; height: 19px" class="TablaColumnaEtiqueta">
                                    <asp:Label ID="lblMateria" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                <td style="width: 85%; height: 19px" align="left" class="TablaColumnaDetalle">
                                    <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                        OnSelectedIndexChanged="ddlArea_SelectedIndexChanged" Width="40%">
                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvArea" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 15%; height: 19px" class="TablaColumnaEtiqueta">
                                    <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                <td style="width: 85%; height: 19px" align="left" class="TablaColumnaDetalle">
                                    <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar" Width="40%">
                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server"
                                        ControlToValidate="ddlTipoExpediente">*</asp:RequiredFieldValidator></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="height: 5px">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td style="width: 100%;" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td><table style="width: 100%" border="0" cellpadding="1" cellspacing="1">
                                                <tr>
                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                        <asp:Label CssClass="TextoEtiqueta" ID="Label5" runat="server">Tipo de Prefactura:</asp:Label></td>
                                                    <td style="width: 40%" class="TablaColumnaDetalle">
                                                        <asp:DropDownList CssClass="TextoEstandar" ID="ddlTipoPrefactura" runat="server" Width="98%" /></td>
                                                    <td style="width: 10%" align="right" class="TablaColumnaEtiqueta" >
                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Periodo:</asp:Label></td>
                                                    <td style="width: 35%" class="TablaColumnaDetalle" >
                                                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                            ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                        <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                            ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 15%" align="right" class="TablaColumnaEtiqueta" >
                                                        <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                    <td style="width: 40%" class="TablaColumnaDetalle" >
                                                        <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="98%">
                                                        </asp:DropDownList></td>
                                                    <td style="width: 10%" align="right" class="TablaColumnaEtiqueta" >
                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                    <td style="width: 35%" class="TablaColumnaDetalle" >
                                                        <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="95%">
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr >
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Empresa:</asp:Label></td>
                                                    <td class="TablaColumnaDetalle" style="width: 40%">
                                                        <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="98%">
                                                        </asp:DropDownList></td>
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 10%">
                                                        <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Periodo Estado:</asp:Label></td>
                                                    <td class="TablaColumnaDetalle" style="width: 35%">
                                                        <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ewc:CalendarPopup
                                                            ID="Calendarpopup1" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                        <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                                                            ID="Calendarpopup2" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                            GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                            ShowClearDate="True" ShowGoToToday="True" Width="75px">
                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                        </ewc:CalendarPopup>
                                                    </td>
                                                </tr>
                                                <tr >
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                        <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Estado:</asp:Label></td>
                                                    <td class="TablaColumnaDetalle" style="width: 40%">
                                                        <asp:DropDownList ID="ddlEstadoPrefactura" runat="server" CssClass="TextoEstandar"
                                                            Width="98%">
                                                        </asp:DropDownList></td>
                                                    <td align="right" class="TablaColumnaEtiqueta" style="width: 10%">
                                                    </td>
                                                    <td class="TablaColumnaDetalle" style="width: 35%">
                                                    </td>
                                                </tr>
                                                <tr >
                                                    <td align="center" colspan="4" style="height: 20px" valign="top">
                                                                        <asp:Button ID="btnBuscar" runat="server" CssClass="BotonEstandarPrincipal" Text="Consultar"
                                                                            Width="80px" />
                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                            Text="Limpiar" Width="80px" /></td>
                                                </tr>
                                            </table>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100%">
                                    <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                        <tr>
                                            <td valign="top" style="width: 100%">
                                                <!-- Grilla -->
                                                <table id="Table3" cellspacing="0" cellpadding="0" border="0" style="width: 100%">
                                                    <tr align="center" valign="top">
                                                        <td style="width: 100%; height: 310px;" align="center">
                                                            <asp:GridView ID="gridv" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                Width="100%" DataKeyNames="idPrefacturaTipo,peatc_iIdPeriodo_AreaGestion_TipoExpediente,tablc_iIdCodigoMoneda,TipoPrefactura,prefc_iIdPrefactura">
                                                                <RowStyle CssClass="ItemGrilla" />
                                                                <PagerStyle CssClass="PagerGrilla" />
                                                                <FooterStyle CssClass="FooterGrilla" />
                                                                <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                <Columns>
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
                                                                    <asp:BoundField DataField="TipoPrefactura" HeaderText="TipoPrefactura" SortExpression="TipoPrefactura" Visible="False" />
                                                                    <asp:BoundField DataField="prefc_iIdPreFactura" HeaderText="prefc_iIdPreFactura"
                                                                        Visible="False" SortExpression="prefc_iIdPreFactura" />
                                                                    <asp:BoundField DataField="DescripcionEstadoPrefactura" HeaderText="Estado" SortExpression="DescripcionEstadoPrefactura">
                                                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="expec_iIdExpediente" HeaderText="expec_iIdExpediente" Visible="False" />
                                                                    <asp:BoundField DataField="agtec_iIdAreaGestion_TipoExpediente" HeaderText="agtec_iIdAreaGestion_TipoExpediente" Visible="False" />
                                                                </Columns>
                                                            </asp:GridView>
                                                            <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                                runat="server" /><input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                                    name="hGrillaIndicePagina" runat="server" /><input id="hGrillaColumnaOrdenamiento" style="width: 16px;
                                                                        height: 16px; size: 1" type="hidden" name="hGrillaIndicePagina" runat="server" />&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100%;" align="center">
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
    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>