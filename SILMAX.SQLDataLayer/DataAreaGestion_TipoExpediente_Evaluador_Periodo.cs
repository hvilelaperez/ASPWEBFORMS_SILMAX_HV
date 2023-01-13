using System;
using System.Collections.Generic;
using System.Text;
using System.EnterpriseServices;
using System.Data;
using System.Data.SqlClient;

namespace SILMAX.SQLDataLayer
{
    /// <summary>
    /// Clase que interactua con el acceso de 
    /// datos de la tabla SILV_AreaGestion_TipoExpediente_Evaluador_Periodo
    /// Creador         : Gustavo Cuentas
    /// Fecha Creacion  : 19/03/2009
    /// </summary>
    [Transaction(TransactionOption.Supported)]
    public sealed class DataAreaGestion_TipoExpediente_Evaluador_Periodo : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_Evaluador_Periodo() { }

        #region "No Transaccionales"
            
        /// <summary>
        /// Obtiene una lista de los roles vinculados con las personas
        /// </summary>
        /// <param name="atevc_iIdAreaGestion_TipoExpediente_Evaluador"></param>
        /// <param name="aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol"></param>
        /// <returns></returns>
        public DataTable ListarEvaluadorPeriodoPersona(int atevc_iIdAreaGestion_TipoExpediente_Evaluador, int? aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol ){

            try
            {
                string strProcedimiento = "SILSS_ListarEvaluadorPeriodoPersona";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@atevc_iIdAreaGestion_TipoExpediente_Evaluador", SqlDbType.Int);
                prm[0].Value = atevc_iIdAreaGestion_TipoExpediente_Evaluador;

                prm[1] = new SqlParameter("@aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol", SqlDbType.Int);
                if (aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol != null)
                    prm[1].Value = aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol;

                DataSet dts;

                //Ejecutar Comando.
                dts = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), strProcedimiento, prm);
                if ((dts != null) && (dts.Tables.Count > 0) && (dts.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = dts.Tables[0];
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
