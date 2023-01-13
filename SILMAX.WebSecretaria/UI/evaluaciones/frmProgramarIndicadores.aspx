<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmProgramarIndicadores.aspx.vb" Inherits="UI_evaluaciones_frmProgramarIndicadores" %>

<%@ Register Src="../../UserControls/ucComboListaTablas.ascx" TagName="ucComboListaTablas"
    TagPrefix="uc5" %>

<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>

<%@ Register Src="../../UserControls/ucCalendarioTool.ascx" TagName="ucCalendarioTool"
    TagPrefix="uc3" %>

<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>

<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
    
    <script language="javascript" type="text/javascript">
        function CopiarSeleccionIndicador(combo, texto){
            var txt = document.getElementById(texto);
            var cbo = document.getElementById(combo);
            
            txt.value = cbo.value
        }
    </script>
    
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
                            <asp:UpdatePanel ID="upAjaxContenido" runat="server">
                               <ContentTemplate>

                                <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="text-align: left; width: 100%;" >
                                    <tr>
                                        <td valign="top">
                                            <table style="width: 100%">
                                                <tr>
                                                    <td align="center" class="TablaFilaTitulo">
                                                        &nbsp;<asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal" Text="MODULO DE PROGRAMACION - INDICADORES"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%" class="tablaFiltros">
                                                            <tr>
                                                                <td class="Titulo" colspan="4">
                                                                    PRINCIPAL</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="control" style="width: 15%">
                                                                    Area:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <uc5:ucComboListaTablas ID="ucComboArea" runat="server" Combo_Width="90%" Combo_CssClass="TextoEstandar"  />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCodigoArea"
                                                                        ErrorMessage="Seleccione un Area" Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator>
                                                                    <asp:TextBox ID="txtCodigoArea" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                                <td class="control" style="width: 15%">
                                                                    Tipo de Expediente:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <asp:DropDownList ID="ddlTipoExp" runat="server" CssClass="TextoEstandar" Width="90%">
                                                                    </asp:DropDownList>
                                                                    <asp:TextBox ID="txtTipoExpediente" runat="server" Visible="False" Width="73px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtTipoExpediente"
                                                                        ErrorMessage="Seleccione un tipo de Expediente" Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator></td></tr>
                                                            <tr>
                                                                <td class="control" style="width: 15%">
                                                                    Rango de Evaluación:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <table style="width: 100%">
                                                                        <tr>
                                                                            <td style="width: 46%" class="TextoDetalleSinBorde">
                                                                                F.
                                                                                Inicio:
                                                                                <ew:calendarpopup id="calFechaInicio" runat="server" cleardatetext="Limpiar Fecha"
                                                                                    gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                                                                                    showcleardate="True" showgototoday="True" text="..." width="50%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle"  />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar"  />
                                                                                    <ButtonStyle CssClass="BotonCalendario"  />
                                                                                </ew:calendarpopup>
                                                                            </td>
                                                                            <td style="width: 5%">
                                                                            </td>
                                                                            <td style="width: 46%" class="TextoDetalleSinBorde">
                                                                                F. Fin:
                                                                                <ew:calendarpopup id="calFechaFin" runat="server" cleardatetext="Limpiar Fecha"
                                                                                    gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                                                                                    showcleardate="True" showgototoday="True" text="..." width="50%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle"  />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar"  />
                                                                                    <ButtonStyle CssClass="BotonCalendario"  />
                                                                                </ew:calendarpopup>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="calFechaFin"
                                                                        ErrorMessage="Seleccione una Fecha Final" Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator><br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="calFechaInicio"
                                                                        ErrorMessage="Seleccione una Fecha de Inicio" Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator></td>
                                                                <td class="control" style="width: 15%">
                                                                </td>
                                                                <td class="input" style="width: 35%">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="control" colspan="4">
                                                                    <asp:Button ID="btnProcesar" runat="server" CssClass="BotonEstandarPrincipal" Text="Procesar" OnClick="btnProcesar_Click" /></td>
                                                            </tr>
                                                        </table>
                                                      
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="Titulo">
                                                        INDICADORES</td>
                                                </tr>
                                                <tr>
                                                    <td align="left" style="padding-right: 0px; padding-left: 0px; padding-bottom: 0px; margin: 0px; padding-top: 0px">
                                                        <table style="padding-right: 0px; padding-left: 0px; padding-bottom: 0px; margin: 0px;
                                                            width: 100%; padding-top: 0px">
                                                            <tr>
                                                                <td align="left" style="width: 90%">
                                                        <asp:Button ID="btnIndCualitativo" runat="server" CausesValidation="false" CommandArgument="0"
                                                            CssClass="BotonEstandarTabActivo" Text="Ind. Cualitativos" CommandName="cualitativo" OnClick="BotonesTipo_Click" /><asp:Button ID="btnIndCuantitativo"
                                                                runat="server" CausesValidation="false" CommandArgument="1" CssClass="BotonEstandarTabInactivo"
                                                                Text="Ind. Cuantitativos" CommandName="cuantitativo" OnClick="BotonesTipo_Click" /></td>
                                                                <td align="right" style="width: 10%">
                                                                    <asp:Button ID="btnAgregar" runat="server" CssClass="BotonEstandarPrincipal"
                                                                         Text="Agregar" />&nbsp;<asp:Button ID="btnGuardar"
                                                                            runat="server" CssClass="BotonEstandarPrincipal" OnClick="btnGuardar_Click"
                                                                            Text="Guardar" /></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnlGrilla1" runat="server"  Width="100%">
                                                        <asp:GridView ID="gvRIndCualitativo" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCancelingEdit="gvGrilla_RowCancelingEdit" OnRowEditing="gvGrilla_RowEditing" OnRowUpdating="gvRIndCualitativo_RowUpdating" OnRowDataBound="gvGrilla_RowDataBound" OnRowCreated="gvRIndCualitativo_RowCreated">
                                                            <RowStyle CssClass="ItemGrilla" />
                                                            <PagerStyle CssClass="PagerGrilla" />
                                                            <HeaderStyle CssClass="GrillaTitulo"  HorizontalAlign="Center" />
                                                            <Columns>
                                                                <asp:CommandField ShowEditButton="True" ButtonType="Image" CancelImageUrl="~/Images/imaMant/ic_undo.gif" DeleteImageUrl="~/Images/imaMant/ic_delete.gif" 
                                                                                                DeleteText="" EditImageUrl="~/Images/imaMant/ic_seleccionar.gif" EditText="Modificar" UpdateImageUrl="~/Images/imaMant/ic_save.gif" UpdateText="Guardar" >
                                                                    <ItemStyle HorizontalAlign ="Center" Width = "4%" />
                                                                </asp:CommandField>
                                                                <asp:TemplateField HeaderText="Evaluaci&#243;n Cualitativa">
                                                                    <EditItemTemplate>
                                                                        <asp:DropDownList ID="ddlIndCuali" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                        </asp:DropDownList>&nbsp;
                                                                        <asp:TextBox ID="txthInd1" runat="server" Text='<%# Bind("indic_iIdIndicador") %>' Width="90px"></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIndCuali" runat="server" Text='<%# Bind("indic_vNombreIndicador") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Left"  Width ="30%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Peso">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="txtPesoIndCuali" runat="server" CssClass="TextoEstandar" Width="20%" Text='<%# Bind("atipc_iPesoEvaluacion") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPesoIndCuali" runat="server" Text='<%# Bind("atipc_iPesoEvaluacion") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Center"  Width ="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Descripci&#243;n">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="txtDesIndCuali" runat="server" CssClass="TextoEstandar" Width="100%" Text='<%# Bind("atipc_vDescripcionEvaluacion") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDesIndCuali" runat="server" Text='<%# Bind("atipc_vDescripcionEvaluacion") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Left"  Width ="40%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="atipc_dFechaFinVigencia" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaFinVigencia1" runat="server" Text='<%# Eval("atipc_dFechaFinVigencia") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaFinVigencia2" runat="server" Text='<%# Bind("atipc_dFechaFinVigencia") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="atipc_dFechaInicioVigencia" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaInicioVigencia1" runat="server" Text='<%# Eval("atipc_dFechaInicioVigencia") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaInicioVigencia2" runat="server" Text='<%# Bind("atipc_dFechaInicioVigencia") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="peatc_iIdPeriodo_AreaGestion_TipoExpediente" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="peatc_iIdPeriodo_AreaGestion_TipoExpediente1" runat="server" Text='<%# Eval("peatc_iIdPeriodo_AreaGestion_TipoExpediente") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="peatc_iIdPeriodo_AreaGestion_TipoExpediente2" runat="server" Text='<%# Bind("peatc_iIdPeriodo_AreaGestion_TipoExpediente") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="aatic_iIdAreaGestion_TipoExpediente_Indicador" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="aatic_iIdAreaGestion_TipoExpediente_Indicador1" runat="server" Text='<%# Eval("aatic_iIdAreaGestion_TipoExpediente_Indicador") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="aatic_iIdAreaGestion_TipoExpediente_Indicador2" runat="server" Text='<%# Bind("aatic_iIdAreaGestion_TipoExpediente_Indicador") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo"
                                                                    Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo1" runat="server" Text='<%# Eval("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo2" runat="server" Text='<%# Bind("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlGrilla2" runat="server" Width="100%" Visible="False">
                                                        <asp:GridView ID="gvRIndCuantitativo" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCancelingEdit="gvGrilla_RowCancelingEdit" OnRowEditing="gvGrilla_RowEditing" OnRowUpdating="gvRIndCuantitativo_RowUpdating" OnRowDataBound="gvGrilla_RowDataBound">
                                                            <RowStyle CssClass="ItemGrilla" />
                                                            <Columns>
                                                                <asp:CommandField ShowEditButton="True" ButtonType="Image" CancelImageUrl="~/Images/imaMant/ic_undo.gif" DeleteImageUrl="~/Images/imaMant/ic_delete.gif" 
                                                                                                DeleteText="" EditImageUrl="~/Images/imaMant/ic_seleccionar.gif" EditText="Modificar" UpdateImageUrl="~/Images/imaMant/ic_save.gif" UpdateText="Guardar" >
                                                                    <ItemStyle HorizontalAlign ="Center" Width = "4%" />
                                                                </asp:CommandField>
                                                                <asp:TemplateField HeaderText="Evaluaci&#243;n Cualitativa">
                                                                    <EditItemTemplate>
                                                                        <asp:DropDownList ID="ddlIndCuant" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                        </asp:DropDownList>&nbsp;
                                                                        <asp:TextBox ID="txthInd2" runat="server"></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblIndCuant" runat="server" Text='<%# Bind("indic_vNombreIndicador") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Left"  Width ="20%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Peso">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="txtPesoIndCuant" runat="server" CssClass="TextoEstandar" Width="20%" Text='<%# Bind("atipc_iPesoEvaluacion") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPesoIndCuant" runat="server" Text='<%# Bind("atipc_iPesoEvaluacion") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Center"  Width ="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Descripci&#243;n">
                                                                    <EditItemTemplate>
                                                                        <asp:TextBox ID="txtDesIndCuant" runat="server" CssClass="TextoEstandar" Width="100%" Text='<%# Bind("atipc_vDescripcionEvaluacion") %>'></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDesIndCuant" runat="server" Text='<%# Bind("atipc_vDescripcionEvaluacion") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign ="Left"  Width ="30%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Unidad de Medida">
                                                                    <EditItemTemplate>
                                                                        <asp:DropDownList ID="ddlUMIndCuant" runat="server" Width="90%">
                                                                        </asp:DropDownList>
                                                                        <asp:TextBox ID="objTxth2" runat="server"></asp:TextBox>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUMIndCuant" runat="server" Text='<%# Bind("tablc_vDescripcionUnidadMedida") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Parametros">
                                                                    <EditItemTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td style="width: 49%">
                                                                                    <asp:TextBox ID="txtParmIndCuant1" runat="server" CssClass="TextoEstandar" Width="50%" Text='<%# Bind("atipc_iParametroInicial") %>'></asp:TextBox></td>
                                                                                <td style="width: 2%">
                                                                                    -</td>
                                                                                <td style="width: 49%">
                                                                                    <asp:TextBox ID="txtParmIndCuant2" runat="server" CssClass="TextoEstandar" Width="50%" Text='<%# Bind("atipc_iParametroFinal") %>'></asp:TextBox></td>
                                                                            </tr>
                                                                        </table>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td style="width: 49%">
                                                                                    <asp:Label ID="lblParIndCuant1" runat="server" Text='<%# Bind("atipc_iParametroInicial") %>'></asp:Label></td>
                                                                                <td style="width: 2%">
                                                                                    -</td>
                                                                                <td style="width: 49%">
                                                                                    <asp:Label ID="lblParIndCuant2" runat="server" Text='<%# Bind("atipc_iParametroFinal") %>'></asp:Label></td>
                                                                            </tr>
                                                                        </table>
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10%" />
                                                                </asp:TemplateField>
                                                              <asp:TemplateField HeaderText="atipc_dFechaFinVigencia" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaFinVigencia3" runat="server" Text='<%# Eval("atipc_dFechaFinVigencia") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaFinVigencia2" runat="server" Text='<%# Bind("atipc_dFechaFinVigencia") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="atipc_dFechaInicioVigencia" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaInicioVigencia3" runat="server" Text='<%# Eval("atipc_dFechaInicioVigencia") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_dFechaInicioVigencia4" runat="server" Text='<%# Bind("atipc_dFechaInicioVigencia") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="peatc_iIdPeriodo_AreaGestion_TipoExpediente" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="peatc_iIdPeriodo_AreaGestion_TipoExpediente3" runat="server" Text='<%# Eval("peatc_iIdPeriodo_AreaGestion_TipoExpediente") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="peatc_iIdPeriodo_AreaGestion_TipoExpediente4" runat="server" Text='<%# Bind("peatc_iIdPeriodo_AreaGestion_TipoExpediente") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="aatic_iIdAreaGestion_TipoExpediente_Indicador" Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="aatic_iIdAreaGestion_TipoExpediente_Indicador3" runat="server" Text='<%# Eval("aatic_iIdAreaGestion_TipoExpediente_Indicador") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="aatic_iIdAreaGestion_TipoExpediente_Indicador4" runat="server" Text='<%# Bind("aatic_iIdAreaGestion_TipoExpediente_Indicador") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo"
                                                                    Visible="False">
                                                                    <EditItemTemplate>
                                                                        <asp:Label ID="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo3" runat="server" Text='<%# Eval("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") %>'></asp:Label>
                                                                    </EditItemTemplate>
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo4" runat="server" Text='<%# Bind("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <PagerStyle CssClass="PagerGrilla" />
                                                            <HeaderStyle CssClass="GrillaTitulo"  HorizontalAlign="Center" />
                                                        </asp:GridView>
                                                            &nbsp;
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                    </td>
                                                </tr>
                                            </table>
                                        
                                        </td>
                                    </tr>
                                </table>
                              </ContentTemplate>
                             </asp:UpdatePanel>
                                &nbsp;
                             <input id="txthPeriodoAreaGestionTipoExpediente" runat="server" type="hidden" /></td>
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
