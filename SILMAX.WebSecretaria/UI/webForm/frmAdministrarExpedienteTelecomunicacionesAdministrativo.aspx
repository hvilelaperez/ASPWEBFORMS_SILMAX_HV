<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarExpedienteTelecomunicacionesAdministrativo.aspx.vb"
    Inherits="UI_webForm_frmAdministrarExpedienteTelecomunicacionesAdministrativo" %>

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
<body class="body"onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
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
                                    <tr style="height: 110px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td id="cCabecera">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 450px">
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
                                                                            <td align="center">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal" Width="404px">AREA TELECOMUNICACIONES  -  EXPEDIENTE ADMINISTRATIVO</asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <!-- Seccion de Filtros -->
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr>
                                                                            <td style="width: 100%">
                                                                                <table class="tablaFiltros" border="0" style="width: 100%">
                                                                                    <tr>
                                                                                        <td class="control" align="right" style="width: 15%">
                                                                                            <asp:Label ID="lblEntidadAdministrativa" runat="server" Text="Entidad Administrativa:"></asp:Label></td>
                                                                                        <td class="input" align="left" style="width: 35%">
                                                                                            <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" CssClass="TextoEstandar"
                                                                                                Width="300px">
                                                                                            </asp:DropDownList></td>
                                                                                        <td class="control" align="right" style="width: 15%">
                                                                                            <asp:Label ID="lblCodigoSIL" runat="server">Codigo SILMAX :</asp:Label></td>
                                                                                        <td class="input" align="left" style="width: 35%">
                                                                                            <asp:TextBox ID="txtCodigoSIL" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                                MaxLength="30"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="control" align="right" style="width: 15%;">
                                                                                            <asp:Label ID="lblNroExpActual" runat="server">Nro. Exp. Actual:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%;">
                                                                                            <asp:TextBox ID="txtNroExpActual" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                                MaxLength="30"></asp:TextBox></td>
                                                                                        <td class="control" align="right" style="width: 15%;">
                                                                                            <asp:Label ID="Label1" runat="server">Fecha Notificaci&oacute;n:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%;">
                                                                                            <asp:Label ID="Label2" runat="server" CssClass="TextoDetalleSinBorde">Inicio:</asp:Label><ew:CalendarPopup
                                                                                                ID="calFechaInicio" runat="server" ButtonStyle-CssClass="BotonCalendario" TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                                Text="..." Width="25%" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True"
                                                                                                NullableLabelText="Seleccione fecha inicio" ShowClearDate="True" ShowGoToToday="True">
                                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                                            </ew:CalendarPopup>
                                                                                            &nbsp;
                                                                                            <asp:Label ID="Label3" runat="server" CssClass="TextoDetalleSinBorde">Fin:</asp:Label><ew:CalendarPopup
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
                                                                                        <td class="control" style="width: 15%;">
                                                                                            <asp:Label ID="lblDemandanteDemandado" runat="server" Text="Nombre"></asp:Label>&nbsp;
                                                                                        </td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:TextBox ID="txtNombre" runat="server" CssClass="TextoEstandar" Width="300px"
                                                                                                MaxLength="30"></asp:TextBox></td>
                                                                                        <td class="control" style="width: 15%">
                                                                                            <asp:Label ID="Label5" runat="server">Estado:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                            </asp:DropDownList></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="control" style="width: 15%">
                                                                                        </td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:RadioButtonList ID="rblTipoCompetencia" runat="server" CssClass="TextoEtiqueta"
                                                                                                RepeatDirection="Horizontal" Font-Size="XX-Small" Width="100px">
                                                                                            </asp:RadioButtonList></td>
                                                                                        <td class="control" style="width: 15%">
                                                                                            <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                            </asp:DropDownList></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="control" style="width: 15%">
                                                                                            <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="300px">
                                                                                            </asp:DropDownList></td>
                                                                                        <td class="control" style="width: 15%">
                                                                                            <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Ver Eliminados:</asp:Label></td>
                                                                                        <td class="input" style="width: 35%">
                                                                                            <asp:CheckBox ID="chkEliminados" Width="15%" Text="Mostrar" runat="server" CssClass="TextoDetalleSinBorde" /></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="right" style="width: 15%">
                                                                                        </td>
                                                                                        <td style="width: 35%">
                                                                                           
                                                                                        </td>
                                                                                        <td align="right" colspan="2" style="width: 15%">
                                                                                            <table style="width: 42%" cellpadding="0" cellspacing="0" border="0">
                                                                                                <tr>
                                                                                                    <td style="width: 50%">
                                                                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                                            Text="Limpiar" />
                                                                                                    </td>
                                                                                                    <td style="width: 50%">
                                                                                                        <asp:Button ID="btnBuscar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                                                            Text="Buscar" /></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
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
                                                                                        <td align="center" style="text-align: right; width: 100%; height: 24px;">
                                                                                            <asp:Button ID="btnPasarCivil" runat="server" CssClass="BotonEstandar" Text="Pasar a Civil" />
                                                                                            <asp:Button ID="btnNuevo" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                Text="Nuevo" />
                                                                                            <asp:Button ID="btnModificar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                Text="Modificar" />
                                                                                            <asp:Button ID="btnEliminar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                Text="Eliminar" />
                                                                                            <asp:Button ID="btnDesarchivar" Visible="false"  runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                                Text="Desarchivar " />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td valign="top" style="width: 100%">
                                                                                            <!-- Grilla -->
                                                                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                                                                <ContentTemplate>
                                                                                                    <table id="Table3" cellspacing="0" cellpadding="0" width="100%" border="0">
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
                                                                                                                        <asp:BoundField HeaderText="DEMANDANTE" DataField="peemc_vNombrePersonaEmpresa" SortExpression="peemc_vNombrePersonaEmpresa">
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
                                                                                                            <td align="center" >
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
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 50px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td id="cPiePagina">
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
