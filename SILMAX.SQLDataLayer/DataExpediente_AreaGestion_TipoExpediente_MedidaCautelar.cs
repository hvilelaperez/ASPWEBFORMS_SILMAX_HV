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
    public sealed class DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar()
        {
        }

        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente_MedidaCautelar,int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente_MedidaCautelar;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = piIdExpediente;
    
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


        public Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar)
        {
            /* 
             * Objetivo	:	Permite obtener una medida cautelar del expediente
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;

                Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                { 
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE = new Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE();
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdTablaCodigoObjetoEmbargo = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdTablaCodigoObjetoEmbargo.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdTablaCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdTablaCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdTablaCodigoEmbargoAplicado = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdTablaCodigoEmbargoAplicado.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoTipoEmbargo.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTablaTipoEmbargo = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoTablaTipoEmbargo.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoObjetoEmbargo.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.tablc_iIdCodigoEmbargoAplicado.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.expec_iIdExpediente.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenadoSoles = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_nMontoOrdenadoSoles.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenadoDolares = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_nMontoOrdenadoDolares.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_nMontoOrdenado.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdUsuarioRegistra.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioModifica = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdUsuarioModifica.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_dFechaRegistra.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_dFechaOdenamiento.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaModifica = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_dFechaModifica.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion = Types.ConvertNullStringTrim(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_vDescripcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_dFechaMedidaCautelar.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion = Types.ConvertNullStringTrim(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_vObservacion.ToString()]);

                    return oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE;

                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }



        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Modificar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR";

                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
                prm[1] = new SqlParameter("@atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar;
                prm[2] = new SqlParameter("@eatmc_vDescripcion", SqlDbType.DateTime);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion;
                prm[3] = new SqlParameter("@eatmc_dFechaMedidaCautelar", SqlDbType.DateTime);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar;
                prm[4] = new SqlParameter("@eatmc_vObservacion", SqlDbType.VarChar, 250);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion;
                prm[5] = new SqlParameter("@tablc_iIdCodigoObjetoEmbargo", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo;
                prm[6] = new SqlParameter("@tablc_iIdCodigoTipoEmbargo", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo;
                prm[7] = new SqlParameter("@tablc_iIdCodigoEmbargoAplicado", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado;
                prm[8] = new SqlParameter("@eatmc_dFechaOdenamiento", SqlDbType.DateTime);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento;
                prm[9] = new SqlParameter("@eatmc_nMontoOrdenado", SqlDbType.Decimal,20);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado;
                prm[10] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda;
                prm[11] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[11].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio;
                prm[12] = new SqlParameter("@eatmc_iIdUsuarioModifica", SqlDbType.Int);
                prm[12].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioModifica;


                //Ejecutar Comando.
                //int retorno = 0;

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

        public int Eliminar(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, int tablc_iIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
                prm[1] = new SqlParameter("@exsec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = tablc_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }


        public int Insertar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR";

                SqlParameter[] prm = new SqlParameter[13];
               
                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar;
                prm[2] = new SqlParameter("@eatmc_vDescripcion", SqlDbType.VarChar, 250);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion;
                prm[3] = new SqlParameter("@eatmc_dFechaMedidaCautelar", SqlDbType.DateTime);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar;
                prm[4] = new SqlParameter("@eatmc_vObservacion", SqlDbType.VarChar, 250);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion;
                prm[5] = new SqlParameter("@tablc_iIdCodigoObjetoEmbargo", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo;
                prm[6] = new SqlParameter("@tablc_iIdCodigoTipoEmbargo", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo;
                prm[7] = new SqlParameter("@tablc_iIdCodigoEmbargoAplicado", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado;
                prm[8] = new SqlParameter("@eatmc_dFechaOdenamiento", SqlDbType.DateTime);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento;
                prm[9] = new SqlParameter("@eatmc_nMontoOrdenado", SqlDbType.Decimal, 22);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado;
                prm[10] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda;
                prm[11] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[11].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio;
                prm[12] = new SqlParameter("@eatmc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[12].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioRegistra;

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


        #endregion "Transaccionales"
    }
}
