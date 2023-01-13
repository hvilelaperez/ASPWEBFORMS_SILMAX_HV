<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmListarEvaluacionProgramada.aspx.vb" Inherits="UI_evaluaciones_frmListarEvaluacionProgramada" %>

<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc6" %>
<%@ Register Src="../../UserControls/ucComboListaTablas.ascx" TagName="ucComboListaTablas"
    TagPrefix="uc5" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>

<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
            text-align: center">
            <tr valign="top">
                <td style="width: 5px">
                </td>
                <td>
                    <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                        text-align: center">
                        <tr style="vertical-align: top">
                            <!--Region de la Cabecera-->
                            <td id="cCabecera">
                                <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                            </td>
                        </tr>
                        <tr style="width: 100%; vertical-align: top">
                            <!--Region de Trabajo del Desarrollador -->
                            <td align="left">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                               <ContentTemplate>
                                <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                    height: 400px; text-align: left">
                                    <tr>
                                        <td valign="top">
                                            <table style="width: 100%">
                                                <tr>
                                                    <td align="center" class="TablaFilaTitulo">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal" Text="MODULO DE PROGRAMACION - EVALUACIÓN GENERAL"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%" class="tablaFiltros">
                                                            <tr>
                                                                <td class="control" style="width: 15%">
                                                                    Area:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <uc5:ucComboListaTablas ID="ucComboArea" runat="server" Combo_CssClass="TextoEstandar"
                                                                        Combo_Width="270px"></uc5:ucComboListaTablas>
                                                                </td>
                                                                <td class="control" style="width: 15%">
                                                                    Periodo:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <table style="width: 100%">
                                                                        <tr>
                                                                            <td colspan="1">
                                                                                <asp:Label ID="lblPeriodoDes" runat="server" CssClass="TextoNegro"></asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Label ID="lblFIniPeriodo" runat="server" CssClass="TextoNegro"></asp:Label>&nbsp;
                                                                                <asp:Label ID="lblFFinPeriodo" runat="server" CssClass="TextoNegro"></asp:Label></td>
                                                                        </tr>
                                                                    </table>
                                                                </td></tr>
                                                            <tr>
                                                                <td align="right" colspan="4">
                                                                    
                                                                    <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                                        Text="Limpiar" />
                                                                     
                                                                    &nbsp;&nbsp;
                                                                    <asp:Button ID="btnBuscar" runat="server" CausesValidation="False"
                                                                            CssClass="BotonEstandarPrincipal" Text="Buscar" /></td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 21px" align="right">
                                                        <asp:Button ID="btnNuevo" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                            Text="Nuevo" />&nbsp;<asp:Button ID="Button1" runat="server" CausesValidation="False"
                                                                CssClass="BotonEstandar" Text="Eliminar" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 21px">
                                                        <asp:GridView ID="gvResultado" runat="server" AutoGenerateColumns="False" Width="100%">
                                                            <RowStyle CssClass="ItemGrilla" />
                                                            <PagerStyle CssClass="PagerGrilla" />
                                                            <HeaderStyle CssClass="GrillaTitulo" />
                                                            <Columns>
                                                                <asp:TemplateField ShowHeader="False">
                                                                    <ItemTemplate>
                                                                        <asp:ImageButton ID="ibtnEditar" runat="server" CausesValidation="false" CommandName="iBtnEditarEvaluador" 
                                                                            CommandArgument = '<%# Bind("atevc_iIdAreaGestion_TipoExpediente_Evaluador") %>' ImageUrl="~/Images/imaMant/ic_editar.gif" />
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle Width="25px" />
                                                                </asp:TemplateField>
                                                                <asp:ButtonField ButtonType="Image" ImageUrl="~/Images/imaMant/ic_delete.gif" Text="Bot&#243;n">
                                                                    <ItemStyle Width="25px" />
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:ButtonField>
                                                                <asp:TemplateField HeaderText="Codigo" Visible="False">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodigo" runat="server" Text='<%# Bind("atevc_iIdAreaGestion_TipoExpediente_Evaluador") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="Area" DataField="tablc_vDescripcionAreaGestion">
                                                                    <ItemStyle Width="250px" HorizontalAlign = "Left" />
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Distribuci&#243;n x Perfil">
                                                                    <ItemTemplate>
                                                                        <asp:DataList ID="dtDistribucionRol" runat="server" HorizontalAlign="Left">
                                                                            <ItemTemplate>
                                                                                <table style="width: 100%; border-top-style: none; border-right-style: none; border-left-style: none;border-bottom-style: none">
                                                                                    <tr>
                                                                                        <td style="width: 30%; text-align: left" align="left">
                                                                                            &nbsp;<asp:Label ID="lblPorcentaje" runat="server" Text='<%# Bind("tablc_nPorcentajeValoracion") %>'></asp:Label>%</td>
                                                                                        <td align="center">
                                                                                            -</td>
                                                                                        <td style="width: 70%; text-align: left" align="left">
                                                                                            <asp:Label ID="lblRol" runat="server" Text='<%# Bind("tablc_vDescripcionRol") %>'></asp:Label></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </ItemTemplate>
                                                                        </asp:DataList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Rango de F. Evaluaci&#243;n">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFIni" runat="server" Text='<%# Bind("peric_dFechaInicioPeriodo") %>'></asp:Label> - 
                                                                        <asp:Label ID="lblFFin" runat="server" Text='<%# Bind("peric_dFechaFinPeriodo") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemStyle Width="200px" />
                                                                </asp:TemplateField>
                                                                <asp:BoundField HeaderText="% Cuanti." DataField="atevc_nPorcentajeValoracionIndicadorCauntitativo" >
                                                                   <ItemStyle Width="50px" />
                                                                   <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:BoundField>
                                                                <asp:BoundField HeaderText="% Cualit." DataField="atevc_nPorcentajeValoracionIndicadorCaulitativo" >
                                                                   <ItemStyle Width="50px" />
                                                                   <HeaderStyle HorizontalAlign="Center" />
                                                                </asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                            </table>
                                        
                                        </td>
                                    </tr>
                                </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdateProgress ID="upgProcesando" runat="server">
                                <ProgressTemplate>
                                    <uc6:ucProgresoProceso ID="ucProgresoProceso1" runat="server">
                                    </uc6:ucProgresoProceso>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                                <input id="txthIdPeriodo" runat="server" type="hidden" />
                                    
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
</body>
</html>
