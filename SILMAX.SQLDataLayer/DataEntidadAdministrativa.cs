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
    public sealed class DataEntidadAdministrativa : ServicedComponent
    {
        public DataEntidadAdministrativa()
        {
        }

        #region "NoTransaccionales"

        public DataTable ListarEntidadAdministrativaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDADADMINISTRATIVA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@iIdCodigoAreaGestion", SqlDbType.Int);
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


        #endregion "NoTransaccionales"

        #region "Transaccionales"



        #endregion "Transaccionales"
    }
}
