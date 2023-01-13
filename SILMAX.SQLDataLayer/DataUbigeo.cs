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
    public sealed class DataUbigeo : ServicedComponent
    {
        public DataUbigeo()
        {
        }

        #region "NoTransaccionales"

        public DataTable ListarDistritos(String psIdDepartamento, String psIdProvincia)
        {          
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_DISTRITO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@IdDepartamento", SqlDbType.VarChar, 6);
                prm[0].Value = psIdDepartamento;
                prm[1] = new SqlParameter("@IdProvincia", SqlDbType.VarChar, 6);
                prm[1].Value = psIdProvincia;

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

        public DataTable ListarProvincias(String psIdDepartamento)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PROVINCIA";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@IdDepartamento", SqlDbType.VarChar, 6);
                prm[0].Value = psIdDepartamento;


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

        public DataTable ListarDepartamentos(String psIdRegion)
        {            
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_DEPARTAMENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@IdRegion", SqlDbType.VarChar,2);
                prm[0].Value = psIdRegion;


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

        public DataTable ListarRegiones()
        {            
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_REGION";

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

        #endregion "NoTransaccionales"

        #region "Transaccionales"

      

        #endregion "Transaccionales"
    }
}
