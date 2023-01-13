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
    public sealed class DataPeriodo : ServicedComponent
    {
        public DataPeriodo()
        {
        }

        //#region "No transaccionales"

        public DataTable Listar(int? tablc_iIdCodigoPeriodo, int? tablc_iIdCodigoEstadoPeriodo)
        {
            
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_PERIODO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoPeriodo", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoPeriodo;

                prm[1] = new SqlParameter("@tablc_iIdCodigoEstadoPeriodo", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoEstadoPeriodo;
                                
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

        public DataTable Listar_Todos()
        {

            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PERIODOS";
                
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

        /// <summary>
        /// Obtiene una lista de Periodos x Area con sus respectivos 
        /// Rangos de Fecha
        /// Autor           : Gustavo Cuentas
        /// Fecha Creacion  : 19/03/2009 
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion">Codigo del Area</param>
        /// <returns>
        /// Bandeja de Periodos
        /// </returns>
        public DataTable ListarPeriodoPorArea(int tablc_iIdCodigoAreaGestion)
        {
            string NombreProcedimiento = "SILSS_Listar_Periodo_Por_CodigoArea";
            try
            {
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                DataSet dts;

                //Ejecutar Comando.
                dts = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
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



        public int Eliminar(PeriodoBE oPeriodoBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_ELIMINAR_PERIODO";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Peric_iIdPeriodo", SqlDbType.Int);
                prm[0].Value = oPeriodoBE.Peric_iIdPeriodo;
                prm[1] = new SqlParameter("@Peric_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oPeriodoBE.Peric_iIdUsuarioElimina;

                //Ejecutar Comando.

                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

    }
}
