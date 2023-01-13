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
    public sealed class DataAreaGestion_TipoExpediente : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente()
        {
        }
        
        #region "NoTransaccionales"

        public DataTable Listar(int piIdCodigoAreaGestion, String piIdCodigoTipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = piIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.VarChar,35);
                prm[1].Value = piIdCodigoTipoExpediente;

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


        public int Retornar_IdAreaGestion_TipoExpediente(int piIdCodigoAreaGestion, String piIdCodigoTipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_Retornar_IdAreaGestion_TipoExpediente";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = piIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.VarChar, 35);
                prm[1].Value = piIdCodigoTipoExpediente;

                //Ejecutar Comando.
                int retorno =Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarAreaGestion_Por_TipoExpediente(int piIdCodigoTipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_AREAS_POR_TIPO_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdCodigoTipoExpediente;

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

        /// <summary>
        /// Autor           : Gustavo Cuentas
        /// Fecha Creacion  : 24/03/2009
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <returns></returns>
        public DataTable ListarAreaGestionTipoExpedientePorArea_Activos(int? tablc_iIdCodigoAreaGestion)
        {

            try
            {
                string NombreProcedimiento = "SILSS_ListarAreaGestionTipoExpedientePorArea_Activos";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                if (tablc_iIdCodigoAreaGestion != null)
                {
                    prm[0].Value = tablc_iIdCodigoAreaGestion;
                }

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

        //public int Insertar(UsuarioBE oUsuarioBE)
        //{
        //    return 1;
        //}

        //public int Modificar(UsuarioBE oUsuarioBE)
        //{
        //    return 1;
        //}

        //public int Eliminar(int IdUsuario,int IdUsuarioElimina)
        //{
        //    return 1;
        //}

        //public int ModeloLogicaNegocio(UsuarioBE oUsuarioBE, Transaccion oTransaccion)
        //{
        //    return 1;
        //}

        #endregion "Transaccionales"
    }
}
