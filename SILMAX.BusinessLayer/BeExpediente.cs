using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.EnterpriseServices;
using SILMAX.Common;
using SILMAX.Entity;
using SILMAX.SQLDataLayer;

namespace SILMAX.BusinessLayer
{
    public class BeExpediente: ServicedComponent
    {
        public BeExpediente()
        {             
        }

   #region "NoTransaccionales"

        public DataTable ListarReporteExpedienteLaboral(int pcod_reporte, string pempresaTDP_demandado, int pforma_finalizacion, string pmoneda, string pubigc_vIdRegion, string pubigc_vIdDepartamento, string pubigc_vIdProvincia, string pubigc_vIdDistrito, int pcod_pretencion, string pmonto_mayor, int piIdCodigoEstadoExpediente, int pasesc_iIdAsesor, DateTime pexpec_dFechaActo_inicio, DateTime pexpec_dFechaActo_fin, int pmes, int pano, int paatec_iIdAsunto_AreaGestion_TipoExpediente, string pvNombre, int pexpec_iIdTipoCompetencia, int pexpec_iIdTipoDependencia, DateTime pexpec_dFechaNotificacion_inicio, DateTime pexpec_dFechaNotificacion_fin, DateTime expec_dFechaIngreso_inicio, DateTime expec_dFechaIngreso_fin, DateTime pexpec_dFechaArchivo_inicio, DateTime pexpec_dFechaArchivo_fin, int pcesados, int patelc_iIdAreaGestion_TipoExpediente_Litigante, int ptablc_iIdCodigoEstadoRegistro)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarReporteExpedienteLaboral(pcod_reporte, pempresaTDP_demandado, pforma_finalizacion, pmoneda, pubigc_vIdRegion, pubigc_vIdDepartamento, pubigc_vIdProvincia, pubigc_vIdDistrito, pcod_pretencion, pmonto_mayor, piIdCodigoEstadoExpediente, pasesc_iIdAsesor, pexpec_dFechaActo_inicio, pexpec_dFechaActo_fin, pmes, pano, paatec_iIdAsunto_AreaGestion_TipoExpediente, pvNombre, pexpec_iIdTipoCompetencia, pexpec_iIdTipoDependencia, pexpec_dFechaNotificacion_inicio, pexpec_dFechaNotificacion_fin, expec_dFechaIngreso_inicio, expec_dFechaIngreso_fin, pexpec_dFechaArchivo_inicio, pexpec_dFechaArchivo_fin, pcesados, patelc_iIdAreaGestion_TipoExpediente_Litigante, ptablc_iIdCodigoEstadoRegistro);
            }
        }
        
        public DataTable ListarExpedienteCivil(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia, string pvPendiente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpedienteCivil(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pdFechaIngreso_inicio, pdFechaIngreso_fin, pvDescripcion, piIdPersonaEmpresa, piIdTipoCompetencia, piIdTipoDependencia, piIdEntidadDependencia, pvPendiente);
            }
        }

        public DataTable ListarExpedienteGeneralCoactivo(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string piIdEntidadAdministrativa, String pvIdTitularCobranza, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String vIdEntidadDelegada)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpedienteGeneralCoactivo(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, piIdEntidadAdministrativa, pvIdTitularCobranza, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, vIdEntidadDelegada);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia, string pvPendiente, int piPretencion)
        {
            //General Penal
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pdFechaIngreso_inicio, pdFechaIngreso_fin, pvDescripcion, piIdPersonaEmpresa, piIdTipoCompetencia, piIdTipoDependencia, piIdEntidadDependencia, pvPendiente, piPretencion);
            }
        }
        
        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia, string pvPendiente)
        {
            //General Civil
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pdFechaIngreso_inicio, pdFechaIngreso_fin, pvDescripcion, piIdPersonaEmpresa, piIdTipoCompetencia, piIdTipoDependencia, piIdEntidadDependencia,pvPendiente);
            }
        }

        public DataTable ListarExpedientesARelacionar(int iIdAreaGestionTipoExpediente, int iIdEntidadAdministrativa, string sNumeroExpediente, string sLitiganteInvolucrado, int iTipoLitiganteInvolucrado)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpedientesARelacionar(iIdAreaGestionTipoExpediente, iIdEntidadAdministrativa, sNumeroExpediente, sLitiganteInvolucrado, iTipoLitiganteInvolucrado);
            }
        }

        public DataTable ListarExpedientesRelacionados(int expec_iIdExpediente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpedientesRelacionados(expec_iIdExpediente);
            }
        }

        public DataTable ListarBandejaExpedientesRelacionados(int expec_iIdExpediente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarBandejaExpedientesRelacionados(expec_iIdExpediente);
            }
        }

        public DataTable ListarBandejaExpedientesPorRelacionar(string sNumeroExpediente, string sCodigoSilmax, int iIdAreaGestionTipoExpediente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarBandejaExpedientesPorRelacionar(sNumeroExpediente, sCodigoSilmax, iIdAreaGestionTipoExpediente);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion, int piIdDependencia)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pvDescripcion, piIdDependencia);
            }
        }
        
        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pdFechaIngreso_inicio, pdFechaIngreso_fin, pvDescripcion, piIdPersonaEmpresa);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion, int piIdPersonaEmpresa)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pvDescripcion, piIdPersonaEmpresa);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string piIdEntidadAdministrativa, String pvIdTitularCobranza, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String vIdEntidadDelegada)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, piIdEntidadAdministrativa, pvIdTitularCobranza, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, vIdEntidadDelegada);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion, pvNumeroExpediente, pvIdCodigoSilmax, pvIdDepartamento, pvIdProvincia, piIdAsunto_AreaGestion_TipoExpediente, piIdAreaGestion_TipoExpediente_Litigante, piIdAsesor, piIdCodigoEstadoExpediente, piIdCodigoEstadoRegistro, pdFechaNotificacion_inicio, pdFechaNotificacion_fin, pvDescripcion);
            }
        }

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int iEntidadAdministrativa, String iNumeroExpediente, int iTipoLitigante, String sNombreLitigante)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ListarExpediente(piIdAreaGestion_TipoExpediente, iEntidadAdministrativa, iNumeroExpediente, iTipoLitigante, sNombreLitigante);
            }
        }
        
        public ExpedienteBE Detalle(int idExpediente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.Detalle(idExpediente);
            }
        }

        public string DetalleCoactivo(int idExpediente)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.DetalleCoactivo(idExpediente);
            }
        }


    #endregion "NoTransaccionales"

   #region "Transaccionales"

        public int Insertar(ExpedienteBE oExpedienteBE)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.Insertar(oExpedienteBE);
            }
        }

        public int Insertar(ExpedienteBE oExpedienteBE, 
                            List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE, 
                            List<Expediente_LitiganteBE> oExpediente_LitiganteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();

                retorno = oDataExpediente.Insertar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;

                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();

                    foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                    {
                        item.Expec_iIdExpediente = idExpediente;
                        retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                        if (retorno == 0)
                        {
                            idExpediente = 0;
                            break;
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();

                        foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                        {
                            item.Expec_iIdExpediente = idExpediente;
                            retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0) //asignando una instancia al expediente
                    {
                        DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia();
                        DataTable dtInstancia = new DataTable();
                        dtInstancia = oDataAreaGestion_TipoExpediente_Instancia.Listar(oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente);
                        if(dtInstancia!=null)
                        {
                            int idInstancia = Convert.ToInt32(dtInstancia.Rows[0][Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()]);
                            
                            Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE = new Expediente_AreaGestion_TipoExpediente_InstanciaBE();
                            
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente = idExpediente;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = idInstancia;               
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra = oExpedienteBE.Expec_iIdUsuarioRegistra;

                            DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);
                            
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                            }
                        }
                        else
                        {
                            retorno = 0;
                        }
                        
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }

        }

        public int Insertar(ExpedienteBE oExpedienteBE, 
                            List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE, 
                            List<Expediente_LitiganteBE> oExpediente_LitiganteBE, 
                            int[] IdExpedientesAdministrativosAAsociar)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();

                retorno = oDataExpediente.Insertar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;

                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();

                    foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                    {
                        item.Expec_iIdExpediente = idExpediente;
                        retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                        if (retorno == 0)
                        {
                            idExpediente = 0;
                            break;
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();

                        foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                        {
                            item.Expec_iIdExpediente = idExpediente;
                            retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0)
                    {                        
                        if ((IdExpedientesAdministrativosAAsociar.Length > 0))
                        {
                            foreach (int idExpedienteAdministrativo in IdExpedientesAdministrativosAAsociar)
                            {
                                if (idExpedienteAdministrativo != 0)
                                {
                                    retorno = oDataExpediente.AsociarAdministrativo(idExpedienteAdministrativo, idExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                    if (retorno == 0)
                                    {
                                        idExpediente = 0;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    if (retorno > 0) //asignando una instancia al expediente
                    {
                        DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia();
                        DataTable dtInstancia = new DataTable();
                        dtInstancia = oDataAreaGestion_TipoExpediente_Instancia.Listar(oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente);
                        if (dtInstancia != null)
                        {
                            int idInstancia = Convert.ToInt32(dtInstancia.Rows[0][Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()]);

                            Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE = new Expediente_AreaGestion_TipoExpediente_InstanciaBE();

                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente = idExpediente;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = idInstancia;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra = oExpedienteBE.Expec_iIdUsuarioRegistra;

                            DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);

                            if (retorno == 0)
                            {
                                idExpediente = 0;
                            }
                        }
                        else
                        {
                            retorno = 0;
                        }

                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int Insertar(ExpedienteBE oExpedienteBE,
                            List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE,
                            List<Expediente_LitiganteBE> oExpediente_LitiganteBE,
                            String[] IdExpedientesAcumulados)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();

                retorno = oDataExpediente.Insertar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;

                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();

                    foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                    {
                        item.Expec_iIdExpediente = idExpediente;
                        retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                        if (retorno == 0)
                        {
                            idExpediente = 0;
                            break;
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();

                        foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                        {
                            item.Expec_iIdExpediente = idExpediente;
                            retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        if ((IdExpedientesAcumulados.Length > 0))
                        {
                            foreach (string idExpedienteAcumular in IdExpedientesAcumulados)
                            {
                                if ((idExpedienteAcumular.Trim().Length > 0) && (idExpedienteAcumular != "0"))
                                {
                                    int iIdExpedienteAcumular = Convert.ToInt32(idExpedienteAcumular);
                                    retorno = oDataExpediente.AcumularExpediente(iIdExpedienteAcumular, idExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                    if (retorno == 0)
                                    {
                                        idExpediente = 0;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    if (retorno > 0) //asignando una instancia al expediente
                    {
                        DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia();
                        DataTable dtInstancia = new DataTable();
                        dtInstancia = oDataAreaGestion_TipoExpediente_Instancia.Listar(oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente);
                        if (dtInstancia != null)
                        {
                            int idInstancia = Convert.ToInt32(dtInstancia.Rows[0][Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()]);

                            Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE = new Expediente_AreaGestion_TipoExpediente_InstanciaBE();

                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente = idExpediente;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = idInstancia;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro);
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro = 1;
                            oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra = oExpedienteBE.Expec_iIdUsuarioRegistra;

                            DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);

                            if (retorno == 0)
                            {
                                idExpediente = 0;
                            }
                        }
                        else
                        {
                            retorno = 0;
                        }

                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int Insertar(ExpedienteBE oExpedienteBE, 
                            int[] IdExpedientesAdministrativosAAsociar, 
                            List<Expediente_LitiganteBE> oExpediente_LitiganteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();

                retorno = oDataExpediente.Insertar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;

                    if ((IdExpedientesAdministrativosAAsociar.Length > 0))
                    {
                        foreach (int idExpedienteAdministrativo in IdExpedientesAdministrativosAAsociar)
                        {
                            if (idExpedienteAdministrativo!=0)
                            {
                                retorno = oDataExpediente.AsociarAdministrativo(idExpedienteAdministrativo, idExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();

                        foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                        {
                            item.Expec_iIdExpediente = idExpediente;
                            retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int Modificar(ExpedienteBE oExpedienteBE)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.Modificar(oExpedienteBE);
            }
        }

        public int Modificar(ExpedienteBE oExpedienteBE, 
                             List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE, 
                             List<Expediente_LitiganteBE> oExpediente_LitiganteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();
                retorno = oDataExpediente.Modificar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;
                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
                    //Desactivando los asesores actuales
                    retorno = 1; //oDataExpediente_Asesor_AreaGestion_TipoExpediente.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra );
                    //Fin desactivación
                    if (retorno > 0)
                    {
                        foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                        {
                            item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                            retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
                        //Desactivando los asesores actuales
                        retorno = oDataExpediente_Litigante.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra );
                        //Fin desactivación
                        if (retorno > 0)
                        {
                            foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                            {
                                item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                                retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int Modificar(ExpedienteBE oExpedienteBE, 
                             List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE, 
                             List<Expediente_LitiganteBE> oExpediente_LitiganteBE, int[] IdExpedientesAdministrativosAAsociar)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();
                retorno = oDataExpediente.Modificar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;
                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
                    //Desactivando los asesores actuales
                    retorno = 1; //oDataExpediente_Asesor_AreaGestion_TipoExpediente.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra);
                    //Fin desactivación
                    if (retorno > 0)
                    {
                        foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                        {
                            item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                            retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
                        //Desactivando los litigantes actuales
                        retorno = oDataExpediente_Litigante.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra);
                        //Fin desactivación
                        if (retorno > 0)
                        {
                            foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                            {
                                item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                                retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        if ((IdExpedientesAdministrativosAAsociar.Length > 0))
                        {
                            //Desactivando los asesores actuales
                            int retorno1;
                            retorno1 = oDataExpediente.EliminarAsociarAdministrativo(oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                            //Fin desactivación
                            foreach (int idExpedienteAdministrativo in IdExpedientesAdministrativosAAsociar)
                            {
                                if (idExpedienteAdministrativo != 0)
                                {
                                    retorno = oDataExpediente.AsociarAdministrativo(idExpedienteAdministrativo, oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                    if (retorno == 0)
                                    {
                                        idExpediente = 0;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int Modificar(ExpedienteBE oExpedienteBE,
                             List<Expediente_Asesor_AreaGestion_TipoExpedienteBE> oExpediente_Asesor_AreaGestion_TipoExpedienteBE,
                             List<Expediente_LitiganteBE> oExpediente_LitiganteBE, String[] IdExpedientesAcumulados)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();
                retorno = oDataExpediente.Modificar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;
                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
                    //Desactivando los asesores actuales
                    retorno = 1; //oDataExpediente_Asesor_AreaGestion_TipoExpediente.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra);
                    //Fin desactivación
                    if (retorno > 0)
                    {
                        foreach (Expediente_Asesor_AreaGestion_TipoExpedienteBE item in oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                        {
                            item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                            retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(item, oTransaccion);
                            if (retorno == 0)
                            {
                                idExpediente = 0;
                                break;
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
                        //Desactivando los litigantes actuales
                        retorno = oDataExpediente_Litigante.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra);
                        //Fin desactivación
                        if (retorno > 0)
                        {
                            foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                            {
                                item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                                retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }
                    }
                    if (retorno > 0)
                    {
                        if ((IdExpedientesAcumulados.Length > 0))
                        {
                            //Desactivando los asesores actuales
                            int retorno1;
                            retorno1 = oDataExpediente.EliminarExpedienteAcumulado(oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                            //Fin desactivación
                            foreach (string idExpedienteAcumular in IdExpedientesAcumulados)
                            {
                                if (idExpedienteAcumular != "")
                                {
                                    int iidExpedienteAcumular = Convert.ToInt32(idExpedienteAcumular);
                                    if (iidExpedienteAcumular != 0)
                                    {
                                        retorno = oDataExpediente.AcumularExpediente(iidExpedienteAcumular, oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                        if (retorno == 0)
                                        {
                                            idExpediente = 0;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }


        public int Modificar(ExpedienteBE oExpedienteBE, 
                             int[] IdExpedientesAdministrativosAAsociar, 
                             List<Expediente_LitiganteBE> oExpediente_LitiganteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                // Implemtar el codigo de la logica de negocio a implementar.
                int retorno = 0;
                int idExpediente = 0;
                DataExpediente oDataExpediente = new DataExpediente();
                retorno = oDataExpediente.Modificar(oExpedienteBE, oTransaccion);
                if (retorno > 0)
                {
                    idExpediente = retorno;
                    if ((IdExpedientesAdministrativosAAsociar.Length > 0))
                    {
                        //Desactivando 
                        retorno = oDataExpediente.EliminarAsociarAdministrativo(oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                        //Fin desactivación
                        foreach (int idExpedienteAdministrativo in IdExpedientesAdministrativosAAsociar)
                        {
                            if (idExpedienteAdministrativo!=0)
                            {
                                retorno = oDataExpediente.AsociarAdministrativo(idExpedienteAdministrativo, oExpedienteBE.Expec_iIdExpediente, Convert.ToInt32(oExpedienteBE.Expec_iIdUsuarioModifica), oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }                 
                    }
                    if (retorno >= 0)
                    {
                        DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
                        //Desactivando los asesores actuales
                        retorno = oDataExpediente_Litigante.Eliminar(oExpedienteBE.Expec_iIdExpediente, oExpedienteBE.Expec_iIdUsuarioRegistra);
                        //Fin desactivación
                        if (retorno > 0)
                        {
                            foreach (Expediente_LitiganteBE item in oExpediente_LitiganteBE)
                            {
                                item.Expec_iIdExpediente = oExpedienteBE.Expec_iIdExpediente;
                                retorno = oDataExpediente_Litigante.Insertar(item, oTransaccion);
                                if (retorno == 0)
                                {
                                    idExpediente = 0;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return idExpediente;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }
        }

        public int ModificarExpedienteEstado(ExpedienteBE oExpedienteBE)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.ModificarEstadoExpediente(oExpedienteBE);
            }
        }

        public string GenerarExpedienteJudicial(int iIdExpedienteOrigen, int iIdAreaGestion_TipoExpediente_Origen, int iIdAreaGestion_TipoExpediente_Destino, int iIdUsuarioRegistra)
        {           
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                string retorno = "";                
                DataExpediente oDataExpediente = new DataExpediente();
                retorno = oDataExpediente.GenerarExpedienteJudicial(iIdExpedienteOrigen, iIdAreaGestion_TipoExpediente_Origen, iIdAreaGestion_TipoExpediente_Destino, iIdUsuarioRegistra, oTransaccion);
               if (retorno.Length > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }
                return retorno;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }

        }

        public int EliminarExpediente(ExpedienteBE oExpedienteBE)
        {
            using (DataExpediente oDataExpediente = new DataExpediente())
            {
                return oDataExpediente.EliminarExpediente(oExpedienteBE);
            }
        }

    #endregion "Transaccionales"

    }
}
