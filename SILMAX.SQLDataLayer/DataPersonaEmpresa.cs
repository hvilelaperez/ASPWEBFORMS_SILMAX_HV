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
    public sealed class DataPersonaEmpresa : ServicedComponent
    {
        public DataPersonaEmpresa()
        {
        }

        #region "No transaccionales"

        public DataTable Listar(int tablc_iIdCodigoPersonaEmpresa, string peemc_vNombrePersonaEmpresa, string peemc_vNumeroCodigoCIP, string peemc_vNumeroDocumentoIdentidad)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PERSONAEMPRESA";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@tablc_iIdCodigoPersonaEmpresa", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoPersonaEmpresa;
                prm[1] = new SqlParameter("@peemc_vNombrePersonaEmpresa", SqlDbType.VarChar, 100);
                prm[1].Value = peemc_vNombrePersonaEmpresa;
                prm[2] = new SqlParameter("@peemc_vNumeroCodigoCIP", SqlDbType.VarChar, 20);
                prm[2].Value = peemc_vNumeroCodigoCIP;
                prm[3] = new SqlParameter("@peemc_vNumeroDocumentoIdentidad", SqlDbType.VarChar, 20);
                prm[3].Value = peemc_vNumeroDocumentoIdentidad;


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

        public DataTable ListarTipoPersona(int tablc_iIdTablaCodigoPersonaEmpresa, int tablc_iIdCodigoPersonaEmpresa)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TIPOPERSONAEMPRESA";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdTablaCodigoPersonaEmpresa", SqlDbType.Int);
                prm[0].Value = tablc_iIdTablaCodigoPersonaEmpresa;
                prm[1] = new SqlParameter("@tablc_iIdCodigoPersonaEmpresa", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoPersonaEmpresa;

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

        public DataTable ListarTipoPersonaFacturada()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PERSONAEMPRESA_FACTURADA";


                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento);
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

        public DataTable ListarEmpleadoPorEmpresa(int peemc_iIdPersonaEmpresa)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EMPLEADOS_POR_EMPRESA";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[0].Value = peemc_iIdPersonaEmpresa;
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


        //---------------------



        #endregion

    }
}
