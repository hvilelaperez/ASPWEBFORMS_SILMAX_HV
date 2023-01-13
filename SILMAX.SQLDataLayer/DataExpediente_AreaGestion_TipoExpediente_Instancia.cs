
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

    public sealed class DataExpediente_AreaGestion_TipoExpediente_Instancia : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_Instancia()
        { 
        }

#region "No Transaccionales"


        public DataTable Listar(int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente, int iIdAreaGestion_TipoExpediente_Instancia)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";
            
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_AreaGestion_TipoExpediente_Instancia;

                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdExpediente;

                prm[2] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[2].Value = iIdAreaGestion_TipoExpediente_Instancia;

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

        public int Insertar(Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */                        
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int,4);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente;
                
                prm[1] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int,4);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia;
                
                prm[2] = new SqlParameter("@tablc_iIdTablaCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia;

                prm[3] = new SqlParameter("@tablc_iIdCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia;

                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[5] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro;

                prm[6] = new SqlParameter("@eatic_iIdUsuarioRegistra", SqlDbType.Int,4);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra;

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

        public int Modificar(Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA";

                SqlParameter[] prm = new SqlParameter[8];

                prm[0] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int,4);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;
                
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int,4);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente;

                prm[2] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int,4);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia;

                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia;

                prm[5] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro;

                prm[7] = new SqlParameter("@eatic_iIdUsuarioModifica", SqlDbType.Int,4);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioModifica;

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

        public int ModificarEstadoInstancia(Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_MODIFICA_ESTADO";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;
              
                prm[1] = new SqlParameter("@tablc_iIdTablaCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia;

                prm[2] = new SqlParameter("@tablc_iIdCodigoEstadoInstancia", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia;

                prm[3] = new SqlParameter("@eatic_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioModifica;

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

#endregion




    }
}
