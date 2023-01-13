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
    public class DataAreaGestion_TipoExpediente_ModalidadEgreso : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_ModalidadEgreso()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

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

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcionAsunto, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	16/02/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@DescripcionAsunto", SqlDbType.Text, 2000);
                prm[1].Value = psDescripcionAsunto;
                prm[2] = new SqlParameter("@Opcion", SqlDbType.Int);
                prm[2].Value = piOpcion;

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

        public int Insertar(AreaGetion_TipoExpediente_ModalidadEgresoBE oAreaGetion_TipoExpediente_ModalidadEgresoBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oAreaGetion_TipoExpediente_ModalidadEgresoBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@tablc_iIdCodigoModalidadEgreso", SqlDbType.Int, 4);
                prm[1].Value = oAreaGetion_TipoExpediente_ModalidadEgresoBE.Tablc_iIdCodigoModalidadEgreso;
                prm[2] = new SqlParameter("@atmec_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[2].Value = oAreaGetion_TipoExpediente_ModalidadEgresoBE.Atmec_iIdUsuarioRegistra;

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

        public int Eliminar(AreaGetion_TipoExpediente_ModalidadEgresoBE oAreaGetion_TipoExpediente_ModalidadEgresoBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_MODALIDADEGRESO";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso", SqlDbType.Int);
                prm[0].Value = oAreaGetion_TipoExpediente_ModalidadEgresoBE.Atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso;
                prm[1] = new SqlParameter("@aatec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oAreaGetion_TipoExpediente_ModalidadEgresoBE.Atmec_iIdUsarioElimina;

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
