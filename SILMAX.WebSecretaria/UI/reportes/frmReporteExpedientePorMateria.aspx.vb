Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms


Partial Class UI_reportes_frmReporteExpedientePorMateria
    Inherits System.Web.UI.Page

#Region "Constantes - Variables"
    'Standar
    Private Shared dFechaActoProcesalInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaActoProcesalFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaNotificacionInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaNotificacionFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaDigitacionInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaDigitacionFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaIngresoEntidadInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaIngresoEntidadFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaEncargoInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaEncargofin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaCeseInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaCeseFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaSiniestroInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaSiniestroFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
    Private Shared dFechaRegistraInicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
    Private Shared dFechaRegistraFin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())

#End Region

#Region "Métodos Públicos"
    'Public Sub CargarFiltros(ByVal piIdAreaGestion As Integer)
    '    Me.hiIdAreaGestion.Value = piIdAreaGestion.ToString

    'End Sub
#End Region

#Region "IPaginaBase"

    Public Sub HistorialWebIrPaginaSiguiente()

    End Sub

    Public Sub HistorialWebRestablecerPagina()

    End Sub

    Public Sub LlenarCombos()
        Me.LlenarAreaGestion()        
        Me.LlenarDepartamento()
        Me.LlenarProvincia()
        Me.LlenarEstadoExpediente()
        'Me.LlenarAsunto_TipoSiniestro()
        'Me.LlenarInstancia()
        'Me.LlenarPretensionDelito()
        Me.LlenarAreaTraslado()
        Me.LlenarComboTipoDemandante()
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
        HelperWeb.ComboAddItemTodos(Me.ddlInstancia)
        HelperWeb.ComboAddItemTodos(Me.ddlPretensionDelito)
        HelperWeb.ComboAddItemTodos(Me.ddlPretensionDelito)

    End Sub

    Public Sub LlenarDatos()
        'Me.calFechaInicio.SelectedValue = "01/01/2008"
        'Me.calFechaFin.SelectedValue = "31/12/2008"
    End Sub

    Public Sub LlenarGrilla()

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String)

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)

    End Sub

    Public Sub LlenarJScript()


    End Sub

    Public Sub RegistrarJScript()

    End Sub

    Public Function ValidarFiltros() As Boolean
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedIndex)
        Dim iIdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)       

        Select Case iIdAreaGestion
            Case 1
                Select Case iIdAreaGestionTipoExpediente
                    Case 1
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        If Me.calInicioFechaNotificacionCivil.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionCivil.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionCivil.SelectedDate.Date < Me.calInicioFechaNotificacionCivil.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        If Me.calInicioFechaIngresoCivil.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaIngresoCivil.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If

                        End If

                        If Me.calInicioFechaIngresoCivil.SelectedValue.HasValue = True AndAlso Me.calFinFechaIngresoCivil.SelectedValue.HasValue = True Then
                            If Me.calFinFechaIngresoCivil.SelectedDate.Date < Me.calInicioFechaIngresoCivil.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        If Me.calInicioFechaEncargoCivil.SelectedValue.HasValue = True AndAlso Me.calFinFechaENcargoCivil.SelectedValue.HasValue = True Then
                            If Me.calFinFechaENcargoCivil.SelectedDate.Date < Me.calInicioFechaEncargoCivil.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                    Case 2, 3, 4, 5
                        If Me.calInicioFechaEncargoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaEncargoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaEncargoProcesal.SelectedDate.Date < Me.calInicioFechaEncargoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        If Me.calInicioFechaSiniestroProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaSiniestroProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaSiniestroProcesal.SelectedDate.Date < Me.calInicioFechaSiniestroProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If


                End Select

            Case 2
                Select Case Me.ddlMateria.SelectedIndex
                    Case 1, 2, 3
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaIngresoEntidadCoactivo.SelectedDate.Date < Me.calInicioFechaIngresoEntidadCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionCoactivo.SelectedDate.Date < Me.calInicioFechaNotificacionCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoCoactivo.SelectedDate.Date < Me.calInicioFechaArchivamientoCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                    Case 4

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaNotificacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionLaboral.SelectedDate.Date < Me.calInicioFechaNotificacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoLaboral.SelectedDate.Date < Me.calInicioFechaArchivamientoLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaDigitacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaDigitacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaDigitacionLaboral.SelectedDate.Date < Me.calInicioFechaDigitacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaCeseLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaCeseLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaCeseLaboral.SelectedDate.Date < Me.calInicioFechaCeseLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                End Select
            Case 3
                Select Case Me.ddlMateria.SelectedIndex
                    Case 1
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        If Me.calInicioFechaEncargoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaEncargoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaEncargoProcesal.SelectedDate.Date < Me.calInicioFechaEncargoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaSiniestroProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaSiniestroProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaSiniestroProcesal.SelectedDate.Date < Me.calInicioFechaSiniestroProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                End Select
            Case 4
                Select Case Me.ddlMateria.SelectedIndex
                    Case 1, 2
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaIngresoEntidadCoactivo.SelectedDate.Date < Me.calInicioFechaIngresoEntidadCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionCoactivo.SelectedDate.Date < Me.calInicioFechaNotificacionCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoCoactivo.SelectedDate.Date < Me.calInicioFechaArchivamientoCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                    Case 3
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaNotificacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionLaboral.SelectedDate.Date < Me.calInicioFechaNotificacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoLaboral.SelectedDate.Date < Me.calInicioFechaArchivamientoLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaDigitacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaDigitacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaDigitacionLaboral.SelectedDate.Date < Me.calInicioFechaDigitacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaCeseLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaCeseLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaCeseLaboral.SelectedDate.Date < Me.calInicioFechaCeseLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                End Select
            Case 5
                Select Case Me.ddlMateria.SelectedIndex
                    Case 1
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaIngresoEntidadCoactivo.SelectedDate.Date < Me.calInicioFechaIngresoEntidadCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionCoactivo.SelectedDate.Date < Me.calInicioFechaNotificacionCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoCoactivo.SelectedDate.Date < Me.calInicioFechaArchivamientoCoactivo.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If
                    Case 2
                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue = True AndAlso Me.calFinFechaActoProcesal.SelectedValue.HasValue = True Then
                            If Me.calFinFechaActoProcesal.SelectedDate.Date < Me.calInicioFechaActoProcesal.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaNotificacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaNotificacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaNotificacionLaboral.SelectedDate.Date < Me.calInicioFechaNotificacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaArchivamientoLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaArchivamientoLaboral.SelectedDate.Date < Me.calInicioFechaArchivamientoLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaDigitacionLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaDigitacionLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaDigitacionLaboral.SelectedDate.Date < Me.calInicioFechaDigitacionLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If
                        End If

                        '*
                        If Me.calInicioFechaCeseLaboral.SelectedValue.HasValue = True AndAlso Me.calFinFechaCeseLaboral.SelectedValue.HasValue = True Then
                            If Me.calFinFechaCeseLaboral.SelectedDate.Date < Me.calInicioFechaCeseLaboral.SelectedDate.Date Then
                                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                                Return False
                            End If                            
                        End If

                End Select
        End Select

        Return True

    End Function

    Public Sub ConfigurarAccesoControles()

    End Sub

    Public Sub HacerControlComandoNetAjax()

    End Sub

