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
    public sealed class DataAreaGestion_TipoExpediente_Pretension : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_Pretension()
        {
        }

        #region "No Transaccionales"


        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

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

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PRETENSION";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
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

        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente,string psPretension,int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	11/02/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@vPretension", SqlDbType.VarChar, 100);
                prm[1].Value = psPretension;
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

        public int Insertar(AreaGestion_TipoExpediente_PretensionBE oAreaGestion_TipoExpediente_PretensionBE, Transaccion oTransaccion) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	13/02/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_PretensionBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoPretension", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_PretensionBE.Tablc_iIdCodigoPretension;
                prm[2] = new SqlParameter("@agtpc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[2].Value = oAreaGestion_TipoExpediente_PretensionBE.Agtpc_iIdUsuarioRegistra;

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

        public int Eliminar(AreaGestion_TipoExpediente_PretensionBE oAreaGestion_TipoExpediente_PretensionBE)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	12/02/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_PretensionBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@agtpc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_PretensionBE.Agtpc_iIdUsuarioElimina;
                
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
