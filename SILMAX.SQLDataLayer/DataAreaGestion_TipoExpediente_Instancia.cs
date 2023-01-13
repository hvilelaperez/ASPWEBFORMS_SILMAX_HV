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
    public sealed class DataAreaGestion_TipoExpediente_Instancia : ServicedComponent    
    {
        public DataAreaGestion_TipoExpediente_Instancia()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";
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
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psInstancia, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	MIGUEL ALMEYDA
             * Fecha	:	11/02/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@vInstancia", SqlDbType.VarChar, 100);
                prm[1].Value = psInstancia;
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

        public int Insertar(AreaGestion_TipoExpediente_InstanciaBE oAreaGestion_TipoExpediente_InstanciaBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";
                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_InstanciaBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoInstancia", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoInstancia;
                prm[2] = new SqlParameter("@ateic_iIdUsuarioRegistra", SqlDbType.Int);
                prm[2].Value = oAreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdUsuarioRegistra;
                prm[3] = new SqlParameter("@tablc_iIdCodigoNivelInstancia", SqlDbType.Int);
                prm[3].Value = oAreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoNivelInstancia;
                prm[4] = new SqlParameter("@Tablc_iIdTablaCodigoNivelInstancia", SqlDbType.Int);
                prm[4].Value = oAreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoNivelInstancia;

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

        public int Eliminar(AreaGestion_TipoExpediente_InstanciaBE oAreaGestion_TipoExpediente_InstanciaBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia ", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia;
                prm[1] = new SqlParameter("@ateic_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdUsuarioElimina;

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
