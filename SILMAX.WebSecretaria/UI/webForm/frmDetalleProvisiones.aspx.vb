Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleProvisiones
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento


#Region "Constantes"

#End Region

#Region "IPaginaBase"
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
        Me.LlenarDatosCabeceraDetallePretension()
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")

        Me.rfvPosible.ErrorMessage = "Ingrese un monto Posible"
        Me.rfvPosible.ToolTip = "Ingrese un monto Posible"

        Me.rfvProbable.ErrorMessage = "Ingrese un monto Probable"
        Me.rfvProbable.ToolTip = "Ingrese un monto Probable"

        Me.rfvRemoto.ErrorMessage = "Ingrese un monto Remoto"
        Me.rfvRemoto.ToolTip = "Ingrese un monto Remoto"
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function
#End Region

#Region "IPaginaMantenimiento"
    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar
        Dim oBEA As New System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE)

        Dim oEntPeriodo_AreaGestion_TipoExpedienteBE As Periodo_AreaGestion_TipoExpedienteBE
        Dim oBePeriodo_AreaGestion_TipoExpediente As BePeriodo_AreaGestion_TipoExpediente

        Dim IdExpediente As Integer = Me.IdExpediente()
        Dim IdAreaGestion_TipoExpediente As Integer = Me.IdAreaGestion_TipoExpediente()
        Dim ihIdEAGTEP As Integer = Me.IdPretencion()
        Dim iTipoProvision As Integer = 0
        Dim iIdPeriodoActivo As Integer = 0

        oBePeriodo_AreaGestion_TipoExpediente = New BePeriodo_AreaGestion_TipoExpediente

        oEntPeriodo_AreaGestion_TipoExpedienteBE = oBePeriodo_AreaGestion_TipoExpediente.RecuperaPeriodoActivo(IdAreaGestion_TipoExpediente)

        If Not oEntPeriodo_AreaGestion_TipoExpedienteBE Is Nothing Then
            Dim oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision As Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE
            iIdPeriodoActivo = Convert.ToInt32(oEntPeriodo_AreaGestion_TipoExpedienteBE.Peatc_iIdPeriodo_AreaGestion_TipoExpediente)

            For i As Integer = 1 To 3
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision = New Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension = ihIdEAGTEP
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Peatc_iIdPeriodo_AreaGestion_TipoExpediente = iIdPeriodoActivo
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Ticac_iIdTipoCambio = 1 'Convert.ToInt32(Me.ddlTipoCambio.SelectedValue)
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_iIdUsuarioRegista = HelperWeb.CuIdUsuarioInicioSession()
                oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.hiIdCodigoMoneda.Value)


                Select Case i
                    Case 1
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision = Convert.ToInt32(Enumeradores.Tipo_Provision.Posible)
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision = Convert.ToDecimal(Me.nbPosible.Text.Trim)

                    Case 2
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision = Convert.ToInt32(Enumeradores.Tipo_Provision.Probable)
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision = Convert.ToDecimal(Me.nbProbable.Text.Trim)

                    Case 3
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision = Convert.ToInt32(Enumeradores.Tipo_Provision.Remoto)
                        oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision = Convert.ToDecimal(Me.nbRemoto.Text.Trim)

                End Select

                oBEA.Add(oEntExpediente_AreaGestion_TipoExpediente_Pretension_Provision)

            Next i

            Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision As New BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision
            Dim retorno As Integer = oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Insertar(oBEA)

            If (retorno > 0) Then
                Me.ltlMensaje.Text = HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
            ElseIf (retorno = -100) Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No se ingreado el tipo de cambio del día")
            End If

        Else
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeAlertaPeriodo.ToString())
        End If
    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
        Me.btnGrabar.Enabled = True
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Me.Agregar()
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        Dim dMontoPretension As Decimal = Convert.ToDecimal(Me.hMontoPretension.Value)
        Dim strMensaje As String = ConstantesWeb.VACIO.ToString

        Dim dMontoPosible As Decimal = Convert.ToDecimal(Me.nbPosible.Text)
        Dim dMontoProbable As Decimal = Convert.ToDecimal(Me.nbProbable.Text)
        Dim dMontoRemoto As Decimal = Convert.ToDecimal(Me.nbRemoto.Text)
        Dim dSumaTotalProvision As Decimal = (dMontoPosible + dMontoProbable + dMontoRemoto)

        If dSumaTotalProvision < dMontoPretension Then
            strMensaje = "El monto de Provision no puede ser menor al Monto de Pretension. "
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(strMensaje)
            Return False

        ElseIf dSumaTotalProvision > dMontoPretension Then
            strMensaje = "El monto de Provision no puede ser mayor al Monto de Pretension. "
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(strMensaje)
            Return False

        End If

        Return True

    End Function

#End Region

