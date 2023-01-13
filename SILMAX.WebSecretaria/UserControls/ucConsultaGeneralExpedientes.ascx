<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucConsultaGeneralExpedientes.ascx.vb"
    Inherits="UserControls_ucConsultaGeneralExpedientes" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="cc1" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>    
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
    <tr valign="top" style="height: 5px">
        <td>
        </td>
    </tr>
    <tr valign="top">
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td align="left" style="width: 100%" valign="top">
                        <table border="0" cellpadding="1" cellspacing="2" style="width: 100%">
                            <tr>
                                <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                    <asp:Label ID="lblMateria" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                <td style="width: 85%" class="TablaColumnaDetalle">
                                    <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                        OnSelectedIndexChanged="ddlArea_SelectedIndexChanged" Width="40%">
                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvArea" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                    <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                <td style="width: 85%" class="TablaColumnaDetalle">
                                    <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                        OnSelectedIndexChanged="ddlTipoExpediente_SelectedIndexChanged" Width="40%">
                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server"
                                        ControlToValidate="ddlTipoExpediente">*</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="width: 100%;">
                                    <table border="0" cellpadding="1" cellspacing="2" style="width: 100%">
                                        <tr runat="server" id="trEntidadAdministrativa">
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Juzgado / Dependencia / Entidad Administrativa:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" CssClass="TextoEstandar"
                                                    Width="40%">
                                                </asp:DropDownList>
                                                            <asp:Label ID="lblNumJuzgado" runat="server" CssClass="TextoEtiqueta">Num. Juzgado:</asp:Label>
                                                            <asp:TextBox ID="txtNumeroJuzgado" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="39%"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Num. Expediente:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                    Width="40%"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Num. Resolucion:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtNumeroResolucion" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                    Width="40%"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 22px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                            <td style="width: 85%; height: 22px;" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="80%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Nombre:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                            <asp:TextBox ID="txtNombre" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="40%"></asp:TextBox>
                                                            <asp:DropDownList ID="ddlTipoPersonaEmpresa" runat="server" CssClass="TextoEstandar"
                                                                Width="19%">
                                                            </asp:DropDownList>
                                                            <asp:DropDownList ID="ddlTipoLitigante" runat="server" CssClass="TextoEstandar" Width="19%">
                                                            </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 10px" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                            <td style="width: 85%; height: 10px" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trFechaEncargo">
                                            <td align="right" style="width: 15%; height: 19px" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label26" runat="server" CssClass="TextoEtiqueta">Fecha Encargo:</asp:Label></td>
                                            <td style="width: 85%; height: 19px" align="left" valign="top" class="TablaColumnaDetalle">
                                                <table border="0" cellspacing="0" style="width: 40%">
                                                    <tr>
                                                        <td style="width: 25%" align="right">
                                                            <asp:Label ID="Label32" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="calFechaInicioEncargo" runat="server" Width="63%" ClearDateText="Limpiar Fecha" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                        <td style="width: 25%" align="right">
                                                            <asp:Label ID="Label33" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="calFechaFinEncargo" runat="server" Width="63%" ClearDateText="Limpiar Fecha" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 19px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblFechaNotificacionDenuncia" runat="server" CssClass="TextoEtiqueta">Fecha Notificacion:</asp:Label></td>
                                            <td style="width: 85%; height: 19px;" align="left" valign="top" class="TablaColumnaDetalle">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 40%">
                                                    <tr>
                                                        <td align="right" style="width: 25%">
                                                            <asp:Label ID="Label34" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="CalFechaInicioNotificacion" runat="server" Width="63%" ClearDateText="Limpiar Fecha" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                        <td align="right" style="width: 25%">
                                                            <asp:Label ID="Label35" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="CalFechaFinNotificacion" runat="server" Width="63%" ClearDateText="Limpiar Fecha" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                &nbsp;<asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">Localidad:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 100%; height: 19px" align="right" class="TablaColumnaDetalle">
                                                            <asp:Button ID="btnActualizarLista" runat="server" Text="List" />
                                                            <asp:Button ID="btnAgregarLocalidad" runat="server" CssClass="BotonEstandar" Text="Agregar"
                                                                CausesValidation="False"  />
                                                            <asp:Button ID="btnEliminarLocalidad" runat="server"
                                                                    CssClass="BotonEstandar" Text="Eliminar" CausesValidation="False"  />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100%">
                                                            <asp:ListBox ID="listLocalidad" runat="server" CssClass="TextoEstandar" Width="100%">
                                                            </asp:ListBox></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="trFormaFinalizacion">
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">Forma Finalizacion:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 100%; height: 19px" class="TablaColumnaDetalle">
                                                            <asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoEstandar"
                                                                Width="100%">
                                                            </asp:DropDownList></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" style="width: 100%; height: 24px" class="TablaColumnaDetalle">
                                                            <asp:Button ID="btnAgregarFormaFinalizacion" runat="server" CssClass="BotonEstandar"
                                                                Text="Agregar" CausesValidation="False"  />
                                                            <asp:Button ID="btnEliminarFomaFinalizacion"
                                                                    runat="server" CssClass="BotonEstandar" Text="Eliminar" CausesValidation="False"
                                                                     /></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100%" class="TablaColumnaDetalle">
                                                            <asp:GridView ID="gvFormaFinalizacion" runat="server" Width="100%" AutoGenerateColumns="False" PageSize="20">
                                                                <RowStyle CssClass="ItemGrilla" />
                                                                <PagerStyle CssClass="PagerGrilla" />
                                                                <HeaderStyle CssClass="GrillaTituloInterior" Height="20px" />
                                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="NRO." >
                                                                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion"
                                                                        HeaderText="ID" Visible="False"  />
                                                                    <asp:BoundField DataField="tablc_vDescripcion" HeaderText="FORMA FINALIZACION" >
                                                                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" />
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                    </asp:BoundField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 100%">
                                                            <input id="hCodigoAreaGestion_TipoExpediente_FormaFinalizacion" runat="server" name="hCodigoAreaGestion_TipoExpediente_FormaFinalizacion"
                                                                style="width: 16px; size: 1" type="hidden" /></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 22px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Relevancia:</asp:Label></td>
                                            <td style="width: 85%; height: 22px;" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlRelevancia" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trViaProcedimental">
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label20" runat="server" CssClass="TextoEtiqueta">Via Procedimental:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlViaProcedimental" runat="server" CssClass="TextoEstandar"
                                                    Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Estado:</asp:Label></td>
                                            <td style="width: 85%;" class="TablaColumnaDetalle">
                                                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="TextoEstandar" Width="40%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">A Fecha:</asp:Label>
                                                            <cc1:CalendarPopup ID="CalEstadoAFecha" runat="server" Width="20%" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="trCambioDeEstado" visible="false" >
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">Cambio de Estado:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                            <asp:DropDownList ID="ddlCambioEstado" runat="server" CssClass="TextoEstandar" Width="40%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="Label36" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label>
                                                            <asp:DropDownList ID="ddlMes" runat="server" CssClass="TextoEstandar" Width="20%">
                                                            </asp:DropDownList>
                                                            <asp:Label ID="Label37" runat="server" CssClass="TextoEtiqueta">Año:</asp:Label>
                                                            <asp:DropDownList ID="ddlanio" runat="server" CssClass="TextoEstandar" Width="20%">
                                                            </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trPretension">
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="lblPretension" runat="server" CssClass="TextoEtiqueta">Pretension:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlPretension" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trEstadoAcum" visible="false" >
                                            <td align="right" style="width: 15%; height: 19px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta">Estado Acum.:</asp:Label></td>
                                            <td style="width: 85%; height: 19px;" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlEstadoAcumulado" runat="server" CssClass="TextoEstandar"
                                                    Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trInstancia">
                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label25" runat="server" CssClass="TextoEtiqueta">Instancia:</asp:Label></td>
                                            <td style="width: 85%" class="TablaColumnaDetalle">
                                                <asp:DropDownList ID="ddlInstancia" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>                                        
                                        <tr runat="server" id="trUltActoProcesal">
                                            <td align="right" style="width: 15%; height: 19px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label22" runat="server" CssClass="TextoEtiqueta">Ult. Acto Procesal:</asp:Label></td>
                                            <td style="width: 85%; height: 19px;" class="TablaColumnaDetalle">
                                                            <asp:TextBox ID="txtUltimoActoProcesal" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="40%"></asp:TextBox>
                                                            <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">A Fecha:</asp:Label>
                                                            <cc1:CalendarPopup ID="CalFechaActo" runat="server" Width="20%" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="trNroSiniestro">
                                            <td align="right" style="width: 15%; height: 19px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Nro. Siniestro:</asp:Label></td>
                                            <td style="width: 85%; height: 19px;" class="TablaColumnaDetalle">
                                                <asp:TextBox ID="txtNumeroSiniestro" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                    Width="40%"></asp:TextBox></td>
                                        </tr>
                                        <tr runat="server" id="trFechaSiniestro">
                                            <td align="right" style="width: 15%; height: 19px;" valign="top" class="TablaColumnaEtiqueta">
                                                <asp:Label ID="Label28" runat="server" CssClass="TextoEtiqueta">Fecha Siniestro:</asp:Label></td>
                                            <td style="width: 85%; height: 19px;" class="TablaColumnaDetalle">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 40%">
                                                    <tr>
                                                        <td align="right" style="width: 25%">
                                                            <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="CalFechaInicioSiniestro" runat="server" Width="63%" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                        <td align="right" style="width: 25%">
                                                            <asp:Label ID="Label17" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label></td>
                                                        <td style="width: 25%">
                                                            <cc1:CalendarPopup ID="CalFechaFinSiniestro" runat="server" Width="63%" Nullable="True">
                                                                <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </cc1:CalendarPopup>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2" style="width: 100%">
                                    <asp:Button ID="btnConsultar" runat="server" CssClass="BotonEstandarPrincipal" OnClick="btnConsultar_Click"
                                                    Text="Consultar" Width="80px" />
                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                    Text="Limpiar" Width="80px" /></td>
                            </tr>
                            <tr>
                                <td colspan="2" style="width: 100%">
                                    <table id="Table3" border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr align="center" valign="top">
                                            <td style="width: 100%">
                                                <asp:GridView ID="gvConsultaExpedientes" runat="server" AllowPaging="True"
                                                    AutoGenerateColumns="False" Width="100%">
                                                    <PagerSettings PageButtonCount="15" />
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="2%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="COD. SILMAX" SortExpression="expec_vIdCodigoSilmax">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="NRO. EXPEDIENTE" SortExpression="expec_vNumeroExpediente">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                            <ItemTemplate>
                                                                <asp:HyperLink ID="LinkVerExpediente" runat="server" Target="_blank"></asp:HyperLink>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="entic_vNombreEntidadDependencia" HeaderText="ENTIDAD" SortExpression="entic_vNombreEntidadDependencia">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="20%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="tablc_vDescripcion_Asunto" HeaderText="ASUNTO"
                                                            SortExpression="tablc_vDescripcion_Asunto">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="18%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="asesc_vNombreAsesor"
                                                            HeaderText="ASESOR" SortExpression="asesc_vNombreAsesor">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="expec_dFechaNotificacion" HeaderText="FEC. NOTIF." SortExpression="expec_dFechaNotificacion" ApplyFormatInEditMode="True" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="12%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="tablc_vDemandante" HeaderText="DENUNCIANTE" SortExpression="tablc_vDemandante" />
                                                        <asp:BoundField DataField="tablc_vDemandado" HeaderText="DENUNCIADO"
                                                            SortExpression="tablc_vDemandado" />
                                                        <asp:BoundField DataField="tablc_vLocalidad" HeaderText="LOCALIDAD" SortExpression="tablc_vLocalidad" />
                                                        <asp:BoundField DataField="tablc_vDescripcion_EstadoExpediente" HeaderText="EST. ACTIVO"
                                                            SortExpression="tablc_vDescripcion_EstadoExpediente" />
                                                        <asp:BoundField DataField="tablc_vActoProcesal" HeaderText="ULT. ACTO PROCESAL" SortExpression="tablc_vActoProcesal" />
                                                        <asp:BoundField DataField="tablc_vInstancia" HeaderText="INSTANCIA" SortExpression="tablc_vInstancia" />
                                                        <asp:BoundField ApplyFormatInEditMode="True" DataField="eatac_dFechaActoProcesal"
                                                            DataFormatString="{0:dd/MM/yyyy}" HeaderText="FECHA ACTO" HtmlEncode="False"
                                                            SortExpression="eatac_dFechaActoProcesal" />
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 100%">
                                                <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                <input id="hCodigoAreaGestionTipoExpediente" runat="server" name="hCodigoAreaGestionTipoExpediente"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <input id="hNumeroExpediente" runat="server" name="hNumeroExpediente" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaIndicePagina"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" style="height: 26px">
                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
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