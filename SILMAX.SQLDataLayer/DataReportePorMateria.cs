using System;
using System.EnterpriseServices;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

using SILMAX.Common;
using SILMAX.Entity;

namespace SILMAX.SQLDataLayer
{
    [Transaction(TransactionOption.Supported)]
    public sealed class DataReportePorMateria : ServicedComponent
    {
        public DataReportePorMateria()
        {
        }

        #region "No Transacccion"

        public DataTable ListarReporteMateriaLaboral
                      (
                                string pvSelect,
                                int piIdAreaGestion_TipoExpediente,
                                int piIdAreaGestion_TipoExpediente_Litigante,
                                string pvIdDepartamento,
                                string pvIdProvincia,
                                int piIdAreaGestion_TipoExpediente_Pretension,
                                DateTime pdFechaActoProcesalInicio,
                                DateTime pdFechaActoProcesalFin,
                                int piIdAsunto_AreaGestion_TipoExpediente,
                                int piIdCodigoEstadoExpediente,
                                int piIdAreaGestion_TipoExpediente_Instancia,
                                int piIdAsesor_AreaGestion_TipoExpediente,
                                DateTime pdFechaNotificacionInicio,
                                DateTime pdFechaNotificacionFin,
                                DateTime pdFechaIngresoInicio,
                                DateTime pdFechaIngresoFin,
                                int piIdAreaGestion_TipoExpediente_ViaProcedimental,
                                int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                                int piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                                int piIdExpedienteAcumula,
                                decimal pnMontoPretensionDesde,
                                decimal pnMontoPretensionHasta,
                                int piIdCodigoRelevancia,
                                int piIndPrescripcion,
                                int piIndPersonaEmpleadoSindicato,
                                DateTime pdFechaCeseEmpleadoInicio,
                                DateTime pdFechaCeseEmpleadoFin,
                                int piIdCodigoPersonaEmpresa,
                                int piIdCodigoEstadoRegistro
                    )
        {
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTE_POR_MATERIA_LABORAL";

                SqlParameter[] prm = new SqlParameter[29];

                prm[0] = new SqlParameter("@select", SqlDbType.VarChar, 2500);
                prm[0].Value = pvSelect;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[2].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[3] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[3].Value = pvIdDepartamento;

                prm[4] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[4].Value = pvIdProvincia;

                prm[5] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int, 4);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Pretension;

                prm[6] = new SqlParameter("@eatac_dFechaActoProcesalInicio", SqlDbType.DateTime);
                prm[6].Value = pdFechaActoProcesalInicio;

                prm[7] = new SqlParameter("@eatac_dFechaActoProcesalFin", SqlDbType.DateTime);
                prm[7].Value = pdFechaActoProcesalFin;

                prm[8] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[8].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[10].Value = piIdAreaGestion_TipoExpediente_Instancia;

                prm[11] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[11].Value = piIdAsesor_AreaGestion_TipoExpediente;

                prm[12] = new SqlParameter("@expec_dFechaNotificacionInicio", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacionInicio;

                prm[13] = new SqlParameter("@expec_dFechaNotificacionFin", SqlDbType.DateTime);
                prm[13].Value = pdFechaNotificacionFin;

                prm[14] = new SqlParameter("@expec_dFechaIngresoInicio", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngresoInicio;

                prm[15] = new SqlParameter("@expec_dFechaIngresoFin", SqlDbType.DateTime);
                prm[15].Value = pdFechaIngresoFin;

                prm[16] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int, 4);
                prm[16].Value = piIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[17] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[17].Value = piIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[18] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[18].Value = piIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[19] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int, 4);
                prm[19].Value = piIdExpedienteAcumula;

                prm[20] = new SqlParameter("@eatpc_nMontoPretensionDesde", SqlDbType.Decimal,23);
                prm[20].Value = pnMontoPretensionDesde;

                prm[21] = new SqlParameter("@eatpc_nMontoPretensionHasta", SqlDbType.Decimal,23);
                prm[21].Value = pnMontoPretensionHasta;

                prm[22] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int,4);
                prm[22].Value = piIdCodigoRelevancia;

                prm[23] = new SqlParameter("@eappc_iIndPrescripcion", SqlDbType.Int, 4);
                prm[23].Value = piIndPrescripcion;

                prm[24] = new SqlParameter("@peemc_iIndPersonaEmpleadoSindicato", SqlDbType.Int, 4);
                prm[24].Value = piIndPersonaEmpleadoSindicato;

                prm[25] = new SqlParameter("@peemc_dFechaCeseEmpleadoInicio", SqlDbType.DateTime);
                prm[25].Value = pdFechaCeseEmpleadoInicio;

