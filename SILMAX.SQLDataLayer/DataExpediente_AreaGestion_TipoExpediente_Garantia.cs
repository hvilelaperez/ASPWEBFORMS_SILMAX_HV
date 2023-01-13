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
    public sealed class DataExpediente_AreaGestion_TipoExpediente_Garantia : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_Garantia()
        { 
        }

        #region "No Transaccionales"
        public Expediente_AreaGestion_TipoExpediente_GarantiaBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Garantia)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_GARANTIA";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Garantia;

                Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_Garantia = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_AreaGestion_TipoExpediente_Garantia = new Expediente_AreaGestion_TipoExpediente_GarantiaBE();
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_vNumeroFianza = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_vNumeroFianza.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianza = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_nMontoFianza.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_dFechaVencimientoFianza = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_dFechaVencimientoFianza.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoEntidadFinanciera = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.tablc_iIdCodigoEntidadFinanciera.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatg_vCondicionFianza = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatg_vCondicionFianza.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianzaSoles = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_nMontoFianzaSoles.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianzaDolares = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_nMontoFianzaDolares.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Ategc_iIdAreaGestion_TipoExpediente_Garantia = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.ategc_iIdAreaGestion_TipoExpediente_Garantia.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Garantia.eatgc_dFechaRegistra.ToString()]);

                    return oExpediente_AreaGestion_TipoExpediente_Garantia;

                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_Garantia;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_GARANTIA";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;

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
        public int Modificar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_GarantiaBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_GARANTIA";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@eatgc_vNumeroFianza", SqlDbType.VarChar, 20);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_vNumeroFianza;
                prm[1] = new SqlParameter("@eatgc_nMontoFianza", SqlDbType.Decimal,22);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_nMontoFianza;
                prm[2] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Tablc_iIdCodigoMoneda;
                prm[3] = new SqlParameter("@eatgc_dFechaVencimientoFianza", SqlDbType.DateTime);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_dFechaVencimientoFianza;
                prm[4] = new SqlParameter("@tablc_iIdCodigoEntidadFinanciera", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Tablc_iIdCodigoEntidadFinanciera;
                prm[5] = new SqlParameter("@eatg_vCondicionFianza", SqlDbType.VarChar,2000);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatg_vCondicionFianza;
                prm[6] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Ticac_iIdTipoCambio;
                prm[7] = new SqlParameter("@eatgc_iIdUsuarioModifica", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_iIdUsuarioModifica;
                prm[8] = new SqlParameter("@eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia", SqlDbType.Int);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_GarantiaBE.Eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia;
                
                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_Garantia)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_GARANTIA";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia;
                prm[1] = new SqlParameter("@eatgc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        public int Insertar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_Garantia)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_Expediente_AreaGestion_TipoExpediente_Garantia";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@ategc_iIdAreaGestion_TipoExpediente_Garantia", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Ategc_iIdAreaGestion_TipoExpediente_Garantia;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Expec_iIdExpediente;
                prm[2] = new SqlParameter("@eatgc_vNumeroFianza", SqlDbType.VarChar, 20);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_vNumeroFianza;
                prm[3] = new SqlParameter("@eatgc_nMontoFianza", SqlDbType.Decimal,22);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_nMontoFianza;
                prm[4] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoMoneda;
                prm[5] = new SqlParameter("@eatgc_dFechaVencimientoFianza", SqlDbType.DateTime);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_dFechaVencimientoFianza;
                prm[6] = new SqlParameter("@tablc_iIdCodigoEntidadFinanciera", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Tablc_iIdCodigoEntidadFinanciera;
                prm[7] = new SqlParameter("@eatg_vCondicionFianza", SqlDbType.VarChar,2000);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatg_vCondicionFianza;
                prm[8] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Ticac_iIdTipoCambio;
                prm[9] = new SqlParameter("@eatgc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_Garantia.Eatgc_iIdUsuarioRegistra;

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
        #endregion

    }
}
