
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

    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion()
        { 
        }

#region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int piIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {          
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion", SqlDbType.Int, 4);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;

                prm[1] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;


                Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read()) 
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = new Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE();

                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.atarc_dFechaResolucion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion =Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.atarc_dFechaNotificacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoResultadoReal = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdTablaCodigoResultadoReal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdCodigoResultadoReal.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_nMontoSentencia.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoMoneda = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdTablaCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaSoles = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_nMontoSentenciaSoles.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaDolares = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_nMontoSentenciaDolares.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIndMontoCuantificable.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIndResolucionConsentida.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIndApelacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_dFechaApelacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_dFechaVerificacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_dFechaArchivamiento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_vObservacionResolucion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_dFechaRegistra.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoPena = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdTablaCodigoPena.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.tablc_iIdCodigoPena.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion= Types.ConvertNullString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_vNumeroResolucion.ToString()]);
    
                    return oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE;
                }
                dr.Close();
                return oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;

                prm[1] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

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

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, Transaccion oTransaccion)

        {            
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[23];
                               
                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                prm[1] = new SqlParameter("@tablc_iIdTablaCodigoTipoResolucion", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;

                prm[2] = new SqlParameter("@atarc_dFechaResolucion", SqlDbType.DateTime, 16);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion;

                prm[3] = new SqlParameter("@atarc_dFechaNotificacion", SqlDbType.DateTime, 16);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion;

                prm[4] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[5] = new SqlParameter("@tablc_iIdCodigoResultadoReal", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal;

                prm[6] = new SqlParameter("@etarc_nMontoSentencia", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia;

                prm[7] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio;

                prm[8] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int, 4);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda;

                prm[9] = new SqlParameter("@etarc_nMontoSentenciaSoles", SqlDbType.Decimal, 22);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaSoles;

                prm[10] = new SqlParameter("@etarc_nMontoSentenciaDolares", SqlDbType.Decimal, 22);
                prm[10].Value=oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaDolares;

                prm[11] = new SqlParameter("@etarc_iIndMontoCuantificable", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable;

                prm[12] = new SqlParameter("@etarc_iIndResolucionConsentida", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida;

                prm[13] = new SqlParameter("@etarc_iIndApelacion", SqlDbType.Int, 4);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion;

                prm[14] = new SqlParameter("@etarc_dFechaApelacion", SqlDbType.DateTime, 16);
                prm[14].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion;

                prm[15] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[15].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[16] = new SqlParameter("@etarc_dFechaVerificacion", SqlDbType.DateTime, 16);
                prm[16].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion;

                prm[17] = new SqlParameter("@etarc_dFechaArchivamiento", SqlDbType.DateTime, 16);
                prm[17].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento;

                prm[18] = new SqlParameter("@etarc_vObservacionResolucion", SqlDbType.Text,2000);
                prm[18].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion;

                prm[19] = new SqlParameter("@etarc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[19].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioRegistra;

                prm[20] = new SqlParameter("@tablc_iIdTablaCodigoPena", SqlDbType.Int, 4);
                prm[20].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoPena;

                prm[21] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int, 4);
                prm[21].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena;

                prm[22] = new SqlParameter("@etarc_vNumeroResolucion", SqlDbType.VarChar, 20);
                prm[22].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion;                                       

                                
                //Ejecutar Comando.
                //int retorno = 0;
                //retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                //return retorno;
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

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[24];

                prm[0] = new SqlParameter("@etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;

                prm[1] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                prm[2] = new SqlParameter("@atarc_iIdAreaGestion_TipoExpediente_TipoResolucion", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;

                prm[3] = new SqlParameter("@atarc_dFechaResolucion", SqlDbType.DateTime, 16);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion;

                prm[4] = new SqlParameter("@atarc_dFechaNotificacion", SqlDbType.DateTime, 16);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion;

                prm[5] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[6] = new SqlParameter("@tablc_iIdCodigoResultadoReal", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal;

                prm[7] = new SqlParameter("@etarc_nMontoSentencia", SqlDbType.Decimal, 22);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia;

                prm[8] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int, 4);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio;

                prm[9] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda;

                prm[10] = new SqlParameter("@etarc_nMontoSentenciaSoles", SqlDbType.Decimal, 22);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaSoles;

                prm[11] = new SqlParameter("@etarc_nMontoSentenciaDolares", SqlDbType.Decimal, 22);
                prm[11].Value=oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentenciaDolares;

                prm[12] = new SqlParameter("@etarc_iIndMontoCuantificable", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable;

                prm[13] = new SqlParameter("@etarc_iIndResolucionConsentida", SqlDbType.Int, 4);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida;

                prm[14] = new SqlParameter("@etarc_iIndApelacion", SqlDbType.Int, 4);
                prm[14].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion;

                prm[15] = new SqlParameter("@etarc_dFechaApelacion", SqlDbType.DateTime, 16);
                prm[15].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion;

                prm[16] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.Int, 4);
                prm[16].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[17] = new SqlParameter("@etarc_dFechaVerificacion", SqlDbType.DateTime, 16);
                prm[17].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion;

                prm[18] = new SqlParameter("@etarc_dFechaArchivamiento", SqlDbType.DateTime, 16);
                prm[18].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento;

                prm[19] = new SqlParameter("@etarc_vObservacionResolucion", SqlDbType.Text,2000);
                prm[19].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion;

                prm[20] = new SqlParameter("@etarc_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[20].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioModifica;                                       

                prm[21] = new SqlParameter("@tablc_iIdTablaCodigoPena", SqlDbType.Int, 4);
                prm[21].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoPena;                                       

                prm[22] = new SqlParameter("@tablc_iIdCodigoPena", SqlDbType.Int, 4);
                prm[22].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena;                                       

                prm[23] = new SqlParameter("@etarc_vNumeroResolucion", SqlDbType.VarChar, 20);
                prm[23].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion;                                       
               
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

        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;
                
                prm[1] = new SqlParameter("@etarc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioElimina; 
                         
                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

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
