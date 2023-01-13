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
    public sealed class DataExpediente : ServicedComponent
    {
        public DataExpediente()
        {
        }
        
    #region "NoTransaccionales"

        public DataTable ListarReporteExpedienteLaboral(int pcod_reporte, string pempresaTDP_demandado, int pforma_finalizacion, string pmoneda, string pubigc_vIdRegion, string pubigc_vIdDepartamento, string pubigc_vIdProvincia, string pubigc_vIdDistrito, int pcod_pretencion, string pmonto_mayor, int piIdCodigoEstadoExpediente, int pasesc_iIdAsesor, DateTime pexpec_dFechaActo_inicio, DateTime pexpec_dFechaActo_fin, int pmes, int pano, int paatec_iIdAsunto_AreaGestion_TipoExpediente, string pvNombre, int pexpec_iIdTipoCompetencia, int pexpec_iIdTipoDependencia, DateTime pexpec_dFechaNotificacion_inicio, DateTime pexpec_dFechaNotificacion_fin, DateTime expec_dFechaIngreso_inicio, DateTime expec_dFechaIngreso_fin, DateTime pexpec_dFechaArchivo_inicio, DateTime pexpec_dFechaArchivo_fin, int pcesados, int patelc_iIdAreaGestion_TipoExpediente_Litigante, int ptablc_iIdCodigoEstadoRegistro)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_EXPEDIENTE_LABORAL";

                SqlParameter[] prm = new SqlParameter[29];

                prm[0] = new SqlParameter("@cod_reporte", SqlDbType.Int);
                prm[0].Value = pcod_reporte;

                prm[1] = new SqlParameter("@empresaTDP_demandado", SqlDbType.Text, 100);
                prm[1].Value = pempresaTDP_demandado;

                prm[2] = new SqlParameter("@forma_finalizacion", SqlDbType.Int);
                prm[2].Value = pforma_finalizacion;

                prm[3] = new SqlParameter("@moneda", SqlDbType.Text, 15);
                prm[3].Value = pmoneda;

                prm[4] = new SqlParameter("@ubigc_vIdRegion", SqlDbType.Text, 6);
                prm[4].Value = pubigc_vIdRegion;

                prm[5] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[5].Value = pubigc_vIdDepartamento;

                prm[6] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[6].Value = pubigc_vIdProvincia;

                prm[7] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.Text, 6);
                prm[7].Value = pubigc_vIdDistrito;

                prm[8] = new SqlParameter("@cod_pretencion", SqlDbType.Int);
                prm[8].Value = pcod_pretencion;

                prm[9] = new SqlParameter("@monto_mayor", SqlDbType.Text, 30);
                prm[9].Value = pmonto_mayor;
                
                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoExpediente;
                               
                prm[11] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[11].Value = pasesc_iIdAsesor;

                prm[12] = new SqlParameter("@expec_dFechaActo_inicio", SqlDbType.DateTime);
                prm[12].Value = pexpec_dFechaActo_inicio;

                prm[13] = new SqlParameter("@expec_dFechaActo_fin", SqlDbType.DateTime);
                prm[13].Value = pexpec_dFechaActo_fin;

                prm[14] = new SqlParameter("@mes", SqlDbType.Int);
                prm[14].Value = pmes;

                prm[15] = new SqlParameter("@ano", SqlDbType.Int);
                prm[15].Value = pano;

                prm[16] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[16].Value = paatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[17] = new SqlParameter("@pvNombre", SqlDbType.VarChar, 30);
                prm[17].Value = pvNombre;

                prm[18] = new SqlParameter("@expec_iIdTipoCompetencia", SqlDbType.Int);
                prm[18].Value = pexpec_iIdTipoCompetencia;

                prm[19] = new SqlParameter("@expec_iIdTipoDependencia", SqlDbType.Int);
                prm[19].Value = pexpec_iIdTipoDependencia;

                prm[20] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[20].Value = pexpec_dFechaNotificacion_inicio;

                prm[21] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[21].Value = pexpec_dFechaNotificacion_fin;

                prm[22] = new SqlParameter("@expec_dFechaIngreso_inicio", SqlDbType.DateTime);
                prm[22].Value = expec_dFechaIngreso_inicio;

                prm[23] = new SqlParameter("@expec_dFechaIngreso_fin", SqlDbType.DateTime);
                prm[23].Value = expec_dFechaIngreso_fin;
                
                prm[24] = new SqlParameter("@expec_dFechaArchivo_inicio", SqlDbType.DateTime);
                prm[24].Value = pexpec_dFechaArchivo_inicio;

                prm[25] = new SqlParameter("@expec_dFechaArchivo_fin", SqlDbType.DateTime);
                prm[25].Value = pexpec_dFechaArchivo_fin;

                prm[26] = new SqlParameter("@cesados", SqlDbType.Int);
                prm[26].Value = pcesados;

                prm[27] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[27].Value = patelc_iIdAreaGestion_TipoExpediente_Litigante;

                prm[28] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[28].Value = ptablc_iIdCodigoEstadoRegistro;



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

        public DataTable ListarExpedienteGeneralCoactivo(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string piIdEntidadAdministrativa, String pvIdTitularCobranza, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String vIdEntidadDelegada)
        {
            try
            {
                //string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_penal";
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL_COACTIVO";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_iIdEntidadAdministrativa", SqlDbType.Int);
                prm[4].Value = piIdEntidadAdministrativa;

                prm[5] = new SqlParameter("@ubigc_vIdTitularCobranza", SqlDbType.Text, 6);
                prm[5].Value = pvIdTitularCobranza;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[6].Value = piIdCodigoEstadoExpediente;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[7].Value = piIdCodigoEstadoRegistro;

                prm[8] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[8].Value = pdFechaNotificacion_inicio;

                prm[9] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[9].Value = pdFechaNotificacion_fin;

                prm[10] = new SqlParameter("@pvEntidadDelegada", SqlDbType.Text, 6);
                prm[10].Value = vIdEntidadDelegada;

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia, string pvPendiente, int piPretencion)
        {
            try
            {
                //string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_penal";
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL_PENAL";

                SqlParameter[] prm = new SqlParameter[22];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@expec_dFechaIngreso_inicio", SqlDbType.DateTime);
                prm[13].Value = pdFechaIngreso_inicio;

                prm[14] = new SqlParameter("@expec_dFechaIngreso_fin", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngreso_fin;

                prm[15] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[15].Value = pvDescripcion;

                prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[16].Value = piIdPersonaEmpresa;

                prm[17] = new SqlParameter("@expec_iIdTipoCompetencia", SqlDbType.Int);
                prm[17].Value = piIdTipoCompetencia;

                prm[18] = new SqlParameter("@expec_iIdTipoDependencia", SqlDbType.Int);
                prm[18].Value = piIdTipoDependencia;

                prm[19] = new SqlParameter("@expec_idIdEntidadDependencia", SqlDbType.Int);
                prm[19].Value = piIdEntidadDependencia;

                prm[20] = new SqlParameter("@pendiente2", SqlDbType.VarChar, 100);
                prm[20].Value = pvPendiente;

                prm[21] = new SqlParameter("@pretencion", SqlDbType.Int);
                prm[21].Value = piPretencion;
                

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia,string pvPendiente)
        {
            try
            {
                //string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL";

                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL_CIVIL";

                SqlParameter[] prm = new SqlParameter[21];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@expec_dFechaIngreso_inicio", SqlDbType.DateTime);
                prm[13].Value = pdFechaIngreso_inicio;

                prm[14] = new SqlParameter("@expec_dFechaIngreso_fin", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngreso_fin;

                prm[15] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[15].Value = pvDescripcion;

                prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[16].Value = piIdPersonaEmpresa;

                prm[17] = new SqlParameter("@expec_iIdTipoCompetencia", SqlDbType.Int);
                prm[17].Value = piIdTipoCompetencia;

                prm[18] = new SqlParameter("@expec_iIdTipoDependencia", SqlDbType.Int);
                prm[18].Value = piIdTipoDependencia;

                prm[19] = new SqlParameter("@expec_idIdEntidadDependencia", SqlDbType.Int);
                prm[19].Value = piIdEntidadDependencia;

                prm[20] = new SqlParameter("@pendiente2", SqlDbType.VarChar, 100);
                prm[20].Value = pvPendiente;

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

        public DataTable ListarExpedienteCivil(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa, int piIdTipoCompetencia, int piIdTipoDependencia, int piIdEntidadDependencia, string pvPendiente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_CIVIL";

                SqlParameter[] prm = new SqlParameter[21];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@expec_dFechaIngreso_inicio", SqlDbType.DateTime);
                prm[13].Value = pdFechaIngreso_inicio;

                prm[14] = new SqlParameter("@expec_dFechaIngreso_fin", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngreso_fin;

                prm[15] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[15].Value = pvDescripcion;

                prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[16].Value = piIdPersonaEmpresa;

                prm[17] = new SqlParameter("@expec_iIdTipoCompetencia", SqlDbType.Int);
                prm[17].Value = piIdTipoCompetencia;

                prm[18] = new SqlParameter("@expec_iIdTipoDependencia", SqlDbType.Int);
                prm[18].Value = piIdTipoDependencia;

                prm[19] = new SqlParameter("@expec_idIdEntidadDependencia", SqlDbType.Int);
                prm[19].Value = piIdEntidadDependencia;

                prm[20] = new SqlParameter("@pendiente2", SqlDbType.VarChar, 100);
                prm[20].Value = pvPendiente;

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

        public DataTable ListarExpedientesARelacionar(int iIdAreaGestionTipoExpediente, int iIdEntidadAdministrativa, string sNumeroExpediente, string sLitiganteInvolucrado, int iTipoLitiganteInvolucrado)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ADMINISTRATIVO_A_RELACIONAR";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@iIdAreaGestionTipoExpediente", SqlDbType.Int);
                prm[0].Value = iIdAreaGestionTipoExpediente;

                prm[1] = new SqlParameter("@iIdEntidadAdministrativa", SqlDbType.Int);
                prm[1].Value = iIdEntidadAdministrativa;

                prm[2] = new SqlParameter("@sNumeroExpediente", SqlDbType.VarChar,20);
                prm[2].Value = sNumeroExpediente;

                prm[3] = new SqlParameter("@sLitiganteInvolucrado", SqlDbType.VarChar, 100);
                prm[3].Value = sLitiganteInvolucrado;

                prm[4] = new SqlParameter("@iTipoLitiganteInvolucrado", SqlDbType.Int);
                prm[4].Value = iTipoLitiganteInvolucrado;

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

        public DataTable ListarBandejaExpedientesPorRelacionar(string sNumeroExpediente, string sCodigoSilmax, int iIdAreaGestionTipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_POR_RELACIONAR";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar,20);
                prm[0].Value = sNumeroExpediente;
                prm[1] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar,15);
                prm[1].Value = sCodigoSilmax;
                prm[2] = new SqlParameter("@iIdAreaGestionTipoExpediente", SqlDbType.Int);
                prm[2].Value = iIdAreaGestionTipoExpediente;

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

        public DataTable ListarBandejaExpedientesRelacionados(int expec_iIdExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_BANDEJA_EXPEDIENTE_RELACIONADO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = expec_iIdExpediente;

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

        public DataTable ListarExpedientesRelacionados(int expec_iIdExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ADMINISTRATIVO_RELACIONADO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = expec_iIdExpediente;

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion, int piIdDependencia)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ADMINISTRATIVO";

                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[4].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[5] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[5].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[6] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[6].Value = piIdAsesor;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[7].Value = piIdCodigoEstadoExpediente;

                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[8].Value = piIdCodigoEstadoRegistro;

                prm[9] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[9].Value = pdFechaNotificacion_inicio;

                prm[10] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[10].Value = pdFechaNotificacion_fin;

                prm[11] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[11].Value = pvDescripcion;

                prm[12] = new SqlParameter("@peemc_iIdDependencia", SqlDbType.Int);
                prm[12].Value = piIdDependencia;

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, DateTime pdFechaIngreso_inicio, DateTime pdFechaIngreso_fin, String pvDescripcion, int piIdPersonaEmpresa)
        {
            try
            {
                //string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_DANOALAPLANTA";
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL_DANOALAPLANTA";

                SqlParameter[] prm = new SqlParameter[17];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@expec_dFechaIngreso_inicio", SqlDbType.DateTime);
                prm[13].Value = pdFechaIngreso_inicio;

                prm[14] = new SqlParameter("@expec_dFechaIngreso_fin", SqlDbType.DateTime);
                prm[14].Value = pdFechaIngreso_fin;

                prm[15] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[15].Value = pvDescripcion;

                prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[16].Value = piIdPersonaEmpresa;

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string piIdEntidadAdministrativa, String pvIdTitularCobranza, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String vIdEntidadDelegada)
        {
            try
            {
                //string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_COACTIVO";
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_GENERAL_COACTIVO";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_iIdEntidadAdministrativa", SqlDbType.Int);
                prm[4].Value = piIdEntidadAdministrativa;

                prm[5] = new SqlParameter("@ubigc_vIdTitularCobranza", SqlDbType.Text, 6);
                prm[5].Value = pvIdTitularCobranza;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[6].Value = piIdCodigoEstadoExpediente;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[7].Value = piIdCodigoEstadoRegistro;

                prm[8] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[8].Value = pdFechaNotificacion_inicio;

                prm[9] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[9].Value = pdFechaNotificacion_fin;

                prm[10] = new SqlParameter("@pvEntidadDelegada", SqlDbType.Text, 6);
                prm[10].Value = vIdEntidadDelegada;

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
      
        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion, int piIdPersonaEmpresa)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_F1";

                SqlParameter[] prm = new SqlParameter[15];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text, 15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar, 100);
                prm[13].Value = pvDescripcion;

                prm[14] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[14].Value = piIdPersonaEmpresa;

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
        
        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion, String pvNumeroExpediente, String pvIdCodigoSilmax, string pvIdDepartamento, String pvIdProvincia, int piIdAsunto_AreaGestion_TipoExpediente, int piIdAreaGestion_TipoExpediente_Litigante, int piIdAsesor, int piIdCodigoEstadoExpediente, int piIdCodigoEstadoRegistro, DateTime pdFechaNotificacion_inicio, DateTime pdFechaNotificacion_fin, String pvDescripcion)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[14];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;

                prm[2] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[2].Value = pvNumeroExpediente;

                prm[3] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.Text,15);
                prm[3].Value = pvIdCodigoSilmax;

                prm[4] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Text, 6);
                prm[4].Value = pvIdDepartamento;

                prm[5] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.Text, 6);
                prm[5].Value = pvIdProvincia;

                prm[6] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[7].Value = piIdAreaGestion_TipoExpediente_Litigante;

                prm[8] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[8].Value = piIdAsesor; 
 
                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = piIdCodigoEstadoExpediente;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[10].Value = piIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@expec_dFechaNotificacion_inicio", SqlDbType.DateTime);
                prm[11].Value = pdFechaNotificacion_inicio;

                prm[12] = new SqlParameter("@expec_dFechaNotificacion_fin", SqlDbType.DateTime);
                prm[12].Value = pdFechaNotificacion_fin;

                prm[13] = new SqlParameter("@pvDescripcion", SqlDbType.VarChar,100);
                prm[13].Value = pvDescripcion;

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

        public DataTable ListarExpediente(int piIdAreaGestion_TipoExpediente, int iEntidadAdministrativa, String iNumeroExpediente, int iTipoLitigante, String sNombreLitigante)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_COACTIVO_DATOS_GENERALES";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@iEntidadAdministrativa", SqlDbType.Int);
                prm[1].Value = iEntidadAdministrativa;

                prm[2] = new SqlParameter("@iNumeroExpediente", SqlDbType.VarChar,20);
                prm[2].Value = iNumeroExpediente;

                prm[3] = new SqlParameter("@iTipoLitigante", SqlDbType.Int);
                prm[3].Value = iTipoLitigante;

                prm[4] = new SqlParameter("@sNombreLitigante", SqlDbType.VarChar,200);
                prm[4].Value = sNombreLitigante;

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

        public ExpedienteBE Detalle(int idExpediente)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@exsec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = idExpediente;

                ExpedienteBE oExpedienteBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {

                    oExpedienteBE = new ExpedienteBE();
                    oExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString()]);
                    oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString()]);
                    oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteAcumula = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteAcumula.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteCoactivo = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteOrigen = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteOrigen.ToString()]);
                    oExpedienteBE.Expec_vIdCodigoSilmax = Convert.ToString(dr[Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()]);
                    oExpedienteBE.Expec_vNumeroExpediente = Convert.ToString(dr[Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()]);
                    oExpedienteBE.Expec_vNumeroExpediente_Anterior = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroExpediente_Anterior.ToString()]);
                    oExpedienteBE.Expec_dFechaIngreso = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaIngreso.ToString()]);
                    oExpedienteBE.Expec_dFechaNotificacion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaNotificacion.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoRelevancia = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoRelevancia.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoRelevancia = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoRelevancia.ToString()]);
                    oExpedienteBE.Regic_vIdRegion = Convert.ToString(dr[Enumeradores.colExpediente.regic_vIdRegion.ToString()]);
                    oExpedienteBE.Ubigc_vIdDepartamento = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdDepartamento.ToString()]);
                    oExpedienteBE.Ubigc_vIdProvincia = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdProvincia.ToString()]);
                    oExpedienteBE.Ubigc_vIdDistrito = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdDistrito.ToString()]);
                    oExpedienteBE.Expec_vNumeroSiniestro = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroSiniestro.ToString()]);
                    oExpedienteBE.Expec_dFechaSiniestro = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaSiniestro.ToString()]);
                    oExpedienteBE.Expec_vLugarSiniestro = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vLugarSiniestro.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoAreaTraslado.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoAreaTraslado = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoAreaTraslado.ToString()]);
                    oExpedienteBE.Expec_vObservacionExpediente = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vObservacionExpediente.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoEstadoExpediente.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoEstadoExpediente.ToString()]);
                    oExpedienteBE.Expec_vEjecutorCoactivo = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vEjecutorCoactivo.ToString()]);
                    oExpedienteBE.Expec_vTitularCobranza = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vTitularCobranza.ToString()]);
                    oExpedienteBE.Expec_vAuxiliarCoactivo = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vAuxiliarCoactivo.ToString()]);
                    oExpedienteBE.Expec_vEntidadDelegada = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vEntidadDelegada.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpedienteBE.Eatpc_nMontoPretensionMoneda = Types.ConvertNullString(dr[Enumeradores.colExpediente.eatpc_nMontoPretensionMoneda.ToString()]);

                    oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoTipoMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoTipoMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoTipoMarca.ToString()]);
                    oExpedienteBE.Expec_vDescripcionMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vDescripcionMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoClaseMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoClaseMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoClaseMarca.ToString()]);
                    oExpedienteBE.Expec_vTitularMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vTitularMarca.ToString()]);
                    oExpedienteBE.Expec_vUsuarioMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vUsuarioMarca.ToString()]);
                    oExpedienteBE.Expec_vNumeroCertificado = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroCertificado.ToString()]);
                    oExpedienteBE.Expec_dFechaVigenciaRegistro = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaVigenciaRegistro.ToString()]);

                    oExpedienteBE.Tablc_iIdTablaCodigoAmbito = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoAmbito.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoAmbito = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoAmbito.ToString()]);

                    return oExpedienteBE;
                }

                dr.Close();

                return oExpedienteBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public string DetalleCoactivo(int idExpediente)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_COACTIVO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = idExpediente;

                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                string expec_vNumeroExpediente = "";

                while (dr.Read())
                {

                    expec_vNumeroExpediente = Convert.ToString(dr[Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()]);

                    return expec_vNumeroExpediente;
                }

                dr.Close();

                return expec_vNumeroExpediente;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion "NoTransaccionales"

    #region "Transaccionales"

        public int Insertar(ExpedienteBE oExpedienteBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[44];

                prm[0] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[2].Value = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                prm[4] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int);
                prm[4].Value = oExpedienteBE.Expec_iIdExpedienteAcumula;
                prm[5] = new SqlParameter("@expec_iIdExpedienteCoactivo", SqlDbType.Int);
                prm[5].Value = oExpedienteBE.Expec_iIdExpedienteCoactivo;
                prm[6] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[6].Value = oExpedienteBE.Expec_iIdExpedienteOrigen;
                prm[7] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar, 15);
                prm[7].Value = oExpedienteBE.Expec_vIdCodigoSilmax;
                prm[8] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[8].Value = oExpedienteBE.Expec_vNumeroExpediente;
                prm[9] = new SqlParameter("@expec_vNumeroExpediente_Anterior", SqlDbType.VarChar, 20);
                prm[9].Value = oExpedienteBE.Expec_vNumeroExpediente_Anterior;
                prm[10] = new SqlParameter("@expec_dFechaIngreso", SqlDbType.DateTime);
                prm[10].Value = oExpedienteBE.Expec_dFechaIngreso;
                prm[11] = new SqlParameter("@expec_dFechaNotificacion", SqlDbType.DateTime);
                prm[11].Value = oExpedienteBE.Expec_dFechaNotificacion;
                prm[12] = new SqlParameter("@tablc_iIdTablaCodigoRelevancia", SqlDbType.Int);
                prm[12].Value = oExpedienteBE.Tablc_iIdTablaCodigoRelevancia;
                prm[13] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int);
                prm[13].Value = oExpedienteBE.Tablc_iIdCodigoRelevancia;
                prm[14] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[14].Value = oExpedienteBE.Regic_vIdRegion;
                prm[15] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[15].Value = oExpedienteBE.Ubigc_vIdDepartamento;
                prm[16] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[16].Value = oExpedienteBE.Ubigc_vIdProvincia;
                prm[17] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[17].Value = oExpedienteBE.Ubigc_vIdDistrito;
                prm[18] = new SqlParameter("@expec_vNumeroSiniestro", SqlDbType.VarChar, 20);
                prm[18].Value = oExpedienteBE.Expec_vNumeroSiniestro;
                prm[19] = new SqlParameter("@expec_dFechaSiniestro", SqlDbType.DateTime);
                prm[19].Value = oExpedienteBE.Expec_dFechaSiniestro;
                prm[20] = new SqlParameter("@expec_vLugarSiniestro", SqlDbType.VarChar, 250);
                prm[20].Value = oExpedienteBE.Expec_vLugarSiniestro;
                prm[21] = new SqlParameter("@tablc_iIdTablaCodigoAreaTraslado", SqlDbType.Int);
                prm[21].Value = oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado;
                prm[22] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int);
                prm[22].Value = oExpedienteBE.Tablc_iIdCodigoAreaTraslado;
                prm[23] = new SqlParameter("@expec_vObservacionExpediente", SqlDbType.VarChar, 2000);
                prm[23].Value = oExpedienteBE.Expec_vObservacionExpediente;
                prm[24] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int);
                prm[24].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;
                prm[25] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[25].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;
                prm[26] = new SqlParameter("@expec_vEjecutorCoactivo", SqlDbType.VarChar, 100);
                prm[26].Value = oExpedienteBE.Expec_vEjecutorCoactivo;
                prm[27] = new SqlParameter("@expec_vTitularCobranza", SqlDbType.VarChar, 100);
                prm[27].Value = oExpedienteBE.Expec_vTitularCobranza;
                prm[28] = new SqlParameter("@expec_vAuxiliarCoactivo", SqlDbType.VarChar, 100);
                prm[28].Value = oExpedienteBE.Expec_vAuxiliarCoactivo;
                prm[29] = new SqlParameter("@expec_vEntidadDelegada", SqlDbType.VarChar, 100);
                prm[29].Value = oExpedienteBE.Expec_vEntidadDelegada;
                prm[30] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[30].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[31] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[31].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                prm[32] = new SqlParameter("@expec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[32].Value = oExpedienteBE.Expec_iIdUsuarioRegistra;

                prm[33] = new SqlParameter("@tablc_iIdTablaCodigoTipoMarca", SqlDbType.Int);
                prm[33].Value = oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca;
                prm[34] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[34].Value = oExpedienteBE.Tablc_iIdCodigoTipoMarca;
                prm[35] = new SqlParameter("@expec_vDescripcionMarca", SqlDbType.VarChar, 200);
                prm[35].Value = oExpedienteBE.Expec_vDescripcionMarca;
                prm[36] = new SqlParameter("@tablc_iIdTablaCodigoClaseMarca", SqlDbType.Int);
                prm[36].Value = oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca;
                prm[37] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[37].Value = oExpedienteBE.Tablc_iIdCodigoClaseMarca;
                prm[38] = new SqlParameter("@expec_vTitularMarca", SqlDbType.VarChar, 100);
                prm[38].Value = oExpedienteBE.Expec_vTitularMarca;
                prm[39] = new SqlParameter("@expec_vUsuarioMarca", SqlDbType.VarChar, 100);
                prm[39].Value = oExpedienteBE.Expec_vUsuarioMarca;
                prm[40] = new SqlParameter("@expec_vNumeroCertificado", SqlDbType.VarChar, 15);
                prm[40].Value = oExpedienteBE.Expec_vNumeroCertificado;
                prm[41] = new SqlParameter("@expec_dFechaVigenciaRegistro", SqlDbType.DateTime);
                prm[41].Value = oExpedienteBE.Expec_dFechaVigenciaRegistro;

                prm[42] = new SqlParameter("@tablc_iIdTablaCodigoAmbito", SqlDbType.Int);
                prm[42].Value = oExpedienteBE.Tablc_iIdTablaCodigoAmbito;
                prm[43] = new SqlParameter("@tablc_iIdCodigoAmbito", SqlDbType.Int);
                prm[43].Value = oExpedienteBE.Tablc_iIdCodigoAmbito;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(ExpedienteBE oExpedienteBE)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[44];

                prm[0] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[2].Value = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                prm[4] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int);
                prm[4].Value = oExpedienteBE.Expec_iIdExpedienteAcumula;
                prm[5] = new SqlParameter("@expec_iIdExpedienteCoactivo", SqlDbType.Int);
                prm[5].Value = oExpedienteBE.Expec_iIdExpedienteCoactivo;
                prm[6] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[6].Value = oExpedienteBE.Expec_iIdExpedienteOrigen;
                prm[7] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar, 15);
                prm[7].Value = oExpedienteBE.Expec_vIdCodigoSilmax;
                prm[8] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[8].Value = oExpedienteBE.Expec_vNumeroExpediente;
                prm[9] = new SqlParameter("@expec_vNumeroExpediente_Anterior", SqlDbType.VarChar, 20);
                prm[9].Value = oExpedienteBE.Expec_vNumeroExpediente_Anterior;
                prm[10] = new SqlParameter("@expec_dFechaIngreso", SqlDbType.DateTime);
                prm[10].Value = oExpedienteBE.Expec_dFechaIngreso;
                prm[11] = new SqlParameter("@expec_dFechaNotificacion", SqlDbType.DateTime);
                prm[11].Value = oExpedienteBE.Expec_dFechaNotificacion;
                prm[12] = new SqlParameter("@tablc_iIdTablaCodigoRelevancia", SqlDbType.Int);
                prm[12].Value = oExpedienteBE.Tablc_iIdTablaCodigoRelevancia;
                prm[13] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int);
                prm[13].Value = oExpedienteBE.Tablc_iIdCodigoRelevancia;
                prm[14] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[14].Value = oExpedienteBE.Regic_vIdRegion;
                prm[15] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[15].Value = oExpedienteBE.Ubigc_vIdDepartamento;
                prm[16] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[16].Value = oExpedienteBE.Ubigc_vIdProvincia;
                prm[17] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[17].Value = oExpedienteBE.Ubigc_vIdDistrito;
                prm[18] = new SqlParameter("@expec_vNumeroSiniestro", SqlDbType.VarChar, 20);
                prm[18].Value = oExpedienteBE.Expec_vNumeroSiniestro;
                prm[19] = new SqlParameter("@expec_dFechaSiniestro", SqlDbType.DateTime);
                prm[19].Value = oExpedienteBE.Expec_dFechaSiniestro;
                prm[20] = new SqlParameter("@expec_vLugarSiniestro", SqlDbType.VarChar, 250);
                prm[20].Value = oExpedienteBE.Expec_vLugarSiniestro;
                prm[21] = new SqlParameter("@tablc_iIdTablaCodigoAreaTraslado", SqlDbType.Int);
                prm[21].Value = oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado;
                prm[22] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int);
                prm[22].Value = oExpedienteBE.Tablc_iIdCodigoAreaTraslado;
                prm[23] = new SqlParameter("@expec_vObservacionExpediente", SqlDbType.VarChar, 2000);
                prm[23].Value = oExpedienteBE.Expec_vObservacionExpediente;
                prm[24] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int);
                prm[24].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;
                prm[25] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[25].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;
                prm[26] = new SqlParameter("@expec_vEjecutorCoactivo", SqlDbType.VarChar, 100);
                prm[26].Value = oExpedienteBE.Expec_vEjecutorCoactivo;
                prm[27] = new SqlParameter("@expec_vTitularCobranza", SqlDbType.VarChar, 100);
                prm[27].Value = oExpedienteBE.Expec_vTitularCobranza;
                prm[28] = new SqlParameter("@expec_vAuxiliarCoactivo", SqlDbType.VarChar, 100);
                prm[28].Value = oExpedienteBE.Expec_vAuxiliarCoactivo;
                prm[29] = new SqlParameter("@expec_vEntidadDelegada", SqlDbType.VarChar, 100);
                prm[29].Value = oExpedienteBE.Expec_vEntidadDelegada;
                prm[30] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[30].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[31] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[31].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                prm[32] = new SqlParameter("@expec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[32].Value = oExpedienteBE.Expec_iIdUsuarioRegistra;

                prm[33] = new SqlParameter("@tablc_iIdTablaCodigoTipoMarca", SqlDbType.Int);
                prm[33].Value = oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca;
                prm[34] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[34].Value = oExpedienteBE.Tablc_iIdCodigoTipoMarca;
                prm[35] = new SqlParameter("@expec_vDescripcionMarca", SqlDbType.VarChar, 200);
                prm[35].Value = oExpedienteBE.Expec_vDescripcionMarca;
                prm[36] = new SqlParameter("@tablc_iIdTablaCodigoClaseMarca", SqlDbType.Int);
                prm[36].Value = oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca;
                prm[37] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[37].Value = oExpedienteBE.Tablc_iIdCodigoClaseMarca;
                prm[38] = new SqlParameter("@expec_vTitularMarca", SqlDbType.VarChar, 100);
                prm[38].Value = oExpedienteBE.Expec_vTitularMarca;
                prm[39] = new SqlParameter("@expec_vUsuarioMarca", SqlDbType.VarChar, 100);
                prm[39].Value = oExpedienteBE.Expec_vUsuarioMarca;
                prm[40] = new SqlParameter("@expec_vNumeroCertificado", SqlDbType.VarChar, 15);
                prm[40].Value = oExpedienteBE.Expec_vNumeroCertificado;
                prm[41] = new SqlParameter("@expec_dFechaVigenciaRegistro", SqlDbType.DateTime);
                prm[41].Value = oExpedienteBE.Expec_dFechaVigenciaRegistro;

                prm[42] = new SqlParameter("@tablc_iIdTablaCodigoAmbito", SqlDbType.Int);
                prm[42].Value = oExpedienteBE.Tablc_iIdTablaCodigoAmbito;
                prm[43] = new SqlParameter("@tablc_iIdCodigoAmbito", SqlDbType.Int);
                prm[43].Value = oExpedienteBE.Tablc_iIdCodigoAmbito;

                //Ejecutar Comando.
                int retorno = 0;

                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int Modificar(ExpedienteBE oExpedienteBE)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try 
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[45];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[3] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[3].Value = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[4] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[4].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                prm[5] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int);
                prm[5].Value = oExpedienteBE.Expec_iIdExpedienteAcumula;
                prm[6] = new SqlParameter("@expec_iIdExpedienteCoactivo", SqlDbType.Int);
                prm[6].Value = oExpedienteBE.Expec_iIdExpedienteCoactivo;
                prm[7] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[7].Value = oExpedienteBE.Expec_iIdExpedienteOrigen;
                prm[8] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar, 15);
                prm[8].Value = oExpedienteBE.Expec_vIdCodigoSilmax;
                prm[9] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[9].Value = oExpedienteBE.Expec_vNumeroExpediente;
                prm[10] = new SqlParameter("@expec_vNumeroExpediente_Anterior", SqlDbType.VarChar, 20);
                prm[10].Value = oExpedienteBE.Expec_vNumeroExpediente_Anterior;
                prm[11] = new SqlParameter("@expec_dFechaIngreso", SqlDbType.DateTime);
                prm[11].Value = oExpedienteBE.Expec_dFechaIngreso;
                prm[12] = new SqlParameter("@expec_dFechaNotificacion", SqlDbType.DateTime);
                prm[12].Value = oExpedienteBE.Expec_dFechaNotificacion;
                prm[13] = new SqlParameter("@tablc_iIdTablaCodigoRelevancia", SqlDbType.Int);
                prm[13].Value = oExpedienteBE.Tablc_iIdTablaCodigoRelevancia;
                prm[14] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int);
                prm[14].Value = oExpedienteBE.Tablc_iIdCodigoRelevancia;
                prm[15] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[15].Value = oExpedienteBE.Regic_vIdRegion;
                prm[16] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[16].Value = oExpedienteBE.Ubigc_vIdDepartamento;
                prm[17] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[17].Value = oExpedienteBE.Ubigc_vIdProvincia;
                prm[18] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[18].Value = oExpedienteBE.Ubigc_vIdDistrito;
                prm[19] = new SqlParameter("@expec_vNumeroSiniestro", SqlDbType.VarChar, 20);
                prm[19].Value = oExpedienteBE.Expec_vNumeroSiniestro;
                prm[20] = new SqlParameter("@expec_dFechaSiniestro", SqlDbType.DateTime);
                prm[20].Value = oExpedienteBE.Expec_dFechaSiniestro;
                prm[21] = new SqlParameter("@expec_vLugarSiniestro", SqlDbType.VarChar, 250);
                prm[21].Value = oExpedienteBE.Expec_vLugarSiniestro;
                prm[22] = new SqlParameter("@tablc_iIdTablaCodigoAreaTraslado", SqlDbType.Int);
                prm[22].Value = oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado;
                prm[23] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int);
                prm[23].Value = oExpedienteBE.Tablc_iIdCodigoAreaTraslado;
                prm[24] = new SqlParameter("@expec_vObservacionExpediente", SqlDbType.VarChar, 2000);
                prm[24].Value = oExpedienteBE.Expec_vObservacionExpediente;
                prm[25] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int);
                prm[25].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;
                prm[26] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[26].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;
                prm[27] = new SqlParameter("@expec_vEjecutorCoactivo", SqlDbType.VarChar, 100);
                prm[27].Value = oExpedienteBE.Expec_vEjecutorCoactivo;
                prm[28] = new SqlParameter("@expec_vTitularCobranza", SqlDbType.VarChar, 100);
                prm[28].Value = oExpedienteBE.Expec_vTitularCobranza;
                prm[29] = new SqlParameter("@expec_vAuxiliarCoactivo", SqlDbType.VarChar, 100);
                prm[29].Value = oExpedienteBE.Expec_vAuxiliarCoactivo;
                prm[30] = new SqlParameter("@expec_vEntidadDelegada", SqlDbType.VarChar, 100);
                prm[30].Value = oExpedienteBE.Expec_vEntidadDelegada;
                prm[31] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[31].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[32] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[32].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                prm[33] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int);
                prm[33].Value = oExpedienteBE.Expec_iIdUsuarioModifica;

                prm[34] = new SqlParameter("@tablc_iIdTablaCodigoTipoMarca", SqlDbType.Int);
                prm[34].Value = oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca;
                prm[35] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[35].Value = oExpedienteBE.Tablc_iIdCodigoTipoMarca;
                prm[36] = new SqlParameter("@expec_vDescripcionMarca", SqlDbType.VarChar, 200);
                prm[36].Value = oExpedienteBE.Expec_vDescripcionMarca;
                prm[37] = new SqlParameter("@tablc_iIdTablaCodigoClaseMarca", SqlDbType.Int);
                prm[37].Value = oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca;
                prm[38] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[38].Value = oExpedienteBE.Tablc_iIdCodigoClaseMarca;
                prm[39] = new SqlParameter("@expec_vTitularMarca", SqlDbType.VarChar, 100);
                prm[39].Value = oExpedienteBE.Expec_vTitularMarca;
                prm[40] = new SqlParameter("@expec_vUsuarioMarca", SqlDbType.VarChar, 100);
                prm[40].Value = oExpedienteBE.Expec_vUsuarioMarca;
                prm[41] = new SqlParameter("@expec_vNumeroCertificado", SqlDbType.VarChar, 15);
                prm[41].Value = oExpedienteBE.Expec_vNumeroCertificado;
                prm[42] = new SqlParameter("@expec_dFechaVigenciaRegistro", SqlDbType.DateTime);
                prm[42].Value = oExpedienteBE.Expec_dFechaVigenciaRegistro;

                prm[43] = new SqlParameter("@tablc_iIdTablaCodigoAmbito", SqlDbType.Int);
                prm[43].Value = oExpedienteBE.Tablc_iIdTablaCodigoAmbito;
                prm[44] = new SqlParameter("@tablc_iIdCodigoAmbito", SqlDbType.Int);
                prm[44].Value = oExpedienteBE.Tablc_iIdCodigoAmbito;

                //Ejecutar Comando.
                int retorno = 0;

                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int Modificar(ExpedienteBE oExpedienteBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[45];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[3] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[3].Value = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[4] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[4].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                prm[5] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int);
                prm[5].Value = oExpedienteBE.Expec_iIdExpedienteAcumula;
                prm[6] = new SqlParameter("@expec_iIdExpedienteCoactivo", SqlDbType.Int);
                prm[6].Value = oExpedienteBE.Expec_iIdExpedienteCoactivo;
                prm[7] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[7].Value = oExpedienteBE.Expec_iIdExpedienteOrigen; 
                prm[8] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar, 15);
                prm[8].Value = oExpedienteBE.Expec_vIdCodigoSilmax;
                prm[9] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[9].Value = oExpedienteBE.Expec_vNumeroExpediente;
                prm[10] = new SqlParameter("@expec_vNumeroExpediente_Anterior", SqlDbType.VarChar, 20);
                prm[10].Value = oExpedienteBE.Expec_vNumeroExpediente_Anterior;
                prm[11] = new SqlParameter("@expec_dFechaIngreso", SqlDbType.DateTime);
                prm[11].Value = oExpedienteBE.Expec_dFechaIngreso;
                prm[12] = new SqlParameter("@expec_dFechaNotificacion", SqlDbType.DateTime);
                prm[12].Value = oExpedienteBE.Expec_dFechaNotificacion;
                prm[13] = new SqlParameter("@tablc_iIdTablaCodigoRelevancia", SqlDbType.Int);
                prm[13].Value = oExpedienteBE.Tablc_iIdTablaCodigoRelevancia;
                prm[14] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int);
                prm[14].Value = oExpedienteBE.Tablc_iIdCodigoRelevancia;
                prm[15] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[15].Value = oExpedienteBE.Regic_vIdRegion;
                prm[16] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[16].Value = oExpedienteBE.Ubigc_vIdDepartamento;
                prm[17] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[17].Value = oExpedienteBE.Ubigc_vIdProvincia;
                prm[18] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[18].Value = oExpedienteBE.Ubigc_vIdDistrito;
                prm[19] = new SqlParameter("@expec_vNumeroSiniestro", SqlDbType.VarChar, 20);
                prm[19].Value = oExpedienteBE.Expec_vNumeroSiniestro;
                prm[20] = new SqlParameter("@expec_dFechaSiniestro", SqlDbType.DateTime);
                prm[20].Value = oExpedienteBE.Expec_dFechaSiniestro;
                prm[21] = new SqlParameter("@expec_vLugarSiniestro", SqlDbType.VarChar,250);
                prm[21].Value = oExpedienteBE.Expec_vLugarSiniestro;
                prm[22] = new SqlParameter("@tablc_iIdTablaCodigoAreaTraslado", SqlDbType.Int);
                prm[22].Value = oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado;
                prm[23] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int);
                prm[23].Value = oExpedienteBE.Tablc_iIdCodigoAreaTraslado;
                prm[24] = new SqlParameter("@expec_vObservacionExpediente", SqlDbType.VarChar, 2000);
                prm[24].Value = oExpedienteBE.Expec_vObservacionExpediente;
                prm[25] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int);
                prm[25].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;
                prm[26] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[26].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;
                prm[27] = new SqlParameter("@expec_vEjecutorCoactivo", SqlDbType.VarChar, 100);
                prm[27].Value = oExpedienteBE.Expec_vEjecutorCoactivo;
                prm[28] = new SqlParameter("@expec_vTitularCobranza", SqlDbType.VarChar, 100);
                prm[28].Value = oExpedienteBE.Expec_vTitularCobranza;
                prm[29] = new SqlParameter("@expec_vAuxiliarCoactivo", SqlDbType.VarChar, 100);
                prm[29].Value = oExpedienteBE.Expec_vAuxiliarCoactivo;
                prm[30] = new SqlParameter("@expec_vEntidadDelegada", SqlDbType.VarChar, 100);
                prm[30].Value = oExpedienteBE.Expec_vEntidadDelegada;
                prm[31] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[31].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[32] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[32].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                prm[33] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int);
                prm[33].Value = oExpedienteBE.Expec_iIdUsuarioModifica;

                prm[34] = new SqlParameter("@tablc_iIdTablaCodigoTipoMarca", SqlDbType.Int);
                prm[34].Value = oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca;
                prm[35] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[35].Value = oExpedienteBE.Tablc_iIdCodigoTipoMarca;
                prm[36] = new SqlParameter("@expec_vDescripcionMarca", SqlDbType.VarChar, 200);
                prm[36].Value = oExpedienteBE.Expec_vDescripcionMarca;
                prm[37] = new SqlParameter("@tablc_iIdTablaCodigoClaseMarca", SqlDbType.Int);
                prm[37].Value = oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca;
                prm[38] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[38].Value = oExpedienteBE.Tablc_iIdCodigoClaseMarca;
                prm[39] = new SqlParameter("@expec_vTitularMarca", SqlDbType.VarChar, 100);
                prm[39].Value = oExpedienteBE.Expec_vTitularMarca;
                prm[40] = new SqlParameter("@expec_vUsuarioMarca", SqlDbType.VarChar, 100);
                prm[40].Value = oExpedienteBE.Expec_vUsuarioMarca;
                prm[41] = new SqlParameter("@expec_vNumeroCertificado", SqlDbType.VarChar, 15);
                prm[41].Value = oExpedienteBE.Expec_vNumeroCertificado;
                prm[42] = new SqlParameter("@expec_dFechaVigenciaRegistro", SqlDbType.DateTime);
                prm[42].Value = oExpedienteBE.Expec_dFechaVigenciaRegistro;

                prm[43] = new SqlParameter("@tablc_iIdTablaCodigoAmbito", SqlDbType.Int);
                prm[43].Value = oExpedienteBE.Tablc_iIdTablaCodigoAmbito;
                prm[44] = new SqlParameter("@tablc_iIdCodigoAmbito", SqlDbType.Int);
                prm[44].Value = oExpedienteBE.Tablc_iIdCodigoAmbito;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int ModificarEstadoExpediente(ExpedienteBE oExpedienteBE)
        {
          try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_MODIFICA_ESTADO";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;

                prm[1] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;

                prm[2] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[2].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[3].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[4].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[5] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[5].Value = oExpedienteBE.Expec_iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;
                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ModificarDependencia(ExpedienteBE oExpedienteBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ENTIDAD_DEPENDENCIA";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@iIdEexpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;

                prm[1] = new SqlParameter("@iIdEtidadDependencia", SqlDbType.Int, 4);
                prm[1].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                
                //Ejecutar Comando.
                //Ejecutar Comando.
                int retorno = 0;
                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int EliminarExpediente(ExpedienteBE oExpedienteBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ELIMINAR";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[2].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[3] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[3].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[4] = new SqlParameter("@expec_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[4].Value = oExpedienteBE.Expec_iIdUsuarioElimina;

                //Ejecutar Comando.
                int retorno = 0;
                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
                     
        public int ModificarEstadoExpediente(ExpedienteBE oExpedienteBE, Transaccion oTransaccion)
        {            
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int,4);
                prm[0].Value = oExpedienteBE.Expec_iIdExpediente;
                
                prm[1] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int,4);
                prm[1].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                
                prm[2] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int,4);
                prm[2].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                
                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int,4);
                prm[3].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                
                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int,4);
                prm[4].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                
                prm[5] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int,4);
                prm[5].Value = oExpedienteBE.Expec_iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AsociarAdministrativo(int idExpedienteAdministrativo, int idExpediente, int iIdUsuarioModifica, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASOCIAR_ADMINISTRATIVO";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@idExpedienteAdministrativo", SqlDbType.Int, 4);
                prm[0].Value = idExpedienteAdministrativo;

                prm[1] = new SqlParameter("@idExpediente", SqlDbType.Int, 4);
                prm[1].Value = idExpediente;

                prm[2] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[2].Value = iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcumularExpediente(int iIdExpedienteAcumular, int idExpediente, int iIdUsuarioModifica, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ACUMULAR_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int, 4);
                prm[0].Value = iIdExpedienteAcumular;

                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[1].Value = idExpediente;

                prm[2] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[2].Value = iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int EliminarAsociarAdministrativo(int idExpediente, int iIdUsuarioModifica, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASOCIAR_ADMINISTRATIVO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@idExpediente", SqlDbType.Int, 4);
                prm[0].Value = idExpediente;

                prm[1] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[1].Value = iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int EliminarExpedienteAcumulado(int idExpediente, int iIdUsuarioModifica, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ACUMULADO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = idExpediente;

                prm[1] = new SqlParameter("@expec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[1].Value = iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GenerarExpedienteJudicial( int iIdExpedienteOrigen, int iIdAreaGestion_TipoExpediente_Origen, int iIdAreaGestion_TipoExpediente_Destino, int iIdUsuarioRegistra, Transaccion oTransaccion)
        {            
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_GENERA_EXPEDIENTE_JUDICIAL";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[0].Value = iIdExpedienteOrigen;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente_Origen", SqlDbType.Int);
                prm[1].Value = iIdAreaGestion_TipoExpediente_Origen;
                prm[2] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente_Destino", SqlDbType.Int);
                prm[2].Value = iIdAreaGestion_TipoExpediente_Destino;
                prm[3] = new SqlParameter("@expec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[3].Value = iIdUsuarioRegistra;

                //Ejecutar Comando.
                string retorno = "";

                if (oTransaccion == null)
                {
                    retorno = Convert.ToString(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToString(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        #endregion "Transaccionales"
    }
}
