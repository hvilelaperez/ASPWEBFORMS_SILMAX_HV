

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

    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal()
        { 
        }

#region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE Detalle(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {          
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = new Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE();

                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_vNumeroDependencia.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_dFechaActoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString()]);
                    //oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdPerito.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(dr["iIdCodigoPerito".ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdPeritaje.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_dFechaPeritaje.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ubigc_vIdDepartamento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje= Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIndResultadoPeritaje.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_vObservacionActoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdUsuarioRegistra.ToString()]);
                    
                    return oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE;

                }

                dr.Close();

                return oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal, int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int,4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                prm[1] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[1].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[2].Value = iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[3].Value = iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[4] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int,4);
                prm[4].Value = iIdExpediente_AreaGestion_TipoExpediente_Instancia;

                prm[5] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int,4);
                prm[5].Value = iIdExpediente;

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

       public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[15];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[2] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@eatac_vNumeroDependencia", SqlDbType.VarChar, 20);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia;

                prm[4] = new SqlParameter("@eatac_dFechaActoProcesal", SqlDbType.DateTime, 16);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal;

                prm[5] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;

                prm[6] = new SqlParameter("@eatac_iIdPerito", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito;

                prm[7] = new SqlParameter("@eatac_iIdPeritaje", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje;

                prm[8] = new SqlParameter("@eatac_dFechaPeritaje", SqlDbType.DateTime, 16);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje;

                prm[9] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento;

                prm[10] = new SqlParameter("@eatac_iIndResultadoPeritaje", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje;

                prm[11] = new SqlParameter("@eatac_vObservacionActoProcesal", SqlDbType.VarChar, 2000);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal;

                prm[12] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[13] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro;

                prm[14] = new SqlParameter("@eatac_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[14].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioRegistra;

                //Ejecutar Comando.                
                if (oTransaccion == null)
                {
                    SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);                    
                }
                else
                {
                    SqlHelper.ExecuteNonQuery(oTransaccion.Transaction, NombreProcedimiento, prm);                    
                }
                return 1;             
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

       public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[16];

                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                prm[1] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesall", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[4] = new SqlParameter("@eatac_vNumeroDependencia", SqlDbType.VarChar, 20);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia;

                prm[5] = new SqlParameter("@eatac_dFechaActoProcesal", SqlDbType.DateTime, 16);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal;

                prm[6] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;

                prm[7] = new SqlParameter("@eatac_iIdPerito", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito;

                prm[8] = new SqlParameter("@eatac_iIdPeritaje", SqlDbType.Int, 4);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje;

                prm[9] = new SqlParameter("@eatac_dFechaPeritaje", SqlDbType.DateTime, 16);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje;

                prm[10] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento;

                prm[11] = new SqlParameter("@eatac_iIndResultadoPeritaje", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje;

                prm[12] = new SqlParameter("@eatac_vObservacionActoProcesal", SqlDbType.VarChar, 2000);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal;

                prm[13] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[14] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[14].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro;

                prm[15] = new SqlParameter("@eatac_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[15].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioModifica;

                //Ejecutar Comando.
                if (oTransaccion == null)
                {
                    SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                }
                else
                {
                    SqlHelper.ExecuteNonQuery(oTransaccion.Transaction, NombreProcedimiento, prm);
                }
                return 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;


                prm[1] = new SqlParameter("@eatac_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioElimina;

                //Ejecutar Comando.
                if (oTransaccion == null)
                {
                    SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                }
                else
                {
                    SqlHelper.ExecuteNonQuery(oTransaccion.Transaction, NombreProcedimiento, prm);
                }
                return 1;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        
       
#endregion

    }
}
