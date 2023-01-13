<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarExpedienteAdministrativo.aspx.vb"
    Inherits="UI_webForm_frmAdministrarExpedienteAdministrativo" %>

<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td style="height: 90px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <!-- Titulo de la tabla -->
                                                            <tr>
                                                                <td>
                                                                    <table class="TablaFilaTitulo" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" style="height: 21px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">EXPEDIENTE ADMINISTRATIVO</asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                    <asp:UpdatePanel ID="UpdatePanelFiltro" runat="server">
                                                                        <ContentTemplate>
                                                                            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblAreaGestion" runat="server" CssClass="TextoEtiqueta">Area de Gestión:</asp:Label></td>
                                                                                    <td align="left" style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:DropDownList ID="ddlAreaGestion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                            Width="300px">
                                                                                        </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server"
                                                                                            ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                    </td>
                                                                                    <td align="left" style="width: 35%" class="TablaColumnaDetalle">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblEntidadAdministrativa" runat="server" CssClass="TextoEtiqueta"
                                                                                            Text="Entidad Administrativa:"></asp:Label></td>
                                                                                    <td align="left" style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" CssClass="TextoEstandar"
                                                                                            Width="300px">
                                                                                        </asp:DropDownList></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblCodigoSIL" runat="server" CssClass="TextoEtiqueta">Codigo SILMAX :</asp:Label></td>
                                                                                    <td align="left" style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:TextBox ID="txtCodigoSIL" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                            MaxLength="30"></asp:TextBox></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblNroExpActual" runat="server" CssClass="TextoEtiqueta">Nro. Exp. Actual:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:TextBox ID="txtNroExpActual" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                            MaxLength="30"></asp:TextBox></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Fecha Notificaciòn:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ew:CalendarPopup
                                                                                            ID="calFechaInicio" runat="server" ButtonStyle-CssClass="BotonCalendario" TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                            Text="..." Width="25%" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True"
                                                                                            NullableLabelText="Seleccione fecha inicio" ShowClearDate="True" ShowGoToToday="True">
                                                                                            <ClearDateStyle CssClass="TextoDetalle" />
                                                                                            <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                                                        </ew:CalendarPopup>
                                                                                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ew:CalendarPopup
                                                                                            ID="calFechaFin" runat="server" ButtonStyle-CssClass="BotonCalendario" TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                            Text="..." Width="25%" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True"
                                                                                            NullableLabelText="Seleccione fecha inicio" ShowClearDate="True" ShowGoToToday="True">
                                                                                            <ClearDateStyle CssClass="TextoDetalle" />
                                                                                            <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                            <ButtonStyle CssClass="BotonCalendario" />
                                                                                        </ew:CalendarPopup>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" rowspan="" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblDemandanteDemandado" runat="server" CssClass="TextoEtiqueta" Text="Nombre"></asp:Label>&nbsp;
                                                                                    </td>
                                                                                    <td style="width: 35%" rowspan="" class="TablaColumnaDetalle">
                                                                                        <asp:TextBox ID="txtNombre" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                            MaxLength="30"></asp:TextBox></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Estado:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                        </asp:DropDownList></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                    </td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:RadioButtonList ID="rblTipoCompetencia" runat="server" CssClass="TextoEtiqueta"
                                                                                            RepeatDirection="Horizontal" Font-Size="XX-Small" Width="100px">
                                                                                        </asp:RadioButtonList></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                        </asp:DropDownList></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                        </asp:DropDownList></td>
                                                                                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                        <asp:Label ID="lblVerExpedienteEliminados" runat="server" CssClass="TextoEtiqueta">Ver Eliminados:</asp:Label></td>
                                                                                    <td style="width: 35%" class="TablaColumnaDetalle">
                                                                                        <asp:CheckBox ID="chkEliminados" Width="15%" Text="Mostrar" runat="server" CssClass="TextoEstandar" /></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 15%">
                                                                                    </td>
                                                                                    <td style="width: 35%">
                                                                                    </td>
                                                                                    <td align="right" colspan="2" style="width: 15%">
                                                                                        <table style="width: 60%" cellpadding="0" cellspacing="0" border="0">
                                                                                            <tr>
                                                                                                <td style="width: 50%; text-align: right">
                                                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                                        Text="Limpiar" />
                                                                                                </td>
                                                                                                <td style="width: 50%; text-align: right">
                                                                                                    <asp:Button ID="btnBuscar" runat="server" CssClass="BotonEstandarPrincipal" Text="Buscar" /></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                            <!-- Seccion de Filtros -->
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td style="width: 100%;">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 100%">
                                                                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td align="center" style="width: 100%; text-align: right">
                                                                                            <uc4:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="center" style="text-align: right; width: 100%; height: 19px;">
                                                                                            <input id="hACPasarCivil" runat="server" name="hACPasarCivil" style="width: 16px;
                                                                                                height: 16px; size: 1" type="hidden" /><input id="hACVerEliminados" runat="server"
                                                                                                    name="hACVerEliminados" style="width: 16px; height: 16px; size: 1" type="hidden" /><input
                                                                                                        id="hACNuevo" runat="server" name="hACNuevo" style="width: 16px; height: 16px;
                                                                                                        size: 1" type="hidden" /><input id="hACEliminar" runat="server" name="hACEliminar"
                                                                                                            style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hACModificar"
                                                                                                                runat="server" name="hACModificar" style="width: 16px; height: 16px; size: 1"
                                                                                                                type="hidden" /><input id="hACDesarchivar" runat="server" name="hACDesarchivar" style="width: 16px;
                                                                                                                    height: 16px; size: 1" type="hidden" /><asp:Button ID="btnPasarCivil" runat="server"
                                                                                                                        CssClass="BotonEstandar" Text="Pasar a Civil" /><asp:Button ID="btnNuevo" runat="server"
                                                                                                                            CssClass="BotonEstandar" Text="Nuevo" /><asp:Button ID="btnModificar" runat="server"
                                                                                                                                CssClass="BotonEstandar" Text="Modificar" /><asp:Button ID="btnEliminar" runat="server"
                                                                                                                                    CssClass="BotonEstandar" Text="Eliminar" /><asp:Button ID="btnDesarchivar" Visible="false"
                                                                                                                                        runat="server" CssClass="BotonEstandar" Text="Desarchivar " />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td valign="top" style="width: 100%">
                                                                                            <!-- Grilla -->
                                                                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                                                                <ContentTemplate>
                                                                                                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                        <tr align="center" valign="top">
                                                                                                            <td style="width: 100%;">
                                                                                                                <asp:GridView ID="gridv" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                                                                                                                    Width="100%">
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
                                                                                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField HeaderText="NRO. EXPEDIENTE" SortExpression="expec_vNumeroExpediente"
                                                                                                                            DataField="expec_vNumeroExpediente">
                                                                                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="entic_vNombreEntidadDependencia" HeaderText="JUZGADO"
                                                                                                                            SortExpression="entic_vNombreEntidadDependecia">
                                                                                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField HeaderText="NOMBRE" DataField="peemc_vNombrePersonaEmpresa" SortExpression="peemc_vNombrePersonaEmpresa">
                                                                                                                            <ItemStyle Width="18%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="ASESOR" SortExpression="asesc_vNombreAsesor">
                                                                                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="tablc_iIdCodigoEstadoExpediente" HeaderText="ESTADO" SortExpression="tablc_iIdCodigoEstadoExpediente">
                                                                                                                            <ItemStyle Width="12%" Height="20px" HorizontalAlign="Left" />
                                                                                                                        </asp:BoundField>
                                                                                                                        <asp:BoundField DataField="VDESCRIPCION" HeaderText="ASUNTO" SortExpression="VDESCRIPCION" />
                                                                                                                        <asp:BoundField DataField="FECHA_NOTIFICACION" HeaderText="FECHA NOTIFICACION" SortExpression="FECHA_NOTIFICACION" />
                                                                                                                    </Columns>
                                                                                                                </asp:GridView>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td style="width: 100%;" align="right">
                                                                                                                <input id="hCodigoExpedienteOrigen" runat="server" name="hCodigoExpedienteOrigen"
                                                                                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                                                                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                                                                                    runat="server" />
                                                                                                                <input id="hCodigoAreaGestionTipoExpediente" style="width: 16px; height: 16px; size: 1"
                                                                                                                    type="hidden" name="hCodigoAreaGestionTipoExpediente" runat="server" />
                                                                                                                <input id="hNumeroExpediente" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                                                                                    name="hNumeroExpediente" runat="server" />
                                                                                                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                                                                                    name="hGrillaIndicePagina" runat="server" />
                                                                                                                <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                                                                                    type="hidden" name="hGrillaIndicePagina" runat="server" />
                                                                                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                                                                                                                <asp:Label ID="lblTotalBdRegistro" runat="server" CssClass="TextoNormal">0.0</asp:Label></td>
                                                                                                        </tr>
                                                                                                        <tr>
                                                                                                            <td align="center">
                                                                                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                                                                                        </tr>
                                                                                                    </table>
                                                                                                </ContentTemplate>
                                                                                                <Triggers>
                                                                                                    <asp:AsyncPostBackTrigger ControlID="btnPasarCivil" />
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
                                                            <tr>
                                                                <td>
                                                                    <!--  Progress -->
                                                                    <asp:UpdateProgress ID="upgProcesando" runat="server">
                                                                        <ProgressTemplate>
                                                                            <uc3:ucProgresoProceso ID="ucProgresoProceso1" runat="server" />
                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                                        ShowSummary="False" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td>
                                            <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
