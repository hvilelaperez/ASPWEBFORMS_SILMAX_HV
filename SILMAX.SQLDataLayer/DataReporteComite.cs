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
    public sealed class DataReporteComite : ServicedComponent
    {
        public DataReporteComite()
        {
        }

        #region "No Transaccionales"

        public DataTable ListarReporteProcesosArchivados
            (
                int piIdAreaGestion_TipoExpediente,
                int? piIdAreaGestion_TipoExpediente_Litigante,
                string pvIdDepartamento,
                int? piIdAsunto_AreaGestion_TipoExpediente,
                Decimal? pdMontoSentencia,
                int? piIdCodigoPena,
                DateTime? pdFechaArchivamiento_inicio, 
                DateTime? pdFechaArchivamiento_fin,
                int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int? piIdCodigoEstadoExpediente
            )
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/
             * Fecha	:	
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_COMITE";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[1].Value = Types.ConvertNullInt32(piIdAreaGestion_TipoExpediente_Litigante);
                prm[2] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Int);
                prm[2].Value = Types.ConvertNullString(pvIdDepartamento);
                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = Types.ConvertNullInt32(piIdAsunto_AreaGestion_TipoExpediente);
                prm[4] = new SqlParameter("@etarc_nMontoSentencia", SqlDbType.Decimal,22);
                prm[4].Value = Types.ConvertNullDecimal(pdMontoSentencia);
                prm[5] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int);
                prm[5].Value = Types.ConvertNullInt32(piIdCodigoPena);
                prm[6] = new SqlParameter("@etarc_dFechaArchivamiento_inicio", SqlDbType.DateTime);
                prm[6].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_inicio);
                prm[7] = new SqlParameter("@etarc_dFechaArchivamiento_fin", SqlDbType.DateTime);
                prm[7].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_fin);
                prm[8] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int);
                prm[8].Value = Types.ConvertNullInt32(piIdAreaGestion_TipoExpediente_FormaFinalizacion);
                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = Types.ConvertNullInt32(piIdCodigoEstadoExpediente);
                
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

        public DataTable ListarReporteArchivadoAgrupado(
                        int piIdAreaGestion_TipoExpediente,
                        int? piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        int? piIdAsunto_AreaGestion_TipoExpediente,
                        decimal? pnMontoSentencia,
                        int? piIdCodigoPena,
                        DateTime? pdFechaArchivamiento_inicio,
                        DateTime? pdFechaArchivamiento_fin,
                        int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        int? piIdCodigoEstadoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/
             * Fecha	:	
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_COMITE_ARCHIVADOS";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[1].Value = Types.ConvertNullInt32(piIdAreaGestion_TipoExpediente_Litigante);
                prm[2] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar,6);
                prm[2].Value = Types.ConvertNullString(pvIdDepartamento);
                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = Types.ConvertNullInt32(piIdAsunto_AreaGestion_TipoExpediente);
                prm[4] = new SqlParameter("@etarc_nMontoSentencia", SqlDbType.Decimal,23);
                prm[4].Value = Types.ConvertNullDecimal(pnMontoSentencia);
                prm[5] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int);
                prm[5].Value = Types.ConvertNullInt32(piIdCodigoPena);
                prm[6] = new SqlParameter("@etarc_dFechaArchivamiento_inicio", SqlDbType.DateTime);
                prm[6].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_inicio);
                prm[7] = new SqlParameter("@etarc_dFechaArchivamiento_fin", SqlDbType.DateTime);
                prm[7].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_fin);
                prm[8] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int);
                prm[8].Value = Types.ConvertNullInt32(piIdAreaGestion_TipoExpediente_FormaFinalizacion);
                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[9].Value = Types.ConvertNullInt32(piIdCodigoEstadoExpediente);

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

        public DataTable ListarReporteProcesosJudicialesAnio
            (
                         int piIdAreaGestion_TipoExpediente,
                         int? piIdAreaGestion_TipoExpediente_Litigante,
                         string pvIdDepartamento,
                         int? piIdAsunto_AreaGestion_TipoExpediente,
                         int? piIdCodigoPena,
                         int? piAnioCurso,
                         int? pimes_inicio,
                         int? pimes_fin,
                         int? piIdCodigoEstadoExpediente
            )
        {               
            /* 
             * Objetivo	:	
             * Author	:	Comsa/
             * Fecha	:	
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_COMITE_PROCESOS_JUDICIALES_AÑO";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int,4);
                prm[1].Value = Types.ConvertNullInt32(@piIdAreaGestion_TipoExpediente_Litigante);
                prm[2] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar,6);
                prm[2].Value = Types.ConvertNullString(pvIdDepartamento);
                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[3].Value = Types.ConvertNullInt32(piIdAsunto_AreaGestion_TipoExpediente);
                prm[4] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int,4);
                prm[4].Value = Types.ConvertNullInt32(piIdCodigoPena);
                prm[5] = new SqlParameter("@AnioCurso", SqlDbType.Int,4);
                prm[5].Value = Types.ConvertNullInt32(piAnioCurso);
                prm[6] = new SqlParameter("@mes_inicio", SqlDbType.Int,4);
                prm[6].Value = Types.ConvertNullInt32(pimes_inicio);
                prm[7] = new SqlParameter("@mes_fin", SqlDbType.Int, 4);
                prm[7].Value = Types.ConvertNullInt32(pimes_fin);
                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int, 4);
                prm[8].Value = Types.ConvertNullInt32(piIdCodigoEstadoExpediente);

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

        public DataTable ListarReporteProcedimientosAdministrativosPorcentaje(
                int piIdAreaGestion_TipoExpediente,
                int? piIdTipoCompetencia,
                string pvIdDepartamento,
                int? piIdAsunto_AreaGestion_TipoExpediente,
                decimal? pdMontoSentencia,
                int? piIdCodigoPena,
                DateTime? pdFechaArchivamiento_inicio,
                DateTime? pdFechaArchivamiento_fin,
                int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int? piIdCodigoEstadoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/
             * Fecha	:	
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_COMITE_PORCENTAJE";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@expec_iIdTipoCompetencia", SqlDbType.Int);
                prm[1].Value = Types.ConvertNullInt32(piIdTipoCompetencia);
                prm[2] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar,6);
                prm[2].Value = Types.ConvertNullString(pvIdDepartamento);
                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = Types.ConvertNullInt32(piIdAsunto_AreaGestion_TipoExpediente);
                prm[4] = new SqlParameter("@etarc_nMontoSentencia", SqlDbType.Decimal,23);
                prm[4].Value = Types.ConvertNullDecimal(pdMontoSentencia);
                prm[5] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int);
                prm[5].Value = Types.ConvertNullInt32(piIdCodigoPena);
                prm[6] = new SqlParameter("@etarc_dFechaArchivamiento_inicio", SqlDbType.DateTime);
                prm[6].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_inicio);
                prm[7] = new SqlParameter("@etarc_dFechaArchivamiento_fin", SqlDbType.DateTime);
                prm[7].Value = Types.ConvertNullDateTime(pdFechaArchivamiento_fin);
                prm[8] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int,4);
                prm[8].Value = Types.ConvertNullInt32(piIdAreaGestion_TipoExpediente_FormaFinalizacion);
                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int,4);
                prm[9].Value = Types.ConvertNullInt32(piIdCodigoEstadoExpediente);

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
