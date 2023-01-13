<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteDatosComunesCoactivo.ascx.vb"
    Inherits="UserControls_ucExpedienteDatosComunesCoactivo" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
    <tr valign="top">
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="always">
                <ContentTemplate>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                            <td class="Titulo" align="center" style="width: 100%;">
                                <asp:Label ID="Label11" runat="server" Text="PRINCIPAL">
                                </asp:Label><input id="hCodigoAreaGestion_TipoExpediente" runat="server" name="hCodigoAreaGestion_TipoExpediente"
                                    style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hCodigoTipoExpediente"
                                        runat="server" name="hCodigoTipoExpediente" style="width: 16px; height: 16px;
                                        size: 1" type="hidden" /><input id="hCodigo" runat="server" name="hCodigo" style="width: 16px;
                                            height: 16px; size: 1" type="hidden" /></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%" valign="top">
                                <table border="0" style="width: 100%" id="tblPrincipal">
                                    <tr>
                                        <td align="right" class="TituloEtiqueta" style="width: 15%">
                                            <asp:Label ID="lblEntidadAdministrativa" runat="server" CssClass="TextoEtiqueta"
                                                Text="Entidad Administrativa:"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                            <asp:DropDownList ID="ddlEntidadAdministrativaPrincipal" runat="server" Width="92%"
                                                CssClass="TextoDetalle">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvEntidadAdministrativa" runat="server" ControlToValidate="ddlEntidadAdministrativaPrincipal">*</asp:RequiredFieldValidator></td>
                                        <td align="right" class="etiqueta" style="width: 15%">
                                            <asp:Label ID="lblCodigoSilmax" runat="server" Text="Label" Visible="False"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%">
                                            <asp:Label ID="lblNumeroExpedienteActual" runat="server" Text="Nro. Expediente Actual/Resolucion:"
                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                            <asp:TextBox ID="txtNumeroExpedienteActual" runat="server" MaxLength="20" Width="90%"
                                                CssClass="TextoDetalle"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvNumeroExpedienteActual" runat="server" ControlToValidate="txtNumeroExpedienteActual">*</asp:RequiredFieldValidator></td>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%">
                                            <asp:Label ID="lblNumeroExpedienteAnterior" runat="server" Text="Nro. Expediente Anterior/Resolucion:"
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
                                            <asp:Label ID="lblFechaIngresoJuzgado" runat="server" Text="Fecha Ingreso Entidad:"
                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                            <ewc:CalendarPopup ID="txtFechaIngresoJuzgado" runat="server" CssClass="TextoDetalleSinBorde">
                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                <ButtonStyle CssClass="BotonCalendario" />
                                            </ewc:CalendarPopup>
                                            &nbsp;<asp:RequiredFieldValidator ID="rfvFechaIngresoJuzgado" runat="server" ControlToValidate="txtFechaIngresoJuzgado">*</asp:RequiredFieldValidator></td>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%">
                                            <asp:Label ID="lblFechaNotificacion" runat="server" Text="Fecha Notificacion:" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%">
                                            <ewc:CalendarPopup ID="txtFechaNotificacion" runat="server" CssClass="TextoDetalleSinBorde">
                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                <ButtonStyle CssClass="BotonCalendario" />
                                            </ewc:CalendarPopup>
                                            &nbsp;<asp:RequiredFieldValidator ID="rfvFechaNotificacion" runat="server" ControlToValidate="txtFechaNotificacion">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%">
                                            <asp:Label ID="lblMontoPretension" runat="server" Text="Monto Pretension:" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                            <asp:TextBox ID="txtMontoPretension" runat="server" Width="30%" CssClass="TextoDetalle"
                                                Enabled="False"></asp:TextBox></td>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%">
                                            <asp:Label ID="lblEmpresaquepaga" runat="server" CssClass="TextoEtiqueta" Text="Empresa que factura:"></asp:Label></td>
                                        <td align="left" style="width: 35%" valign="top">
                                            <asp:DropDownList ID="ddlEmpresaQuePaga" runat="server" Width="92%" CssClass="TextoDetalle">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvEmpresaQuePaga" runat="server" ControlToValidate="ddlEmpresaQuePaga">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                            <asp:Label ID="lblRelevancia" runat="server" Text="Relevancia:" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%;" valign="top">
                                            <asp:DropDownList ID="ddlRelevancia" runat="server" Width="92%" CssClass="TextoDetalle">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvRelevancia" runat="server" ControlToValidate="ddlRelevancia">*</asp:RequiredFieldValidator></td>
                                        <td class="TituloEtiqueta" align="right" style="width: 15%;">
                                            <asp:Label ID="lblViaProcedimental" runat="server" Text="Via Procedimental:" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 35%;" valign="top">
                                            <asp:DropDownList ID="ddlViaProcedimental" runat="server" Width="92%" CssClass="TextoDetalle">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvViaProcedimental" runat="server" ControlToValidate="ddlViaProcedimental">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="width: 100%" valign="top" class="Titulo">
                                <asp:Label ID="Label12" runat="server" CssClass="TextoNormalNegrita" Text="UBICACION DEL PROCESO"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%" valign="top">
                                <table border="0" style="width: 100%">
                                    <tr>
                                        <td align="right" class="TituloEtiqueta" style="width: 15%">
                                            <asp:Label ID="lblRegion" runat="server" CssClass="TextoEtiqueta" Text="Region:"></asp:Label></td>
                                        <td style="width: 35%">
                                            <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" Width="92%">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ControlToValidate="ddlRegion">*</asp:RequiredFieldValidator></td>
                                        <td align="right" class="TituloEtiqueta" style="width: 15%">
                                            <asp:Label ID="lblDepartamento" runat="server" CssClass="TextoEtiqueta" Text="Departamento:"></asp:Label></td>
                                        <td style="width: 35%">
                                            <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                OnSelectedIndexChanged="ddlDepartamento_SelectedIndexChanged" Width="92%">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvDepartamento" runat="server" ControlToValidate="ddlDepartamento">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr>
                                        <td align="right" class="TituloEtiqueta" style="width: 15%">
                                            <asp:Label ID="lblProvincia" runat="server" CssClass="TextoEtiqueta" Text="Provincia:"></asp:Label></td>
                                        <td style="width: 30%">
                                            <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged" Width="92%">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddlProvincia">*</asp:RequiredFieldValidator></td>
                                        <td align="right" class="TituloEtiqueta" style="width: 15%">
                                            <asp:Label ID="lblDistrito" runat="server" CssClass="TextoEtiqueta" Text="Distrito:"></asp:Label></td>
                                        <td style="width: 35%">
                                            <asp:DropDownList ID="ddlDistrito" runat="server" CssClass="TextoDetalle" Width="92%">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvDistrito" runat="server" ControlToValidate="ddlDistrito">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="width: 100%" valign="top" class="Titulo">
                                <asp:Label ID="Label8" runat="server" Text="EJECUTORES" CssClass="TextoNormalNegrita"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%;" valign="top">
                                <table border="0" style="width: 100%">
                                    <tr>
                                        <td align="right" style="width: 14%" class="TituloEtiqueta">
                                            <asp:Label ID="lblEjecutorCoactivo" runat="server" CssClass="TextoEtiqueta" Text="Ejecutor Coactivo:"></asp:Label></td>
                                        <td style="width: 32%">
                                            <asp:TextBox ID="txtEjecutorCoactivo" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                Width="95%"></asp:TextBox></td>
                                        <td align="right" style="width: 13%" class="TituloEtiqueta">
                                            <asp:Label ID="lblAuxiliarCoactivo" runat="server" CssClass="TextoEtiqueta" Text="AuxiliarCoactivo:"></asp:Label></td>
                                        <td style="width: 32%">
                                            <asp:TextBox ID="txtAuxiliarCoactivo" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                Width="95%"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 14%" class="TituloEtiqueta">
                                            <asp:Label ID="lblTitularCobranza" runat="server" CssClass="TextoEtiqueta" Text="Titular Cobranza:"></asp:Label></td>
                                        <td style="width: 32%">
                                            <asp:TextBox ID="txtTitularCobranza" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                Width="95%"></asp:TextBox></td>
                                        <td align="right" style="width: 13%" class="TituloEtiqueta">
                                            <asp:Label ID="lblEntidadDelegada" runat="server" CssClass="TextoEtiqueta" Text="Entidad Delegada:"></asp:Label></td>
                                        <td style="width: 32%">
                                            <asp:TextBox ID="txtEntidadDelegada" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                Width="95%"></asp:TextBox></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" class="Titulo" style="width: 100%" valign="top">
                                <asp:Label ID="Label1" runat="server" CssClass="TextoNormalNegrita" Text="ASESOR ENCARGADO"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%" valign="top">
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
                                                                    <input id="Hidden1" runat="server" name="hCodigoAreaGestion_TipoExpediente" style="width: 16px;
                                                                        size: 1" type="hidden" />
                                                                    <input id="Hidden2" runat="server" name="hCodigoTipoExpediente" style="width: 16px;
                                                                        size: 1" type="hidden" />
                                                                    <input id="hCodigoExpedienteAsesor" runat="server" name="hCodigoExpedienteAsesor"
                                                                        style="width: 16px; size: 1" type="hidden" />
                                                                    <input id="Hidden3" runat="server" name="hCodigo" style="width: 16px; size: 1" type="hidden" />
                                                                    <input id="hGrillaIndicePaginaAsesores" runat="server" name="hGrillaIndicePaginaAsesores"
                                                                        style="width: 16px; size: 1" type="hidden" />
                                                                    <input id="hGrillaColumnaOrdenamientoAsesores" runat="server" name="hGrillaColumnaOrdenamientoAsesores"
                                                                        style="width: 16px; size: 1" type="hidden" />
                                                                    <asp:Label ID="lblTotalRegistrosAsesores" Visible="False" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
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
                                                            <tr>
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Text="Forma de Pago Asesor:"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <asp:DropDownList ID="ddlFormaPagoAsesor" runat="server" CssClass="TextoDetalle"
                                                                        Width="80%">
                                                                    </asp:DropDownList><asp:Label ID="lblFaltaFormaPago" runat="server" CssClass="TextoRojo"
                                                                        Text="*" Visible="False"></asp:Label></td>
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
                            <td align="center" style="width: 100%;" valign="top" class="Titulo">
                                <asp:Label ID="Label13" runat="server" Text="EJECUTANTES / OBLIGADOS" CssClass="TextoNormalNegrita"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%;" valign="top">
                                <asp:UpdatePanel ID="UpdatePanelLitigantes" runat="server">
                                    <ContentTemplate>
                                        <table id="Table1" border="0" width="100%">
                                            <tr>
                                                <td class="TituloEtiqueta" align="right" style="width: 15%" valign="top">
                                                    <asp:Label ID="lblDemandante" runat="server" Text="Ejecutantes :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                <td align="right" style="width: 35%">
                                                    <asp:Button ID="btnModificarDemandante" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                        OnClick="btnModificarDemandante_Click" Visible="False" />
                                                    <asp:Button ID="btnNuevoDemandante" runat="server" CssClass="BotonEstandar" Text="Nuevo"
                                                        OnClick="btnNuevoDemandante_Click" />
                                                    <asp:Button ID="btnEliminarDemandante" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                        OnClick="btnEliminarDemandante_Click" />
                                                </td>
                                                <td class="TituloEtiqueta" align="right" style="width: 15%" valign="top">
                                                    <asp:Label ID="lblDemandado" runat="server" Text="Obligados :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                <td align="right" style="width: 35%">
                                                    <asp:Button ID="btnModificarDemandado" runat="server" CssClass="BotonEstandar" Text="Modificar"
                                                        OnClick="btnModificarDemandado_Click" Visible="False" />
                                                    <asp:Button ID="btnNuevoDemandado" runat="server" CssClass="BotonEstandar" Text="Nuevo"
                                                        OnClick="btnNuevoDemandado_Click" />
                                                    <asp:Button ID="btnEliminarDemandado" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                        OnClick="btnEliminarDemandado_Click" />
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
                                                            <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="EJECUTANTE" />
                                                            <asp:BoundField DataField="tablc_vDescripcion" HeaderText="TIPO" />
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
                                                            <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="OBLIGADO" />
                                                            <asp:BoundField DataField="tablc_vDescripcion" HeaderText="TIPO" />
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
                                                    <asp:Label ID="lblTotalRegistrosDemandante" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
                                                </td>
                                                <td align="right" style="width: 15%;" valign="top">
                                                </td>
                                                <td align="right" style="width: 35%;">
                                                    &nbsp;&nbsp;
                                                    <input id="hCodigoDemandado" runat="server" name="hCodigoDemandado" style="width: 16px;
                                                        height: 16px; size: 1" type="hidden" />
                                                    <input id="hGrillaIndicePaginaDemandado" runat="server" name="hGrillaIndicePaginaDemandado"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" />&nbsp;
                                                    <asp:Label ID="lblTotalRegistrosDemandado" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="width: 15%;" valign="top">
                                                </td>
                                                <td align="left" colspan="3" valign="top" style="width: 85%;">
                                                    <asp:Panel ID="panelMantenimiento" CssClass="ModalPopup" runat="server" Visible="False"
                                                        Width="100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="width: 100%">
                                                                    <asp:Label ID="lblTituloBuscaPersona" runat="server" Text="BUSCAR PERSONA" CssClass="TextoNormalNegrita"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" style="width: 100%;" valign="top">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td style="width: 20%" align="right">
                                                                                <asp:Label ID="lblTipoPersona" runat="server" Text="Tipo:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td style="width: 80%">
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
                                                                                <asp:Label ID="lblApellidosNombresEmpleadoGrupoTelefonica" runat="server" Text="Apellidos y Nombres:"
                                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:TextBox ID="txtApellidosNombresEmpleadoGrupoTelefonica" runat="server" MaxLength="200"
                                                                                    Width="80%" CssClass="TextoDetalle"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 20%" align="right">
                                                                                <asp:Label ID="lblCIPEmpleadoGrupoTelefonica" runat="server" Text="C.I.P:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:TextBox ID="txtCIPEmpleadoGrupoTelefonica" runat="server" MaxLength="20" Width="50%"
                                                                                    CssClass="TextoDetalle"></asp:TextBox>
                                                                                <asp:Button ID="btnBuscarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                    Text="Buscar" OnClick="btnBuscarEmpleadoGrupoTelefonica_Click" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="2">
                                                                                <asp:GridView ID="gvEmpleadoGrupoTelefonica" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                                    OnPageIndexChanging="gvEmpleadoGrupoTelefonica_PageIndexChanging" OnRowDataBound="gvEmpleadoGrupoTelefonica_RowDataBound"
                                                                                    PageSize="6" Width="100%">
                                                                                    <Columns>
                                                                                        <asp:BoundField HeaderText="NRO.">
                                                                                            <ItemStyle Width="10%" />
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="peemc_vNombrePersonaEmpresa" HeaderText="PERSONA/EMPRESA">
                                                                                            <ItemStyle Width="90%" HorizontalAlign="Left" />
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
                                                                                            CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" colspan="2">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 50%">
                                                                                    <tr>
                                                                                        <td align="left" colspan="5" style="width: 100%;" valign="top">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 94%" runat="server"
                                                                                                visible="false" id="sss">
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
                                                                                                OnClick="btnGrabarEmpleadoGrupoTelefonica_Click" Text="Agregar" /></td>
                                                                                        <td align="center" style="width: 5%">
                                                                                        </td>
                                                                                        <td align="center" style="width: 30%">
                                                                                            <asp:Button ID="btnCancelarEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                                OnClick="btnCancelarEmpleadoGrupoTelefonica_Click" Text="Cerrar" /></td>
                                                                                        <td align="center" style="width: 5%">
                                                                                        </td>
                                                                                        <td align="center" style="width: 30%">
                                                                                            <asp:Button ID="btnNuevoEmpleadoGrupoTelefonica" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Nuevo" /></td>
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
                        <tr>
                            <td align="center" style="width: 100%;" valign="top" class="Titulo">
                                <asp:Label ID="Label14" runat="server" Text="EXPEDIENTES ADMINISTRATIVOS ASOCIADOS"
                                    CssClass="TextoNormalNegrita"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100%" valign="top">
                                <asp:UpdatePanel ID="UpdatePanelExpedienteAdministrativoAsociado" runat="server">
                                    <ContentTemplate>
                                        <table id="Table2" border="0" width="100%">
                                            <tr>
                                                <td class="TituloEtiqueta" align="right" style="width: 15%;" valign="top">
                                                    <asp:Label ID="lblExpedientes" runat="server" CssClass="TextoEtiqueta" Text="Expedientes:"></asp:Label></td>
                                                <td align="right" style="width: 35%;">
                                                    <asp:Button ID="btnActualizarGrillaExpedientesAsociados" runat="server" CausesValidation="False"
                                                        OnClick="btnActualizarGrillaExpedientesAsociados_Click" Text="G.Asociados" />
                                                    <asp:Button ID="btnNuevoExpedienteRelacionado" runat="server" CssClass="BotonEstandar"
                                                        Text="Nuevo" OnClick="btnNuevoExpedienteRelacionado_Click" />
                                                    <asp:Button ID="btnEliminarExpedienteRelacionado" runat="server" CssClass="BotonEstandar"
                                                        Text="Eliminar" OnClick="btnEliminarExpedienteRelacionado_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="width: 15%;" valign="top">
                                                </td>
                                                <td align="right" style="width: 35%;">
                                                    <asp:GridView ID="gvExpedientesRelacionados" runat="server" AllowPaging="True" AllowSorting="True"
                                                        AutoGenerateColumns="False" PageSize="6" Width="100%" OnPageIndexChanging="gvExpedientesRelacionados_PageIndexChanging"
                                                        OnRowDataBound="gvExpedientesRelacionados_RowDataBound">
                                                        <PagerSettings PageButtonCount="15" />
                                                        <RowStyle CssClass="ItemGrilla" />
                                                        <Columns>
                                                            <asp:BoundField HeaderText="NRO">
                                                                <ItemStyle Width="5%" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="CODIGO SIL" />
                                                            <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="NUM. EXPEDIENTE" />
                                                            <asp:BoundField HeaderText="ASUNTO" DataField="tablc_vDescripcion" />
                                                        </Columns>
                                                        <PagerStyle CssClass="PagerGrilla" />
                                                        <HeaderStyle CssClass="GrillaTituloInterior" Height="20px" />
                                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    </asp:GridView>
                                                    <asp:Label ID="lblResultadoExpedientesRelacionados" runat="server" CssClass="ResultadoBusqueda"
                                                        Visible="False"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="width: 15%;" valign="top">
                                                </td>
                                                <td align="right" style="width: 35%;">
                                                    &nbsp;&nbsp;
                                                    <input id="hCodigoExpedienteRelacionado" runat="server" name="hCodigoExpedienteRelacionado"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                    <input id="hGrillaIndicePaginaExpedienteRelacionado" runat="server" name="hGrillaIndicePaginaExpedienteRelacionado"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                    <asp:Label ID="lblTotalRegistrosExpedientesRelacionados" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" style="width: 15%;" valign="top">
                                                </td>
                                                <td align="left" colspan="1" valign="top" style="width: 85%;">
                                                    <asp:Panel ID="panelMantenimientoExpedientesRelacionados" CssClass="ModalPopup" runat="server"
                                                        Visible="False" Width="100%">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="width: 100%">
                                                                    <asp:Label ID="lblTituloBuscaExpedientes" runat="server" CssClass="TextoNormalNegrita"
                                                                        Text="BUSCAR EXPEDIENTES"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" style="width: 100%;" valign="top">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 20%">
                                                                                <asp:Label ID="lblMateria" runat="server" CssClass="TextoEtiqueta" Text="Materia:"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:Label ID="lblDescripcionMateria" runat="server" CssClass="TextoEtiqueta" Text="Administrativo"></asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 20%" align="right">
                                                                                <asp:Label ID="lblTipo" runat="server" CssClass="TextoEtiqueta" Text="Entidad Administrativa:"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" Width="78%" CssClass="TextoDetalle">
                                                                                </asp:DropDownList>
                                                                                <asp:Button ID="btnBuscarExpedientesRelacionados" runat="server" CssClass="BotonEstandar"
                                                                                    Text="Buscar" OnClick="btnBuscarExpedientesRelacionados_Click" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 20%" align="right">
                                                                                <asp:Label ID="lblNumeroExpediente" runat="server" CssClass="TextoEtiqueta" Text="Nro. Expediente:"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                                                                    Width="78%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 20%" align="right" valign="top">
                                                                                <asp:Label ID="lblPaternoEmpleadoGrupoTelefonica" runat="server" CssClass="TextoEtiqueta"
                                                                                    Text="Involucrado:"></asp:Label></td>
                                                                            <td style="width: 80%">
                                                                                <asp:TextBox ID="txtLitiganteInvolucrado" runat="server" CssClass="TextoDetalle"
                                                                                    MaxLength="100" Width="39%"></asp:TextBox>
                                                                                <asp:DropDownList ID="ddlTipoLitiganteInvolucrado" runat="server" Width="38%" CssClass="TextoDetalle">
                                                                                </asp:DropDownList><br />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" colspan="2">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="2">
                                                                                <asp:GridView ID="gvExpedientesAdministrativosEncontrados" runat="server" AllowPaging="True"
                                                                                    AutoGenerateColumns="False" PageSize="6" Width="100%" OnPageIndexChanging="gvExpedientesAdministrativosEncontrados_PageIndexChanging"
                                                                                    OnRowDataBound="gvExpedientesAdministrativosEncontrados_RowDataBound">
                                                                                    <RowStyle CssClass="ItemGrilla" />
                                                                                    <Columns>
                                                                                        <asp:BoundField HeaderText="NRO.">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <ItemStyle Width="10%" VerticalAlign="Top" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="NUM. EXPEDIENTE">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <ItemStyle Width="5%" VerticalAlign="Top" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField HeaderText="ASUNTO" DataField="tablc_vDescripcion">
                                                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="25%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField HeaderText="DEMANDANTE" DataField="peemc_vNombrePersonaEmpresaE">
                                                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="10%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField HeaderText="JUZGADO" DataField="entic_vNombreEntidadDependencia">
                                                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="20%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField HeaderText="DEMANDADO" DataField="peemc_vNombrePersonaEmpresaO">
                                                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="10%" />
                                                                                        </asp:BoundField>
                                                                                        <asp:BoundField HeaderText="EXP. ADMIN. ASOC." DataField="expec_vNumeroExpedientes">
                                                                                            <ItemStyle VerticalAlign="Top" Width="20%" />
                                                                                        </asp:BoundField>
                                                                                    </Columns>
                                                                                    <PagerStyle CssClass="PagerGrilla" />
                                                                                    <HeaderStyle CssClass="GrillaTituloInterior" />
                                                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                </asp:GridView>
                                                                                <asp:Label ID="lblResultadoExpedientesRelacionadosEncontrados" runat="server" CssClass="ResultadoBusqueda"
                                                                                    Visible="False"></asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="2" style="width: 100%">
                                                                                <input id="hGrillaIndicePaginaExpedienteRelacionadoEncontrado" runat="server" name="hGrillaIndicePaginaExpedienteRelacionadoEncontrado"
                                                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hCodigoExpedienteRelacionadoEncontrado"
                                                                                        runat="server" name="hCodigoExpedienteRelacionadoEncontrado" style="width: 16px;
                                                                                        height: 16px; size: 1" type="hidden" /><asp:Label ID="lblTotalRegistrosExpedientesRelacionadosEncontrados"
                                                                                            runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" colspan="2">
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 40%">
                                                                                    <tr>
                                                                                        <td align="center" style="width: 48%">
                                                                                            <asp:Button ID="btnGrabarExpedienteRelacionado" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Agregar" OnClick="btnGrabarExpedienteRelacionado_Click" /></td>
                                                                                        <td align="center" style="width: 4%">
                                                                                        </td>
                                                                                        <td align="center" style="width: 48%">
                                                                                            <asp:Button ID="btnCancelarExpedienteRelacionado" runat="server" CssClass="BotonEstandar"
                                                                                                Text="Cerrar" OnClick="btnCancelarExpedienteRelacionado_Click" /></td>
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
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
