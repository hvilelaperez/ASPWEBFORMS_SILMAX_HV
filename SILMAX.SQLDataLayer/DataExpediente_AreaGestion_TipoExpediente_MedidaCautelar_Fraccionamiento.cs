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
    public sealed class DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento()
        {
        }
        
        #region "NoTransaccionales"


        public DataTable Listar(int piIdAreaGestion_TipoExpediente_MedidaCautelar)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente_MedidaCautelar;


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
        
        public int Eliminar(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento, int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, int tablc_iIdUsuarioElimina,Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento;
                prm[1] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[1].Value = piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
                prm[2] = new SqlParameter("@eatfc_iIdUsuarioElimina", SqlDbType.Int);
                prm[2].Value = tablc_iIdUsuarioElimina;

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

        public int Insertar(Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_MEDIDACAUTELAR_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
                prm[1] = new SqlParameter("@tablc_iIdCodigoCondicionEmbargo", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoCondicionEmbargo;
                prm[2] = new SqlParameter("@eatfc_nMonto", SqlDbType.Decimal , 22);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto;
                prm[3] = new SqlParameter("@eatfc_dFechaEjecucion", SqlDbType.DateTime);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_dFechaEjecucion;
                prm[4] = new SqlParameter("@tablc_iIdCodigoEntidadFinanciera", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoEntidadFinanciera;
                prm[5] = new SqlParameter("@eatfc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdUsuarioRegistra;
                prm[6] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Ticac_iIdTipoCambio;
  
                //Ejecutar Comando.
                int retorno = 0;

                //Ejecutar Comando.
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
