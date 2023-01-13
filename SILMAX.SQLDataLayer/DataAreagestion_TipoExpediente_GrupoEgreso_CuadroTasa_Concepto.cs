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
    public sealed class DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto : ServicedComponent
    {
        public DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto()
        {
        }
        
        #region "NoTransaccionales"
        
        public DataTable Listar(int piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_GRUPOEGRESO_CUADROTASA_CONCEPTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa", SqlDbType.Int);
                prm[0].Value = piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;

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
