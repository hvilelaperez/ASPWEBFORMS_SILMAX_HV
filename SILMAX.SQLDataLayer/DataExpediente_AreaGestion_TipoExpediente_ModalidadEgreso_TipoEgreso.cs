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
    public class DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso()
        {
        }

        #region "No Transaccionales"

        public Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {                  
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;

                Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE();
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.expec_iIdExpediente.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoViaPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdTablaCodigoViaPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoViaPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoDocumentoPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdTablaCodigoDocumentoPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoDocumentoPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_vNumeroDocumento.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_nMontoEgreso.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoMoneda = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdTablaCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgresoSoles = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_nMontoEgresoSoles.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgresoDolares = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_nMontoEgresoDolares.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_vChequeEmitidoA.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_dFechaChequeEmitido.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_vObservacionEgreso.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_dFechaLiquidacionPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoEstadoPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_dFechaRegistra.ToString()]);

                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoUIT = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdTablaCodigoUIT.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoUIT.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_nPorcentajeUIT.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_dFechaEgreso.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoFormaPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdTablaCodigoFormaPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.tablc_iIdCodigoFormaPago.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.ToString()]);                                      
                    return oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente_ModalidadEgreso)
        {          
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;
                prm[1] = new SqlParameter("@atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso", SqlDbType.Int);
                prm[1].Value = piIdAreaGestion_TipoExpediente_ModalidadEgreso;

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

        public int Insertar(Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[24];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
                prm[2] = new SqlParameter("@tablc_iIdCodigoViaPago", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago;
                prm[3] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago;
                prm[4] = new SqlParameter("@eamec_vNumeroDocumento", SqlDbType.VarChar,20);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento;
                prm[5] = new SqlParameter("@eamec_nMontoEgreso", SqlDbType.Decimal,22);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso;
                prm[6] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda;
                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoPago", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago;
                prm[8] = new SqlParameter("@eamec_dFechaLiquidacionPago", SqlDbType.DateTime);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago;
                prm[9] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio;
                prm[10] = new SqlParameter("@eamec_vChequeEmitidoA", SqlDbType.VarChar,150);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA;
                prm[11] = new SqlParameter("@eamec_dFechaChequeEmitido", SqlDbType.DateTime);
                prm[11].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido;
                prm[12] = new SqlParameter("@eamec_vObservacionEgreso", SqlDbType.VarChar, 4000);
                prm[12].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso;
                prm[13] = new SqlParameter("@eamec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[13].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdUsuarioRegistra;

                prm[14] = new SqlParameter("@tablc_iIdTablaCodigoUIT", SqlDbType.Int);
                prm[14].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoUIT;

                prm[15] = new SqlParameter("@tablc_iIdCodigoUIT", SqlDbType.Int);
                prm[15].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT;

                prm[16] = new SqlParameter("@eamec_nPorcentajeUIT", SqlDbType.Decimal);
                prm[16].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT;

                prm[17] = new SqlParameter("@eamec_dFechaEgreso", SqlDbType.DateTime);
                prm[17].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso;

                prm[18] = new SqlParameter("@tablc_iIdTablaCodigoFormaPago", SqlDbType.Int);
                prm[18].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoFormaPago;

                prm[19] = new SqlParameter("@tablc_iIdCodigoFormaPago", SqlDbType.Int);
                prm[19].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago;

                prm[20] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[20].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[21] = new SqlParameter("@atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso", SqlDbType.Int);
                prm[21].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;

                prm[22] = new SqlParameter("@atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa", SqlDbType.Int);
                prm[22].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;

                prm[23] = new SqlParameter("@agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto", SqlDbType.Int);
                prm[23].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;


                //Ejecutar Comando.
                int retorno = 0;

                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[25];

                prm[0] = new SqlParameter("@eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Expec_iIdExpediente;
                prm[2] = new SqlParameter("@atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
                prm[3] = new SqlParameter("@tablc_iIdCodigoViaPago", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago;
                prm[4] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago;
                prm[5] = new SqlParameter("@eamec_vNumeroDocumento", SqlDbType.VarChar,20);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento;
                prm[6] = new SqlParameter("@eamec_nMontoEgreso", SqlDbType.Decimal,22);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso;
                prm[7] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda;
                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoPago", SqlDbType.Int);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago;
                prm[9] = new SqlParameter("@eamec_dFechaLiquidacionPago", SqlDbType.DateTime);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago;
                prm[10] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio;
                prm[11] = new SqlParameter("@eamec_vChequeEmitidoA", SqlDbType.VarChar,150);
                prm[11].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA;
                prm[12] = new SqlParameter("@eamec_dFechaChequeEmitido", SqlDbType.DateTime);
                prm[12].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido;
                prm[13] = new SqlParameter("@eamec_vObservacionEgreso", SqlDbType.VarChar,2000);
                prm[13].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso;
                prm[14] = new SqlParameter("@eamec_iIdUsuarioModifica", SqlDbType.Int);
                prm[14].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdUsuarioModifica;

                prm[15] = new SqlParameter("@tablc_iIdTablaCodigoUIT", SqlDbType.Int);
                prm[15].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoUIT;

                prm[16] = new SqlParameter("@tablc_iIdCodigoUIT", SqlDbType.Int);
                prm[16].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT;

                prm[17] = new SqlParameter("@eamec_nPorcentajeUIT", SqlDbType.Decimal);
                prm[17].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT;

                prm[18] = new SqlParameter("@eamec_dFechaEgreso", SqlDbType.DateTime);
                prm[18].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso;

                prm[19] = new SqlParameter("@tablc_iIdTablaCodigoFormaPago", SqlDbType.Int);
                prm[19].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoFormaPago;

                prm[20] = new SqlParameter("@tablc_iIdCodigoFormaPago", SqlDbType.Int);
                prm[20].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago;

                prm[21] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[21].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[22] = new SqlParameter("@atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso", SqlDbType.Int);
                prm[22].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;

                prm[23] = new SqlParameter("@atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa", SqlDbType.Int);
                prm[23].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;

                prm[24] = new SqlParameter("@agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto", SqlDbType.Int);
                prm[24].Value = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(
                int piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso,
                int piIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_TIPOEGRESO";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
                prm[1] = new SqlParameter("@eamec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = piIdUsuarioElimina;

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