#Region "Metodos Privados"

    Private Sub LlenarDatosCabeceraDetallePretension()
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension As New BeExpediente_AreaGestion_TipoExpediente_Pretension
        Dim oExpediente_AreaGestion_TipoExpediente_PretensionBE As Expediente_AreaGestion_TipoExpediente_PretensionBE = oBeExpediente_AreaGestion_TipoExpediente_Pretension.Detalle(Me.IdPretencion())
        If Not (oExpediente_AreaGestion_TipoExpediente_PretensionBE Is Nothing) Then
            Dim oBeTablaTablas As New BeTablaTablas
            Dim oTABLA_TABLASBE As TABLA_TABLASBE
            If (oExpediente_AreaGestion_TipoExpediente_PretensionBE.Tablc_iIdCodigoMoneda.HasValue) Then
                Me.hiIdCodigoMoneda.Value = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Tablc_iIdCodigoMoneda.Value.ToString()
                oTABLA_TABLASBE = oBeTablaTablas.ListarTablaTablasDetalle(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda), Convert.ToInt32(Me.hiIdCodigoMoneda.Value), "")
                Me.lblMonedaD.Text = oTABLA_TABLASBE.Tablc_vDescripcion
                oTABLA_TABLASBE = Nothing
            End If
            Me.lblFechaP.Text = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_dFechaRegistra.ToString(ConstantesWeb.FormatoFecha1)
            If (oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_nMontoPretension.HasValue) Then
                Me.lblMontoPretension.Text = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_nMontoPretension.Value.ToString(ConstantesWeb.FormatoNumerico2)
                Me.hMontoPretension.Value = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Eatpc_nMontoPretension.Value.ToString()
            End If
            Dim IdExpediente_AreaGestion_TipoExpediente_Pretension As Integer = oExpediente_AreaGestion_TipoExpediente_PretensionBE.Agtpc_iIdAreaGestion_TipoExpediente_Pretension
            Me.lblPretensionD.Text = ""

            Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
            Dim iIdExpediente As Integer = Me.IdExpediente()
            Dim iIdAreaGestionTipoExpediente As Integer = Me.IdAreaGestion_TipoExpediente()
            Dim dt As DataTable
            dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(iIdExpediente, iIdAreaGestionTipoExpediente)
            If (Not (dt Is Nothing)) AndAlso (dt.Rows.Count > 0) Then
                Dim dw As DataView = dt.DefaultView
                Dim strFiltro As String = Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString() + ConstantesWeb.SignoIGUAL + IdExpediente_AreaGestion_TipoExpediente_Pretension.ToString()
                dw.RowFilter = strFiltro
                If (dw.Count > 0) Then
                    Me.lblPretensionD.Text = Convert.ToString(dw(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()))
                End If
            End If

            ''oTABLA_TABLASBE = oBeTablaTablas.ListarTablaTablasDetalle(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Pretension), Convert.ToInt32(Me.hiIdCodigoMoneda.Value), "")
            'Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
            ''Dim iIdExpediente As Integer = Convert.ToInt32(Me.IdExpediente()) '(Me.hCodigo.Value)
            ''Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente()) '(Me.hIdAreaGestionTipoExpediente.Value)
            'Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Pretension.Listar_Detalle(
            ''me.lblPretensionD.Text=oExpediente_AreaGestion_TipoExpediente_PretensionBE.

        End If
    End Sub

    Private Function IdPretencion() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension.ToString()))
        Return Id

    End Function

    Private Function IdAreaGestion_TipoExpediente() As Integer
        Dim Id As Integer = Convert.ToString(Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Return id
    End Function

    Private Function ListarTablasDatosManual() As DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision As New BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision
        Dim iIdEAGTEP As Integer = Me.IdPretencion()

        Return oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision.ListarManual(iIdEAGTEP)

    End Function



    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision As BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision = Nothing
        Dim oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE As Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE = Nothing

        If Me.IdPretencion <= 0 Then Return 0

        Dim ihIdEAGTEP As Integer = Me.IdPretencion()
        Dim dt As DataTable = Me.ListarTablasDatosManual()

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            If (dt.Rows.Count < 3) Then
                Return 0
            End If

            Me.nbPosible.Text = Convert.ToDecimal(dt.Rows(0)(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.eappc_nMontoProvision.ToString())).ToString()
            Me.nbProbable.Text = Convert.ToDecimal(dt.Rows(1)(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.eappc_nMontoProvision.ToString())).ToString()
            Me.nbRemoto.Text = Convert.ToDecimal(dt.Rows(2)(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.eappc_nMontoProvision.ToString())).ToString()

            oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision = New BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision
            oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE = New Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE
            oEntExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE = oBeExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Detalle(ihIdEAGTEP)

            Return 1
        Else
            Return 0
        End If

    End Function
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
                Me.CargarModoPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnGrabar_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            If Me.IsValid Then
                If Me.ValidarCampos() Then
                    Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                    Select Case ModoPagina
                        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                            Me.Agregar()
                        Case ConstantesWeb.ModoPagina.Modificar.ToString()
                            Me.Modificar()
                    End Select
                End If
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub
End Class
