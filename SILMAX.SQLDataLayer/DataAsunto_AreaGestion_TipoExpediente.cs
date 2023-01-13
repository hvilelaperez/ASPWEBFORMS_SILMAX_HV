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
    public sealed class DataAsunto_AreaGestion_TipoExpediente : ServicedComponent
    {
        public DataAsunto_AreaGestion_TipoExpediente()
        {
        }

        #region "NoTransaccionales"        

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ASUNTO_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;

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

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente, string psDescripcionAsunto, int piOpcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ASUNTO_AREAGESTION_TIPOEXPEDIENTE_DETALLE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@DescripcionAsunto", SqlDbType.Text,2000);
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


        //INICIO
        //Colocado los metodos para Probar: FALLANDO las clases BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros y Data
        public DataTable Listar1(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO_COBROS";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;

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

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE Detalle1(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO_COBROS";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;

                Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE = new Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE();
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_nMontoPago = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_nMontoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaVencimiento = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaVencimiento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaPago = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.tablc_iIdCodigoDocumentoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroDocumento = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_vNumeroDocumento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroAbono = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_vNumeroAbono.ToString()]);

                    return oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE;

                }

                dr.Close();

                return oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Insertar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO_COBROS";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
                prm[1] = new SqlParameter("@ettcc_nMontoPago", SqlDbType.Decimal, 22);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_nMontoPago;
                prm[2] = new SqlParameter("@ettcc_dFechaVencimiento", SqlDbType.DateTime);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaVencimiento;
                prm[3] = new SqlParameter("@ettcc_dFechaPago", SqlDbType.DateTime);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaPago;
                prm[4] = new SqlParameter("tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoDocumentoPago;
                prm[5] = new SqlParameter("@ettcc_vNumeroDocumento", SqlDbType.VarChar, 20);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroDocumento;
                prm[6] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ticac_iIdTipoCambio;
                prm[7] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoMoneda;
                prm[8] = new SqlParameter("@ettcc_vNumeroAbono", SqlDbType.VarChar, 20);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroAbono;
                prm[9] = new SqlParameter("@ettcc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdUsuarioRegistra;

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

        public int Modificar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO_COBROS";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
                prm[1] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
                prm[2] = new SqlParameter("@ettcc_nMontoPago", SqlDbType.Decimal, 22);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_nMontoPago;
                prm[3] = new SqlParameter("@ettcc_dFechaVencimiento", SqlDbType.DateTime);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaVencimiento;
                prm[4] = new SqlParameter("@ettcc_dFechaPago", SqlDbType.DateTime);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaPago;
                prm[5] = new SqlParameter("tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoDocumentoPago;
                prm[6] = new SqlParameter("@ettcc_vNumeroDocumento", SqlDbType.VarChar, 20);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroDocumento;
                prm[7] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ticac_iIdTipoCambio;
                prm[8] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoMoneda;
                prm[9] = new SqlParameter("@ettcc_vNumeroAbono", SqlDbType.VarChar, 20);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroAbono;
                prm[10] = new SqlParameter("@ettcc_iIdUsuarioModifica", SqlDbType.Int);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdUsuarioModifica;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO_COBROS";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
                prm[1] = new SqlParameter("@ettcc_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        //FIN

        #endregion "NoTransaccionales"


        #region "Transaccionales"

        public int Insertar(Asunto_AreaGestion_TipoExpedienteBE oAsunto_AreaGestion_TipoExpedienteBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_ASUNTO_AREAGESTION_TIPOEXPEDIENTE";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oAsunto_AreaGestion_TipoExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente ;
                prm[1] = new SqlParameter("@tablc_iIdCodigoAsunto", SqlDbType.Int, 4);
                prm[1].Value = oAsunto_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoAsunto;
                prm[2] = new SqlParameter("@aatec_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[2].Value = oAsunto_AreaGestion_TipoExpedienteBE.Aatec_iIdUsuarioRegistra;
                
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

        public int Eliminar(int piAgtec_iIdAreaGestion_TipoExpediente, int piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piAatec_iIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_ASUNTO_AREAGESTION_TIPOEXPEDIENTE";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@aatec_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[2].Value = piAatec_iIdUsuarioElimina;

                //Ejecutar Comando.
                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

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
