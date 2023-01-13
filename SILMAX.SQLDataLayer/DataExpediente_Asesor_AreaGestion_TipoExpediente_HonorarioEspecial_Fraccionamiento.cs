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
    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento()
        {
        }
        
        #region "NoTransaccionales"

        public DataTable Listar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;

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


        public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento)
        {
            /* 
             * Objetivo	:	Permite obtener una registro del Fraccionamiento
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;

                Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE = new Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE();
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaCarta.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaElimina = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaElimina.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaDocumento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaModifica = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaModifica.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaRegistra.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioElimina = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdUsuarioElimina.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioModifica = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdUsuarioModifica.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdUsuarioRegistra.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta = Types.ConvertNullDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoCarta.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPagoDolares = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPagoDolares.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPagoSoles = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPagoSoles.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago = Types.ConvertNullString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vCondicionPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta = Types.ConvertNullString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroCarta.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroCT.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroDocumento.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroFile.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoEstadoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdTablaCodigoEstadoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdTablaCodigoEstadoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdTablaCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdTablaCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Ticac_iIdTipoCambio = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.ticac_iIdTipoCambio.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdTablaCodigoDocumentoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdTablaCodigoDocumentoPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoDocumentoPago.ToString()]);

                    return oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE;

                }

                dr.Close();

                return oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Eliminar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento, int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, int piIdUsuarioElimina, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
                prm[1] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[1].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
                prm[2] = new SqlParameter("@eahfc_iIdUsuarioElimina", SqlDbType.Int);
                prm[2].Value = piIdUsuarioElimina;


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


        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, Transaccion oTransaccion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL_FRACCIONAMIENTO";

                SqlParameter[] prm = new SqlParameter[17];

                prm[0] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
                prm[1] = new SqlParameter("@eahfc_vNumeroCT", SqlDbType.VarChar, 20);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT;
                prm[2] = new SqlParameter("@eahfc_vNumeroFile", SqlDbType.VarChar, 20);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile;
                prm[3] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago;
                prm[4] = new SqlParameter("@eahfc_vNumeroDocumento", SqlDbType.VarChar, 20);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento;
                prm[5] = new SqlParameter("@eahfc_dFechaDocumento", SqlDbType.DateTime);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento;
                prm[6] = new SqlParameter("@eahfc_nMontoPago", SqlDbType.Decimal, 22);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago;
                prm[7] = new SqlParameter("@eahfc_dFechaPago", SqlDbType.DateTime);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago;
                prm[8] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda;
                prm[9] = new SqlParameter("@ticac_iIdTipoCambio", SqlDbType.Int);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Ticac_iIdTipoCambio;
                prm[10] = new SqlParameter("@eahfc_vCondicionPago", SqlDbType.VarChar, 1000);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago;
                prm[11] = new SqlParameter("@patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago", SqlDbType.Int);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago;
                prm[12] = new SqlParameter("@tablc_iIdCodigoEstadoPago", SqlDbType.Int);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago;
                prm[13] = new SqlParameter("@eahfc_vNumeroCarta", SqlDbType.VarChar, 20);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta;
                prm[14] = new SqlParameter("@eahfc_dFechaCarta", SqlDbType.DateTime);
                prm[14].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta;
                prm[15] = new SqlParameter("@eahfc_nMontoCarta", SqlDbType.Decimal, 22);
                prm[15].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta;
                prm[16] = new SqlParameter("@eahfc_iIdUsuarioRegistra", SqlDbType.Int);
                prm[16].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioRegistra;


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

