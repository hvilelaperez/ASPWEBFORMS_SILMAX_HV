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
    public class DataExpediente_AreaGestion_TipoExpediente_Pretension : ServicedComponent 
    {
        public DataExpediente_AreaGestion_TipoExpediente_Pretension()
        { 
        }

        #region "No Transaccionales"

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = piIdAreaGestion_TipoExpediente;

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

        public Expediente_AreaGestion_TipoExpediente_PretensionBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Pretension;

                Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_Pretension = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_AreaGestion_TipoExpediente_Pretension = new Expediente_AreaGestion_TipoExpediente_PretensionBE();
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretension = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_nMontoPretension.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretensionSoles = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_nMontoPretensionSoles.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretensionDolares = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_nMontoPretensionDolares.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_vObservacionPretension = Convert.ToString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_vObservacionPretension.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension.eatpc_dFechaRegistra.ToString()]);
                    
                    return oExpediente_AreaGestion_TipoExpediente_Pretension;

                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_Pretension;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
                prm[1] = new SqlParameter("@eatpc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdUsuarioElimina;

                //Ejecutar Comando.

                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
                prm[1] = new SqlParameter("@eatpc_nMontoPretension", SqlDbType.Decimal,22);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretension;
                prm[2] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Tablc_iIdCodigoMoneda;
                prm[3] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Ticac_iIdTipoCambio;
                prm[4] = new SqlParameter("@eatpc_vObservacionPretension", SqlDbType.VarChar,2000);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_vObservacionPretension;
                prm[5] = new SqlParameter("@eatpc_iIdUsuarioModifica", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdUsuarioModifica;
                prm[6] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Agtpc_iIdAreaGestion_TipoExpediente_Pretension;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Agtpc_iIdAreaGestion_TipoExpediente_Pretension;
                prm[2] = new SqlParameter("@eatpc_nMontoPretension", SqlDbType.Decimal,22);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_nMontoPretension;
                prm[3] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Tablc_iIdCodigoMoneda;
                prm[4] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Ticac_iIdTipoCambio;
                prm[5] = new SqlParameter("@eatpc_vObservacionPretension", SqlDbType.VarChar,2000);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_vObservacionPretension;
                prm[6] = new SqlParameter("@eatpc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Pretension.Eatpc_iIdUsuarioRegistra;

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
