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
    public sealed class DataAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso()
        {
        }

        #region "No Transaccionales"
        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {                             
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[1];
                                          
                prm[0] = new SqlParameter("@atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso", SqlDbType.Int);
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

        #endregion

        #region "Transaccionales"

        #endregion
    }
}
