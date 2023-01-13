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
    public sealed class DataAreaGestion_TipoExpediente_ViaProcedimental : ServicedComponent    
    {
        public DataAreaGestion_TipoExpediente_ViaProcedimental()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_VIAPROCEDIMENTAL";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;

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

        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psViaProcedimental, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	MIGUEL ALMEYDA
             * Fecha	:
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_VIAPROCEDIMENTAL_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@vViaProcedimental", SqlDbType.VarChar, 100);
                prm[1].Value = psViaProcedimental;
                prm[2] = new SqlParameter("@opcion", SqlDbType.Int);
                prm[2].Value = piOpcion;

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

        public int Insertar(AreaGestion_TipoExpediente_ViaProcedimentalBE oAreaGestion_TipoExpediente_ViaProcedimentalBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_VIAPROCEDIMENTAL";
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_ViaProcedimentalBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoViaProcedimental", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_ViaProcedimentalBE.Tablc_iIdCodigoViaProcedimental;
                prm[2] = new SqlParameter("@agvpc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[2].Value = oAreaGestion_TipoExpediente_ViaProcedimentalBE.Agvpc_iIdUsuarioRegistra;

                int retorno = 0;

                if (oTransaccion != null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }

                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(AreaGestion_TipoExpediente_ViaProcedimentalBE oAreaGestion_TipoExpediente_ViaProcedimentalBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_VIAPROCEDIMENTAL";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_ViaProcedimentalBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[1] = new SqlParameter("@agvpc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_ViaProcedimentalBE.Agvpc_iIdUsuarioElimina;

                int retorno = 0;
                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


    }
}