                prm[26] = new SqlParameter("@peemc_dFechaCeseEmpleadoFin", SqlDbType.DateTime);
                prm[26].Value = pdFechaCeseEmpleadoFin;

                prm[27] = new SqlParameter("@tablc_iIdCodigoPersonaEmpresa", SqlDbType.Int,4);
                prm[27].Value = piIdCodigoPersonaEmpresa;

                prm[28] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int,4);
                prm[28].Value = piIdCodigoEstadoRegistro;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarReporteMateriaPenal
                            (
                                string pvSelect,
                                int piIdAreaGestion_TipoExpediente,
                                int piIdAreaGestion_TipoExpediente_Litigante,
                                string pvIdDepartamento,
                                string pvIdProvincia,
                                int piIdAreaGestion_TipoExpediente_Pretension,
                                DateTime pdFechaActoProcesalInicio,
                                DateTime pdFechaActoProcesalFin,
                                int piIdAsunto_AreaGestion_TipoExpediente,
                                int piIdCodigoEstadoExpediente,
                                int piIdAreaGestion_TipoExpediente_Instancia,
                                int piIdAsesor_AreaGestion_TipoExpediente,
                                DateTime pdFechaEncargoAsesorInicio,
                                DateTime pdFechaEncargoAsesorFin,
                                DateTime pdFechaIngresoInicio,
                                DateTime pdFechaIngresoFin,
                                int piIdAreaGestion_TipoExpediente_ViaProcedimental,
                                int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                                int piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                                int piIdCodigoAreaTraslado
                            )
        {
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTE_POR_MATERIA_PENAL";

                SqlParameter[] prm = new SqlParameter[20];                                             

                prm[0] = new SqlParameter("@select", SqlDbType.VarChar, 2500);
                prm[0].Value = pvSelect;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[2].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[3] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[3].Value = pvIdDepartamento;

                prm[4] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[4].Value = pvIdProvincia;

                prm[5] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int, 4);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Pretension;

                prm[6] = new SqlParameter("@eatac_dFechaActoProcesalInicio", SqlDbType.DateTime);
                prm[6].Value = pdFechaActoProcesalInicio;

                prm[7] = new SqlParameter("@eatac_dFechaActoProcesalFin", SqlDbType.DateTime);
                prm[7].Value = pdFechaActoProcesalFin;

                prm[8] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[8].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[10].Value = piIdAreaGestion_TipoExpediente_Instancia;

                prm[11] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[11].Value = piIdAsesor_AreaGestion_TipoExpediente;
                
                prm[12] = new SqlParameter("@eaatc_dFechaEncargoAsesorInicio", SqlDbType.DateTime);
                prm[12].Value = pdFechaEncargoAsesorInicio;

                prm[13] = new SqlParameter("@eaatc_dFechaEncargoAsesorFin", SqlDbType.DateTime);
                prm[13].Value = pdFechaEncargoAsesorFin;

                prm[14] = new SqlParameter("@expec_dFechaIngresoInicio", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngresoInicio;

                prm[15] = new SqlParameter("@expec_dFechaIngresoFin", SqlDbType.DateTime);
                prm[15].Value = pdFechaIngresoFin;

                prm[16] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int, 4);
                prm[16].Value = piIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[17] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[17].Value = piIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[18] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[18].Value = piIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[19] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int, 4);
                prm[19].Value = piIdCodigoAreaTraslado;
               
                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarReporteMateriaAdministrativo
                    (
                        string pvselect,
                        int piIdAreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        string pvIdProvincia,
                        int piIdAreaGestion_TipoExpediente_Pretension,
                        DateTime pdFechaActoProcesalInicio,
                        DateTime pdFechaActoProcesalFin,
                        int piIdAsunto_AreaGestion_TipoExpediente,
                        int piIdCodigoEstadoExpediente,
                        int piIdAreaGestion_TipoExpediente_Instancia,
                        int piIdAsesor_AreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        int piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        DateTime pdFechaNotificacionInicio,
                        DateTime pdFechaNotificacionFin,
                        Decimal pnMontoPretensionDesde,
                        Decimal pnMontoPretensionHasta,
                        Decimal pnMontoSentenciaDesde,
                        Decimal pnMontoSentenciaHasta,
                        DateTime pdFechaRegistraInicio,
                        DateTime pdFechaRegistraFin
                    )
        {
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTE_POR_MATERIA_ADMINISTRATIVO";                
                SqlParameter[] prm = new SqlParameter[22];

                prm[0] = new SqlParameter("@select", SqlDbType.VarChar, 5000);
                prm[0].Value = pvselect;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[2].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[3] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[3].Value = pvIdDepartamento;

                prm[4] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[4].Value = pvIdProvincia;

                prm[5] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int, 4);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Pretension;

                prm[6] = new SqlParameter("@eatac_dFechaActoProcesalInicio", SqlDbType.DateTime);
                prm[6].Value = pdFechaActoProcesalInicio;

                prm[7] = new SqlParameter("@eatac_dFechaActoProcesalFin", SqlDbType.DateTime);
                prm[7].Value = pdFechaActoProcesalFin;

                prm[8] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[8].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[10].Value = piIdAreaGestion_TipoExpediente_Instancia;

                prm[11] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[11].Value = piIdAsesor_AreaGestion_TipoExpediente;

                prm[12] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[12].Value = piIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[13] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[13].Value = piIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[14] = new SqlParameter("@expec_dFechaNotificacionInicio", SqlDbType.DateTime);
                prm[14].Value = pdFechaNotificacionInicio;

                prm[15] = new SqlParameter("@expec_dFechaNotificacionFin", SqlDbType.DateTime);
                prm[15].Value = pdFechaNotificacionFin;

                prm[16] = new SqlParameter("@eatpc_nMontoPretensionDesde", SqlDbType.Decimal, 23);
                prm[16].Value = pnMontoPretensionDesde;

                prm[17] = new SqlParameter("@eatpc_nMontoPretensionHasta", SqlDbType.Decimal, 23);
                prm[17].Value = pnMontoPretensionHasta;

                prm[18] = new SqlParameter("@etarc_nMontoSentenciaDesde", SqlDbType.Decimal, 23);
                prm[18].Value = pnMontoSentenciaDesde;

                prm[19] = new SqlParameter("@etarc_nMontoSentenciaHasta", SqlDbType.Decimal, 23);
                prm[19].Value = pnMontoSentenciaHasta;

                prm[20] = new SqlParameter("@expec_dFechaRegistraInicio", SqlDbType.DateTime);
                prm[20].Value = pdFechaRegistraInicio;

                prm[21] = new SqlParameter("@expec_dFechaRegistraFin", SqlDbType.DateTime);
                prm[21].Value = pdFechaRegistraFin;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarReporteMateriaDañosAlaPlanta
                    (
                        string pvselect,
                        int piIdAreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        string pvIdProvincia,
                        int piIdAreaGestion_TipoExpediente_Pretension,
                        DateTime pdFechaActoProcesalInicio,
                        DateTime pdFechaActoProcesalFin,
                        int piIdAsunto_AreaGestion_TipoExpediente,
                        int piIdCodigoEstadoExpediente,
                        int piIdAreaGestion_TipoExpediente_Instancia,
                        int piIdAsesor_AreaGestion_TipoExpediente,
                        DateTime pdFechaEncargoAsesorInicio,
                        DateTime pdFechaEncargoAsesorFin,
                        DateTime pdFechaNotificacionInicio,
                        DateTime pdFechaSiniestroFin,
                        int piIdAreaGestion_TipoExpediente_ViaProcedimental,
                        int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        int pidCodigoAreaTraslado,
                        int piIdAreaGestion_TipoExpediente_FormaFinalizacion

                    )
        {
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTE_POR_MATERIA_DAÑOS_A_LA_PLANTA";

                SqlParameter[] prm = new SqlParameter[20];     
                         
                prm[0] = new SqlParameter("@select", SqlDbType.VarChar, 2500);
                prm[0].Value = pvselect;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[2].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[3] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[3].Value = pvIdDepartamento;

                prm[4] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[4].Value = pvIdProvincia;

                prm[5] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int, 4);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Pretension;

                prm[6] = new SqlParameter("@eatac_dFechaActoProcesalInicio", SqlDbType.DateTime);
                prm[6].Value = pdFechaActoProcesalInicio;

                prm[7] = new SqlParameter("@eatac_dFechaActoProcesalFin", SqlDbType.DateTime);
                prm[7].Value = pdFechaActoProcesalFin;

                prm[8] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[8].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[10].Value = piIdAreaGestion_TipoExpediente_Instancia;

                prm[11] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[11].Value = piIdAsesor_AreaGestion_TipoExpediente;

                prm[12] = new SqlParameter("@eaatc_dFechaEncargoAsesorInicio", SqlDbType.DateTime);
                prm[12].Value = pdFechaEncargoAsesorInicio;

                prm[13] = new SqlParameter("@eaatc_dFechaEncargoAsesorFin", SqlDbType.DateTime);
                prm[13].Value = pdFechaEncargoAsesorFin;

                prm[14] = new SqlParameter("@expec_dFechaSiniestroInicio", SqlDbType.DateTime);
                prm[14].Value = pdFechaEncargoAsesorInicio;

                prm[15] = new SqlParameter("@expec_dFechaSiniestroFin", SqlDbType.DateTime);
                prm[15].Value = pdFechaSiniestroFin;

                prm[16] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int, 4);
                prm[16].Value = piIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[17] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[17].Value = piIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[18] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int, 4);
                prm[18].Value = pidCodigoAreaTraslado;

                prm[19] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[19].Value = piIdAreaGestion_TipoExpediente_FormaFinalizacion;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable ListarReporteMateriaCivil
            (
                string	pvselect, 
                int	piIdAreaGestion_TipoExpediente,	
                int	piIdAreaGestion_TipoExpediente_Litigante,	
                string	pvIdDepartamento, 
                string	pvIdProvincia, 
                int	piIdAreaGestion_TipoExpediente_Pretension, 
                DateTime pdFechaActoProcesalInicio, 
                DateTime pdFechaActoProcesalFin,
                int	piIdAsunto_AreaGestion_TipoExpediente, 
                int	piIdCodigoEstadoExpediente, 
                int	piIdAreaGestion_TipoExpediente_Instancia, 
                int	piIdAsesor_AreaGestion_TipoExpediente, 
                DateTime pdFechaNotificacionInicio, 
                DateTime pdFechaNotificacionFin, 
                DateTime pdFechaIngresoInicio, 
                DateTime pdFechaIngresoFin, 
                DateTime pdFechaEncargoAsesorInicio, 
                DateTime pdFechaEncargoAsesorFin, 
                int piIdAreaGestion_TipoExpediente_ViaProcedimental, 
                int	piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                int	piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int	piIdExpedienteAcumula, 
                decimal	pnMontoPretensionDesde,
                decimal	pnMontoPretensionHasta,
                int	piIdCodigoRelevancia, 
                int	piIndPrescripcion             
              )
        {
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTE_POR_MATERIA_CIVIL";       

                SqlParameter[] prm = new SqlParameter[26];

                prm[0] = new SqlParameter("@select", SqlDbType.VarChar, 2500);
                prm[0].Value = pvselect;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[2].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[3] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar,6);
                prm[3].Value = pvIdDepartamento;

                prm[4] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar,6);
                prm[4].Value = pvIdProvincia;

                prm[5] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int,4);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Pretension;

                prm[6] = new SqlParameter("@eatac_dFechaActoProcesalInicio", SqlDbType.DateTime);
                prm[6].Value = pdFechaActoProcesalInicio;

                prm[7] = new SqlParameter("@eatac_dFechaActoProcesalFin", SqlDbType.DateTime);
                prm[7].Value = pdFechaActoProcesalFin;

                prm[8] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[8].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int,4);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[10].Value = piIdAreaGestion_TipoExpediente_Instancia;

                prm[11] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[11].Value = piIdAsesor_AreaGestion_TipoExpediente;

                prm[12] = new SqlParameter("@expec_dFechaNotificacionInicio", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacionInicio;

                prm[13] = new SqlParameter("@expec_dFechaNotificacionfin", SqlDbType.DateTime);
                prm[13].Value = pdFechaNotificacionFin;

                prm[14] = new SqlParameter("@expec_dFechaIngresoInicio", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngresoInicio;

                prm[15] = new SqlParameter("@expec_dFechaIngresoFin", SqlDbType.DateTime);
                prm[15].Value = pdFechaIngresoFin;

                prm[16] = new SqlParameter("@eaatc_dFechaEncargoAsesorInicio", SqlDbType.DateTime);
                prm[16].Value = pdFechaEncargoAsesorInicio;

                prm[17] = new SqlParameter("@eaatc_dFechaEncargoAsesorFin", SqlDbType.DateTime);
                prm[17].Value = pdFechaEncargoAsesorFin;

                prm[18] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int,4);
                prm[18].Value = piIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[19] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[19].Value = piIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[20] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[20].Value = piIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[21] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int, 4);
                prm[21].Value = piIdExpedienteAcumula;

                prm[22] = new SqlParameter("@eatpc_nMontoPretensionDesde", SqlDbType.Decimal,23);
                prm[22].Value = pnMontoPretensionDesde;

                prm[23] = new SqlParameter("@eatpc_nMontoPretensionHasta", SqlDbType.Decimal,23);
                prm[23].Value = pnMontoPretensionHasta;

                prm[24] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int, 4);
                prm[24].Value = piIdCodigoRelevancia;

                prm[25] = new SqlParameter("@eappc_iIndPrescripcion", SqlDbType.Int, 4);
                prm[25].Value = piIndPrescripcion;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

    }
}
