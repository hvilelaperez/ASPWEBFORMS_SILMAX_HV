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
    public sealed class DataIndicadores : ServicedComponent
    {
        public DataIndicadores()
        {
        }

        #region "No transaccionales"

        public DataTable Listar()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_CONFIGURACION_INDICADORES";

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


        public DataTable Reporte_Tabla_Mando(int piAgtec_iIdAreaGestion, int pi_anio, int pi_mes,int pi_Asesor)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_INDICADORES_MONTOS";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion;

                prm[1] = new SqlParameter("@pi_anio", SqlDbType.Int);
                prm[1].Value = pi_anio;

                prm[2] = new SqlParameter("@pi_mes", SqlDbType.Int);
                prm[2].Value = pi_mes;

                prm[3] = new SqlParameter("@pi_Asesor", SqlDbType.Int);
                prm[3].Value = pi_Asesor;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public int RetornarCodigoPaquetePreFacturacion()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_RETORNAR_CODIGO_PAQUETE_PREFACTURACION";

                SqlParameter[] prm = null;
                //Ejecutar Comando.
                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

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


        /// <summary>
        /// Autor       : gustavo Cuentas
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <param name="tablc_indic_iIdIndicadores_Omitir"></param>
        /// <param name="tablc_iIdCodigoTipoIndicador"></param>
        /// <returns></returns>
        public DataTable ListarIndicadoresPorArea(int tablc_iIdCodigoAreaGestion, string tablc_indic_iIdIndicadores_Omitir, int? tablc_iIdCodigoTipoIndicador)
        {
            try
            {
                string NombreProcedimiento = "SILSS_ListarIndicadoresPorArea";
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_indic_iIdIndicadores_Omitir", SqlDbType.VarChar, 2000);
                if (tablc_indic_iIdIndicadores_Omitir != null)
                    prm[1].Value = tablc_indic_iIdIndicadores_Omitir;

                prm[2] = new SqlParameter("@tablc_iIdCodigoTipoIndicador", SqlDbType.Int);
                if (tablc_iIdCodigoTipoIndicador != null)
                    prm[2].Value = tablc_iIdCodigoTipoIndicador;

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

        public int Insertar(IndicadorBE oIndicadorBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AAT_ASESOR_EVALUACION";
                SqlParameter[] prm = new SqlParameter[6];
                prm[0] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oIndicadorBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int, 4);
                prm[1].Value = oIndicadorBE.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;
                prm[2] = new SqlParameter("@atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo", SqlDbType.Int, 4);
                prm[2].Value = oIndicadorBE.Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoValorEvaluacion", SqlDbType.Decimal);
                prm[3].Value = oIndicadorBE.Monto;
                prm[4] = new SqlParameter("@tablc_iIdCodigoValorEvaluacion", SqlDbType.Int, 4);
                prm[4].Value = oIndicadorBE.Atipc_iPesoEvaluacion;
                prm[5] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[5].Value = oIndicadorBE.Tablc_iIdTablaCodigoEstadoRegistro;
                                                 
                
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

        public int Modificar(IndicadorBE oIndicadoresBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_INDICADOR_COMFIGURACION";
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@Indic_iIdIndicador", SqlDbType.Int, 4);
                prm[0].Value = oIndicadoresBE.Indic_iIdIndicador;
                prm[1] = new SqlParameter("@Tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[1].Value = oIndicadoresBE.Tablc_iIdCodigoEstadoRegistro;
                             
                //Ejecutar Comando.
                int retorno = 0;
                if (oTransaccion == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaccion.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(int prefc_iIdPrefactura, int prefc_iIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_PREFACTURA";
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@prefc_iIdPrefactura", SqlDbType.Int, 4);
                prm[0].Value = prefc_iIdPrefactura;
                prm[1] = new SqlParameter("@prefc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = prefc_iIdUsuarioElimina;
               
                //Ejecutar Comando.
                int retorno=Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
      
        #endregion "Transaccionales"

    }
}
