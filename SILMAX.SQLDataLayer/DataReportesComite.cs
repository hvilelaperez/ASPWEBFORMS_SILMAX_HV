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
    public sealed class DataReportesComite : ServicedComponent
    {
        public DataReportesComite()
        {
        }

        #region "No Transaccionales"
        public DataTable Listar(
                int piIdCodigoLitigante, 
                int pvIdDepartamento, 
                int piIdCodigoAsunto, 
                DateTime pdFechaArchivamiento_inicio, 
                DateTime pdFechaArchivamiento_fin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/
             * Fecha	:	
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REPORTE_COMITE";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[0].Value = piIdCodigoLitigante;
                prm[1] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.Int);
                prm[1].Value = pvIdDepartamento;
                prm[2] = new SqlParameter("@tablc_iIdCodigoAsunto", SqlDbType.Int);
                prm[2].Value = piIdCodigoAsunto;
                prm[3] = new SqlParameter("@etarc_dFechaArchivamiento_inicio", SqlDbType.DateTime);
                prm[3].Value = pdFechaArchivamiento_inicio;
                prm[4] = new SqlParameter("@etarc_dFechaArchivamiento_fin", SqlDbType.DateTime);
                prm[4].Value = pdFechaArchivamiento_fin;
                
                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento);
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
