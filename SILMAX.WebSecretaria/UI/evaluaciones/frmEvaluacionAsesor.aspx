<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmEvaluacionAsesor.aspx.vb" Inherits="UI_evaluaciones_frmEvaluacionAsesor" %>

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
                        text-align: center" class="tablaFiltros">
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
                                
                                    <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="text-align: left; width: 100%;" >
                                        <tr>
                                            <td>
                                                <table style="width: 100%">
                                                    <tr>
                                                        <td align="center" class="TablaFilaTitulo" colspan="4">
                                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal" Text="MODULO DE EVALUACIÓN - ASESORES"></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="Titulo" colspan="4">
                                                            PRINCIPAL</td>
                                                    </tr>
                                                    <tr>
                                                        <td class="control" style="width: 15%">
                                                            Area:</td>
                                                        <td class="input" style="width: 35%">
                                                            <uc5:ucComboListaTablas ID="ucComboArea" runat="server" Combo_CssClass="TextoEstandar"
                                                                Combo_Width="90%"></uc5:ucComboListaTablas>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCodigoArea"
                                                                ErrorMessage="Seleccione un Area" Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator><asp:TextBox
                                                                    ID="txtCodigoArea" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                        <td class="control" style="width: 15%">
                                                            Tipo de Expediente:</td>
                                                        <td class="input" style="width: 35%">
                                                            <asp:DropDownList ID="ddlTipoExp" runat="server" CssClass="TextoEstandar" Width="90%">
                                                            </asp:DropDownList><asp:TextBox ID="txtTipoExpediente" runat="server" Visible="False"
                                                                Width="73px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2"
                                                                    runat="server" ControlToValidate="txtTipoExpediente" ErrorMessage="Seleccione un tipo de Expediente"
                                                                    Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="control">
                                                            Evaluador:</td>
                                                        <td class="input">
                                                            <asp:DropDownList ID="ddlEvaluador" runat="server" CssClass="TextoEstandar" Width="90%" OnSelectedIndexChanged="ddlEvaluador_SelectedIndexChanged">
                                                            </asp:DropDownList><asp:TextBox ID="txtCodigoEvaluador" runat="server" Visible="False"
                                                                Width="73px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator3"
                                                                    runat="server" ControlToValidate="txtCodigoEvaluador" ErrorMessage="Seleccione un tipo de Expediente"
                                                                    Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator></td>
                                                        <td class="control">
                                                            Asesor:</td>
                                                        <td class="input">
                                                            <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="90%" OnSelectedIndexChanged="ddlAsesor_SelectedIndexChanged">
                                                            </asp:DropDownList><asp:TextBox ID="txtCodigoAsesor" runat="server" Visible="False"
                                                                Width="73px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator4"
                                                                    runat="server" ControlToValidate="txtCodigoAsesor" ErrorMessage="Seleccione un tipo de Expediente"
                                                                    Font-Names="Arial" Font-Size="X-Small"></asp:RequiredFieldValidator></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right" colspan="4">
                                                            <asp:Button ID="btnProcesar" runat="server" CssClass="BotonEstandarPrincipal" 
                                                                Text="Buscar " OnClick="btnProcesar_Click" /></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="Titulo">
                                                EVALUACIÓN</td>
                                        </tr>
                                        <tr>
                                            <td align="right"><asp:Button ID="btnVaciarEvaluacion" runat="server" CssClass="BotonEstandarPrincipal" 
                                                                Text="Vaciar " OnClick="btnVaciarEvaluacion_Click" />
                                                <asp:Button ID="btnGuardarEvaluacion" runat="server" CssClass="BotonEstandarPrincipal" 
                                                                Text="Guardar" OnClick="btnGuardarEvaluacion_Click" /></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:GridView ID="gvResultado" runat="server" AutoGenerateColumns="False" Width="100%" OnRowCancelingEdit="gvResultado_RowCancelingEdit" OnRowDataBound="gvResultado_RowDataBound" OnRowEditing="gvResultado_RowEditing" OnRowUpdating="gvResultado_RowUpdating">
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo"  HorizontalAlign="Center" />
                                                    <Columns>
                                                        <asp:CommandField ShowEditButton="True" ButtonType="Image" CancelImageUrl="~/Images/imaMant/ic_undo.gif" DeleteImageUrl="~/Images/imaMant/ic_delete.gif" 
                                                                          DeleteText="" EditImageUrl="~/Images/imaMant/ic_seleccionar.gif" EditText="Modificar" UpdateImageUrl="~/Images/imaMant/ic_save.gif" UpdateText="Guardar" >
                                                            <ItemStyle HorizontalAlign ="Center" Width = "4%" />
                                                        </asp:CommandField>
                                                        <asp:TemplateField HeaderText="ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion"
                                                            Visible="False">
                                                            <EditItemTemplate>
                                                                <asp:Label ID="lblCodigo2" runat="server" Text='<%# Bind("ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion") %>'></asp:Label>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCodigo1" runat="server" Text='<%# Bind("ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Indicador" DataField="indic_vNombreIndicador" ReadOnly="True" >
                                                            <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="Descripci&#243;n">
                                                            <EditItemTemplate>
                                                                <asp:TextBox ID="txtDescripcion" runat="server" Text='<%# Bind("ataec_vDescripcion") %>' CssClass="TextoEstandar" Width="90%"></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescripcion" runat="server" Text='<%# Bind("ataec_vDescripcion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left" Width="45%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Puntaje ">
                                                            <ItemTemplate>
                                                                &nbsp;<asp:Label ID="lblPuntaje" runat="server" Text='<%# Bind("tablc_vDescripcionValorEvaluacion") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:DropDownList ID="ddlPuntaje" runat="server" Width="80%" CssClass="TextoEstandar">
                                                                </asp:DropDownList>
                                                                <asp:TextBox ID="txtCodigoPuntaje" runat="server" Text='<%# Bind("tablc_vDescripcionValorEvaluacion") %>'
                                                                    Visible="False" Width="90px"></asp:TextBox>
                                                            </EditItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo"
                                                            Visible="False">
                                                            <EditItemTemplate>
                                                                <asp:Label ID="lblIndicadorPeriodo" runat="server" Text='<%# Bind("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") %>'></asp:Label>
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                        </tr>
                                    </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                               
                            
                            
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
