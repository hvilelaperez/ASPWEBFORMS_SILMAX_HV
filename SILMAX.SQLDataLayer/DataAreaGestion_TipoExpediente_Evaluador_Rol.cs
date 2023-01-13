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
    /// datos de la tabla SILT_AreaGestion_TipoExpediente_Evaluador_Rol
    /// Creador         : Gustavo Cuentas
    /// Fecha Creacion  : 19/03/2009
    /// </summary>
    [Transaction(TransactionOption.Supported)]
    public sealed class DataAreaGestion_TipoExpediente_Evaluador_Rol: ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_Evaluador_Rol()
        { 
        
        }

        #region "No Transaccionales"
        /// <summary>
        /// Obtiene una lista de la distribuciones 
        /// porcentuales por Roles
        /// Autor           : Gustavo Cuentas
        /// FEcha Creacion  : 19/03/2009
        /// </summary>
        /// <param name="atevc_iIdAreaGestion_TipoExpediente_Evaluador">Codigo del Evaluador</param>
        /// <returns>DataTable</returns>
        public DataTable ListarDistribuciondeRoles(int atevc_iIdAreaGestion_TipoExpediente_Evaluador, int? atevc_nListaTotal)
        {
            try
            {
                string strProcedimiento = "SILSS_ListarDistribucionRol";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@atevc_iIdAreaGestion_TipoExpediente_Evaluador", SqlDbType.Int);
                prm[0].Value = atevc_iIdAreaGestion_TipoExpediente_Evaluador;
                if (atevc_nListaTotal != null)
                {
                    prm[1] = new SqlParameter("@atevc_nListaTotal", SqlDbType.Int);
                    prm[1].Value = atevc_nListaTotal;
                }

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

        public DataTable ListarPersonasPorRol(int tablc_iIdCodigoRol) {

            try
            {
                string strProcedimiento = "SILSS_ListarPersonasPorRol";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoRol", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoRol;
              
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
