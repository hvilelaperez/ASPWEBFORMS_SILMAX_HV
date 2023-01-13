<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmEvaluacionGeneralAsesoresExt.aspx.vb" Inherits="UI_evaluaciones_frmEvaluacionGeneralAsesoresExt" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc6" %>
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
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
<script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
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
                             <asp:UpdatePanel ID="upAjaxFiltro" runat="server">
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

                                                        <table style="width: 100%" class="tablaFiltros" id="TABLE1" onclick="return TABLE1_onclick()">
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
                                                                        ErrorMessage="Seleccione un Area" Font-Names="Arial" Font-Size="X-Small" ValidationGroup="guardar"></asp:RequiredFieldValidator><asp:TextBox
                                                                            ID="txtCodigoArea" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                                <td class="control" style="width: 15%">
                                                                    Tipo de Expediente:</td>
                                                                <td class="input" style="width: 35%">
                                                                    <asp:DropDownList ID="ddlTipoExp" runat="server" CssClass="TextoEstandar" Width="90%">
                                                                    </asp:DropDownList><asp:TextBox ID="txtTipoExpediente" runat="server" Visible="False"
                                                                        Width="73px"></asp:TextBox><asp:RequiredFieldValidator ID="RequiredFieldValidator2"
                                                                            runat="server" ControlToValidate="txtTipoExpediente" ErrorMessage="Seleccione un tipo de Expediente"
                                                                            Font-Names="Arial" Font-Size="X-Small" ValidationGroup="guardar"></asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="Titulo" colspan="4">
                                                                    UBICACIÓN DEL ASESOR</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="control">
                                                                    Region:
                                                                </td>
                                                                <td class="input">
                                                                    <asp:DropDownList ID="ddlRegion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                        Width="270px">
                                                                    </asp:DropDownList><br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlRegion"
                                                                        ErrorMessage="Seleccione una Región " Font-Names="Arial" Font-Size="X-Small" ValidationGroup="guardar"></asp:RequiredFieldValidator><asp:TextBox
                                                                            ID="txtCodReg" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                                <td class="control">
                                                                    Departamento:</td>
                                                                <td class="input">
                                                                    <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                        Width="270px">
                                                                    </asp:DropDownList><br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtCodDep"
                                                                        ErrorMessage="Seleccione un Departamento" Font-Names="Arial" Font-Size="X-Small" ValidationGroup="guardar"></asp:RequiredFieldValidator><asp:TextBox
                                                                            ID="txtCodDep" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="control">
                                                                    Provincia:
                                                                </td>
                                                                <td class="input">
                                                                    <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                        Width="270px">
                                                                    </asp:DropDownList><br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtCodProv"
                                                                        ErrorMessage="Seleccione una Provincia" Font-Names="Arial" Font-Size="X-Small" ValidationGroup="guardar"></asp:RequiredFieldValidator><asp:TextBox
                                                                            ID="txtCodProv" runat="server" Visible="False" Width="73px"></asp:TextBox></td>
                                                                <td class="control">
                                                                    Distrito:
                                                                </td>
                                                                <td class="input">
                                                                    <asp:DropDownList ID="ddlDistrito" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                        Width="270px">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="control" colspan="4">
                                                                    <asp:Button ID="btnAgregar" runat="server" CssClass="BotonEstandarPrincipal" Text="Cancelar" />&nbsp;<asp:Button
                                                                        ID="btnGuardar" runat="server" CssClass="BotonEstandarPrincipal" Text="Guardar"
                                                                        ValidationGroup="guardar" /></td>
                                                            </tr>
                                                        </table>
                                                      
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="Titulo">
                                                        DISTRIBUCIÓN DE PERFILES</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table class="tablaFiltros" style="width: 100%">
                                                            <tr>
                                                                <td class="control" style="width: 15%" valign="top">
                                                                    % de Valoración</td>
                                                                <td class="input" style="width: 85%">
                                                                    <asp:GridView ID="gvDistribucionPerfil" runat="server" AutoGenerateColumns="False" Width="100%" ShowFooter="True" OnRowDataBound="gvDistribucionPerfil_RowDataBound">
                                                                        <RowStyle CssClass="ItemGrilla" />
                                                                        <PagerStyle CssClass="PagerGrilla" />
                                                                        <HeaderStyle CssClass="GrillaTitulo" />
                                                                        <Columns>
                                                                            <asp:CommandField ShowEditButton="True" ButtonType="Image" CancelImageUrl="~/Images/imaMant/ic_undo.gif" DeleteImageUrl="~/Images/imaMant/ic_delete.gif" 
                                                                                                DeleteText="" EditImageUrl="~/Images/imaMant/ic_seleccionar.gif" EditText="Modificar" UpdateImageUrl="~/Images/imaMant/ic_save.gif" UpdateText="Guardar" >
                                                                                <ItemStyle HorizontalAlign ="Center" Width = "4%" />
                                                                            </asp:CommandField >
                                                                            <asp:TemplateField HeaderText="Rol">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("tablc_vDescripcionRol") %>'></asp:Label><br />
                                                                                    <asp:TextBox ID="txtCodRol" runat="server" Text='<%# Bind("tablc_iIdCodigoRol") %>'
                                                                                        Visible="False"></asp:TextBox>
                                                                                </ItemTemplate>
                                                                                <ItemStyle HorizontalAlign="Left" Width="34%" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="chkSeleccion0" runat="server" Enabled ="false" Checked='<%# Bind("tablc_nExiste") %>' />
                                                                                </ItemTemplate>
                                                                                <EditItemTemplate >
                                                                                    <asp:CheckBox ID="chkSeleccion1" runat="server"  Enabled ="true" Checked='<%# Bind("tablc_nExiste") %>' />
                                                                                </EditItemTemplate>
                                                                                <ItemStyle Width="4%" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="%">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblPorcentaje" runat="server"  Text='<%# Bind("tablc_nPorcentajeValoracion") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                                <EditItemTemplate>
                                                                                    <asp:TextBox ID="txtPorcentaje" runat="server" CssClass ="TextoEstandar" Width="30px" Text='<%# Bind("tablc_nPorcentajeValoracion") %>'></asp:TextBox>
                                                                                </EditItemTemplate>
                                                                                <ItemStyle Width="8%"  HorizontalAlign ="Center" />
                                                                                <FooterTemplate>
                                                                                    <asp:Label ID="lblPorcentTotal" runat="server" Text="0%"></asp:Label>
                                                                                </FooterTemplate>
                                                                                <FooterStyle CssClass ="ItemGrilla" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Programacion Participantes">
                                                                                <EditItemTemplate>
                                                                                    <asp:DropDownList ID="ddlPersona" runat="server">
                                                                                    </asp:DropDownList>
                                                                                    &nbsp;&nbsp;&nbsp;<br />
                                                                                    <asp:TextBox ID="txtCodigoPersona2" runat="server" Text='<%# Bind("peemc_iIdPersonaEmpresa") %>'
                                                                                        Visible="False"></asp:TextBox>
                                                                                </EditItemTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblPersona" runat="server" Text='<%# Bind("peemc_vFullNombre") %>'></asp:Label>&nbsp;<br />
                                                                                    <asp:TextBox ID="txtCodigoPersona1" runat="server" Text='<%# Bind("peemc_iIdPersonaEmpresa") %>'
                                                                                        Visible="False"></asp:TextBox>
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="50%" />
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="Titulo">
                                                        DISTRIBUCIÓN DE INDICADORES</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%" class="tablaFiltros">
                                                            <tr>
                                                                <td style="width: 15%" class="control" valign="top">
                                                                    Comentario :</td>
                                                                <td style="width: 85%">
                                                                    <table style="width: 50%" class="tablaFiltros">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TituloPrincipal" Text="TIPO"></asp:Label></td>
                                                                            <td align="center" class="TablaFilaTitulo">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TituloPrincipal" Text="PARTICPA %"></asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="width: 25%" class="control">
                                                                                Cuantitavo</td>
                                                                            <td style="width: 75%" class="input">
                                                                                &nbsp;<asp:CheckBox ID="chkIndCuan" runat="server" Text=" " />
                                                                                <asp:TextBox ID="txtPorcIndCuantiativo" runat="server" CssClass="TextoEstandar" Width="50px"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="control">
                                                                                Cualitativo</td>
                                                                            <td class="input">
                                                                                &nbsp;<asp:CheckBox ID="chkIndCual" runat="server" Text=" " />
                                                                                <asp:TextBox ID="txtPorcIndCualitativo" runat="server" CssClass="TextoEstandar" Width="50px"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="input">
                                                                            </td>
                                                                            <td class="input">
                                                                                &nbsp; &nbsp; &nbsp;&nbsp;
                                                                                <asp:TextBox ID="txtPorcTotal" runat="server" CssClass="TextoEstandar" Width="50px"></asp:TextBox></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="Titulo">
                                                        DATOS ADICIONALES</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table class="tablaFiltros" style="width: 100%">
                                                            <tr>
                                                                <td class="control" style="width: 15%" valign="top">
                                                                    Control</td>
                                                                <td style="width: 85%">
                                                                    <asp:TextBox ID="txtComentario" runat="server" CssClass="TextoEstandar" TextMode="MultiLine"
                                                                        Width="80%" Height="50px"></asp:TextBox></td>
                                                            </tr>
                                                        </table>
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
