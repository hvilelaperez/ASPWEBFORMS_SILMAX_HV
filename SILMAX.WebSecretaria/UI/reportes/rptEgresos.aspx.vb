Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptEgresos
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
        If (Me.ddlArea_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAreaExpediente.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlTipoExpediente_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvTipoExpediente.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        'If (Me.ddlModalidad_E.SelectedValue = -1) Then
        '    NetAjax.JsMensajeAlert(Me.Page, Me.rfvModalidad.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
        '    Return False
        'End If

        If (Me.ddlArea_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAreaExpediente_EP.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlTipoExpediente_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvTipoExpediente_EP.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If Me.calFechaInicio_E.SelectedValue.HasValue = False And Me.calFechaFin_E.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la Fecha de Inicio")
            Return False
        End If

        If Me.calFechaFin_E.SelectedValue.HasValue = False And Me.calFechaInicio_E.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la Fecha de Fin")
            Return False
        End If

        If Me.calFechaInicio_E.SelectedValue.HasValue And Me.calFechaFin_E.SelectedValue.HasValue Then
            If Me.calFechaInicio_E.SelectedValue.Value > Me.calFechaFin_E.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La Fecha de Inicio no puede ser mayor a la Fecha Fin")
                Return False
            End If
        End If

        'Validar Anio y Mes
        If Me.ddlAnioInicio_EP.SelectedValue = "-1" And (Me.ddlMesInicio_EP.SelectedValue <> "-1" Or Me.ddlMesFin_EP.SelectedValue <> "-1" Or Me.ddlAnioFin_EP.SelectedValue <> "-1") Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese el Anio de Inicio")
            Return False
        End If

        If Me.ddlMesInicio_EP.SelectedValue = "-1" And (Me.ddlAnioInicio_EP.SelectedValue <> "-1" Or Me.ddlMesFin_EP.SelectedValue <> "-1" Or Me.ddlAnioFin_EP.SelectedValue <> "-1") Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese el Mes de Inicio")
            Return False
        End If

        If Me.ddlAnioFin_EP.SelectedValue = "-1" And (Me.ddlMesInicio_EP.SelectedValue <> "-1" Or Me.ddlMesFin_EP.SelectedValue <> "-1" Or Me.ddlAnioInicio_EP.SelectedValue <> "-1") Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese el Anio de Fin")
            Return False
        End If

        If Me.ddlMesFin_EP.SelectedValue = "-1" And (Me.ddlAnioInicio_EP.SelectedValue <> "-1" Or Me.ddlMesInicio_EP.SelectedValue <> "-1" Or Me.ddlAnioFin_EP.SelectedValue <> "-1") Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese el Mes de Fin")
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
        LlenarComboAreas_E()
        LlenarComboTipoExpedientes_E()
        LlenarComboAsuntos_E()
        LlenarComboEmpresa_E()
        LlenarComboAsesor_E()
        LlenarComboModalidadPago_E()
        LlenarComboViaPago_E()
        LlenarComboTipoEgreso_E()
        LlenarComboGrupo_E()
        LlenarComboCuadroTasa_E()
        LlenarComboConceptoTasa_E()
        LlenarComboEstadoPago_E()
        LlenarComboMoneda_E()

        LlenarComboAreas_EP()
        LlenarComboTipoExpedientes_EP()
        LlenarComboAsesor_EP()
        LlenarComboAnioInicio_EP()
        LlenarComboAnioFin_EP()
        LlenarComboMesesInicio_EP()
        LlenarComboMesesFin_EP()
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
        Me.rfvAreaExpediente.ErrorMessage = "Seleccione el Area(Egresos)"
        Me.rfvAreaExpediente.ToolTip = "Seleccione el Area(Egresos)"
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvTipoExpediente.ErrorMessage = "Seleccione el Tipo Expediente(Egresos)"
        Me.rfvTipoExpediente.ToolTip = "Seleccione el Tipo Expediente(Egresos)"
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        'Me.rfvModalidad.ErrorMessage = "Seleccione la Modalidad"
        'Me.rfvModalidad.ToolTip = "Seleccione la Modalidad"
        'Me.rfvModalidad.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvAreaExpediente_EP.ErrorMessage = "Seleccione el Area(Egresos Pago Fijo)"
        Me.rfvAreaExpediente_EP.ToolTip = "Seleccione el Area(Egresos Pago Fijo)"
        Me.rfvAreaExpediente_EP.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvTipoExpediente_EP.ErrorMessage = "Seleccione el Tipo Expediente(Egresos Pago Fijo)"
        Me.rfvTipoExpediente_EP.ToolTip = "Seleccione el Tipo Expediente(Egresos Pago Fijo)"
        Me.rfvTipoExpediente_EP.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_E_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea_E.SelectedIndexChanged
        Try

            Me.ddlTipoExpediente_E.Items.Clear()
            LlenarComboTipoExpedientes_E()

            Me.ddlAsunto_E.Items.Clear()
            LlenarComboAsuntos_E()

            Me.ddlAsesor_E.Items.Clear()
            LlenarComboAsesor_E()

            Me.ddlTipoExpediente_E.Items.Clear()
            LlenarComboTipoExpedientes_E()

            Me.ddlModalidad_E.Items.Clear()
            LlenarComboModalidadPago_E()

            Me.ddlViaPago_E.Items.Clear()
            LlenarComboViaPago_E()

            Me.ddlTipoEgreso_E.Items.Clear()
            LlenarComboTipoEgreso_E()

            Me.ddlGrupo_E.Items.Clear()
            LlenarComboGrupo_E()

            Me.ddlCuadroTasa_E.Items.Clear()
            LlenarComboCuadroTasa_E()

            Me.ddlConceptoTasa_E.Items.Clear()
            LlenarComboConceptoTasa_E()

            Me.ddlEstadoEgreso_E.Items.Clear()
            LlenarComboEstadoPago_E()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_E_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente_E.SelectedIndexChanged
        Try
            Me.ddlAsunto_E.Items.Clear()
            LlenarComboAsuntos_E()

            Me.ddlAsesor_E.Items.Clear()
            LlenarComboAsesor_E()

            Me.ddlModalidad_E.Items.Clear()
            LlenarComboModalidadPago_E()

            Me.ddlViaPago_E.Items.Clear()
            LlenarComboViaPago_E()

            Me.ddlTipoEgreso_E.Items.Clear()
            LlenarComboTipoEgreso_E()

            Me.ddlGrupo_E.Items.Clear()
            LlenarComboGrupo_E()

            Me.ddlCuadroTasa_E.Items.Clear()
            LlenarComboCuadroTasa_E()

            Me.ddlConceptoTasa_E.Items.Clear()
            LlenarComboConceptoTasa_E()

            Me.ddlEstadoEgreso_E.Items.Clear()
            LlenarComboEstadoPago_E()

            MostrarFilasModalidadPago()

            MostrarFilasTipoEgreso()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try

    End Sub

    Protected Sub ddlModalidadPago_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlModalidad_E.SelectedIndexChanged
        MostrarFilasModalidadPago()

        'Me.ddlTipoEgreso_E.Items.Clear()
        'LlenarComboTipoEgreso_E()

        Me.ddlViaPago_E.Items.Clear()
        LlenarComboViaPago_E()

        Me.ddlTipoEgreso_E.Items.Clear()
        LlenarComboTipoEgreso_E()

        Me.ddlGrupo_E.Items.Clear()
        LlenarComboGrupo_E()

        Me.ddlCuadroTasa_E.Items.Clear()
        LlenarComboCuadroTasa_E()

        Me.ddlConceptoTasa_E.Items.Clear()
        LlenarComboConceptoTasa_E()

        Me.ddlEstadoEgreso_E.Items.Clear()
        LlenarComboEstadoPago_E()

        MostrarFilasModalidadPago()

        MostrarFilasTipoEgreso()


    End Sub

    Protected Sub ddlTipoEgreso_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoEgreso_E.SelectedIndexChanged
        MostrarFilasTipoEgreso()
    End Sub

    Protected Sub ddlGrupo_E_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGrupo_E.SelectedIndexChanged
        Me.ddlCuadroTasa_E.Items.Clear()
        LlenarComboCuadroTasa_E()

        Me.ddlConceptoTasa_E.Items.Clear()
        LlenarComboConceptoTasa_E()

    End Sub

    Protected Sub ddlCuadroTasa_E_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCuadroTasa_E.SelectedIndexChanged
        Me.ddlConceptoTasa_E.Items.Clear()
        LlenarComboConceptoTasa_E()
    End Sub

    Protected Sub ddlArea_EP_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea_EP.SelectedIndexChanged
        Try
            Me.ddlTipoExpediente_EP.Items.Clear()
            LlenarComboTipoExpedientes_EP()

            Me.ddlAsesor_EP.Items.Clear()
            LlenarComboAsesor_EP()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_EP_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente_EP.SelectedIndexChanged
        Me.ddlAsesor_EP.Items.Clear()
        LlenarComboAsesor_EP()

    End Sub

    Protected Sub bntAdicionarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarEmpresa.Click
        Dim Item As ListItem
        Try
            If Me.ddlEmpresa_E.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listEmpresa_E.Items.FindByValue(Me.ddlEmpresa_E.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlEmpresa_E.SelectedItem.Text, Me.ddlEmpresa_E.SelectedValue)
                    Me.listEmpresa_E.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarEmpresa.Click
        If ((Me.listEmpresa_E.Items.Count > 0) AndAlso (Me.listEmpresa_E.SelectedIndex > -1)) Then
            Me.listEmpresa_E.Items.RemoveAt(Me.listEmpresa_E.SelectedIndex)
        End If
    End Sub

    Protected Sub bntAdicionarAsesor_EP_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarAsesor_EP.Click

        Dim Item As ListItem
        Try
            If Me.ddlAsesor_EP.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listAsesor_EP.Items.FindByValue(Me.ddlAsesor_EP.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsesor_EP.SelectedItem.Text, Me.ddlAsesor_EP.SelectedValue)
                    Me.listAsesor_EP.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarAsesor_EP_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarAsesor_EP.Click
        If ((Me.listAsesor_EP.Items.Count > 0) AndAlso (Me.listAsesor_EP.SelectedIndex > -1)) Then
            Me.listAsesor_EP.Items.RemoveAt(Me.listAsesor_EP.SelectedIndex)
        End If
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

                Dim DtParametros_DtEgreso As DataTable = Me.CargarParametros_Egreso()
                DtParametros_DtEgreso.TableName = "DtEgresos_DtParametro"

                Dim DtParametros_DtEgreso_PagoFijo As DataTable = Me.CargarParametros_Egreso_PagoFijo()
                DtParametros_DtEgreso_PagoFijo.TableName = "DtEgresos_PagoFijo_DtParametro"

                Dim cadenaEmpresa As String = Nothing
                cadenaEmpresa = HelperWeb.CadenaConcatenada(Me.listEmpresa_E)

                Dim DtEgreso As DataTable = Me.ListarTablasDatos_Egresos(cadenaEmpresa)
                DtEgreso.TableName = "DtEgresos"

                'Dim DtEgreso_Temp As DataTable = Me.ListarTablasDatos_Egresos(cadenaEmpresa)
                'Dim dw As DataView = DtEgreso_Temp.DefaultView
                'dw.Sort = Me.ddlOrdenarPor.SelectedValue.ToString + " DESC"

                'Dim DtEgreso As DataTable = dw.ToTable()
                'DtEgreso.TableName = "DtEgresos"

                Dim cadenaAsesor As String = Nothing
                cadenaAsesor = HelperWeb.CadenaConcatenada(Me.listAsesor_EP)
                Dim DtEgreso_PagoFijo As DataTable = Me.ListarTablasDatos_Egresos_PagoFijo(cadenaAsesor)
                DtEgreso_PagoFijo.TableName = "DtEgresos_PagoFijo"

                HelperWeb.MostrarMicrosoftReporte(Me.rpv, "RptEgresoss.rdlc", "dsEgreso", DtEgreso, DtEgreso_PagoFijo, DtParametros_DtEgreso, DtParametros_DtEgreso_PagoFijo)

            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        'Limpiar: Egreso
        Me.ddlArea_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_E_SelectedIndexChanged(sender, e)
        Me.txtNroExpediente_E.Text = ""
        Me.ddlAsunto_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEmpresa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa_E.Items.Clear()
        Me.ddlAsesor_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlModalidad_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlViaPago_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlTipoEgreso_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlGrupo_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlCuadroTasa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlConceptoTasa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEstadoEgreso_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaInicio_E.Clear()
        Me.calFechaFin_E.Clear()

        'Limpiar: Egreso-Pago Fijo
        Me.ddlArea_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_EP_SelectedIndexChanged(sender, e)
        Me.ddlAsesor_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listAsesor_EP.Items.Clear()
        Me.ddlAnioInicio_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlAnioFin_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlMesInicio_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlMesFin_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

        Me.ddlMesFin_EP.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.rpv.Visible = False
    End Sub

    Private Sub LlenarComboAreas_E()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea_E, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea_E)
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea_E)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea_E)
    End Sub

    Private Sub LlenarComboTipoExpedientes_E()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea_E.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea_E.SelectedValue)), Nothing)

        Me.ddlTipoExpediente_E.DataSource = dt
        Me.ddlTipoExpediente_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente_E.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente_E)
    End Sub

    Private Sub LlenarComboAsuntos_E()
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(IIf(Me.ddlTipoExpediente_E.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue)))
        Me.ddlAsunto_E.DataSource = dt
        Me.ddlAsunto_E.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto_E)
    End Sub

    Private Sub LlenarComboEmpresa_E()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa_E.DataSource = dt

        Me.ddlEmpresa_E.Items.Clear()

        Me.ddlEmpresa_E.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa_E.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa_E)
    End Sub

    Private Sub LlenarComboAsesor_E()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor_E.DataSource = dt
        Me.ddlAsesor_E.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor_E.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor_E)
    End Sub

    Private Sub LlenarComboModalidadPago_E()
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ModalidadEgreso.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue)))

        Me.ddlModalidad_E.DataSource = dt
        'Me.ddlModalidad_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString()
        Me.ddlModalidad_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.tablc_iIdCodigoModalidadEgreso.ToString()
        Me.ddlModalidad_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlModalidad_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlModalidad_E)
    End Sub

    Private Sub LlenarComboTipoEgreso_E()
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(IIf(Convert.ToInt32(Me.ddlModalidad_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlModalidad_E.SelectedValue)))

        Me.ddlTipoEgreso_E.Items.Clear()
        Me.ddlTipoEgreso_E.DataSource = dt
        'Me.ddlTipoEgreso_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString()
        Me.ddlTipoEgreso_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoTipoEgreso.ToString()
        Me.ddlTipoEgreso_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoEgreso_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoEgreso_E)

    End Sub

    Private Sub LlenarComboViaPago_E()
        Me.ddlViaPago_E.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlViaPago_E, Enumeradores.Cabecera_Tabla_Tablas.Via_Pago)
        HelperWeb.ComboAddItemTodos(Me.ddlViaPago_E)
    End Sub

    Private Sub LlenarComboEstadoPago_E()
        Me.ddlEstadoEgreso_E.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoEgreso_E, Enumeradores.Cabecera_Tabla_Tablas.Estado_Pago)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoEgreso_E)
    End Sub

    Private Sub LlenarComboMoneda_E()
        Me.ddlMoneda_E.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda_E, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Private Sub LlenarComboGrupo_E()
        Dim oBeAreaGestion_TipoExpediente_GrupoEgreso As New BeAreaGestion_TipoExpediente_GrupoEgreso
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_GrupoEgreso.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue)))

        Me.ddlGrupo_E.Items.Clear()
        Me.ddlGrupo_E.DataSource = dt
        Me.ddlGrupo_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_GrupoEgreso.atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso.ToString()
        Me.ddlGrupo_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlGrupo_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlGrupo_E)

    End Sub

    Private Sub LlenarComboCuadroTasa_E()
        Dim oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa As New BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa
        Dim dt As DataTable = oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa.Listar(IIf(Convert.ToInt32(Me.ddlGrupo_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlGrupo_E.SelectedValue)))

        Me.ddlCuadroTasa_E.Items.Clear()
        Me.ddlCuadroTasa_E.DataSource = dt
        Me.ddlCuadroTasa_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa.ToString()
        Me.ddlCuadroTasa_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlCuadroTasa_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlCuadroTasa_E)

    End Sub

    Private Sub LlenarComboConceptoTasa_E()
        Dim oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto As New BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto
        Dim dt As DataTable = oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.Listar(IIf(Convert.ToInt32(Me.ddlCuadroTasa_E.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlCuadroTasa_E.SelectedValue)))

        Me.ddlConceptoTasa_E.Items.Clear()
        Me.ddlConceptoTasa_E.DataSource = dt
        Me.ddlConceptoTasa_E.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.ToString()
        Me.ddlConceptoTasa_E.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlConceptoTasa_E.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlConceptoTasa_E)
    End Sub

    'Parte de Egreso-pago Fijo
    Private Sub LlenarComboAreas_EP()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea_EP, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea_EP)
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea_EP)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea_EP)
    End Sub

    Private Sub LlenarComboTipoExpedientes_EP()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea_EP.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea_EP.SelectedValue)), Nothing)

        Me.ddlTipoExpediente_EP.DataSource = dt
        Me.ddlTipoExpediente_EP.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente_EP.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente_EP.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente_EP)
    End Sub

    Private Sub LlenarComboAsesor_EP()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Convert.ToInt32(Me.ddlTipoExpediente_EP.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente_EP.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor_EP.DataSource = dt
        Me.ddlAsesor_EP.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor_EP.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor_EP.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor_EP)
    End Sub

    Private Sub LlenarComboAnioInicio_EP()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAnioInicio_EP)
        Me.ddlAnioInicio_EP.Items.RemoveAt(0)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAnioInicio_EP)
    End Sub

    Private Sub LlenarComboMesesInicio_EP()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicio_EP)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlMesInicio_EP)
    End Sub

    Private Sub LlenarComboAnioFin_EP()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAnioFin_EP)
        Me.ddlAnioFin_EP.Items.RemoveAt(0)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAnioFin_EP)
    End Sub

    Private Sub LlenarComboMesesFin_EP()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesFin_EP)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlMesFin_EP)
    End Sub

    Private Function ListarTablasDatos_Egresos(ByVal psCadenaEmpresa As String) As DataTable
        Dim piAgtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim psExpec_vNumeroExpediente As String
        Dim piAatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim piTablc_iIdCodigoLitigante As Integer
        Dim psPeemc_iIdPersonaEmpresa As String
        Dim piAagtc_iIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso As Nullable(Of Integer) = Nothing
        Dim piTablc_iIdCodigoViaPago As Nullable(Of Integer) = Nothing
        Dim piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Nullable(Of Integer) = Nothing
        Dim piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso As Nullable(Of Integer) = Nothing
        Dim piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa As Nullable(Of Integer) = Nothing
        Dim piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto As Nullable(Of Integer) = Nothing
        Dim piTablc_iIdCodigoEstadoPago As Nullable(Of Integer) = Nothing
        Dim piTablc_iIdCodigoMoneda As Nullable(Of Integer) = Nothing
        Dim pdEamec_dFechaInicioModifica As Nullable(Of DateTime) = Nothing
        Dim pdEamec_dFechaFinModifica As Nullable(Of DateTime) = Nothing

        piAgtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente_E.SelectedValue)
        psExpec_vNumeroExpediente = Trim(Me.txtNroExpediente_E.Text)

        If Len(Trim(Me.ddlAsunto_E.SelectedValue)) > 0 And Me.ddlAsunto_E.SelectedValue <> "-1" Then piAatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsunto_E.SelectedValue)

        If Me.rbDemandado_E.Checked = True Then
            piTablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        ElseIf Me.rbDemandante_E.Checked = True Then
            piTablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        End If

        psPeemc_iIdPersonaEmpresa = psCadenaEmpresa

        If Me.ddlAsesor_E.SelectedValue <> "-1" Then piAagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsesor_E.SelectedValue)

        If Me.ddlModalidad_E.SelectedValue <> "-1" Then piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso = Convert.ToInt32(Me.ddlModalidad_E.SelectedValue)
        If Me.ddlViaPago_E.SelectedValue <> "-1" Then piTablc_iIdCodigoViaPago = Convert.ToInt32(Me.ddlViaPago_E.SelectedValue)
        If Me.ddlTipoEgreso_E.SelectedValue <> "-1" Then piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = Convert.ToInt32(Me.ddlTipoEgreso_E.SelectedValue)
        If Me.ddlGrupo_E.SelectedValue <> "-1" Then piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso = Convert.ToInt32(Me.ddlGrupo_E.SelectedValue)
        If Me.ddlCuadroTasa_E.SelectedValue <> "-1" Then piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = Convert.ToInt32(Me.ddlCuadroTasa_E.SelectedValue)
        If Me.ddlConceptoTasa_E.SelectedValue <> "-1" Then piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = Convert.ToInt32(Me.ddlConceptoTasa_E.SelectedValue)
        If Me.ddlEstadoEgreso_E.SelectedValue <> "-1" Then piTablc_iIdCodigoEstadoPago = Convert.ToInt32(Me.ddlEstadoEgreso_E.SelectedValue)
        If Me.ddlMoneda_E.SelectedValue <> "-1" Then piTablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda_E.SelectedValue)

        If (Me.calFechaInicio_E.SelectedValue.HasValue) Then
            pdEamec_dFechaInicioModifica = Me.calFechaInicio_E.SelectedValue.Value
        End If

        If (Me.calFechaFin_E.SelectedValue.HasValue) Then
            pdEamec_dFechaFinModifica = Me.calFechaFin_E.SelectedValue.Value
        End If

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Egresos(piAgtec_iIdAreaGestion_TipoExpediente, psExpec_vNumeroExpediente, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso, piTablc_iIdCodigoViaPago, piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso, piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso, piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa, piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto, piTablc_iIdCodigoEstadoPago, piTablc_iIdCodigoMoneda, pdEamec_dFechaInicioModifica, pdEamec_dFechaFinModifica)

    End Function

    Private Function ListarTablasDatos_Egresos_PagoFijo(ByVal psCadenaAsesor As String) As DataTable
        Dim piAgtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim psAsesc_iIdAsesor As String = Nothing
        Dim pdEamec_dFechaRegistraInicioAnho As Nullable(Of Integer) = Nothing
        Dim pdEamec_dFechaRegistraInicioMes As Nullable(Of Integer) = Nothing
        Dim pdEamec_dFechaRegistraFinAnho As Nullable(Of Integer) = Nothing
        Dim pdEamec_dFechaRegistraFinMes As Nullable(Of Integer) = Nothing

        Dim piOrderby As Integer = 0
        psAsesc_iIdAsesor = psCadenaAsesor

        If Me.ddlTipoExpediente_EP.SelectedValue <> "-1" Then piAgtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente_EP.SelectedValue)
        If Me.ddlAnioInicio_EP.SelectedValue <> "-1" Then pdEamec_dFechaRegistraInicioAnho = Convert.ToInt32(Me.ddlAnioInicio_EP.SelectedValue)
        If Me.ddlAnioFin_EP.SelectedValue <> "-1" Then pdEamec_dFechaRegistraFinAnho = Convert.ToInt32(Me.ddlAnioFin_EP.SelectedValue)
        If Me.ddlMesInicio_EP.SelectedValue <> "-1" Then pdEamec_dFechaRegistraInicioMes = Convert.ToInt32(Me.ddlMesInicio_EP.SelectedValue)
        If Me.ddlMesFin_EP.SelectedValue <> "-1" Then pdEamec_dFechaRegistraFinMes = Convert.ToInt32(Me.ddlMesFin_EP.SelectedValue)

        piOrderby = 1

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Egresos_PagoFijo(psAsesc_iIdAsesor, piAgtec_iIdAreaGestion_TipoExpediente, pdEamec_dFechaRegistraInicioAnho, pdEamec_dFechaRegistraInicioMes, pdEamec_dFechaRegistraFinAnho, pdEamec_dFechaRegistraFinMes, piOrderby)

    End Function

    Private Sub MostrarFilasModalidadPago()
        'CAMBIAR AQUI VALOR EN DURO, QUE REPRESENTA EL VALOR DE MODALIDAD(CODIGO=3): 12-3-PAGO VENTANILLA UNICA, FONDO FIJO Y REEMBOLSO 
        '3
        Select Case Convert.ToInt32(Me.ddlModalidad_E.SelectedValue)
            Case Convert.ToInt32(Enumeradores.Tipo_Egreso.PAGO_VENTANILLA_UNICA_FONDO_FIJO_Y_REEMBOLSO)
                Me.FilaViaPago.Visible = True
            Case Else
                Me.FilaViaPago.Visible = False
        End Select

    End Sub

    Private Sub MostrarFilasTipoEgreso()
        Select Case convert.ToInt32(Me.ddlTipoEgreso_E.SelectedValue)
            'CAMBIAR AQUI VALOR EN DURO, QUE REPRESENTA EL VALOR DE "TASA"(CODIGO = 8)
            '20
            Case Convert.ToInt32(Enumeradores.Tipo_Egreso.TASAS)
                Me.FilaGrupo.Visible = True
                Me.FilaCuadroTasa.Visible = True
                Me.FilaConceptoTasa.Visible = True
            Case Else
                Me.FilaGrupo.Visible = False
                Me.FilaCuadroTasa.Visible = False
                Me.FilaConceptoTasa.Visible = False
        End Select

    End Sub

    Private Function CargarParametros_Egreso() As DataTable
        Dim DtParametros As New DataTable("DtEgresos_DtParametro")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("Asunto", GetType(String))
        DtParametros.Columns.Add("Litigante", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("Modalidad", GetType(String))
        DtParametros.Columns.Add("ViaPago", GetType(String))
        DtParametros.Columns.Add("TipoEgreso", GetType(String))
        DtParametros.Columns.Add("Grupo", GetType(String))
        DtParametros.Columns.Add("CuadroTasa", GetType(String))
        DtParametros.Columns.Add("ConceptoTasa", GetType(String))
        DtParametros.Columns.Add("EstadoEgreso", GetType(String))
        DtParametros.Columns.Add("RangoFechaEstado", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))

        Dim empresa As String = Nothing
        Dim litigante As String = Nothing
        Dim row As DataRow = DtParametros.NewRow()

        row("TipoExpediente") = Me.ddlTipoExpediente_E.SelectedItem.Text
        row("NroExpediente") = Me.txtNroExpediente_E.Text.Trim
        row("Asunto") = Me.ddlAsunto_E.SelectedItem.Text.Trim

        If Me.rbDemandado_E.Checked = True Then
            litigante = Me.rbDemandado_E.Text
        Else
            litigante = Me.rbDemandante_E.Text
        End If
        row("Litigante") = litigante

        empresa = HelperWeb.CadenaConcatenada(Me.listEmpresa_E, ",")
        If empresa Is Nothing Then empresa = "-Todos-"
        row("Empresa") = empresa

        row("Asesor") = Me.ddlAsesor_E.SelectedItem.Text
        row("Modalidad") = Me.ddlModalidad_E.SelectedItem.Text
        row("ViaPago") = Me.ddlViaPago_E.SelectedItem.Text
        row("TipoEgreso") = Me.ddlTipoEgreso_E.SelectedItem.Text
        row("Grupo") = Me.ddlGrupo_E.SelectedItem.Text
        row("CuadroTasa") = Me.ddlCuadroTasa_E.SelectedItem.Text
        row("ConceptoTasa") = Me.ddlConceptoTasa_E.SelectedItem.Text
        row("EstadoEgreso") = Me.ddlEstadoEgreso_E.SelectedItem.Text

        row("RangoFechaEstado") = FormatCadenaFecha()
        row("Moneda") = Me.ddlMoneda_E.SelectedItem.Text

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function CargarParametros_Egreso_PagoFijo() As DataTable
        Dim DtParametros As New DataTable("DtEgresos_PagoFijo_DtParametro")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("PeriodoRegistro", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        Dim asesor As String = Nothing

        row("TipoExpediente") = Me.ddlTipoExpediente_E.SelectedItem.Text
        row("PeriodoRegistro") = ""
        asesor = HelperWeb.CadenaConcatenada(Me.listAsesor_EP, ",")
        If asesor Is Nothing Then asesor = "-Todos-"
        row("Asesor") = asesor

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function FormatCadenaFecha() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicio_E.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicio_E.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaInicio_E.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFin_E.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

    'Private Sub Limpiar_Egresos()
    '    Me.txtNroExpediente_E.Text = ConstantesWeb.VACIO.ToString
    '    Me.ddlEmpresa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.listEmpresa_E.Items.Clear()
    '    Me.ddlAsesor_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlModalidad_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlViaPago_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlTipoEgreso_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlEstadoEgreso_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlGrupo_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlCuadroTasa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString
    '    Me.ddlConceptoTasa_E.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString

    'End Sub


#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

End Class