#End Region

#Region "Metodos Privados"
    Private Function ConstruirCampos() As String
        Dim i As Integer
        Dim sBuilder As New StringBuilder

        For i = 0 To Me.cblCamposMateria.Items.Count - 1
            If Me.cblCamposMateria.Items(i).Selected = True Then
                sBuilder.Append(Me.cblCamposMateria.Items(i).Value)
                sBuilder.Append(",")

            End If
        Next
        If sBuilder.Length = 0 Then
            NetAjax.JsMensajeAlert(Me.Page, "seleccione al menos un campo.")
            Return ""
        Else
            sBuilder.Remove(sBuilder.Length - 1, 1)
            Return sBuilder.ToString()

        End If

    End Function

    Private Sub LlenarComboTipoDemandante()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim Dt As DataTable = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa, -1, Nothing)

        Me.ddlNombre.DataSource = Dt
        Me.ddlNombre.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
        Me.ddlNombre.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlNombre.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlNombre)
    End Sub

    Private Sub LlenarDepartamento()
        HelperWeb.LlenarDepartamento(Me.ddlDepartamento, ConstantesWeb.VACIO.ToString())

    End Sub

    Private Sub LlenarProvincia()
        Dim vIdDepartamento As String = Me.ddlDepartamento.SelectedValue
        HelperWeb.LlenarProvincia(Me.ddlProvincia, vIdDepartamento)

    End Sub

    Private Sub LlenarAsunto_TipoSiniestro()
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Private Sub LlenarPretensionDelito()
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Pretension.Listar(iIdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlPretensionDelito, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlPretensionDelito)

    End Sub

    Private Sub LlenarInstancia()
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia.Listar(iIdAreaGestion_TipoExpediente)

        If Not Dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlInstancia, Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), Dt)
        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlInstancia)
    End Sub

    Private Sub LlenarAsesor()
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim Dt As DataTable = oBeAsesor_AreaGestion_TipoExpediente.Listar(-1, IdAreaGestion_TipoExpediente, -1)

        If Not Dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlAsesor, Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString(), Enumeradores.colAsesor.asesc_vNombreAsesor.ToString(), Dt)
        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)
    End Sub

    Private Sub LlenarViaProcedimental(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        Dim oBeAreaGestion_TipoExpediente_ViaProcedimental As New BeAreaGestion_TipoExpediente_ViaProcedimental
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ViaProcedimental.Listar(iIdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(pDropDownList, Enumeradores.colAreaGestion_TipoExpediente_ViaProcedimental.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LlenarResultadoProcesal(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        Dim oBeAreaGestion_TipoExpediente_ResultadoProcesal As New BeAreaGestion_TipoExpediente_ResultadoProcesal
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))

        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ResultadoProcesal.Listar(iIdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(pDropDownList, Enumeradores.colAreagestion_Tipoexpediente_Resultadoprocesal.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LlenarAreaTraslado()
        HelperWeb.LlenarComboTablaTablas(Me.ddlAreaTraslado, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Area_Traslado))
        HelperWeb.ComboAddItemTodos(Me.ddlAreaTraslado)

    End Sub

    Private Sub LlenarFormaFinalizacion(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        Dim oBeAreaGestion_TipoExpediente_FormaFinalizacion As New BeAreaGestion_TipoExpediente_FormaFinalizacion
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_FormaFinalizacion.Listar(iIdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(pDropDownList, Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LlenarEstadoExpediente()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoExpediente, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente))
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoExpediente)

    End Sub

    Private Sub LlenarCompetencia()
        Dim idAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)        
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")        
        Dim idTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim oCBeCompetencia As New BeCompetencia
        Dim dt As New DataTable

        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(idTipoExpediente, idAreaGestion)
        Me.btlLitigantes.Items.Clear()
        Me.btlLitigantes.DataSource = dt
        Me.btlLitigantes.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.btlLitigantes.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()
        Me.btlLitigantes.DataBind()

        Me.btlLitigantes.Items(0).Selected = True
        HelperWeb.ComboAddItemTodos(Me.btlLitigantes)
    End Sub

    Private Sub LlenarAreaGestionTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As BeAreaGestion_TipoExpediente
        oBeAreaGestion_TipoExpediente = New BeAreaGestion_TipoExpediente
        Dim iIdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
        Dim dt As DataTable = Nothing

        dt = oBeAreaGestion_TipoExpediente.Listar(iIdAreaGestion, ConstantesWeb.VACIO.ToString())
        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlMateria, "vCodigoTipoExpediente", Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)

        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlMateria)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)

    End Sub

    Private Sub LlenarAreaGestion()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)

        HelperWeb.ComboAddItemSeleccionar(Me.ddlMateria)
    End Sub

    Private Sub ConfigurarFiltros(ByVal iIdTipoExpediente As Integer, ByVal iIdAreaGestion As Integer)        
        Select Case iIdAreaGestion
            Case 1
                Select Case iIdTipoExpediente
                    Case 1
                        Me.filaFiltrosCivil.Visible = True
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCivil()
                    Case 5, 6, 7, 8
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = True
                End Select
            Case 2
                Select Case iIdTipoExpediente
                    Case 4, 1, 10
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = True
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCoactivo()
                    Case 3
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = True
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosLaboral()
                End Select
            Case 3
                Select Case iIdTipoExpediente
                    Case 2
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = True
                End Select
            Case 4
                Select Case iIdTipoExpediente
                    Case 9, 4
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = True
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCoactivo()
                    Case 1
                        Me.filaFiltrosCivil.Visible = True
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCivil()
                End Select
            Case 5
                Select Case iIdTipoExpediente
                    Case 1
                        Me.filaFiltrosCivil.Visible = False
                        Me.filaFiltrosCoactivo.Visible = True
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCoactivo()
                    Case 4, 8
                        Me.filaFiltrosCivil.Visible = True
                        Me.filaFiltrosCoactivo.Visible = False
                        Me.filaFiltrosLaboral.Visible = False
                        Me.filaOtrosFiltros.Visible = False
                        Me.ConfigurarCombosCivil()
                End Select
        End Select
    End Sub

    Private Sub LimpiarFilros()
        Me.ddlAcumulacionCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAcumulacionLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAdministrativosAsociadosCoactivo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAreaGestion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAreaTraslado.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlDepartamento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlDmteActivoLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlDmteEmpresaLaboraLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlEstadoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlDmteSindicatoLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFlagPrescripcionCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFlagPrescripcionLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFormaFinalizacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFormaFinalizacionCoactivo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFornaFinalizacionCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlInstancia.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()        
        Me.ddlMateria.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlNombre.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlPretensionDelito.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlProvincia.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlRelevanciaCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlRelevanciaLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlResultadoProcesal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlResultadoProcesalCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlResultadoProcesalCoactivo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlResultadoProcesalLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlViaProcedimental.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlViaProcedimentalCivil.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlViaProcedimentalLaboral.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.nbDesdeMontoPretendidoCivil.Text = ConstantesWeb.VACIO.ToString()
        Me.nbDesdeMontoPretendidoCoactivo.Text = ConstantesWeb.VACIO.ToString()
        Me.nbDesdeMontoSentenciadoCoactivo.Text = ConstantesWeb.VACIO.ToString()
        Me.nbHastaMontoPretendidoCivil.Text = ConstantesWeb.VACIO.ToString()
        Me.nbHastaMontoPretendidoCoactivo.Text = ConstantesWeb.VACIO.ToString()
        Me.nbHastaMontoSentenciadoCoactivo.Text = ConstantesWeb.VACIO.ToString()
        Me.nbJuzgadoActualNroCivil.Text = ConstantesWeb.VACIO.ToString()
        Me.nbJuzgadoActualNroLaboral.Text = ConstantesWeb.VACIO.ToString()
        Me.nbJuzgadoOrigenNroCivil.Text = ConstantesWeb.VACIO.ToString()
        Me.nbJuzgadoOrigenNroLaboral.Text = ConstantesWeb.VACIO.ToString()
        Me.nbMontoPretendidoLaboral.Text = ConstantesWeb.VACIO.ToString()
        Me.calFinFechaActoProcesal.Clear()
        Me.calFinFechaDigitacionCivil.Clear()
        Me.calFinFechaArchivamientoCoactivo.Clear()
        Me.calFinFechaArchivamientoLaboral.Clear()
        Me.calFinFechaCeseLaboral.Clear()
        Me.calFinFechaIngresoCivil.Clear()
        Me.calFinFechaDigitacionLaboral.Clear()
        Me.calFinFechaENcargoCivil.Clear()
        Me.calFinFechaEncargoProcesal.Clear()
        Me.calFinFechaIngresoEntidadCoactivo.Clear()
        Me.calFinFechaNotificacionCivil.Clear()
        Me.calFinFechaNotificacionCoactivo.Clear()
        Me.calFinFechaNotificacionLaboral.Clear()
        Me.calFinFechaSiniestroProcesal.Clear()
        Me.calInicioFechaActoProcesal.Clear()
        Me.calInicioFechaIngresoCivil.Clear()
        Me.calInicioFechaArchivamientoCoactivo.Clear()
        Me.calInicioFechaArchivamientoLaboral.Clear()
        Me.calInicioFechaCeseLaboral.Clear()
        Me.calInicioFechaIngresoCivil.Clear()
        Me.calInicioFechaDigitacionCivil.Clear()
        Me.calInicioFechaDigitacionLaboral.Clear()
        Me.calInicioFechaEncargoCivil.Clear()
        Me.calInicioFechaEncargoProcesal.Clear()
        Me.calInicioFechaIngresoEntidadCoactivo.Clear()
        Me.calInicioFechaNotificacionCivil.Clear()
        Me.calInicioFechaNotificacionCoactivo.Clear()
        Me.calInicioFechaNotificacionLaboral.Clear()
        Me.calInicioFechaSiniestroProcesal.Clear()

    End Sub

    Private Sub ConfigurarCombosCivil()
        Me.LlenarViaProcedimental(Me.ddlViaProcedimentalCivil)
        Me.LLenarFlagPrescripcion(Me.ddlFlagPrescripcionCivil)
        Me.LlenarResultadoProcesal(Me.ddlResultadoProcesalCivil)
        Me.LlenarFormaFinalizacion(Me.ddlFornaFinalizacionCivil)
        Me.LLenarAcumulacion(Me.ddlAcumulacionCivil)
        Me.LlenarRelevancia(Me.ddlRelevanciaCivil)

    End Sub

    Private Sub ConfigurarCombosLaboral()
        Me.LlenarViaProcedimental(Me.ddlViaProcedimentalLaboral)
        Me.LLenarFlagPrescripcion(Me.ddlFlagPrescripcionLaboral)
        Me.LlenarDmteSindicato(Me.ddlDmteSindicatoLaboral)
        Me.LlenarEmpresasGrupo(Me.ddlDmteEmpresaLaboraLaboral)
        Me.LlenarResultadoProcesal(Me.ddlResultadoProcesalLaboral)
        Me.LlenarFormaFinalizacion(Me.ddlFormaFinalizacionLaboral)
        Me.LLenarAcumulacion(Me.ddlAcumulacionLaboral)
        Me.LlenarRelevancia(Me.ddlRelevanciaLaboral)
        Me.LlenarDmteActivo(Me.ddlDmteActivoLaboral)

    End Sub
    Private Sub LlenarRelevancia(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.LlenarComboTablaTablas(pDropDownList, Enumeradores.Cabecera_Tabla_Tablas.Relevancia)
        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LLenarAcumulacion(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.ComboValidacionSiNo(pDropDownList)
        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub
    Private Sub LLenarFlagPrescripcion(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.ComboValidacionSiNo(pDropDownList)
        HelperWeb.ComboAddItemTodos(pDropDownList)

    End Sub
    Private Sub LlenarEmpresasGrupo(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(pDropDownList, Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString(), Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LlenarDmteSindicato(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.ComboValidacionSiNo(pDropDownList)
        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub
    Private Sub LlenarDmteActivo(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.ComboValidacionSiNo(pDropDownList)
        HelperWeb.ComboAddItemTodos(pDropDownList)
    End Sub

    Private Sub LlenarAdministrativosAsociados(ByVal pDropDownList As System.Web.UI.WebControls.DropDownList)
        HelperWeb.ComboValidacionSiNo(pDropDownList)
        HelperWeb.ComboAddItemTodos(pDropDownList)

    End Sub
    Private Sub ConfigurarCombosCoactivo()
        Me.LlenarAdministrativosAsociados(Me.ddlAdministrativosAsociadosCoactivo)
        Me.LlenarResultadoProcesal(Me.ddlResultadoProcesalCoactivo)
        Me.LlenarFormaFinalizacion(Me.ddlFormaFinalizacionCoactivo)

    End Sub

    Private Sub LlenarCamposExpediente()
        Dim oBeAreaGestion_TipoExpediente_CamposReporte As New BeAreaGestion_TipoExpediente_CamposReporte
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iLongitud As Integer = Me.ddlMateria.SelectedValue.Trim.Length - iPosInicial
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(iPosInicial, iLongitud))

        'Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(1, 1))
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_CamposReporte.Listar(iIdAreaGestionTipoExpediente)

        If iIdAreaGestionTipoExpediente = -1 Then Me.cblCamposMateria.Visible = False

        Me.cblCamposMateria.Items.Clear()
        If Not dt Is Nothing Then
            Me.cblCamposMateria.DataSource = dt                                                          'atcrc_iIdAreaGestion_TipoExpediente_CamposReporte
            Me.cblCamposMateria.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_CamposReporte.tablc_iIdCodigoCampoReporte.ToString()
            Me.cblCamposMateria.DataTextField = "VDESCRIPCION"
            Me.cblCamposMateria.DataBind()
            Me.cblCamposMateria.Visible = True
        End If

    End Sub

    Private Function ListarDatos() As DataTable
        Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
        Dim iLongitud As Integer = Me.ddlMateria.SelectedValue.Trim.Length - iPosInicial
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(0, iPosInicial - 1))
        Dim iIdTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(iPosInicial, iLongitud))
        Dim iIdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)

        Dim sIdDepartamento As String = ConstantesWeb.VACIO.ToString()
        Dim sIdProvincia As String = ConstantesWeb.VACIO.ToString()
        Dim iIdPretensionDelito As Integer = -1
        Dim iIdAsunto As Integer = -1
        Dim iIdEstadoExpediente As Integer = -1
        Dim iIdInstancia As Integer = -1
        Dim iIdAsesor As Integer = -1
        Dim iIdLitigante As Integer = -1
        Dim iIdViaProcedimental As Integer = -1
        Dim iIdFlagPrescripcion As Integer = -1
        Dim iIdResultadoProcesal As Integer = -1
        Dim iIdAcumulacion As Integer = -1
        Dim iIdRelevancia As Integer = -1
        Dim iIdAreaTraslado As Integer = -1
        Dim iIdFormaFinalizacion As Integer = -1
        Dim iIdAdministrativosAsociados As Integer = -1
        Dim iIdDmteSindicato As Integer = -1
        Dim iIdDmteEmpresa As Integer = -1
        Dim iIdDmteActivo As Integer = -1

        If Me.ddlPretensionDelito.SelectedValue <> "-1" Then iIdPretensionDelito = Convert.ToInt32(Me.ddlPretensionDelito.SelectedValue)
        If Me.ddlAsunto.SelectedValue <> "-1" Then iIdAsunto = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Me.ddlEstadoExpediente.SelectedValue <> "-1" Then iIdEstadoExpediente = Convert.ToInt32(Me.ddlEstadoExpediente.SelectedValue)
        If Me.ddlInstancia.SelectedValue <> "-1" Then iIdInstancia = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
        If Me.ddlAsesor.SelectedValue <> "-1" Then iIdAsesor = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        If Me.btlLitigantes.SelectedValue <> "-1" Then iIdLitigante = Convert.ToInt32(Me.btlLitigantes.SelectedValue)

        Dim nMontoPretendidoDesde, nMontoPretendidoHasta As Decimal
        Dim nMontoSentenciadoDesde, nMontoSentenciadoHasta As Decimal

        If Me.ddlDepartamento.SelectedValue <> "-1" Then
            sIdDepartamento = Me.ddlDepartamento.SelectedValue
        Else
            sIdDepartamento = "1"
        End If

        If Me.ddlProvincia.SelectedValue <> "-1" Then
            sIdProvincia = Me.ddlProvincia.SelectedValue
        Else
            sIdProvincia = "1"
        End If

        Dim dt As DataTable = Nothing

        Dim sSeleccionado As String = Me.ConstruirCampos()
        Dim oBeReportePorMateria As New BeReportePorMateria

        Select Case iIdAreaGestion
            Case 1
                Select Case iIdTipoExpediente
                    Case 1
                        If Me.ddlRelevanciaCivil.SelectedValue <> "-1" Then iIdRelevancia = Convert.ToInt32(Me.ddlRelevanciaCivil.SelectedValue)
                        If Me.ddlAcumulacionCivil.SelectedValue <> "-1" Then iIdAcumulacion = Convert.ToInt32(Me.ddlAcumulacionCivil.SelectedIndex)
                        If Me.ddlViaProcedimentalCivil.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimentalCivil.SelectedValue)
                        If Me.ddlFlagPrescripcionCivil.SelectedValue <> "-1" Then iIdFlagPrescripcion = Convert.ToInt32(Me.ddlFlagPrescripcionCivil.SelectedIndex)
                        If Me.ddlResultadoProcesalCivil.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCivil.SelectedValue)
                        If Me.ddlFornaFinalizacionCivil.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFornaFinalizacionCivil.SelectedValue)
                        'If Me.ddlAcumulacionCivil.SelectedValue <> "-1" Then iIdAcumulacion = Convert.ToInt32(Me.ddlAcumulacionCivil.SelectedValue)
                        If Me.ddlRelevanciaCivil.SelectedValue <> "-1" Then iIdRelevancia = Convert.ToInt32(Me.ddlRelevanciaCivil.SelectedValue)
                        If Me.nbDesdeMontoPretendidoCivil.Text.Trim().Length <> 0 Then nMontoPretendidoDesde = Convert.ToDecimal(Me.nbDesdeMontoPretendidoCivil.Text)
                        If Me.nbHastaMontoPretendidoCivil.Text.Trim().Length <> 0 Then nMontoPretendidoHasta = Convert.ToDecimal(Me.nbHastaMontoPretendidoCivil.Text)

                        '*
                        If Me.nbDesdeMontoPretendidoCivil.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoDesde = Me.nbDesdeMontoPretendidoCivil.Text.Trim
                        Else
                            nMontoPretendidoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCivil.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoHasta = Me.nbHastaMontoPretendidoCivil.Text.Trim
                        Else
                            nMontoPretendidoHasta = 0
                        End If

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*                            
                        If Me.calInicioFechaNotificacionCivil.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionCivil.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaDigitacionCivil.SelectedValue.HasValue Then
                            dFechaDigitacionInicio = Me.calInicioFechaDigitacionCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaDigitacionCivil.SelectedValue.HasValue Then
                            dFechaDigitacionFin = Me.calFinFechaDigitacionCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaIngresoCivil.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaIngresoCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaIngresoCivil.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaIngresoCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaEncargoCivil.SelectedValue.HasValue Then
                            dFechaEncargoInicio = Me.calInicioFechaEncargoCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaENcargoCivil.SelectedValue.HasValue Then
                            dFechaEncargofin = Me.calFinFechaENcargoCivil.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaCivil(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaNotificacionInicio, dFechaNotificacionFin, dFechaIngresoEntidadInicio, dFechaIngresoEntidadFin, dFechaEncargoInicio, dFechaEncargofin, iIdViaProcedimental, iIdResultadoProcesal, iIdFormaFinalizacion, iIdAcumulacion, nMontoPretendidoDesde, nMontoPretendidoHasta, iIdRelevancia, iIdFlagPrescripcion)

                    Case 5, 6, 7, 8   ''''2, 3, 4, 5
                        If Me.ddlViaProcedimental.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimental.SelectedValue)
                        If Me.ddlResultadoProcesal.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesal.SelectedValue)
                        If Me.ddlAreaTraslado.SelectedValue <> "-1" Then iIdAreaTraslado = Convert.ToInt32(Me.ddlAreaTraslado.SelectedValue)
                        If Me.ddlFormaFinalizacion.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacion.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaEncargoProcesal.SelectedValue.HasValue Then
                            dFechaEncargoInicio = Me.calInicioFechaEncargoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaEncargoProcesal.SelectedValue.HasValue Then
                            dFechaEncargofin = Me.calFinFechaEncargoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaSiniestroProcesal.SelectedValue.HasValue Then
                            dFechaSiniestroInicio = Me.calInicioFechaSiniestroProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaSiniestroProcesal.SelectedValue.HasValue Then
                            dFechaSiniestroFin = Me.calFinFechaSiniestroProcesal.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaDañosAlaPlanta(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaEncargoInicio, dFechaEncargofin, dFechaSiniestroInicio, dFechaSiniestroFin, iIdViaProcedimental, iIdResultadoProcesal, iIdAreaTraslado, iIdFormaFinalizacion)

                End Select
            Case 2
                Select Case iIdTipoExpediente
                    Case 4, 1, 10   ''''1, 2, 3
                        If Me.ddlAdministrativosAsociadosCoactivo.SelectedValue <> "-1" Then iIdAdministrativosAsociados = Convert.ToInt32(Me.ddlAdministrativosAsociadosCoactivo.SelectedValue)
                        If Me.ddlResultadoProcesalCoactivo.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCoactivo.SelectedValue)
                        If Me.ddlFormaFinalizacionCoactivo.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacionCoactivo.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.nbDesdeMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoDesde = Me.nbDesdeMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoPretendidoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoHasta = Me.nbHastaMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoPretendidoHasta = 0
                        End If

                        '*
                        If Me.nbDesdeMontoSentenciadoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoSentenciadoDesde = Me.nbDesdeMontoSentenciadoCoactivo.Text.Trim
                        Else
                            nMontoSentenciadoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoSentenciadoHasta = Me.nbHastaMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoSentenciadoHasta = 0
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaAdministrativo(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, iIdResultadoProcesal, iIdFormaFinalizacion, dFechaNotificacionInicio, dFechaNotificacionFin, nMontoPretendidoDesde, nMontoPretendidoHasta, nMontoSentenciadoDesde, nMontoSentenciadoHasta, dFechaRegistraInicio, dFechaRegistraFin)

                    Case 3  ''4 ''--LABORAL
                        If Me.ddlViaProcedimentalLaboral.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimentalLaboral.SelectedValue)
                        If Me.ddlFlagPrescripcionLaboral.SelectedValue <> "-1" Then iIdFlagPrescripcion = Convert.ToInt32(Me.ddlFlagPrescripcionLaboral.SelectedValue)
                        If Me.ddlDmteSindicatoLaboral.SelectedValue <> "-1" Then iIdDmteSindicato = Convert.ToInt32(Me.ddlDmteSindicatoLaboral.SelectedValue)
                        If Me.ddlDmteEmpresaLaboraLaboral.SelectedValue <> "-1" Then iIdDmteEmpresa = Convert.ToInt32(Me.ddlDmteEmpresaLaboraLaboral.SelectedValue)
                        If Me.ddlResultadoProcesalLaboral.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalLaboral.SelectedValue)
                        If Me.ddlFormaFinalizacionLaboral.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacionLaboral.SelectedValue)
                        If Me.ddlAcumulacionLaboral.SelectedValue <> "-1" Then iIdAcumulacion = Convert.ToInt32(Me.ddlAcumulacionLaboral.SelectedValue)
                        If Me.ddlRelevanciaLaboral.SelectedValue <> "-1" Then iIdRelevancia = Convert.ToInt32(Me.ddlRelevanciaLaboral.SelectedValue)
                        If Me.ddlDmteActivoLaboral.SelectedValue <> "-1" Then iIdDmteActivo = Convert.ToInt32(Me.ddlDmteActivoLaboral.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaNotificacionLaboral.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionLaboral.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoLaboral.SelectedValue.HasValue Then
                            dFechaDigitacionInicio = Me.calInicioFechaArchivamientoLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaArchivamientoLaboral.SelectedValue.HasValue Then
                            dFechaDigitacionFin = Me.calFinFechaArchivamientoLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaDigitacionLaboral.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaDigitacionLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaDigitacionLaboral.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaDigitacionLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaCeseLaboral.SelectedValue.HasValue Then
                            dFechaCeseInicio = Me.calInicioFechaCeseLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaCeseLaboral.SelectedValue.HasValue Then
                            dFechaCeseFin = Me.calFinFechaCeseLaboral.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaLaboral(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaNotificacionInicio, dFechaNotificacionFin, dFechaIngresoEntidadInicio, dFechaIngresoEntidadFin, iIdViaProcedimental, iIdResultadoProcesal, iIdFormaFinalizacion, iIdAcumulacion, nMontoPretendidoDesde, nMontoPretendidoHasta, iIdRelevancia, iIdFlagPrescripcion, iIdDmteSindicato, dFechaCeseInicio, dFechaCeseFin, iIdDmteEmpresa, iIdDmteActivo)
                End Select
            Case 3
                Select Case iIdTipoExpediente
                    Case 2
                        If Me.ddlViaProcedimental.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimental.SelectedValue)
                        If Me.ddlResultadoProcesal.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesal.SelectedValue)
                        If Me.ddlAreaTraslado.SelectedValue <> "-1" Then iIdAreaTraslado = Convert.ToInt32(Me.ddlAreaTraslado.SelectedValue)
                        If Me.ddlFormaFinalizacion.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacion.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaEncargoProcesal.SelectedValue.HasValue Then
                            dFechaEncargoInicio = Me.calInicioFechaEncargoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaEncargoProcesal.SelectedValue.HasValue Then
                            dFechaEncargofin = Me.calFinFechaEncargoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaSiniestroProcesal.SelectedValue.HasValue Then
                            dFechaSiniestroInicio = Me.calInicioFechaSiniestroProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaSiniestroProcesal.SelectedValue.HasValue Then
                            dFechaSiniestroFin = Me.calFinFechaSiniestroProcesal.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaPenal(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaEncargoInicio, dFechaEncargofin, dFechaIngresoEntidadInicio, dFechaIngresoEntidadFin, iIdViaProcedimental, iIdResultadoProcesal, iIdFormaFinalizacion, iIdAreaTraslado)

                End Select
            Case 4
                Select Case iIdTipoExpediente
                    Case 9, 4 '''''1, 2
                        If Me.ddlAdministrativosAsociadosCoactivo.SelectedValue <> "-1" Then iIdAdministrativosAsociados = Convert.ToInt32(Me.ddlAdministrativosAsociadosCoactivo.SelectedValue)
                        If Me.ddlResultadoProcesalCoactivo.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCoactivo.SelectedValue)
                        If Me.ddlFormaFinalizacionCoactivo.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacionCoactivo.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaAdministrativo(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, iIdResultadoProcesal, iIdFormaFinalizacion, dFechaNotificacionInicio, dFechaNotificacionFin, nMontoPretendidoDesde, nMontoPretendidoHasta, nMontoSentenciadoDesde, nMontoSentenciadoHasta, dFechaRegistraInicio, dFechaRegistraFin)

                    Case 1 '''''3
                        If Me.ddlViaProcedimentalCivil.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimentalCivil.SelectedValue)
                        If Me.ddlFlagPrescripcionCivil.SelectedValue <> "-1" Then iIdFlagPrescripcion = Convert.ToInt32(Me.ddlFlagPrescripcionCivil.SelectedValue)
                        If Me.ddlResultadoProcesalCivil.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCivil.SelectedValue)
                        If Me.ddlFornaFinalizacionCivil.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFornaFinalizacionCivil.SelectedValue)
                        If Me.ddlAcumulacionCivil.SelectedValue <> "-1" Then iIdAcumulacion = Convert.ToInt32(Me.ddlAcumulacionCivil.SelectedValue)
                        If Me.ddlRelevanciaCivil.SelectedValue <> "-1" Then iIdRelevancia = Convert.ToInt32(Me.ddlRelevanciaCivil.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaNotificacionLaboral.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionLaboral.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoLaboral.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaArchivamientoLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaArchivamientoLaboral.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaArchivamientoLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaDigitacionLaboral.SelectedValue.HasValue Then
                            dFechaDigitacionInicio = Me.calInicioFechaDigitacionLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaDigitacionLaboral.SelectedValue.HasValue Then
                            dFechaDigitacionFin = Me.calFinFechaDigitacionLaboral.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaCeseLaboral.SelectedValue.HasValue Then
                            dFechaCeseInicio = Me.calInicioFechaCeseLaboral.SelectedValue.Value
                        End If

                        If Me.calFinFechaCeseLaboral.SelectedValue.HasValue Then
                            dFechaCeseFin = Me.calFinFechaCeseLaboral.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaCivil(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaNotificacionInicio, dFechaNotificacionFin, dFechaIngresoEntidadInicio, dFechaIngresoEntidadFin, dFechaEncargoInicio, dFechaEncargofin, iIdViaProcedimental, iIdResultadoProcesal, iIdFormaFinalizacion, iIdAcumulacion, nMontoPretendidoDesde, nMontoPretendidoHasta, iIdRelevancia, iIdFlagPrescripcion)

                End Select
            Case 5
                Select Case iIdTipoExpediente
                    Case 1
                        If Me.ddlAdministrativosAsociadosCoactivo.SelectedValue <> "-1" Then iIdAdministrativosAsociados = Convert.ToInt32(Me.ddlAdministrativosAsociadosCoactivo.SelectedValue)
                        If Me.ddlResultadoProcesalCoactivo.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCoactivo.SelectedValue)
                        If Me.ddlFormaFinalizacionCoactivo.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFormaFinalizacionCoactivo.SelectedValue)

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaIngresoEntidadCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        If Me.calFinFechaArchivamientoCoactivo.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCoactivo.SelectedValue.Value
                        End If

                        '*
                        If Me.nbDesdeMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoDesde = Me.nbDesdeMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoPretendidoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoHasta = Me.nbHastaMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoPretendidoHasta = 0
                        End If

                        '*
                        If Me.nbDesdeMontoSentenciadoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoSentenciadoDesde = Me.nbDesdeMontoSentenciadoCoactivo.Text.Trim
                        Else
                            nMontoSentenciadoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCoactivo.Text.Trim.Length() <> 0 Then
                            nMontoSentenciadoHasta = Me.nbHastaMontoPretendidoCoactivo.Text.Trim
                        Else
                            nMontoSentenciadoHasta = 0
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaAdministrativo(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, iIdResultadoProcesal, iIdFormaFinalizacion, dFechaNotificacionInicio, dFechaNotificacionFin, nMontoPretendidoDesde, nMontoPretendidoHasta, nMontoSentenciadoDesde, nMontoSentenciadoHasta, dFechaRegistraInicio, dFechaRegistraFin)

                    Case 4, 8 ''''2, 3
                        If Me.ddlViaProcedimentalCivil.SelectedValue <> "-1" Then iIdViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimentalCivil.SelectedValue)
                        If Me.ddlFlagPrescripcionCivil.SelectedValue <> "-1" Then iIdFlagPrescripcion = Convert.ToInt32(Me.ddlFlagPrescripcionCivil.SelectedValue)
                        If Me.ddlResultadoProcesalCivil.SelectedValue <> "-1" Then iIdResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesalCivil.SelectedValue)
                        If Me.ddlFornaFinalizacionCivil.SelectedValue <> "-1" Then iIdFormaFinalizacion = Convert.ToInt32(Me.ddlFornaFinalizacionCivil.SelectedValue)
                        If Me.ddlAcumulacionCivil.SelectedValue <> "-1" Then iIdAcumulacion = Convert.ToInt32(Me.ddlAcumulacionCivil.SelectedValue)
                        If Me.ddlRelevanciaCivil.SelectedValue <> "-1" Then iIdRelevancia = Convert.ToInt32(Me.ddlRelevanciaCivil.SelectedValue)

                        '*
                        If Me.nbDesdeMontoPretendidoCivil.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoDesde = Me.nbDesdeMontoPretendidoCivil.Text.Trim
                        Else
                            nMontoPretendidoDesde = 0
                        End If

                        If Me.nbHastaMontoPretendidoCivil.Text.Trim.Length() <> 0 Then
                            nMontoPretendidoHasta = Me.nbHastaMontoPretendidoCivil.Text.Trim
                        Else
                            nMontoPretendidoHasta = 0
                        End If

                        '*
                        If Me.calInicioFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalInicio = Me.calInicioFechaActoProcesal.SelectedValue.Value
                        End If

                        If Me.calFinFechaActoProcesal.SelectedValue.HasValue Then
                            dFechaActoProcesalFin = Me.calFinFechaActoProcesal.SelectedValue.Value
                        End If

                        '*                            
                        If Me.calInicioFechaNotificacionCivil.SelectedValue.HasValue Then
                            dFechaNotificacionInicio = Me.calInicioFechaNotificacionCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaNotificacionCivil.SelectedValue.HasValue Then
                            dFechaNotificacionFin = Me.calFinFechaNotificacionCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaDigitacionCivil.SelectedValue.HasValue Then
                            dFechaDigitacionInicio = Me.calInicioFechaDigitacionCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaDigitacionCivil.SelectedValue.HasValue Then
                            dFechaDigitacionFin = Me.calFinFechaDigitacionCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaIngresoCivil.SelectedValue.HasValue Then
                            dFechaIngresoEntidadInicio = Me.calInicioFechaIngresoCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaIngresoCivil.SelectedValue.HasValue Then
                            dFechaIngresoEntidadFin = Me.calFinFechaIngresoCivil.SelectedValue.Value
                        End If

                        '*
                        If Me.calInicioFechaEncargoCivil.SelectedValue.HasValue Then
                            dFechaEncargoInicio = Me.calInicioFechaEncargoCivil.SelectedValue.Value
                        End If

                        If Me.calFinFechaENcargoCivil.SelectedValue.HasValue Then
                            dFechaEncargofin = Me.calFinFechaENcargoCivil.SelectedValue.Value
                        End If

                        dt = oBeReportePorMateria.ListarReporteMateriaCivil(sSeleccionado, iIdAreaGestionTipoExpediente, iIdLitigante, sIdDepartamento, sIdProvincia, iIdPretensionDelito, dFechaActoProcesalInicio, dFechaActoProcesalFin, iIdAsunto, iIdEstadoExpediente, iIdInstancia, iIdAsesor, dFechaNotificacionInicio, dFechaNotificacionFin, dFechaIngresoEntidadInicio, dFechaIngresoEntidadFin, dFechaEncargoInicio, dFechaEncargofin, iIdViaProcedimental, iIdResultadoProcesal, iIdFormaFinalizacion, iIdAcumulacion, nMontoPretendidoDesde, nMontoPretendidoHasta, iIdRelevancia, iIdFlagPrescripcion)

                End Select
        End Select

        Return dt

    End Function

#End Region

#Region "Eventos Formulario"
    Protected Sub ddlAreaGestionTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMateria.SelectedIndexChanged
        Try
            Me.LlenarComboTipoDemandante()
            Me.LlenarCompetencia()
            Me.LlenarAsunto_TipoSiniestro()
            Me.LlenarAsesor()
            Me.LlenarInstancia()
            Me.LlenarPretensionDelito()
            Me.LlenarViaProcedimental(Me.ddlViaProcedimental)
            Me.LlenarResultadoProcesal(Me.ddlResultadoProcesal)
            Me.LlenarFormaFinalizacion(Me.ddlFormaFinalizacion)

            Dim iPosInicial As Integer = InStr(Me.ddlMateria.SelectedValue, "-")
            Dim iLongitud As Integer = Me.ddlMateria.SelectedValue.Trim.Length - iPosInicial
            Dim iIdTipoExpediente As Integer = Convert.ToInt32(Me.ddlMateria.SelectedValue.Substring(iPosInicial, iLongitud))
            Dim iIdAreaGEstion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)

            Me.ConfigurarFiltros(iIdTipoExpediente, iIdAreaGEstion)
            Me.LlenarCamposExpediente()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try            
            If Me.ValidarFiltros() Then
                Dim dt As DataTable = Me.ListarDatos()
                If Not dt Is Nothing Then
                    HelperWeb.ExportarExcelDataTable(Me.Page, dt)
                Else
                    NetAjax.JsMensajeAlert(Me.Page, "No hay retorno de registros")
                End If
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub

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
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion.SelectedIndexChanged
        Me.LlenarAreaGestionTipoExpediente()
        Me.cblCamposMateria.Visible = False

    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Me.LlenarProvincia()

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFilros()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)

        End Try

    End Sub

#End Region

    
End Class
