<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptExpedienteLaboralJudicial.aspx.vb" Inherits="UI_reportes_rptExpedienteLaboralJudicial" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucCalendarioTool.ascx" TagName="ucCalendarioTool" TagPrefix="uc5" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso" TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();" onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
    <!--Region de la Cabecera-->
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <table border="0" cellspacing="0" cellpadding="0">
    <tr>
        <td id="cCabecera">
            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
        </td>
    </tr>
    </table>
    <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
        <!--Region de Trabajo del Desarrollador -->
        <tr style="width: 100%; vertical-align: top">
        <td>
        <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
            text-align: left">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <!-- Titulo de la tabla -->
                        <tr>
                            <td style="height: 44px">
                                <table class="TablaFilaTitulo" style="width: 100%">
                                    <tr>
                                        <td align="center" style="height: 21px">
                                            <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTES DE EXPEDIENTES LABORALES</asp:Label>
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
                                                <tr style="margin-top: inherit">
                                                    <td class="input" style="vertical-align: top; width: 499px;">
                                                        <asp:Panel ID="pnlTipoReporte" runat="server" Width="100%">
                                                            <asp:Label ID="lblTipoReporte" runat="server" Text="Tipo Reporte :" Width="35%" CssClass="TextoEtiqueta"></asp:Label>&nbsp;
                                                            <asp:DropDownList ID="ddlTipoReporte" runat="server" CssClass="TextoEstandar" Width="60%"
                                                                AutoPostBack="True">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlEmpresaTDP" runat="server" Width="100%" Visible="False">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblEmpresaTDP" runat="server" CssClass="TextoEtiqueta" Text="Empresa TDP Demandado :"
                                                                            Width="100%"></asp:Label></td>
                                                                    <td colspan="2">
                                                                        &nbsp;<asp:DropDownList ID="ddlEmpresaTDP" runat="server" CssClass="TextoEstandar"
                                                                            Width="95%">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                    </td>
                                                                    <td style="width: 60%">
                                                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:ListBox ID="lbEmpresaTDP" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:ListBox>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="btAdjuntarEmpresaTDP" />
                                                                                <asp:AsyncPostBackTrigger ControlID="btQuitarEmpresaTDP" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Button ID="btAdjuntarEmpresaTDP" runat="server" Text="  +  " CssClass="BotonEstandar"
                                                                            Width="29px" /><asp:Button ID="btQuitarEmpresaTDP" runat="server" CssClass="BotonEstandar"
                                                                                Text="  -  " Width="29px" /></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlNombre" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblNombre" runat="server" CssClass="TextoEtiqueta" Width="30%">Nombre:</asp:Label>&nbsp;
                                                            <asp:TextBox ID="txtNombre" runat="server" CssClass="TextoEstandar" Width="30%" MaxLength="30"></asp:TextBox>&nbsp;
                                                            <asp:DropDownList ID="ddlDependencia" runat="server" CssClass="TextoEstandar" Width="35%">
                                                            </asp:DropDownList><br />
                                                            <asp:RadioButtonList ID="rblTipoCompetencia" runat="server" CssClass="TextoEtiqueta"
                                                                RepeatDirection="Horizontal" Font-Size="XX-Small">
                                                            </asp:RadioButtonList><br />
                                                            &nbsp;</asp:Panel>
                                                        <asp:Panel ID="pnlEstadoExpediente" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblEstadoExpediente" runat="server" CssClass="TextoEtiqueta" Width="35%">Estado Expediente:</asp:Label>&nbsp;
                                                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlAgrupar" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblAgrupar" runat="server" Text="Agrupar por: " CssClass="TextoEtiqueta"
                                                                Width="35%"></asp:Label>&nbsp;
                                                            <asp:DropDownList ID="ddlAgrupar" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlFormaFinalizacion" runat="server" Width="100%" Visible="False">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 40%">
                                                                        <asp:Label ID="lblFormaFinalizacion" runat="server" CssClass="TextoEtiqueta" Text="Forma Finalizacion:"
                                                                            Width="100%"></asp:Label></td>
                                                                    <td colspan="2">
                                                                        &nbsp;<asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoEstandar"
                                                                            Width="95%">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="height: 108px">
                                                                    </td>
                                                                    <td style="width: 60%; height: 108px;">
                                                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:ListBox ID="lbFormaFinalizacion" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:ListBox>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="BtAdjuntarFormaFinalizacion" />
                                                                                <asp:AsyncPostBackTrigger ControlID="BtQuitarFormaFinalizacion" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td style="height: 108px">
                                                                        <asp:Button ID="BtAdjuntarFormaFinalizacion" runat="server" Text="  +  " CssClass="BotonEstandar"
                                                                            Width="29px" /><asp:Button ID="BtQuitarFormaFinalizacion" runat="server" CssClass="BotonEstandar"
                                                                                Text="  -  " Width="29px" /></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlMontoPretendido" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Width="35%">Monto Pretendido Mayor a:</asp:Label>&nbsp;
                                                            <asp:TextBox ID="txtMontoPretendido" runat="server" CssClass="TextoEstandar" MaxLength="30"
                                                                Width="60%"></asp:TextBox><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlFechaNotificacion" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblFechaNotificacion" runat="server" ToolTip="Fecha de notificación"
                                                                CssClass="TextoEtiqueta" Width="25%">Fecha de Notificaci&oacute;n:
                                                            </asp:Label>&nbsp;
                                                            <asp:Label ID="lblFechaNotificacionInicio" runat="server" CssClass="TextoEtiqueta"
                                                                Width="5%">Inicio:</asp:Label>&nbsp;<ew:CalendarPopup ID="calFechaInicio" runat="server"
                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." Width="25%">
                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                </ew:CalendarPopup>
                                                            <asp:Label ID="lblFechaNotificacionFin" runat="server" CssClass="TextoEtiqueta" Width="5%">Fin:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                            <br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlFechaActo" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblFechaActo" runat="server" CssClass="TextoEtiqueta" Width="25%">FechaActo:</asp:Label>&nbsp;
                                                            <asp:Label ID="lblFechaActoInicio" runat="server" CssClass="TextoEtiqueta" Width="5%">Inicio:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                ID="calFechaActoInicio" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                            <asp:Label ID="lblFechaActoFin" runat="server" CssClass="TextoEtiqueta" Width="5%">Fin:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                ID="calFechaActoFin" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                            <br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlAsunto" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta" Width="35%">Asunto:</asp:Label>
                                                            <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlMes" runat="server" Visible="False" Width="100%">
                                                            <asp:Label ID="lblMes" runat="server" CssClass="TextoEtiqueta" Width="35%">Mes:</asp:Label>&nbsp;
                                                            <asp:DropDownList ID="ddlMes" runat="server" CssClass="TextoEstandar" Width="60%">
                                                                <asp:ListItem Selected="True" Value="0">Todos</asp:ListItem>
                                                                <asp:ListItem Value="1">Enero</asp:ListItem>
                                                                <asp:ListItem Value="2">Febrero</asp:ListItem>
                                                                <asp:ListItem Value="3">Marzo</asp:ListItem>
                                                                <asp:ListItem Value="4">Abril</asp:ListItem>
                                                                <asp:ListItem Value="5">Mayo</asp:ListItem>
                                                                <asp:ListItem Value="6">Junio</asp:ListItem>
                                                                <asp:ListItem Value="7">Julio</asp:ListItem>
                                                                <asp:ListItem Value="8">Agosto</asp:ListItem>
                                                                <asp:ListItem Value="9">Setiembre</asp:ListItem>
                                                                <asp:ListItem Value="10">Octubre</asp:ListItem>
                                                                <asp:ListItem Value="11">Noviembre</asp:ListItem>
                                                                <asp:ListItem Value="12">Diciembre</asp:ListItem>
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlCesados" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblCesados" runat="server" CssClass="TextoEtiqueta" Width="35%">Cesados de Dmdte :</asp:Label>&nbsp;<asp:DropDownList
                                                                ID="ddlCesados" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlAnio" runat="server" Visible="False" Width="100%">
                                                            <asp:Label ID="lblAnio" runat="server" CssClass="TextoEtiqueta" Width="35%">Año:</asp:Label>&nbsp;
                                                            <asp:DropDownList ID="ddlAnio" runat="server" CssClass="TextoEstandar" Width="60%">
                                                                <asp:ListItem Value="1">2006</asp:ListItem>
                                                                <asp:ListItem Value="2">2007</asp:ListItem>
                                                                <asp:ListItem Selected="True" Value="3">2008</asp:ListItem>
                                                                <asp:ListItem Value="4">2009</asp:ListItem>
                                                            </asp:DropDownList></asp:Panel>
                                                        <asp:Panel ID="pnlFechaArchivo" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblFechaArchivo" runat="server" CssClass="TextoEtiqueta" Width="28%">Fecha Archivo:</asp:Label><asp:Label
                                                                ID="lblFechaArchivoInicio" runat="server" CssClass="TextoEtiqueta" Width="5%">Inicio:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                    ID="calFechaArchivoInicio" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                    Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                    ShowGoToToday="True" Text="..." Width="25%">
                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                </ew:CalendarPopup>
                                                            &nbsp;
                                                            <asp:Label ID="lblFechaArchivoFin" runat="server" CssClass="TextoEtiqueta" Width="5%">Fin:</asp:Label><ew:CalendarPopup
                                                                ID="calFechaArchivoFin" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                        </asp:Panel>
                                                    </td>
                                                    <td class="input" xml:lang="width=50%" style="vertical-align: top; width: 50%">
                                                        <asp:Panel ID="pnlRealizada" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblRealizada" runat="server" CssClass="TextoEtiqueta" Text="Realizada :"
                                                                Width="30%"></asp:Label>
                                                            <asp:DropDownList ID="ddlRealizada" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList></asp:Panel>
                                                        <asp:Panel ID="pnlLocalidad" runat="server" Width="100%" Visible="False">
                                                            <table width="100%">
                                                                <tr>
                                                                    <td style="width: 30%">
                                                                        <asp:Label ID="lblRegion" runat="server" Text="Region:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddlRegion" runat="server" CssClass="TextoEstandar" Width="80%"
                                                                            AutoPostBack="True">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 28%">
                                                                        <asp:Label ID="lblDepartamento" runat="server" CssClass="TextoEtiqueta">Departamento:</asp:Label></td>
                                                                    <td>
                                                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="TextoEstandar" AutoPostBack="True"
                                                                                    Width="80%">
                                                                                </asp:DropDownList>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                        &nbsp;
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 28%">
                                                                        <asp:Label ID="lblProvincia" runat="server" CssClass="TextoEtiqueta">Provincia:</asp:Label></td>
                                                                    <td>
                                                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="TextoEstandar" Width="80%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="width: 28%">
                                                                        <asp:Label ID="lblDistrito" runat="server" Text="Distrito:" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                    <td>
                                                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:DropDownList ID="ddlDistrito" runat="server" CssClass="TextoEstandar" Width="80%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <table width="100%">
                                                                <tr>
                                                                    <td style="width: 30%">
                                                                    </td>
                                                                    <td style="width: 285px; height: 20px">
                                                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:ListBox ID="lblocalidad" runat="server" CssClass="TextoEstandar" Width="96%"
                                                                                    OnSelectedIndexChanged="lblocalidad_SelectedIndexChanged"></asp:ListBox>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="BtAndjuntarLocalidad" />
                                                                                <asp:AsyncPostBackTrigger ControlID="btQuitarLocalidad" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td style="height: 20px">
                                                                        <asp:Button ID="BtAndjuntarLocalidad" runat="server" Text="  +  " CssClass="BotonEstandar"
                                                                            Width="29px" /><asp:Button ID="btQuitarLocalidad" runat="server" CssClass="BotonEstandar"
                                                                                Text="  -  " Width="29px" /></td>
                                                                </tr>
                                                            </table>
                                                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                                            &nbsp; &nbsp;
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlAsesor" runat="server" Width="100%" Visible="False">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 30%; height: 22px;">
                                                                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta" Text="Asesor:"
                                                                            Width="100%"></asp:Label></td>
                                                                    <td colspan="2" style="height: 22px">
                                                                        &nbsp;<asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="95%">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="height: 108px">
                                                                    </td>
                                                                    <td style="width: 60%; height: 108px;">
                                                                        <asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:ListBox ID="lbAsesor" runat="server" CssClass="TextoEstandar" Width="100%"></asp:ListBox>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="BtAdjuntarAsesor" />
                                                                                <asp:AsyncPostBackTrigger ControlID="btQuitarAsesor" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td style="height: 108px">
                                                                        <asp:Button ID="BtAdjuntarAsesor" runat="server" Text="  +  " CssClass="BotonEstandar"
                                                                            Width="29px" /><asp:Button ID="btQuitarAsesor" runat="server" CssClass="BotonEstandar"
                                                                                Text="  -  " Width="29px" /></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlMoneda" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblMoneda" runat="server" Text="Moneda: " CssClass="TextoEtiqueta"
                                                                Width="30%"></asp:Label>&nbsp;<asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoEstandar"
                                                                    Width="60%">
                                                                </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlPretencion" runat="server" Width="100%" Visible="False">
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 30%; height: 22px;">
                                                                        <asp:Label ID="lblPretencion" runat="server" CssClass="TextoEtiqueta" Text="Pretension:"
                                                                            Width="100%"></asp:Label></td>
                                                                    <td colspan="2" style="height: 22px">
                                                                        &nbsp;<asp:DropDownList ID="ddlPretencion" runat="server" CssClass="TextoEstandar"
                                                                            Width="95%">
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="height: 108px">
                                                                    </td>
                                                                    <td style="width: 60%; height: 108px;">
                                                                        <asp:UpdatePanel ID="UpdatePanel9" runat="server" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <asp:ListBox ID="lbPretencion" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:ListBox>
                                                                            </ContentTemplate>
                                                                            <Triggers>
                                                                                <asp:AsyncPostBackTrigger ControlID="btAdjuntarPretencion" />
                                                                                <asp:AsyncPostBackTrigger ControlID="btQuitarPretencion" />
                                                                            </Triggers>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td style="height: 108px">
                                                                        <asp:Button ID="btAdjuntarPretencion" runat="server" Text="  +  " CssClass="BotonEstandar"
                                                                            Width="29px" /><asp:Button ID="btQuitarPretencion" runat="server" CssClass="BotonEstandar"
                                                                                Text="  -  " Width="29px" /></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlOrdenadoPor" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblOrdenadoPor" runat="server" CssClass="TextoEtiqueta" Width="30%">Ordenado por:</asp:Label>&nbsp;<asp:DropDownList
                                                                ID="ddlOrdenadoPor" runat="server" CssClass="TextoEstandar" Width="60%">
                                                            </asp:DropDownList><br />
                                                            <br />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlFechaDigitacion" runat="server" Width="100%" Visible="False">
                                                            <asp:Label ID="lblFechaDigitacion" runat="server" CssClass="TextoEtiqueta" Width="27%">Fecha de Digitacion (Ingreso Demanda):</asp:Label>
                                                            <asp:Label ID="lblFechaDigitacionInicio" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                ID="calFechaDigitacionInicio" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                            <asp:Label ID="lblFechaDigitacionFin" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label>&nbsp;<ew:CalendarPopup
                                                                ID="calFechaDigitacionFin" runat="server" ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:"
                                                                Nullable="True" NullableLabelText="Seleccione fecha inicio" ShowClearDate="True"
                                                                ShowGoToToday="True" Text="..." Width="25%">
                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                            </ew:CalendarPopup>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="input" colspan="4" style="vertical-align: top; height: 23px; text-align:center">
                                                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                            Text="Limpiar" Visible="False" />&nbsp;
                                                        <asp:Button ID="btnBuscar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                            Text="Generar Reporte" Visible="False" /></td>
                                                </tr>
                                                <tr>
                                                    <td class="input" colspan="4" style="vertical-align: top;" xml:lang="width=50%">
                                                        <uc4:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                        <asp:Panel ID="pnlReporte" runat="server" Visible="False">
                                                            <rsweb:ReportViewer ID="ReportViewer" runat="server" Width="100%" Height="500px">
                                                            </rsweb:ReportViewer>
                                                        </asp:Panel>
                                                        <br />
                                                        <asp:Panel ID="pnlVacio" runat="server" Visible="False" Width="100%">
                                                            <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Font-Bold="True" Font-Size="Medium"
                                                                Text="NO HAY ELEMENTOS EN EL REPORTE" Width="100%"></asp:Label></asp:Panel>
                                                        <br />
                                                        <asp:UpdateProgress ID="upgProcesando" runat="server">
                                                            <ProgressTemplate>
                                                                <uc3:ucProgresoProceso ID="ucProgresoProceso1" runat="server" />
                                                            </ProgressTemplate>
                                                        </asp:UpdateProgress>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="vertical-align: top; width: 499px;" xml:lang="width=50%">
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
            <tr style="width: 100%; vertical-align: top">
                <!--Region del Pie de Pagina-->
                <td id="cPiePagina">
                    <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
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
