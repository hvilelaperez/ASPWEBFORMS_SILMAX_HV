Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptFichaExpediente
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"

#End Region

#Region "Constantes"

#End Region

#Region "IPaginaMantenimiento"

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

        If Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvAreaExpediente.ErrorMessage)
            Return False
        End If

        If Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvTipoExpediente.ErrorMessage)
            Return False
        End If

        If (Me.chkDatosComunes.Checked = ConstantesWeb.VALORFALSO) And (Me.chkInstanciasActosProcesales.Checked = ConstantesWeb.VALORFALSO) And (Me.chkSeguimiento.Checked = ConstantesWeb.VALORFALSO) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvFicha.ErrorMessage)
            Return False
        End If

        If (Me.txtNroExpediente.Text = ConstantesWeb.VACIO.ToString()) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvNroExpediente.ErrorMessage)
            Return False
        End If

        Return True
    End Function

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        LlenarComboAreas()
        LlenarComboTipoExpedientes()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal columnaOrdenar As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "../reportes/frmBuscarExpediente.aspx", Me.btnActualizarLista, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoAreaGestion.ToString() + ConstantesWeb.SignoIGUAL + hIdAreaGestion.Value.ToString()
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + hidAreaGestion_TipoExpediente.Value.ToString()
        'strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 620, 500, 80, 300, False, False)

        Dim js As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigoValida.ClientID, "Seleccione el Tipo de Expediente")

        Me.btnBuscar1.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Me.btnBuscar.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.rfvAreaExpediente.ErrorMessage = "Falta Seleccionar el Area de Gestion"
        Me.rfvAreaExpediente.ToolTip = Me.rfvAreaExpediente.ErrorMessage
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExpediente.ErrorMessage = "Falta Seleccionar el Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvNroExpediente.ErrorMessage = "Falta Buscar al Expediente"
        Me.rfvNroExpediente.ToolTip = Me.rfvNroExpediente.ErrorMessage
        Me.rfvNroExpediente.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvFicha.ErrorMessage = "Falta Seleccionar la Ficha"
        Me.rfvFicha.ToolTip = Me.rfvFicha.ErrorMessage
        Me.rfvFicha.InitialValue = ConstantesWeb.VALORFALSO

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        'HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBoton(Me.btnActualizarLista)
    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.hIdAreaGestion.Value = Convert.Tostring(Me.ddlArea.SelectedValue)


            Me.LlenarComboTipoExpedientes()

            Me.MostrarBotonBuscar()
            Me.LlenarJScript()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Private Sub MostrarBotonBuscar()
        If Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) > ConstantesWeb.ValorConstanteCero _
                    AndAlso Convert.ToInt32(Me.ddlArea.SelectedValue) > ConstantesWeb.ValorConstanteCero Then
            Me.hCodigoValida.Value = ConstantesWeb.ValorConstanteUno.ToString()
            Me.btnBuscar.Visible = True
            Me.btnBuscar1.Visible = False
        Else          
            Me.hCodigoValida.Value = ConstantesWeb.VACIO
            Me.btnBuscar.Visible = False
            Me.btnBuscar1.Visible = True
        End If
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.hidAreaGestion_TipoExpediente.Value = Convert.Tostring(Me.ddlTipoExpediente.SelectedValue)

            Me.MostrarBotonBuscar()
            Me.LlenarJScript()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnActualizarLista_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarLista.Click
        Try
            Dim retorno() As String = Nothing
            If Not (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then
                retorno = Split(Convert.ToString(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl), "/")
            End If

            Me.hIdExpediente.Value = Convert.ToInt32(retorno(0))
            Me.txtNroExpediente.Text = Convert.ToString(retorno(1))

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarCampos() Then

                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "DtParametros"

                Dim DtPrincipalUbicacion As DataTable = Me.ListarTablasDatos_DatosComunes_PrincipaUbicacion()
                DtPrincipalUbicacion.TableName = "DtPrincipalUbicacion"

                Dim DtAsesor As DataTable = Me.ListarTablasDatos_Asesores()
                DtAsesor.TableName = "DtAsesor"


                Dim DtDemandante As DataTable = Me.ListarTablasDatos_Demandantes()
                DtDemandante.TableName = "DtDemandante"

                Dim DtDemandado As DataTable = Me.ListarTablasDatos_Demandados()
                DtDemandado.TableName = "DtDemandado"

                Dim DtSituacion As DataTable = Me.ListarTablasDatos_Situacion()

                If Not (DtSituacion Is Nothing) And (DtSituacion.Rows.Count > 0) Then
                    Dim FilaUbicada As DataRow()
                    FilaUbicada = DtSituacion.Select(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString() & "<>'" & DtSituacion.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString()) & "'")
                    If Not (FilaUbicada Is Nothing) Then
                        For Each Fila As DataRow In FilaUbicada
                            Fila.Delete()
                        Next
                    End If
                    '    Me.trSituacion_tit.Visible = True
                    '    Me.trSituacion_det.Visible = True
                    '    Me.gvSituacion.DataSource = dt
                    '    IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvSituacion.PageSize, IndicePagina)
                    '    Me.gvSituacion.PageIndex = IndicePagina
                    '    Me.lblTotalRegistrosSituacion.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                    '    Me.VisualizarControlesSituacion(True)
                    '    Me.gvSituacion.DataBind()
                    'Else
                    '    Me.trSituacion_tit.Visible = False
                    '    Me.trSituacion_det.Visible = False
                    '    Me.gvSituacion.DataSource = Nothing
                    '    Me.lblResultadoSituacion.Text = GRILLAVACIA
                    '    Me.VisualizarControlesSituacion(False)
                    '    Me.gvSituacion.DataBind()
                End If

                Dim DtSituacion_vista As DataView = DtSituacion.DefaultView
                Dim DtSituacion_datos As DataTable = DtSituacion_vista.ToTable
                DtSituacion_datos.TableName = "DtSituacion"


                Dim DtResultados As DataTable = Me.ListarTablasDatos_Resultados()
                Dim DtResultados_datos As New DataTable
                DtResultados_datos.TableName = "DtResultados"

                DtResultados_datos.Columns.Add("Procesal", GetType(String))
                DtResultados_datos.Columns.Add("MontoSentenciado", GetType(String))
                DtResultados_datos.Columns.Add("Real", GetType(String))

                If Not (DtResultados Is Nothing) And (DtResultados.Rows.Count > 0) Then
                    Dim IdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)
                    Dim FilasSelect As DataRow() = DtResultados.Select(Enumeradores.colExpediente.expec_iIdExpediente.ToString() = "'" & IdExpediente & "'")
                    'Me.trResultados_tit.Visible = False
                    'Me.trResultados_det.Visible = False
                    If FilasSelect.Length > 0 Then
                        'Me.trResultados_tit.Visible = True
                        'Me.trResultados_det.Visible = True

                        'Me.txtProcesal.Text = FilasSelect(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
                        'Me.txtReal.Text = FilasSelect(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_vresultadoreal.ToString())

                        Dim row As DataRow = DtResultados_datos.NewRow()
                        row("Procesal") = FilasSelect(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
                        row("MontoSentenciado") = FilasSelect(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_nMontoSentencia.ToString())
                        row("Real") = FilasSelect(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_vresultadoreal.ToString())
                        DtResultados_datos.Rows.Add(row)
                    End If
                End If


                Dim DtAcumulativo As DataTable = ListarTablasDatos_Acumulativo()
                DtAcumulativo.TableName = "DtAcumulativo"

                Dim DtActoProcesal As DataTable = ListarTablasDatos_ActoProcesal()
                DtActoProcesal.TableName = "DtActoProcesal"

                Dim DtSeguimientos As DataTable = ListarTablasDatos_Seguimientos()
                DtSeguimientos.TableName = "DtSeguimientos"

                'Cargar Reporte
                HelperWeb.MostrarMicrosoftReporte(Me.rpv, "RptFichaExpediente.rdlc", "dsFichaExpediente", DtParametros, DtPrincipalUbicacion, DtAsesor, DtDemandante, DtDemandado, DtSituacion_datos, DtResultados_datos, DtAcumulativo, DtActoProcesal, DtSeguimientos)

            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.txtNroExpediente.Text = ""
        Me.chkDatosComunes.Checked = ConstantesWeb.VALORFALSO
        Me.chkInstanciasActosProcesales.Checked = ConstantesWeb.VALORFALSO
        Me.chkSeguimiento.Checked = ConstantesWeb.VALORFALSO
        Me.rpv.Visible = False
    End Sub

    Private Sub LlenarComboAreas()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Convert.ToInt32(Me.ddlArea.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)), Nothing)
        Me.ddlTipoExpediente.Items.Clear()
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlTipoExpediente.DataSource = dt

            Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoExpediente.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("TipoDatosComunes", GetType(String))
        DtParametros.Columns.Add("TipoInstancias", GetType(String))
        DtParametros.Columns.Add("TipoSeguimientos", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("NroExpediente") = Me.txtNroExpediente.Text.Trim
        row("TipoDatosComunes") = Convert.ToInt32(IIf(Me.chkDatosComunes.Checked = True, 1, 0))
        row("TipoInstancias") = Convert.ToInt32(IIf(Me.chkInstanciasActosProcesales.Checked = True, 2, 0))
        row("TipoSeguimientos") = Convert.ToInt32(IIf(Me.chkSeguimiento.Checked = True, 3, 0))
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarTablasDatos_DatosComunes_PrincipaUbicacion() As DataTable
        Dim expec_iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente(expec_iIdExpediente)

    End Function

    Private Function ListarTablasDatos_Asesores() As DataTable
        Dim expec_iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)

        'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente As New BeExpediente_Asesor_AreaGestion_TipoExpediente
        'Return oBeExpediente_Asesor_AreaGestion_TipoExpediente.Listar(-1, -1, expec_iIdExpediente)
        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente_Asesor(-1, -1, expec_iIdExpediente)

    End Function

    Private Function ListarTablasDatos_Demandantes() As DataTable
        Dim expec_iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)

        'Dim oBeExpediente_Litigante As New BeExpediente_Litigante
        'Dim dtLitigantes_Demandantes As DataTable = oBeExpediente_Litigante.Listar(expec_iIdExpediente, iIdAreaGestionTipoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, Enumeradores.TablaTipoLitigante.Demandante)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Dim dtLitigantes_Demandantes As DataTable = oBeReporteGeneral.Reporte_Ficha_Expediente_Litigante(expec_iIdExpediente, iIdAreaGestionTipoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, Enumeradores.TablaTipoLitigante.Demandante)

        Return dtLitigantes_Demandantes
    End Function

    Private Function ListarTablasDatos_Demandados() As DataTable
        Dim expec_iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)

        'Dim oBeExpediente_Litigante As New BeExpediente_Litigante
        'Dim dtLitigantes_Demandados As DataTable = oBeExpediente_Litigante.Listar(expec_iIdExpediente, iIdAreaGestionTipoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, Enumeradores.TablaTipoLitigante.Demandado)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Dim dtLitigantes_Demandados As DataTable = oBeReporteGeneral.Reporte_Ficha_Expediente_Litigante(expec_iIdExpediente, iIdAreaGestionTipoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, Enumeradores.TablaTipoLitigante.Demandado)

        Return dtLitigantes_Demandados
    End Function

    Private Function ListarTablasDatos_Situacion() As DataTable
        Dim expec_iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal

        Dim MenusUno As Integer = ConstantesWeb.ValorConstanteMenosUno
        'Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(MenusUno, MenusUno, MenusUno, MenusUno, MenusUno, expec_iIdExpediente)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente_Situacion(MenusUno, MenusUno, MenusUno, MenusUno, MenusUno, expec_iIdExpediente)

    End Function

    Private Function ListarTablasDatos_Resultados() As DataTable

        Dim MenosUno As Integer = ConstantesWeb.ValorConstanteMenosUno
        'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        'Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Listar(MenosUno, MenosUno)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente_Resultados(MenosUno, MenosUno)

    End Function

    Private Function ListarTablasDatos_Acumulativo() As DataTable
        'Dim oBeExpediente As New BeExpediente
        'Dim oExpedienteBe As New ExpedienteBE

        'oExpedienteBe = oBeExpediente.Detalle(Convert.ToInt32(Me.hIdExpediente.Value.ToString))

        Dim oBeReporteGeneral As New BeReporteGeneral
        Dim oExpedienteBe As New ExpedienteBE

        oExpedienteBe = oBeReporteGeneral.Reporte_Ficha_Expediente_Acumulativo(Convert.ToInt32(Me.hIdExpediente.Value.ToString))

        Dim DtAcumulativo As New DataTable
        DtAcumulativo.Columns.Add("Estado", GetType(String))

        'Me.trAcumulacion_tit.Visible = False
        'Me.trAcumulacion_det.Visible = False

        If Not (oExpedienteBe Is Nothing) Then
            'Me.trAcumulacion_tit.Visible = True
            'Me.trAcumulacion_det.Visible = True

            Dim row As DataRow = DtAcumulativo.NewRow()
            If (oExpedienteBe.Expec_iIdExpedienteAcumula.HasValue) Then
                row("Estado") = ConstantesWeb.MensajeExpedienteAcumulativoSi
            Else
                row("Estado") = ConstantesWeb.MensajeExpedienteAcumulativoNo
            End If
            DtAcumulativo.Rows.Add(row)

        End If

        Return DtAcumulativo
    End Function

    Private Function ListarTablasDatos_ActoProcesal() As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)
        'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        'Return oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, iIdExpediente)
        Dim MenusUno As Integer = ConstantesWeb.ValorConstanteMenosUno
        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente_Situacion(MenusUno, MenusUno, MenusUno, MenusUno, MenusUno, iIdExpediente)

    End Function

    Private Function ListarTablasDatos_Seguimientos() As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value.ToString)

        'Dim oBeExpediente_Seguimiento As New BeExpediente_Seguimiento
        'Return oBeExpediente_Seguimiento.Listar(iIdExpediente)
        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ficha_Expediente_Seguimiento(iIdExpediente)

    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub


End Class




