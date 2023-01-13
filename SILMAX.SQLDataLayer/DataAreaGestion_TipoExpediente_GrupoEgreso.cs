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
    public class DataAreaGestion_TipoExpediente_GrupoEgreso : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_GrupoEgreso()
        {
        }

        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_GRUPOEGRESO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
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
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psGrupoEgreso, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	MIGUEL ALMEYDA
             * Fecha	:	11/02/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_GRUPOEGRESO_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@vGrupoEgreso", SqlDbType.VarChar, 100);
                prm[1].Value = psGrupoEgreso;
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


        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Insertar(AreaGestion_TipoExpediente_GrupoEgresoBE oAreaGestion_TipoExpediente_GrupoEgresoBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_GRUPOEGRESO";
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_GrupoEgresoBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoGrupoEgreso", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_GrupoEgresoBE.Tablc_iIdCodigoGrupoEgreso;
                prm[2] = new SqlParameter("@atgec_iIdUsuarioRegistra ", SqlDbType.Int);
                prm[2].Value = oAreaGestion_TipoExpediente_GrupoEgresoBE.Atgec_iIdUsuarioRegistra;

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

        public int Eliminar(AreaGestion_TipoExpediente_GrupoEgresoBE oAreaGestion_TipoExpediente_GrupoEgresoBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_GRUPOEGRESO";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_GrupoEgresoBE.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;
                prm[1] = new SqlParameter("@atgec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_GrupoEgresoBE.Atgec_iIdUsuarioElimina;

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
