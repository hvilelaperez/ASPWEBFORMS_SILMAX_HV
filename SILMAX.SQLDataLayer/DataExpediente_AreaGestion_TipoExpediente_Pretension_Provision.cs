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
    public sealed class DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision()
        { 
        }

        #region "No Transaccionales"

        public DataTable ListarValidacion(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION_VALIDAR";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Pretension;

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

        public DataTable ListarManual(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION_MANUAL";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Pretension;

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

        public DataTable Listar(int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION";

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

        public Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE Detalle
                (
                    int piIdExpediente_AreaGestion_TipoExpediente_Pretension
                )
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Pretension;

                Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE();
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.tablc_iIdCodigoProvision.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision = Convert.ToDecimal(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.eappc_nMontoProvision.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Pretension_Provision.eappc_dFechaRegistra.ToString()]);

                    return oExpediente_AreaGestion_TipoExpediente_Pretension_Provision;

                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_Pretension_Provision;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }


        #endregion

        #region "Transaccionales"
        public int Eliminar(Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
                prm[1] = new SqlParameter("@eappc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
                prm[1] = new SqlParameter("@eappc_nMontoProvision", SqlDbType.Decimal,22);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision;
                prm[2] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoMoneda;
                prm[3] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Ticac_iIdTipoCambio;
                prm[4] = new SqlParameter("@eappc_iIdUsuarioModifica", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_iIdUsuarioModifica;
                prm[5] = new SqlParameter("@tablc_iIdCodigoProvision", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision;

                //Ejecutar Comando.

                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_PRETENSION_PROVISION";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
                prm[1] = new SqlParameter("@peatc_iIdPeriodo_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Peatc_iIdPeriodo_AreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@tablc_iIdCodigoProvision", SqlDbType.Int);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoProvision;
                prm[3] = new SqlParameter("@eappc_nMontoProvision", SqlDbType.Decimal,22);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_nMontoProvision;
                prm[4] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Tablc_iIdCodigoMoneda;
                prm[5] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Ticac_iIdTipoCambio;
                prm[6] = new SqlParameter("@eappc_iIdUsuarioRegista", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eappc_iIdUsuarioRegista;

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

        #endregion

    }
}
