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
    public sealed class DataAreaGestion_TipoExpediente_Evaluador : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_Evaluador()
        {
        }

        #region "No Transaccional"
        public DataTable Listar(int? tablc_iIdCodigoAreaGestion, int? tablc_iIdCodigoTipoExpediente)
        {
            /* 
            * Objetivo	:	
            * Author	:	MIGUEL ALMEYDA RAMOS
            * Fecha	:	11/02/2009
            */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_DETALLE_POR_AREAGESTION_TIPOEXPEDIENTE_EVALUADOR";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@AreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;
                prm[1] = new SqlParameter("@TipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;
                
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


        public DataTable ListarEvaluacionesProgramadas(int? tablc_iIdCodigoAreaGestion, int? peric_iIdPeriodo)
        {
            try
            {
                string strProcedimiento = "SILS_ListarEvaluacionesProgramadas";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                if (tablc_iIdCodigoAreaGestion != null)
                    prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@peric_iIdPeriodo", SqlDbType.Int);
                if (peric_iIdPeriodo != null)
                    prm[1].Value = peric_iIdPeriodo;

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

        /// <summary>
        /// Obtiene El TipoExpediente Evaluador 
        /// </summary>
        /// <param name="atevc_iIdAreaGestion_TipoExpediente_Evaluador">
        /// Codigo Principal
        /// </param>
        /// <returns></returns>
        public DataTable ObtenerTipoExpedienteEvaluador(int atevc_iIdAreaGestion_TipoExpediente_Evaluador)
        {
            try
            {
                string strProcedimiento = "SILSS_ObtenerTipoExpedienteEvaluador";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@atevc_iIdAreaGestion_TipoExpediente_Evaluador", SqlDbType.Int);
                prm[0].Value = atevc_iIdAreaGestion_TipoExpediente_Evaluador;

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

        public DataTable ListarEvaluadoresPorTipoExpediente(int agtec_iIdAreaGestion_TipoExpediente)
        {

            try
            {
                string strProcedimiento = "SILSS_ListarEvaluadoresPorTipoExpediente";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;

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

        //#region "Transaccionales"

        //public int Insertar(AreaGestion_TipoExpediente_ExcepcionBE oAreaGestion_TipoExpediente_ExcepcionBE, Transaccion oTransaccion)
        //{
        //    try
        //    {
        //        string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";
        //        SqlParameter[] prm = new SqlParameter[3];

        //        prm[0] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
        //        prm[0].Value = oAreaGestion_TipoExpediente_ExcepcionBE.Agtec_iIdAreaGestion_TipoExpediente;
        //        prm[1] = new SqlParameter("@tablc_iIdCodigoExcepcion", SqlDbType.Int);
        //        prm[1].Value = oAreaGestion_TipoExpediente_ExcepcionBE.Tablc_iIdCodigoExcepcion;
        //        prm[2] = new SqlParameter("@ateec_iIdUsuarioRegistra", SqlDbType.Int);
        //        prm[2].Value = oAreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdUsuarioRegistra;

        //        int retorno = 0;

        //        if (oTransaccion != null)
        //        {
        //            retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
        //        }
        //        else
        //        {
        //            retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
        //        }

        //        return retorno;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public int Eliminar(AreaGestion_TipoExpediente_ExcepcionBE oAreaGestion_TipoExpediente_ExcepcionBE)
        //{
        //    try
        //    {
        //        string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";
        //        SqlParameter[] prm = new SqlParameter[2];

        //        prm[0] = new SqlParameter("@ateec_iIdAreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
        //        prm[0].Value = oAreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdAreaGestion_TipoExpediente_Excepcion;
        //        prm[1] = new SqlParameter("@ateec_iIdUsuarioElimina", SqlDbType.Int);
        //        prm[1].Value = oAreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdUsuarioElimina;
        //        int retorno = 0;
        //        retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

        //        return retorno;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //#endregion
    }
}
