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
    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso()
        {
        }

        #region "No Transaccionales"
        public DataTable Listar(
                int piIdExpediente_Asesor_AreaGestion_TipoExpediente,
                int piIdExpediente,
                int piIdAreaGestion_TipoExpediente_TipoIngreso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = piIdExpediente;
                prm[2] = new SqlParameter("@attic_iIdAreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[2].Value = piIdAreaGestion_TipoExpediente_TipoIngreso;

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

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;

                Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE();
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.attic_iIdAreaGestion_TipoExpediente_TipoIngreso.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.tablc_iIdCodigoDocumentoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_vNumeroDocumento = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_vNumeroDocumento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_nMontoIngreso = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_nMontoIngreso.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaIngreso = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaIngreso.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaConsignacion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaConsignacion.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaEndose = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaEndose.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaRecojoCertificado = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaRecojoCertificado.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaDeposito = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaDeposito.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_dFechaRegistra.ToString()]);

                    return oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;

                }

                dr.Close();

                return oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
                prm[1] = new SqlParameter("@ettic_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO";

                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
                prm[1] = new SqlParameter("@attic_iIdAreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso;
                prm[2] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoDocumentoPago;
                prm[3] = new SqlParameter("@ettic_vNumeroDocumento", SqlDbType.VarChar,4000);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_vNumeroDocumento;
                prm[4] = new SqlParameter("@ettic_nMontoIngreso", SqlDbType.Decimal);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_nMontoIngreso;
                prm[5] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ticac_iIdTipoCambio;
                prm[6] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoMoneda;
                prm[7] = new SqlParameter("@ettic_dFechaIngreso", SqlDbType.DateTime);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaIngreso;
                prm[8] = new SqlParameter("@ettic_dFechaConsignacion", SqlDbType.DateTime);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaConsignacion;
                prm[9] = new SqlParameter("@ettic_dFechaEndose", SqlDbType.DateTime);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaEndose;
                prm[10] = new SqlParameter("@ettic_dFechaRecojoCertificado", SqlDbType.DateTime);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaRecojoCertificado;
                prm[11] = new SqlParameter("@ettic_dFechaDeposito", SqlDbType.DateTime);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaDeposito;
                prm[12] = new SqlParameter("@ettic_iIdUsuarioModifica", SqlDbType.Int);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_iIdUsuarioModifica;


                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_TIPOINGRESO";

                SqlParameter[] prm = new SqlParameter[14];

                prm[0] = new SqlParameter("@attic_iIdAreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso;
                prm[1] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoDocumentoPago;
                prm[2] = new SqlParameter("@ettic_vNumeroDocumento", SqlDbType.VarChar, 4000);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_vNumeroDocumento;
                prm[3] = new SqlParameter("@ettic_nMontoIngreso", SqlDbType.Decimal);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_nMontoIngreso;
                prm[4] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ticac_iIdTipoCambio;
                prm[5] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Tablc_iIdCodigoMoneda;
                prm[6] = new SqlParameter("@ettic_dFechaIngreso", SqlDbType.DateTime);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaIngreso;
                prm[7] = new SqlParameter("@ettic_dFechaConsignacion", SqlDbType.DateTime);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaConsignacion;
                prm[8] = new SqlParameter("@ettic_dFechaEndose", SqlDbType.DateTime);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaEndose;
                prm[9] = new SqlParameter("@ettic_dFechaRecojoCertificado", SqlDbType.DateTime);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaRecojoCertificado;
                prm[10] = new SqlParameter("@ettic_dFechaDeposito", SqlDbType.DateTime);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_dFechaDeposito;
                prm[11] = new SqlParameter("@ettic_iIdUsuarioRegistra", SqlDbType.Int);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Ettic_iIdUsuarioRegistra;
                prm[12] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
                prm[13] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Expec_iIdExpediente;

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
