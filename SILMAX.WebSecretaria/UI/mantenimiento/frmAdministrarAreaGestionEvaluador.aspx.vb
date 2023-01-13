Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_mantenimiento_frmAdministrarAreaGestionEvaluador
    Inherits System.Web.UI.Page
    Implements IPaginaBase
    Implements IPaginaMantenimiento



    Protected Sub form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles form1.Load

        If Not IsPostBack Then
            Me.ddlbArea.Enabled = False
            Me.ddlbTipoExpediente.Enabled = False
            Dim CodigoArea As Integer
            Me.hiCodigoArea.Value() = Request.QueryString("tablc_iIdCodigoAreaGestion")
            Me.hiTIpoEXpediente.Value() = Request.QueryString("tablc_iIdCodigoTipoExpediente")
            Me.hiCodigoEmpresa.Value() = Request.QueryString("peemc_iIdPersonaEmpresa")
            CodigoArea = Convert.ToInt32(hiCodigoArea.Value().ToString())
            Me.LlenarJScript()
            HelperWeb.LlenarComboTablaTablas(Me.ddlbArea, 5)
            Me.ddlbArea.SelectedValue = CodigoArea
            Me.LLenarComboTipoExpdiente()
        End If
    End Sub
    Private Sub LLenarComboTipoExpdiente()
        Dim CodTipoExpediente As Integer
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Convert.ToInt32(ddlbArea.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlbArea.SelectedValue)), Nothing)
        Me.ddlbTipoExpediente.Items.Clear()
        Me.ddlbTipoExpediente.DataSource = dt
        Me.ddlbTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlbTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlbTipoExpediente.DataBind()
        CodTipoExpediente = Convert.ToInt32(hiTIpoEXpediente.Value().ToString())
        Me.ddlbTipoExpediente.SelectedValue() = CodTipoExpediente
    End Sub

    

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos

    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmAdministrarEmpleadosPorEmpresa.aspx", Me.btnCancelar, ConstantesWeb.ModoPagina.Modificar)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString() + ConstantesWeb.SignoIGUAL + Me.hiCodigoEmpresa.Value()
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup + "1", 400, 280, 50, 200, False, False)
        imgbBuscarEmpleado.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar

    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina

    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar

    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos

    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                LlenarJScript()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
        

    End Sub


End Class
