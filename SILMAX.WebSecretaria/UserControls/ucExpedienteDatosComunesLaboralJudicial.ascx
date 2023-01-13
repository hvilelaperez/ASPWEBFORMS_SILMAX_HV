<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteDatosComunesLaboralJudicial.ascx.vb"
    Inherits="UserControls_ucExpedienteDatosComunesLaboralJudicial" %>
<%@ Register Src="ucExpedientesAcumulados.ascx" TagName="ucExpedientesAcumulados"
    TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
    <tr valign="top">
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td class="Titulo" align="center" style="width: 100%;">
                        <asp:Label ID="lblPrincipal" runat="server" Text="PRINCIPAL" CssClass="TextoNormalNegrita">
                        </asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%" valign="top">
                        <table border="0" style="width: 100%" id="tblPrincipal">
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblNumeroExpedienteActual" runat="server" Text="Nro. Expediente Actual:"
                                        CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <asp:TextBox ID="txtNumeroExpedienteActual" runat="server" MaxLength="20" Width="90%"
                                        CssClass="TextoDetalle"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNumeroExpedienteActual" runat="server" ControlToValidate="txtNumeroExpedienteActual">*</asp:RequiredFieldValidator></td>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblNumeroExpedienteAnterior" runat="server" Text="Nro. Expediente Anterior:"
                                        CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <asp:TextBox ID="txtNumeroExpedienteAnterior" runat="server" MaxLength="20" Width="91%"
                                        CssClass="TextoDetalle"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                    <asp:Label ID="lblasunto" runat="server" Text="Asunto:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" colspan="3" style="width: 100%;">
                                    <asp:DropDownList ID="ddlAsunto" runat="server" Width="85%" CssClass="TextoDetalle">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvAsunto" runat="server" ControlToValidate="ddlAsunto">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblFechaIngresoJuzgado" runat="server" Text="Fecha Ingreso Juzgado (Demandante):"
                                        CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <ewc:CalendarPopup ID="txtFechaIngresoJuzgado" runat="server" CssClass="TextoDetalleSinBorde">
                                        <TextBoxLabelStyle CssClass="TextoDetalle" />
                                        <ButtonStyle CssClass="BotonCalendario" />
                                    </ewc:CalendarPopup>
                                    <asp:RequiredFieldValidator ID="rfvFechaIngresoJuzgado" runat="server" ControlToValidate="txtFechaIngresoJuzgado">*</asp:RequiredFieldValidator></td>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblFechaNotificacion" runat="server" Text="Fecha Notificacion (Demandado):"
                                        CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 35%">
                                    <ewc:CalendarPopup ID="txtFechaNotificacion" runat="server" CssClass="TextoDetalleSinBorde">
                                        <TextBoxLabelStyle CssClass="TextoDetalle" />
                                        <ButtonStyle CssClass="BotonCalendario" />
                                    </ewc:CalendarPopup>
                                    <asp:RequiredFieldValidator ID="rfvFechaNotificacion" runat="server" ControlToValidate="txtFechaNotificacion">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblMontoPretension" runat="server" Text="Monto Pretension:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <asp:TextBox ID="txtMontoPretension" runat="server" Width="30%" Enabled="False" CssClass="TextoDetalle"></asp:TextBox>
                                </td>
                                <td class="TituloEtiqueta" align="right" style="width: 15%">
                                    <asp:Label ID="lblEmpresaquepaga" runat="server" CssClass="TextoEtiqueta" Text="Empresa que factura:"
                                        Visible="False"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <asp:DropDownList ID="ddlEmpresaQuePaga" runat="server" Width="92%" CssClass="TextoDetalle"
                                        Visible="False">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvEmpresaQuePaga" runat="server" ControlToValidate="ddlEmpresaQuePaga">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td align="right" class="TituloEtiqueta" style="width: 15%">
                                    <asp:Label ID="lblDependenciaOrigen" runat="server" CssClass="TextoEtiqueta" Text="Dependencia de Origen:"></asp:Label></td>
                                <td align="left" style="width: 35%" valign="top">
                                    <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" CssClass="TextoDetalle"
                                        Width="92%">
                                    </asp:DropDownList></td>
                                <td align="right" class="etiqueta" style="width: 15%">
                                </td>
                                <td align="left" style="width: 35%" valign="top">
                                </td>
                            </tr>
                        </table>
                        <asp:Label ID="lblCodigoSilmax" runat="server" Text="Label" Visible="False"></asp:Label></td>
                </tr>
                <tr>
                    <td class="Titulo" align="center" style="width: 100%;" valign="top">
                        <asp:Label ID="Label12" runat="server" Text="UBICACION DEL PROCESO" CssClass="TextoNormalNegrita"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%" valign="top">
                        <table border="0" style="width: 100%">
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                    <asp:Label ID="lblRegion" runat="server" Text="Region:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td style="width: 35%;">
                                    <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged"
                                        Width="92%" CssClass="TextoDetalle">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ControlToValidate="ddlRegion">*</asp:RequiredFieldValidator></td>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                    <asp:Label ID="lblDepartamento" runat="server" Text="Departamento:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td style="width: 35%;">
                                    <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged"
                                        Width="92%" CssClass="TextoDetalle">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvDepartamento" runat="server" ControlToValidate="ddlDepartamento">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                    <asp:Label ID="lblProvincia" runat="server" Text="Provincia:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td style="width: 30%;">
                                    <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged"
                                        Width="92%" CssClass="TextoDetalle">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddlProvincia">*</asp:RequiredFieldValidator></td>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                    <asp:Label ID="lblDistrito" runat="server" Text="Distrito:" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td style="width: 35%;">
                                    <asp:DropDownList ID="ddlDistrito" runat="server" Width="92%" CssClass="TextoDetalle">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvDistrito" runat="server" ControlToValidate="ddlDistrito">*</asp:RequiredFieldValidator></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Titulo" align="center" style="width: 100%" valign="top">
                        <asp:Label ID="Label8" runat="server" Text="ASESOR ENCARGADO" CssClass="TextoNormalNegrita">
                        </asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%;" valign="top">
                        <asp:UpdatePanel ID="UpdatePanelAsesores" runat="server">
                            <ContentTemplate>
                                <table id="tbGrilla" border="0" width="100%">
                                    <tr>
                                        <td class="TituloEtiqueta" style="width: 15%" valign="top" align="right">
                                            <asp:Label ID="lblAsesores" runat="server" Text="Asesores :" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td style="width: 85%">
                                            <asp:Panel ID="pnlGrilla" runat="server" Visible="true" Width="100%">
                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                    <tr align="center" valign="top">
                                                        <td style="width: 100%; text-align: right">
                                                            <asp:Button ID="btnActualizarGrillaAsesores" runat="server" CausesValidation="False"
                                                                OnClick="btnActualizarGrillaAsesores_Click" Text="G.Asesores" />
                                                            <asp:Button ID="btnModificarAsesor" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                                OnClick="btnModificarAsesor_Click" CausesValidation="False" Visible="False" />
                                                            <asp:Button ID="btnNuevoAsesor" runat="server" CssClass="BotonEstandar" Text="Nuevo"
                                                                OnClick="btnNuevoAsesor_Click" CausesValidation="False" />
                                                            <asp:Button ID="btnEliminarAsesor" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                                OnClick="btnEliminarAsesor_Click" CausesValidation="False" />
                                                        </td>
                                                    </tr>
                                                    <tr align="center" valign="top">
                                                        <td style="width: 100%">
                                                            <asp:GridView ID="gvActoProcesal" runat="server" AllowPaging="True" AllowSorting="True"
                                                                AutoGenerateColumns="False" PageSize="6" Width="100%" OnPageIndexChanging="gvActoProcesal_PageIndexChanging"
                                                                OnRowCommand="gvActoProcesal_RowCommand" OnRowDataBound="gvActoProcesal_RowDataBound">
                                                                <PagerSettings PageButtonCount="15" />
                                                                <RowStyle CssClass="ItemGrilla" />
                                                                <PagerStyle CssClass="PagerGrilla" />
                                                                <HeaderStyle CssClass="GrillaTituloInterior" Height="20px" />
                                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="NRO">
                                                                        <ItemStyle Width="5%" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="ASESOR">
                                                                        <ItemStyle Width="25%" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="Tablc_vDescripcionTipoPago" HeaderText="FORMA PAGO" />
                                                                    <asp:BoundField DataField="eaatc_vNombreAbogado" HeaderText="ABOGADO">
                                                                        <ItemStyle Width="30%" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="eaatc_dFechaEncargoAsesor" HeaderText="FECHA ENCARGO" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False">
                                                                        <ItemStyle Width="15%" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                </Columns>
                                                            </asp:GridView>
                                                            <asp:Label ID="lblResultadoAsesor" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td id="hIdES" align="right" style="width: 100%">
                                                            <input id="hCodigoAreaGestion_TipoExpediente" runat="server" name="hCodigoAreaGestion_TipoExpediente"
                                                                style="width: 16px; size: 1" type="hidden" />
                                                            <input id="hCodigoTipoExpediente" runat="server" name="hCodigoTipoExpediente" style="width: 16px;
                                                                size: 1" type="hidden" />
                                                            <input id="hCodigoExpedienteAsesor" runat="server" name="hCodigoExpedienteAsesor"
                                                                style="width: 16px; size: 1" type="hidden" />
                                                            <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; size: 1" type="hidden" />
                                                            <input id="hGrillaIndicePaginaAsesores" runat="server" name="hGrillaIndicePaginaAsesores"
                                                                style="width: 16px; size: 1" type="hidden" />
                                                            <input id="hGrillaColumnaOrdenamientoAsesores" runat="server" name="hGrillaColumnaOrdenamientoAsesores"
                                                                style="width: 16px; size: 1" type="hidden" />
                                                            <asp:Label ID="lblTotalRegistrosAsesores" Visible="False" runat="server" CssClass="TextoNormal"></asp:Label>&nbsp;
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 15%">
                                            &nbsp;</td>
                                        <td style="width: 85%">
                                            <asp:Panel ID="pnlDetalle" runat="server" CssClass="modalPopup" Visible="False" Width="700px">
                                                <table id="tbDetalle" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                    <tr>
                                                        <td align="center" colspan="2" style="width: 100%">
                                                            <asp:Label ID="lblAccion" runat="server" Width="80%"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr runat="server" visible="false" id="filaxx">
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Text="Tipo Asesor :"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <asp:DropDownList ID="ddlTipoAsesor" runat="server" AutoPostBack="False" CssClass="TextoDetalle"
                                                                Width="80%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblFaltaTipoAsesor" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                            </asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Text="Forma de Pago Asesor:"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <asp:DropDownList ID="ddlFormaPagoAsesor" runat="server" CssClass="TextoDetalle"
                                                                Width="80%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblFaltaFormaPago" runat="server" CssClass="TextoRojo" Text="*" Visible="False"></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta" Text="Asesor :"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <asp:DropDownList ID="ddlAsesor" runat="server" AutoPostBack="False" CssClass="TextoDetalle"
                                                                Width="80%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblFaltaAsesor" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                            </asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr id="trAsesor" runat="server" visible="false">
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="lblEstadoAsesor" runat="server" CssClass="TextoEtiqueta" Text="Estado Asesor :"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <asp:DropDownList ID="ddlEstadoAsesor" runat="server" AutoPostBack="False" CssClass="TextoDetalle"
                                                                Width="80%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblFaltaEstadoAsesor" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                            </asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="lblActoProcesal" runat="server" CssClass="TextoEtiqueta" Text="Abogado :"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <asp:TextBox ID="txtAbogado" runat="server" CssClass="TextoDetalle" Width="80%" MaxLength="100"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 30%">
                                                            <asp:Label ID="lblFechaEncargo" runat="server" CssClass="TextoEtiqueta" Text="Fecha Encargo :"></asp:Label></td>
                                                        <td align="left" style="width: 70%" valign="top">
                                                            <ewc:CalendarPopup ID="calFechaEncargo" runat="server" CssClass="TextoDetalleSinBorde">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ewc:CalendarPopup>
                                                            <asp:Label ID="lblFaltaFechaEncargo" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                            </asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" colspan="2">
                                                            <table border="0" cellpadding="1" cellspacing="1" style="width: 75%">
                                                                <tr>
                                                                    <td align="center" style="width: 50%">
                                                                        <asp:Button ID="btnGrabarAsesores" runat="server" CssClass="BotonEstandar" Text="Agregar"
                                                                            OnClick="btnGrabarAsesores_Click" CausesValidation="False" />
                                                                    </td>
                                                                    <td align="center" style="width: 50%">
                                                                        <asp:Button ID="btnCancelarAsesores" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                            Text="Cerrar" OnClick="btnCancelarAsesores_Click" />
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
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="Titulo" align="center" style="width: 100%;" valign="top">
                        <asp:Label ID="Label13" runat="server" Text="DEMANDANTE / DEMANDADO" CssClass="TextoNormalNegrita">
                        </asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%;" valign="top">
                        <asp:UpdatePanel ID="UpdatePanelLitigantes" runat="server">
                            <ContentTemplate>
                                <table id="Table1" border="0" width="100%">
                                    <tr>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%;" valign="top">
                                            <asp:Label ID="lblDemandante" runat="server" Text="Demandante :" CssClass="TextoEtiqueta">
                                            </asp:Label></td>
                                        <td align="right" style="width: 35%;">
                                            <asp:Button ID="btnModificarDemandante" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                OnClick="btnModificarDemandante_Click" CausesValidation="False" Visible="False" />
                                            <asp:Button ID="btnNuevoDemandante" runat="server" CssClass="BotonEstandar" Text="Nuevo"
                                                OnClick="btnNuevoDemandante_Click" CausesValidation="False" />
                                            <asp:Button ID="btnEliminarDemandante" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                OnClick="btnEliminarDemandante_Click" CausesValidation="False" />
                                        </td>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%;" valign="top">
                                            <asp:Label ID="lblDemandado" runat="server" Text="Demandado :" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="right" style="width: 35%;">
                                            <asp:Button ID="btnModificarDemandado" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                OnClick="btnModificarDemandado_Click" CausesValidation="False" Visible="False" />
                                            <asp:Button ID="btnNuevoDemandado" runat="server" CssClass="BotonEstandar" Text="Nuevo"
                                                OnClick="btnNuevoDemandado_Click" CausesValidation="False" />
                                            <asp:Button ID="btnEliminarDemandado" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                OnClick="btnEliminarDemandado_Click" CausesValidation="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 15%;" valign="top">
                                        </td>
                                        <td align="right" style="width: 35%;">
                                            <asp:GridView ID="gvDemandante" runat="server" AllowPaging="True" AllowSorting="True"
                                                AutoGenerateColumns="False" PageSize="6" Width="100%" OnPageIndexChanging="gvDemandante_PageIndexChanging"
                                                OnRowDataBound="gvDemandante_RowDataBound">
                                                <PagerSettings PageButtonCount="15" />
                                                <RowStyle CssClass="ItemGrilla" />
                                                <PagerStyle CssClass="PagerGrilla" />
                                                <HeaderStyle CssClass="GrillaTituloInterior" Height="20px" />
                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                <Columns>
                                                    <asp:BoundField HeaderText="NRO">
                                                        <ItemStyle Width="5%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="DEMANDANTE">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="tablc_vDescripcion" HeaderText="TIPO">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:Label ID="lblResultadoDemandante" runat="server" CssClass="ResultadoBusqueda"
                                                Visible="False"></asp:Label></td>
                                        <td align="right" style="width: 15%;" valign="top">
                                            <asp:Button ID="btnActualizarGrillaDemandante" runat="server" CausesValidation="False"
                                                OnClick="btnActualizarGrillaDemandante_Click" Text="G.Demandante" /><br />
                                            <asp:Button ID="btnActualizarGrillaDemandado" runat="server" CausesValidation="False"
                                                OnClick="btnActualizarGrillaDemandado_Click" Text="G.Demandado" /></td>
                                        <td align="right" style="width: 35%;">
                                            <asp:GridView ID="gvDemandado" runat="server" AllowPaging="True" AllowSorting="True"
                                                AutoGenerateColumns="False" PageSize="6" Width="100%" OnPageIndexChanging="gvDemandado_PageIndexChanging"
                                                OnRowDataBound="gvDemandado_RowDataBound">
                                                <PagerSettings PageButtonCount="15" />
                                                <RowStyle CssClass="ItemGrilla" />
                                                <PagerStyle CssClass="PagerGrilla" />
                                                <HeaderStyle CssClass="GrillaTituloInterior" Height="20px" />
                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                <Columns>
                                                    <asp:BoundField HeaderText="NRO">
                                                        <ItemStyle Width="5%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="DEMANDADO">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="tablc_vDescripcion" HeaderText="TIPO">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:Label ID="lblResultadoDemandado" runat="server" CssClass="ResultadoBusqueda"
                                                Visible="False"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 15%;" valign="top">
                                        </td>
                                        <td align="right" style="width: 35%;">
                                            &nbsp;&nbsp;
                                            <input id="hCodigoDemandante" runat="server" name="hCodigoDemandante" style="width: 16px;
                                                height: 16px; size: 1" type="hidden" />
                                            <input id="hGrillaIndicePaginaDemandante" runat="server" name="hGrillaIndicePaginaDemandante"
                                                style="width: 16px; height: 16px; size: 1" type="hidden" />
                                            <asp:Label ID="lblTotalRegistrosDemandante" Visible="False" runat="server" CssClass="TextoNormal"></asp:Label>&nbsp;
                                        </td>
                                        <td align="right" style="width: 15%;" valign="top">
                                        </td>
                                        <td align="right" style="width: 35%;">
                                            &nbsp;&nbsp;
                                            <input id="hCodigoDemandado" runat="server" name="hCodigoDemandado" style="width: 16px;
                                                height: 16px; size: 1" type="hidden" />
                                            <input id="hGrillaIndicePaginaDemandado" runat="server" name="hGrillaIndicePaginaDemandado"
                                                style="width: 16px; height: 16px; size: 1" type="hidden" />&nbsp;
                                            <asp:Label ID="lblTotalRegistrosDemandado" Visible="False" runat="server" CssClass="TextoNormal"></asp:Label>&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 15%;" valign="top">
                                        </td>
                                        <td align="left" colspan="3" valign="top" style="width: 85%;">
                                            <asp:Panel ID="panelMantenimiento" CssClass="ModalPopup" runat="server" Visible="False"
                                                Width="700px">
                                                <table id="tbDetalleMantenimiento" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                    <tr>
                                                        <td align="center" colspan="2" style="width: 100%">
                                                            <asp:Label ID="lblTituloBuscaPersona" runat="server" Text="BUSCAR PERSONA" CssClass="TextoNormalNegrita">
                                                            </asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" style="width: 100%;" valign="top">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 20%" align="right" valign="top">
                                                                        <asp:Label ID="lblTipo" runat="server" Text="Tipo:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td style="width: 80%" align="left" valign="top">
                                                                        <asp:DropDownList ID="ddlTipoPersona" runat="server" Width="80%" CssClass="TextoDetalle"
                                                                            AutoPostBack="True" OnSelectedIndexChanged="ddlTipoPersona_SelectedIndexChanged">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 20%" align="right">
                                                                        <asp:Label ID="lblNumeroDocumento" runat="server" Text="Nro. Documento:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td style="width: 80%">
                                                                        <asp:TextBox ID="txtNumeroDocumento" runat="server" MaxLength="20" Width="80%" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 20%" align="right">
                                                                        <asp:Label ID="lblPaternoEmpleadoGrupoTelefonica" runat="server" Text="Apellidos y Nombres:"
                                                                            CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td style="width: 80%">
                                                                        <asp:TextBox ID="txtApellidosNombresEmpleadoGrupoTelefonica" runat="server" MaxLength="200"
                                                                            Width="80%" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="right" valign="top">
                                                                        <asp:Label ID="lblCIPEmpleadoGrupoTelefonica" runat="server" Text="C.I.P:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td align="left" valign="top">
                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                            <tr>
                                                                                <td style="width: 80%">
                                                                                    <asp:TextBox ID="txtCIPEmpleadoGrupoTelefonica" runat="server" MaxLength="20" Width="100%"
                                                                                        CssClass="TextoDetalle"></asp:TextBox>
                                                                                </td>
                                                                                <td align="right" style="width: 20%">
                                                                                    <asp:Button ID="Button1" runat="server" CssClass="BotonEstandar" Text="Buscar" OnClick="btnBuscarEmpleadoGrupoTelefonica_Click"
                                                                                        CausesValidation="False" /></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="right" style="width: 20%">
                                                                    </td>
                                                                    <td align="right" style="width: 80%">
                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                            <tr>
                                                                                <td style="width: 80%">
                                                                                </td>
                                                                                <td align="right" style="width: 20%">
                                                                                    <asp:Button ID="Button2" runat="server" CssClass="BotonEstandar" Text="Nuevo" CausesValidation="False" /></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="right" colspan="2">
                                                                        <asp:GridView ID="gvEmpleadoGrupoTelefonica" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                            OnPageIndexChanging="gvEmpleadoGrupoTelefonica_PageIndexChanging" OnRowDataBound="gvEmpleadoGrupoTelefonica_RowDataBound"
                                                                            PageSize="6" Width="100%">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="NRO.">
                                                                                    <ItemStyle Width="10%" HorizontalAlign="Center" VerticalAlign="Top" />
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                </asp:BoundField>
                                                                                <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="PERSONA/EMPRESA">
                                                                                    <ItemStyle Width="90%" HorizontalAlign="Left" VerticalAlign="Top" />
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                </asp:BoundField>
                                                                            </Columns>
                                                                            <RowStyle CssClass="ItemGrilla" />
                                                                            <HeaderStyle CssClass="GrillaTituloInterior" />
                                                                            <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                            <PagerStyle CssClass="PagerGrilla" />
                                                                        </asp:GridView>
                                                                        <asp:Label ID="lblResultadoPersonaEmpresa" runat="server" CssClass="ResultadoBusqueda"
                                                                            Visible="False"></asp:Label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="right" colspan="2" style="width: 100%">
                                                                        <input id="hGrillaIndicePaginaPersonaEmpresa" runat="server" name="hGrillaIndicePaginaPersonaEmpresa"
                                                                            style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hCodigoPersonaEmpresa"
                                                                                runat="server" name="hCodigoPersonaEmpresa" style="width: 16px; height: 16px;
                                                                                size: 1" type="hidden" /><asp:Label ID="lblTotalRegistrosPersonaEmpresa" runat="server"
                                                                                    CssClass="TextoNormal" Visible="False"></asp:Label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center" colspan="2">
                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 50%">
                                                                            <tr>
                                                                                <td align="left" colspan="3" style="width: 100%;" valign="top">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 94%" runat="server"
                                                                                        visible="false" id="dsss">
                                                                                        <tr>
                                                                                            <td align="right" style="width: 18%">
                                                                                            </td>
                                                                                            <td style="width: 82%">
                                                                                                <asp:CheckBox ID="chkTerceroResponsable" runat="server" Text="Tercero civilmente responsable"
                                                                                                    CssClass="TextoDetalle" TextAlign="Left" /></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td align="right" style="width: 18%">
                                                                                                <asp:Label ID="lblContrata" runat="server" Text="Contrata:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                                            <td style="width: 82%">
                                                                                                <asp:DropDownList ID="ddlEmpresaContrata" runat="server" Width="70%" CssClass="TextoDetalle">
                                                                                                </asp:DropDownList></td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="center" style="width: 30%">
                                                                                    <asp:Button ID="btnGrabarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                        OnClick="btnGrabarEmpleadoGrupoTelefonica_Click" Text="Agregar" CausesValidation="False" /></td>
                                                                                <td align="center" style="width: 5%">
                                                                                </td>
                                                                                <td align="center" style="width: 30%">
                                                                                    <asp:Button ID="btnCancelarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                        OnClick="btnCancelarEmpleadoGrupoTelefonica_Click" Text="Cerrar" CausesValidation="False" /></td>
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
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr runat="server" visible="false" id="trSituacion_tit">
                    <td class="Titulo" align="center" style="width: 100%;" valign="top">
                        <asp:Label ID="Label14" runat="server" Text="SITUACION" CssClass="TextoNormalNegrita"></asp:Label></td>
                </tr>
                <tr runat="server" visible="false" id="trSituacion_det">
                    <td align="center" style="width: 100%;" valign="top">
                        <table border="0" style="width: 100%">
                            <tr>
                                <td align="right" style="width: 100%" valign="top">
                                    <asp:GridView ID="gvSituacion" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                        PageSize="6" Width="100%">
                                        <Columns>
                                            <asp:BoundField DataField="EstadoExpediente" HeaderText="ESTADO ACTIVO" />
                                            <asp:BoundField DataField="ActoProcesal" HeaderText="ULTIMO ACTO PROCESAL" />
                                            <asp:BoundField DataField="Instancia" HeaderText="INSTANCIA" />
                                            <asp:BoundField DataField="NombreEntidadDependencia" HeaderText="DEPENDENCIA" />
                                            <asp:BoundField DataField="eatac_dFechaActoProcesal" HeaderText="FECHA ACTO" DataFormatString="{0:MM/dd/yyyy}" />
                                            <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="NRO. EXPEDIENTE" />
                                        </Columns>
                                        <HeaderStyle CssClass="GrillaTituloInterior" />
                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                        <RowStyle CssClass="ItemGrilla" />
                                    </asp:GridView>
                                    <asp:Label ID="lblResultadoSituacion" runat="server" CssClass="ResultadoBusqueda"
                                        Visible="False"></asp:Label></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 100%" valign="top">
                                    <input id="hCodigoSituacion" runat="server" name="hCodigoSituacion" style="width: 16px;
                                        height: 16px; size: 1" type="hidden" /><input id="hGrillaIndicePaginaSituacion" runat="server"
                                            name="hGrillaIndicePaginaSituacion" style="width: 16px; height: 16px; size: 1"
                                            type="hidden" /><asp:Label ID="lblTotalRegistrosSituacion" runat="server" CssClass="TextoNormal"
                                                Visible="False"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr runat="server" visible="false" id="trResultados_tit">
                    <td class="Titulo" align="center" style="width: 100%" valign="top">
                        <asp:Label ID="Label15" runat="server" Text="RESULTADOS" CssClass="TextoNormalNegrita"></asp:Label></td>
                </tr>
                <tr runat="server" visible="false" id="trResultados_det">
                    <td align="center" style="width: 100%" valign="top">
                        <table border="0" style="width: 70%">
                            <tr>
                                <td align="right" style="width: 15%" class="TituloEtiqueta">
                                    <asp:Label ID="lblProcesal" runat="server" CssClass="TextoNormalNegrita" Text="PROCESAL:"></asp:Label></td>
                                <td style="width: 35%">
                                    <asp:TextBox ID="txtProcesal" runat="server" CssClass="TextoDetalle" ReadOnly="True"
                                        Width="95%"></asp:TextBox></td>
                                <td align="right" style="width: 15%" class="TituloEtiqueta">
                                    <asp:Label ID="lblReal" runat="server" CssClass="TextoNormalNegrita" Text="REAL:"></asp:Label></td>
                                <td style="width: 35%">
                                    <asp:TextBox ID="txtReal" runat="server" CssClass="TextoDetalle" ReadOnly="True"
                                        Width="95%"></asp:TextBox></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr runat="server" visible="false" id="trAcumulacion_tit">
                    <td align="center" style="width: 100%" valign="top" class="Titulo">
                        <asp:Label ID="Label1" runat="server" CssClass="TextoNormalNegrita" Text="ACUMULACION"></asp:Label></td>
                </tr>
                <tr runat="server" visible="false" id="trAcumulacion_det">
                    <td align="left" style="width: 100%" valign="top">
                        <asp:Label ID="lblEstadoAcumulacion" runat="server" CssClass="TextoEtiqueta" Text="Estado: "></asp:Label></td>
                </tr>
                <tr>
                    <td align="center" class="Titulo" style="width: 100%" valign="top">
                        <asp:Label ID="Label4" runat="server" CssClass="TextoNormalNegrita" Text="EXPEDIENTES ACUMULADOS"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%" valign="top">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td style="width: 15%">
                                </td>
                                <td style="width: 85%">
                                    <uc1:ucExpedientesAcumulados ID="UcExpedientesAcumulados1" runat="server"></uc1:ucExpedientesAcumulados>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="Titulo" align="center" style="width: 100%;" valign="top">
                        <asp:Label ID="Label16" runat="server" Text="COMENTARIOS" CssClass="TextoNormalNegrita"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100%;" valign="top">
                        <table border="0" style="width: 100%">
                            <tr>
                                <td class="TituloEtiqueta" align="right" style="width: 15%;" valign="top">
                                    <asp:Label ID="lblComentario" runat="server" Text="Comentario :" CssClass="TextoEtiqueta"></asp:Label></td>
                                <td style="width: 85%;">
                                    <asp:TextBox ID="txtComentario" runat="server" Height="70px" TextMode="MultiLine"
                                        Width="98%" CssClass="TextoEtiqueta"></asp:TextBox></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="height: 30px">
                    <td valign="middle" align="center">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 70%">
                            <tr>
                                <td style="text-align: center; width: 50%">
                                    <asp:Button ID="btnGuardar" runat="server" CssClass="BotonEstandarPrincipal" Text="GUARDAR" /></td>
                                <td style="text-align: center; width: 50%">
                                    <asp:Button ID="btnCancelar" runat="server" CssClass="BotonEstandarPrincipal" Text="CANCELAR"
                                        CausesValidation="False" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
