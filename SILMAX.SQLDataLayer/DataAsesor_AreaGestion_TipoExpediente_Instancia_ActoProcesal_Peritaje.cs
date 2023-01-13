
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
    public sealed class DataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje : ServicedComponent
    {
        public DataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje()
        {
        }

        #region "NoTransaccionales"

        public DataTable Listar(int iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje, int iIdAsesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ASESOR_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_ACTOPROCESAL_PERITAJE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@aapec_iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje", SqlDbType.Int, 4);
                prm[0].Value = iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[2].Value = iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento,prm);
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
