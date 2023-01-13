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
    public sealed class DataCompetencia : ServicedComponent
    {
        public DataCompetencia()
        {
        }
        
        #region "NoTransaccionales"

        public DataTable ListarCompetenciaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_COMPETENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[1].Value = piIdCodigoAreaGestion;
             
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

        public DataTable ListarCompetenciaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_COMPETENCIA_AREAGESTION_TIPOEXPEDIENTE_02";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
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


        #endregion "NoTransaccionales"

        #region "Transaccionales"



        #endregion "Transaccionales"
    }
}
