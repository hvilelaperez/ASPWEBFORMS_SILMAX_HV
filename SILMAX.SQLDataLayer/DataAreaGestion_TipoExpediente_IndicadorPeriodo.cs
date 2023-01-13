using System;
using System.Collections.Generic;
using System.Text;
using System.EnterpriseServices;
using System.Data;
using System.Data.SqlClient;

using SILMAX.Entity; 

namespace SILMAX.SQLDataLayer
{
    /// <summary>
    /// Clase que interactua con el acceso de 
    /// datos de la tabla SILT_AreaGestion_TipoExpediente_indicador_Periodo
    /// Creador         : Gustavo Cuentas
    /// Fecha Creacion  : 19/03/2009
    /// </summary>
    [Transaction(TransactionOption.Supported)]
    public sealed  class DataAreaGestion_TipoExpediente_IndicadorPeriodo : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_IndicadorPeriodo() { }

        public DataTable ListarAreaGestionTipoExpedinte_BolsaIndicadores
            (
                int? tablc_iIdCodigoAreaGestion,
                int? peric_iIdPeriodo,
                int? tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente
            )
        {
            try
            {
                string strProcedimiento = "SILSS_ListarAreaGestionTipoExpedinte_BolsaIndicadores";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                if (tablc_iIdCodigoAreaGestion != null)
                    prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@peric_iIdPeriodo", SqlDbType.Int);
                if (peric_iIdPeriodo != null)
                    prm[1].Value = peric_iIdPeriodo;

                prm[2] = new SqlParameter("@tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente", SqlDbType.Int);
                if (tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente != null)
                    prm[2].Value = tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente;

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
        
        public DataTable ListarAreaGestionTipoExpedienteIndicadorPeriodo
            (
                int? tablc_iIdCodigoTipoIndicador,
                DateTime? atipc_dFechaInicioVigencia,
                DateTime? atipc_dFechaFinVigencia
            )
        {
            try
            {
                string strProcedimiento = "SILSS_ListarAreaGestionTipoExpedienteIndicadorPeriodo";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdCodigoTipoIndicador", SqlDbType.Int);
                if (tablc_iIdCodigoTipoIndicador != null)
                    prm[0].Value = tablc_iIdCodigoTipoIndicador;

                prm[1] = new SqlParameter("@atipc_dFechaInicioVigencia", SqlDbType.DateTime);
                if (atipc_dFechaInicioVigencia != null)
                    prm[1].Value = atipc_dFechaInicioVigencia;

                prm[2] = new SqlParameter("@atipc_dFechaFinVigencia", SqlDbType.DateTime);
                if (atipc_dFechaFinVigencia != null)
                    prm[2].Value = atipc_dFechaFinVigencia;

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

        public DataTable ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente
            (
                DateTime? atipc_dFechaInicioVigencia,
	            DateTime? atipc_dFechaFinVigencia, 
	            int? tablc_iIdCodigoAreaGestion,
	            int? agtec_iIdAreaGestion_TipoExpediente,
	            int? peric_iIdPeriodo,
	            int? tablc_iIdCodigoTipoIndicador
            )
            {

                try
                {
                    string strProcedimiento = "SILSS_ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente";

                    SqlParameter[] prm = new SqlParameter[6];

                    prm[0] = new SqlParameter("@atipc_dFechaInicioVigencia", SqlDbType.DateTime);
                    if (atipc_dFechaInicioVigencia != null)
                        prm[0].Value = atipc_dFechaInicioVigencia;

                    prm[1] = new SqlParameter("@atipc_dFechaFinVigencia", SqlDbType.DateTime);
                    if (atipc_dFechaFinVigencia != null)
                        prm[1].Value = atipc_dFechaFinVigencia;

                    prm[2] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                    if (tablc_iIdCodigoAreaGestion != null)
                        prm[2].Value = tablc_iIdCodigoAreaGestion;

                    prm[3] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                    if (agtec_iIdAreaGestion_TipoExpediente != null)
                        prm[3].Value = agtec_iIdAreaGestion_TipoExpediente;

                    prm[4] = new SqlParameter("@peric_iIdPeriodo", SqlDbType.Int);
                    if (peric_iIdPeriodo != null)
                        prm[4].Value = peric_iIdPeriodo;

                    prm[5] = new SqlParameter("@tablc_iIdCodigoTipoIndicador", SqlDbType.Int);
                    if (tablc_iIdCodigoTipoIndicador != null)
                        prm[5].Value = tablc_iIdCodigoTipoIndicador;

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

        public DataRow ObtenerParametrosIndicadorPeriodo(string tablc_iIdCodigoAreaGestion, string agtec_iIdAreaGestion_TipoExpediente ) 
        {

            try
            {
                string strProcedimiento = "SILSS_ObtenerParametrosIndicadorPeriodo";


                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.DateTime);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.DateTime);
                prm[1].Value = agtec_iIdAreaGestion_TipoExpediente;

                DataSet dts;

                //Ejecutar Comando.
                dts = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), strProcedimiento, prm);
                if ((dts != null) && (dts.Tables.Count > 0) && (dts.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = dts.Tables[0];
                    DataRow dr = dt.Rows[dt.Rows.Count - 1];
                
                    return dr;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertarAreaGestionTipoExpedienteIndicadorPeriodo(SILMAX.Entity.AreaGestion_TipoExpediente_Indicador_PeriodoBE oEntidad, Transaccion oTran) {
            
             
            try
            {
                string NombreProcedimiento = "SILSI_InsertarAreaGestionTipoExpedientePeriodo";
                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@aatic_iIdAreaGestion_TipoExpediente_Indicador", SqlDbType.Int);
                prm[0].Value = oEntidad.aatic_iIdAreaGestion_TipoExpediente_Indicador;

                prm[1] = new SqlParameter("@peatc_iIdPeriodo_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oEntidad.peatc_iIdPeriodo_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atipc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[2].Value = oEntidad.atipc_iIdUsuarioRegistra;

                prm[3] = new SqlParameter("@atipc_iPesoEvaluacion", SqlDbType.Int);
                prm[3].Value = oEntidad.atipc_iPesoEvaluacion;

                prm[4] = new SqlParameter("@atipc_vDescripcionEvaluacion", SqlDbType.VarChar, 250);
                prm[4].Value = oEntidad.atipc_vDescripcionEvaluacion;

                prm[5] = new SqlParameter("@atipc_nPorcentaje", SqlDbType.Decimal);
                prm[5].Value = oEntidad.atipc_nPorcentaje;

                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoUnidadMedida", SqlDbType.Int);
                prm[6].Value = oEntidad.tablc_iIdTablaCodigoUnidadMedida;

                prm[7] = new SqlParameter("@tablc_iIdCodigoUnidadMedida", SqlDbType.Int);
                prm[7].Value = oEntidad.tablc_iIdCodigoUnidadMedida;

                prm[8] = new SqlParameter("@atipc_dFechaInicioVigencia", SqlDbType.DateTime );
                prm[8].Value = oEntidad.atipc_dFechaInicioVigencia;

                prm[9] = new SqlParameter("@atipc_dFechaFinVigencia", SqlDbType.DateTime );
                prm[9].Value = oEntidad.atipc_dFechaFinVigencia;

                prm[10] = new SqlParameter("@atipc_iParametroInicial", SqlDbType.Int);
                prm[10].Value = oEntidad.atipc_iParametroInicial;

                prm[11] = new SqlParameter("@atipc_iParametroFinal", SqlDbType.Int);
                prm[11].Value = oEntidad.atipc_iParametroFinal;
                
                prm[12] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int);
                prm[12].Direction = ParameterDirection.Output;

                int retorno = 0;

                if (oTran != null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTran.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
                    if (retorno > 0) 
                        oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = Convert.ToInt32(prm[12].Value.ToString()); 
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                    if (retorno > 0)
                        oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = Convert.ToInt32(prm[12].Value.ToString()); 
                }
                return retorno;

            }
            catch (Exception ex) {
                throw ex;
            }
        }

        public int ActualizarAreaGestionTipoExpedientePeriodo(SILMAX.Entity.AreaGestion_TipoExpediente_Indicador_PeriodoBE oEntidad, Transaccion oTran)
        {
            try
            {
                string NombreProcedimiento = "SILSI_ActualizarAreaGestionTipoExpedientePeriodo";
                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@aatic_iIdAreaGestion_TipoExpediente_Indicador", SqlDbType.Int);
                prm[0].Value = oEntidad.aatic_iIdAreaGestion_TipoExpediente_Indicador;

                prm[1] = new SqlParameter("@peatc_iIdPeriodo_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oEntidad.peatc_iIdPeriodo_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atipc_iIdUsuarioModifica", SqlDbType.Int);
                prm[2].Value = oEntidad.atipc_iIdUsuarioModifica;

                prm[3] = new SqlParameter("@atipc_iPesoEvaluacion", SqlDbType.Int);
                prm[3].Value = oEntidad.atipc_iPesoEvaluacion;

                prm[4] = new SqlParameter("@atipc_vDescripcionEvaluacion", SqlDbType.VarChar, 250);
                prm[4].Value = oEntidad.atipc_vDescripcionEvaluacion;

                prm[5] = new SqlParameter("@atipc_nPorcentaje", SqlDbType.Decimal);
                prm[5].Value = oEntidad.atipc_nPorcentaje;

                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoUnidadMedida", SqlDbType.Int);
                prm[6].Value = oEntidad.tablc_iIdTablaCodigoUnidadMedida;

                prm[7] = new SqlParameter("@tablc_iIdCodigoUnidadMedida", SqlDbType.Int);
                prm[7].Value = oEntidad.tablc_iIdCodigoUnidadMedida;

                prm[8] = new SqlParameter("@atipc_dFechaInicioVigencia", SqlDbType.DateTime);
                prm[8].Value = oEntidad.atipc_dFechaInicioVigencia;

                prm[9] = new SqlParameter("@atipc_dFechaFinVigencia", SqlDbType.DateTime);
                prm[9].Value = oEntidad.atipc_dFechaFinVigencia;

                prm[10] = new SqlParameter("@atipc_iParametroInicial", SqlDbType.Int);
                prm[10].Value = oEntidad.atipc_iParametroInicial;

                prm[11] = new SqlParameter("@atipc_iParametroFinal", SqlDbType.Int);
                prm[11].Value = oEntidad.atipc_iParametroFinal;

                prm[12] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int);
                prm[12].Value = oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;
                
                int retorno = 0;

                if (oTran != null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTran.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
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

        public int EliminarAreaGestionTipoExpedientePeriodo(int atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo, int? atipc_iIdUsuarioElimina, Transaccion oTran)
        {

            try
            {
                string NombreProcedimiento = "SILSI_ActualizarAreaGestionTipoExpedientePeriodo";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int);
                prm[0].Value = atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;

                prm[1] = new SqlParameter("@atipc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = atipc_iIdUsuarioElimina;
                if (atipc_iIdUsuarioElimina != null)
                {
                    int retorno = 0;

                    if (oTran != null)
                    {
                        retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTran.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
                    }
                    else
                    {
                        retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                    }
                    return retorno;
                }
                else {
                    throw new Exception("Tiene que ingresar el usuario que elimina el registro"); 
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }


    }
}
