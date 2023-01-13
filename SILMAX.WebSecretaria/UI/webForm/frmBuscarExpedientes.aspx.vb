Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_webForm_frmBuscarExpedientes
    Inherits WebPaginaBasePopup
    Implements IPaginaBase

    Private Shared dtExpedientesRelacionadosEncontrados As DataTable = Nothing
    Private Shared dtExpedientesRelacionados As DataTable = Nothing

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarEntidadAdministrativa()
        Me.LlenarComboTipoLitigante()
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
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page, "")
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Privados"
    Private Sub LlenarComboTipoLitigante()
        Dim dtTipoLitigante As DataTable
        Dim oBeAreaGestion_TipoExpediente_Litigante As New BeAreaGestion_TipoExpediente_Litigante
        'dtTipoLitigante = oBeAreaGestion_TipoExpediente_Litigante.Listar(Me.hCodigoAreaGestion_TipoExpediente.Value)
        dtTipoLitigante = oBeAreaGestion_TipoExpediente_Litigante.Listar(Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO))
        HelperWeb.LlenarCombo(Me.ddlTipoLitiganteInvolucrado, Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtTipoLitigante)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoLitiganteInvolucrado)
    End Sub

    Private Sub LlenarEntidadAdministrativa()
        Dim IdAreaGestion_TipoExpediente As Integer = Me.IdAreaGestion_TipoExpediente()
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, IdAreaGestion_TipoExpediente, -1)
        Dim CampoValor As String = Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
        Dim CampoMostrar As String = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()

        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativa, CampoValor, CampoMostrar, dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEntidadAdministrativa)

    End Sub

    Private Sub LlenarGrillaExpedientesRelacionadosEncontrados()
        Me.ReiniciarControlesExpedientesRelacionadosEncontrados()
        Me.LlenarGrillaPaginacionExpedientesRelacionadosEncontrados(Convert.ToInt32(Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value))
    End Sub

    Private Sub ReiniciarControlesExpedientesRelacionadosEncontrados()
        Me.VisualizarControlesExpedientesRelacionadosEncontrados(False)
    End Sub

    Private Sub VisualizarControlesExpedientesRelacionadosEncontrados(ByVal blnEsVisible As Boolean)
        Me.lblResultadoExpedientesRelacionadosEncontrados.Visible = Not blnEsVisible
        Me.lblTotalRegistrosExpedientesRelacionadosEncontrados.Visible = blnEsVisible
    End Sub

    Private Sub LlenarGrillaPaginacionExpedientesRelacionadosEncontrados(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarExpedientesRelacionadosEncontrados() 'Falta Implementar
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvExpedientesAdministrativosEncontrados.DataSource = dt
                dtExpedientesRelacionadosEncontrados = dt
                Me.gvExpedientesAdministrativosEncontrados.PageIndex = IndicePagina
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvExpedientesAdministrativosEncontrados.PageSize, IndicePagina)
                'Me.lblTotalRegistrosExpedientesRelacionadosEncontrados.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                'Me.VisualizarControlesExpedientesRelacionadosEncontrados(True)
                Me.gvExpedientesAdministrativosEncontrados.DataSource = dt
                Me.gvExpedientesAdministrativosEncontrados.DataBind()
            Else
                Me.gvExpedientesAdministrativosEncontrados.DataSource = Nothing
                'Me.lblResultadoPersonaEmpresa.Text = GRILLAVACIA
                'Me.VisualizarControlesLitigantes(True)
                Me.gvExpedientesAdministrativosEncontrados.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Function ListarExpedientesRelacionadosEncontrados() As DataTable
        Dim iIdExpediente As Integer = Me.IdExpediente()
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) 'Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim iIdEntidadAdministrativa As Integer = Convert.ToInt32(Me.ddlEntidadAdministrativa.SelectedValue)
        Dim sNumeroExpediente As String = Me.txtNumeroExpediente.Text
        Dim sLitiganteInvolucrado As String = Me.txtLitiganteInvolucrado.Text
        Dim iTipoLitiganteInvolucrado As Integer = Convert.ToInt32(Me.ddlTipoLitiganteInvolucrado.SelectedValue)

        Dim oBeExpediente As New BeExpediente
        Dim dtExpedienteRelacionadosEncontrados As DataTable

        dtExpedienteRelacionadosEncontrados = oBeExpediente.ListarExpedientesARelacionar(iIdAreaGestionTipoExpediente, iIdEntidadAdministrativa, sNumeroExpediente, sLitiganteInvolucrado, iTipoLitiganteInvolucrado)

        Return dtExpedienteRelacionadosEncontrados
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Return Id
    End Function

    Private Function IdAreaGestion_TipoExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Return ID
    End Function

    Private Sub CrearColumnas()
        dtExpedientesRelacionados = New DataTable()
        dtExpedientesRelacionados.Columns.Add(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        dtExpedientesRelacionados.Columns.Add(Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString())
        dtExpedientesRelacionados.Columns.Add(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
        dtExpedientesRelacionados.Columns.Add(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())
        dtExpedientesRelacionados.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

    End Sub


    Private Sub AgregarExpedienteRelacionado()
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        Me.CrearColumnas()
        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Me.IdExpediente()
        Dim iDExpedienteRelacionadoEncontrado As Integer = Convert.ToInt32(Me.hCodigoExpedienteRelacionadoEncontrado.Value)
        Dim expec_vIdCodigoSilmax As String = Me.hCodigo_expec_vIdCodigoSilmax.Value
        Dim tablc_vDescripcion As String = Me.hCodigo_tablc_vDescripcion.Value
        Dim expec_vNumeroExpediente As String = Me.hCodigo_expec_vNumeroExpediente.Value

        NuevaFila = dtExpedientesRelacionados.NewRow()

        NuevaFila(Enumeradores.colExpediente.expec_iIdExpediente.ToString()) = iDExpedienteRelacionadoEncontrado
        NuevaFila(Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString()) = iIdExpediente
        NuevaFila(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()) = expec_vIdCodigoSilmax 'Codigo SIL
        NuevaFila(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()) = expec_vNumeroExpediente 'Num. Exp.
        NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion 'Asunto

        dtExpedientesRelacionados.Rows.Add(NuevaFila)

        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = dtExpedientesRelacionados.Copy()
        dtExpedientesRelacionados = Nothing
        Me.ltlMensaje.Text = HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)

    End Sub

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnBuscarExpedientesRelacionados_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscarExpedientesRelacionados.Click
        Try
            Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value = "0"
            Me.LlenarGrillaExpedientesRelacionadosEncontrados()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub gvExpedientesAdministrativosEncontrados_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvExpedientesAdministrativosEncontrados.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExpedientesAdministrativosEncontrados, e)

            Dim IdExpediente As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim expec_vIdCodigoSilmax As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()))
            Dim tablc_vDescripcion As String = Convert.ToString(dr(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()))
            Dim expec_vNumeroExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteRelacionadoEncontrado.ClientID, IdExpediente.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigo_expec_vIdCodigoSilmax.ClientID, expec_vIdCodigoSilmax.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigo_tablc_vDescripcion.ClientID, tablc_vDescripcion.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigo_expec_vNumeroExpediente.ClientID, expec_vNumeroExpediente.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If

    End Sub

    Protected Sub gvExpedientesAdministrativosEncontrados_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvExpedientesAdministrativosEncontrados.PageIndexChanging
        Try
            Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaExpedientesRelacionadosEncontrados()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGrabarExpedienteRelacionado_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabarExpedienteRelacionado.Click
        Try
            If Me.hCodigoExpedienteRelacionadoEncontrado.Value.Length > 0 Then
                Me.AgregarExpedienteRelacionado()
            End If
        Catch ex As Exception
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
