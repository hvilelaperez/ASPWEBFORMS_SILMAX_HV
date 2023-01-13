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
    public sealed class DataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago : ServicedComponent
    {
        public DataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago()
        {
        }
        
        #region "NoTransaccionales"


        public DataTable Listar(int pIdAreaGestion_TipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PERSONAEMPRESA_AREAGESTION_TIPOEXPEDIENTE_APROBADORPAGO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@piIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = pIdAreaGestion_TipoExpediente;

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
