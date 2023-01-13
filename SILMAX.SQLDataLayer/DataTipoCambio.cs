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
    public class DataTipoCambio : ServicedComponent
    {

        public DataTable Listar(
                DateTime pidFechaRegistra, 
                int piIdCodigoEstadoTipoCambio, 
                int piIdCodigoMoneda)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TIPOCAMBIO";

                SqlParameter[] prm = new SqlParameter[3];

            
                prm[0] = new SqlParameter("@ticac_dFechaRegistra", SqlDbType.DateTime);
                prm[0].Value = pidFechaRegistra;
                prm[1] = new SqlParameter("@tablc_iIdCodigoEstadoTipoCambio", SqlDbType.Int);
                prm[1].Value = piIdCodigoEstadoTipoCambio;

                prm[2] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[2].Value = piIdCodigoMoneda;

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
        
        public DataTable Listar(DateTime pidFechaRegistra, int piIdCodigoEstadoTipoCambio)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TIPOCAMBIO";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@ticac_dFechaRegistra", SqlDbType.DateTime);
                prm[0].Value = pidFechaRegistra;
                prm[1] = new SqlParameter("@tablc_iIdCodigoEstadoTipoCambio", SqlDbType.Int);
                prm[1].Value = piIdCodigoEstadoTipoCambio;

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


        public DataTable Listar(int piIdCodigoMoneda)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TIPOCAMBIO_ACTUAL";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[0].Value = piIdCodigoMoneda;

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


    }
}
