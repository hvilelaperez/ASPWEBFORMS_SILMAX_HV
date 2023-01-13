Imports System
Imports System.Data
Imports System.Web.UI.WebControls
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteDanosPlanta
    Inherits WebPaginaBase
 

#Region "Constantes"
   
#End Region

    Public Sub ConfigurarAccesoControles()

    End Sub


    Public Sub LlenarJScript()

    End Sub

    Public Sub RegistrarJScript()

    End Sub

#Region "Eventos de Formulario"

    Private Sub CargarModoNuevo()
        Me.FilaMenuTab.Visible = False
        Me.lblTitulo.Text = "AREA CIVIL / EXPEDIENTE DAÑOS A LA PLANTA   -  REGISTRAR NUEVO EXPEDIENTE"
    End Sub
    Private Sub CargarModoModificar()
        Me.FilaMenuTab.Visible = True
        Me.lblTitulo.Text = "AREA CIVIL / EXPEDIENTE DAÑOS A LA PLANTA   -  MANTENIMIENTO DE EXPEDIENTE No. " & Me.Page.Request.Params(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())
    End Sub

    Private Sub CargarModoPagina()
        Dim strModoPagina As String = Convert.ToString(Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA))
        Select Case strModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
        End Select

    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                HelperWeb.ReiniciarSession()
                Me.LlenarJScript()
                Me.CargarModoPagina()
                Dim IdExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
                Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
                If IdAreaGestion_TipoExpediente = 2 Then
                    'Me.TBMenu.Width = 770
                    btnExcepcionesGarantias.Visible = False
                Else
                    'Me.TBMenu.Width = 880
                    btnExcepcionesGarantias.Visible = True
                End If
                Me.UcExpedienteDatosComunesDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente)
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnTABControlSeleccionadoDatosMostrar(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
                                                            btnDatosComunes.Click, btnActosProcesales.Click, btnExcepcionesGarantias.Click, _
                                                            btnHonorariosEspeciales.Click, btnIngresosEgresos.Click, btnMedidasCautelares.Click, _
                                                            btnPretensiones.Click, btnSeguimiento.Click
        Try
            For Each cot As System.Web.UI.Control In Me.pnControlTAB.Controls
                If (System.Type.Equals(cot.GetType(), CType(sender, Button).GetType())) Then
                    Dim btn As Button = CType(cot, Button)
                    Dim btnSelect As Button = CType(sender, Button)

                    'Dim varNombreImagen As String = ConstantesWeb.VACIO.ToString()
                    'varNombreImagen = btn.ID.ToString().Substring(4)

                    'btn.ImageUrl = ConstantesWeb.RutaImagenesTabs.ToString() + varNombreImagen + "_off.jpg"
                    btn.CssClass = "BotonEstandarTabInactivo"
                    If (btn.Equals(btnSelect)) Then
                        ' btnSelect.ImageUrl = ConstantesWeb.RutaImagenesTabs.ToString() + varNombreImagen + "_on.jpg"

                        btnSelect.CssClass = "BotonEstandarTabActivo"
                        Dim index As Integer = Convert.ToInt32(btnSelect.CommandArgument)
                        Me.mvTAB.ActiveViewIndex = index
                        Me.ProcesoTabIndex(index)
                    End If
                End If
            Next
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Private Sub ProcesoTabIndex(ByVal index As Integer)

        Dim IdExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Dim strNumeroExpediente As String = Convert.ToString(Me.Page.Request.Params(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))

        If IdAreaGestion_TipoExpediente = 2 Then
            Select Case index
                Case 0
                    Me.UcExpedienteDatosComunesDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente)
                Case 1
                    Me.UcExpedienteActosProcesalesDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 2
                    Me.ucExpedienteIngresosDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                    Me.UcExpedienteEgresos1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 3
                    Me.ucExpedienteHonorariosEspeciales1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 4
                    Me.UcExpedienteMedidasCautelares1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 5
                    Me.UcExpedientePretension1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 6
                    Me.UcExpedienteSeguimiento1.CargarFormulario(IdExpediente, strNumeroExpediente)
                Case 7
                    Me.UcExpedienteGarantias1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                    Me.UcExpedienteExcepciones1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
            End Select
        Else
            Select Case index
                Case 0
                    Me.UcExpedienteDatosComunesDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente)
                Case 1
                    Me.UcExpedienteActosProcesalesDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 2
                    Me.ucExpedienteIngresosDanosPlanta1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 3
                    Me.ucExpedienteHonorariosEspeciales1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 4
                    Me.UcExpedienteMedidasCautelares1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 5
                    Me.UcExpedientePretension1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                Case 6
                    Me.UcExpedienteSeguimiento1.CargarFormulario(IdExpediente, strNumeroExpediente)
                Case 7
                    Me.UcExpedienteGarantias1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
                    Me.UcExpedienteExcepciones1.CargarFormulario(IdExpediente, IdAreaGestion_TipoExpediente, strNumeroExpediente)
            End Select
        End If
    End Sub


#End Region

   
End Class