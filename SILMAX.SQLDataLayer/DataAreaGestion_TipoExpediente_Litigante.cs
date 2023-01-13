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

    public sealed class DataAreaGestion_TipoExpediente_Litigante : ServicedComponent    
    {
        public DataAreaGestion_TipoExpediente_Litigante()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_LITIGANTE";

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

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcion, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_LITIGANTE_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@Descripcion", SqlDbType.Text, 200);
                prm[1].Value = psDescripcion;
                prm[2] = new SqlParameter("@Opcion", SqlDbType.Int);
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

        public int Insertar(AreaGestion_TipoExpediente_LitiganteBE oAreaGestion_TipoExpediente_LitiganteBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_LITIGANTE";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oAreaGestion_TipoExpediente_LitiganteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int, 4);
                prm[1].Value = oAreaGestion_TipoExpediente_LitiganteBE.Tablc_iIdCodigoLitigante;
                prm[2] = new SqlParameter("@atelc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[2].Value = oAreaGestion_TipoExpediente_LitiganteBE.Atelc_iIdUsuarioRegistra;

                //Ejecutar Comando.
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
        
        public int Eliminar(AreaGestion_TipoExpediente_LitiganteBE oAreaGestion_TipoExpediente_LitiganteBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_LITIGANTE";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oAreaGestion_TipoExpediente_LitiganteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int, 4);
                prm[1].Value = oAreaGestion_TipoExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante;
                prm[2] = new SqlParameter("@atelc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[2].Value = oAreaGestion_TipoExpediente_LitiganteBE.Atelc_iIdUsuarioElimina;

                //Ejecutar Comando.
                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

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
