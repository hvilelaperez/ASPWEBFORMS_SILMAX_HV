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
    /// <summary>
    /// Autor           : Gustavo Cuentas
    /// Fecha CReacion  : 26/03/2009
    /// </summary>
    [Transaction(TransactionOption.Supported)]
    public sealed class DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion : ServicedComponent
    {
        public DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion(){}

        public DataTable ListaEvaluacionAsesor(int peatc_iIdPeriodo_AreaGestion_TipoExpediente, int aagtc_iIdAsesor_AreaGestion_TipoExpediente ) {

            try
            {
                string NombreProcedimiento = "SILSS_ListaEvaluacionAsesor";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@peatc_iIdPeriodo_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = peatc_iIdPeriodo_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = aagtc_iIdAsesor_AreaGestion_TipoExpediente;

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

        public int InsertarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(SILMAX.Entity.Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE oEntidad, Transaccion oTran)
        {
            try
            {
                string NombreProcedimiento = "SILSI_InsertarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion";
                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oEntidad.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int);
                prm[1].Value = oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;

                prm[2] = new SqlParameter("@ataec_vDescripcion", SqlDbType.VarChar, 250);
                prm[2].Value = oEntidad.Ataec_vDescripcion;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoValorEvaluacion", SqlDbType.Int);
                prm[3].Value = oEntidad.Tablc_iIdTablaCodigoValorEvaluacion;

                prm[4] = new SqlParameter("@tablc_iIdCodigoValorEvaluacion", SqlDbType.VarChar, 250);
                prm[4].Value = oEntidad.Tablc_iIdCodigoValorEvaluacion;

                prm[5] = new SqlParameter("@ataec_iIdUsuarioRegistra", SqlDbType.Decimal);
                prm[5].Value = oEntidad.Ataec_iIdUsuarioRegistra;

                prm[6] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo", SqlDbType.Int);
                prm[6].Value = oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
                    

                int retorno = 0;

                if (oTran != null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTran.Transaction, CommandType.StoredProcedure, NombreProcedimiento, prm));
                    if (retorno > 0)
                        oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = Convert.ToInt32(prm[12].Value.ToString());
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                    if (retorno > 0)
                        oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = Convert.ToInt32(prm[12].Value.ToString());
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int ActualizarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(SILMAX.Entity.Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE  oEntidad, Transaccion oTran)
        {
            try
            {
                string NombreProcedimiento = "SILSU_ModificarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion";
                SqlParameter[] prm = new SqlParameter[8];

                prm[0] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oEntidad.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", SqlDbType.Int);
                prm[1].Value = oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;

                prm[2] = new SqlParameter("@ataec_vDescripcion", SqlDbType.VarChar, 250);
                prm[2].Value = oEntidad.Ataec_vDescripcion;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoValorEvaluacion", SqlDbType.Int);
                prm[3].Value = oEntidad.Tablc_iIdTablaCodigoValorEvaluacion;

                prm[4] = new SqlParameter("@tablc_iIdCodigoValorEvaluacion", SqlDbType.VarChar, 250);
                prm[4].Value = oEntidad.Tablc_iIdCodigoValorEvaluacion;

                prm[5] = new SqlParameter("@atae_iIdUsuarioModifica", SqlDbType.Decimal);
                prm[5].Value = oEntidad.Atae_iIdUsuarioModifica;

                prm[6] = new SqlParameter("@atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo", SqlDbType.Int);
                prm[6].Value = oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;

                prm[7] = new SqlParameter("@ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion", SqlDbType.Int);
                prm[7].Value = oEntidad.Ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion;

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

        public int EliminarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(int ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion, int? atipc_iIdUsuarioElimina, Transaccion oTran)
        {

            try
            {
                string NombreProcedimiento = "SILD_EliminarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion";
                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion", SqlDbType.Int);
                prm[0].Value = ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion;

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
                else
                {
                    throw new Exception("Tiene que ingresar el usuario que elimina el registro");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





    }
}
