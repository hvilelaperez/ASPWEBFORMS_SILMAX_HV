<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucPreFacturaHonorarioEspecialTabla.ascx.vb"
    Inherits="UserControls_ucPreFacturaHonorarioEspecialTabla" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <!-- Titulo de la tabla -->
    <tr>
        <td align="center">
            &nbsp;
        </td>
    </tr>
    <!-- Seccion de Filtros -->
    <tr>
        <td style="width: 100%">
            <asp:UpdatePanel ID="uppBotones" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                        <tr>
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                <asp:Label ID="lblAreaGestion" runat="server" CssClass="TextoEtiqueta">Area de Gestión:</asp:Label></td>
                            <td class="TablaColumnaDetalle" style="width: 35%">
                                <asp:DropDownList ID="ddlAreaGestion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                    Width="300px" OnSelectedIndexChanged="ddlAreaGestion_SelectedIndexChanged">
                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server"
                                    ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo de Expediente:</asp:Label></td>
                            <td class="TablaColumnaDetalle" style="width: 35%">
                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                    OnSelectedIndexChanged="ddlTipoExpediente_SelectedIndexChanged" Width="300px">
                                </asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Codigo SILMAX :</asp:Label></td>
                            <td class="TablaColumnaDetalle" style="width: 35%">
                                <ew:NumericBox ID="nbCodigoSILMAX" runat="server" CssClass="TextoDetalle" MaxLength="15"
                                    Width="100px"></ew:NumericBox></td>
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Numero Expediente :</asp:Label></td>
                            <td class="TablaColumnaDetalle" style="width: 35%">
                                <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                    Width="120px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto :</asp:Label></td>
                            <td style="width: 35%;" class="TablaColumnaDetalle">
                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="89%">
                                </asp:DropDownList></td>
                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor :</asp:Label></td>
                            <td style="width: 35%;" class="TablaColumnaDetalle">
                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="90%">
                                </asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Tipo de Honorario :</asp:Label></td>
                            <td style="width: 35%" class="TablaColumnaDetalle">
                                <asp:DropDownList ID="ddlTipoHonorario" runat="server" CssClass="TextoEstandar" Width="89%">
                                </asp:DropDownList><input id="hidAreaGestion_TipoExpediente"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" name="hidAreaGestion_TipoExpediente"
                                        runat="server" /></td>
                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Empresa :</asp:Label></td>
                            <td style="width: 35%" class="TablaColumnaDetalle">
                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="90%">
                                </asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Periodo Honorario :</asp:Label></td>
                            <td class="TablaColumnaDetalle" style="width: 35%">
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
                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                            </td>
                            <td style="width: 35%; text-align: right">
                                <asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="false" Text="Refrescar"
                                    CssClass="BotonEstandar" />
                                <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                    Text="Limpiar" />
                                <asp:Button ID="btnGenerarP" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                    Text="Generar" Visible="True"/>
                                <asp:Button ID="btnGenerar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                    Text="Generar" Visible="False" />
                                <asp:Button ID="btnBuscar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                    Text="Buscar" />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
    <tr>
        <td style="text-align: right">
            <uc1:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
        </td>
    </tr>
    <!-- Grilla -->
    <tr>
        <td style="width: 100%">
            <asp:UpdatePanel ID="UpdatePanelGrilla" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellspacing="0" cellpadding="0" border="0" style="width: 1000">
                        <tr align="center" valign="top">
                            <td style="width: 100%;" align="center">
                                <asp:GridView ID="gridv" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                                    Width="100%" DataKeyNames="eahec_vBloqueHonorarioEspecial,expec_iIdExpediente,eahec_iIdTablaCodigoHonorarioEspecial,agtec_iIdAreaGestion_TipoExpediente,eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente"
                                    AllowPaging="True">
                                    <RowStyle CssClass="ItemGrilla" />
                                    <PagerStyle CssClass="PagerGrilla" />
                                    <FooterStyle CssClass="FooterGrilla" />
                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sel.">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionar" runat="server" AutoPostBack="True" OnCheckedChanged="chkSeleccionar_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                SEL.
                                            </HeaderTemplate>
                                            <ItemStyle Width="2%" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="eahec_vBloqueHonorarioEspecial" HeaderText="eahec_vBloqueHonorarioEspecial"
                                            Visible="False">
                                            <ItemStyle Width="0px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_iIdExpediente" HeaderText="expec_iIdExpediente"
                                            Visible="False" SortExpression="expec_iIdExpediente">
                                            <ItemStyle Width="0%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="Numero Expediente"
                                            SortExpression="expec_vNumeroExpediente">
                                            <ItemStyle Width="10%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="Codigo Silmax" ApplyFormatInEditMode="True"
                                            HtmlEncode="False" SortExpression="expec_vIdCodigoSilmax">
                                            <ItemStyle Width="10%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="Asesor" SortExpression="asesc_vNombreAsesor">
                                            <ItemStyle Width="20%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="Nombre Empresa"
                                            SortExpression="peemc_vNombrePersonaEmpresa">
                                            <ItemStyle Width="15%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AbreviaturaMoneda" HeaderText="Moneda" SortExpression="AbreviaturaMoneda">
                                            <ItemStyle Width="2%" HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="eahfc_nMontoPago" HeaderText="Monto" SortExpression="eahfc_nMontoPago"
                                            ApplyFormatInEditMode="True" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                            <ItemStyle HorizontalAlign="Right" Width="10%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="tablc_vDescripcionHonorarioEspecial" HeaderText="Tipo Honorario"
                                            SortExpression="tablc_vDescripcionHonorarioEspecial">
                                            <ItemStyle Width="15%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="tablc_vDescripcionAsunto" HeaderText="Asunto" SortExpression="tablc_vDescripcionAsunto">
                                            <ItemStyle Width="23%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="asesc_iIdAsesor" HeaderText="asesc_iIdAsesor" SortExpression="asesc_iIdAsesor"
                                            Visible="False">
                                            <ItemStyle Width="0px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="eahec_iIdTablaCodigoHonorarioEspecial" HeaderText="eahec_iIdTablaCodigoHonorarioEspecial"
                                            Visible="False">
                                            <ItemStyle Width="0px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="peatc_iIdPeriodo_AreaGestion_TipoExpediente" HeaderText="peatc_iIdPeriodo_AreaGestion_TipoExpediente"
                                            Visible="False">
                                            <ItemStyle Width="0px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="agtec_iIdAreaGestion_TipoExpediente" HeaderText="agtec_iIdAreaGestion_TipoExpediente"
                                            Visible="False">
                                            <ItemStyle Width="0px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial"
                                            HeaderText="eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial"
                                            Visible="False" />
                                        <asp:BoundField DataField="eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente"
                                            HeaderText="eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente" Visible="False" />
                                        <asp:BoundField DataField="eahec_vBloqueHonorarioEspecial" HeaderText="eahec_vBloqueHonorarioEspecial"
                                            Visible="False" />
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%" align="center">
                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                    runat="server" />
                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hGrillaIndicePagina" runat="server" />
                                <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                    type="hidden" name="hGrillaIndicePagina" runat="server" /><input id="hCodigoCheckSelecccion"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigoCheckSelecccion"
                                        runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%;" align="center">
                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnBuscar" />
                    <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                </Triggers>
            </asp:UpdatePanel>
            <!-- Fin Grilla -->
        </td>
    </tr>
</table>
