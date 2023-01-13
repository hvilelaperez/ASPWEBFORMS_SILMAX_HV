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

    public sealed class DataPrefacturadaHonorarioEspecial : ServicedComponent
    {
        public DataPrefacturadaHonorarioEspecial()
        {
        }

        #region "No transaccionales"

        public DataTable Listar(string pvIdCodigoSilmax, string pvNumeroExpediente, int? piIdAsunto_AreaGestion_TipoExpediente, int? piIdAsesor_AreaGestion_TipoExpediente, int? piIdPersonaEmpresa, DateTime? pdFechaInicio, DateTime? pdFechaFin, int? piIdAreaGestion_TipoExpediente, int? piIdCodigoHonorarioEspecial)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PREFACTURA_HONORARIO_ESPECIAL";

                SqlParameter[] prm = new SqlParameter[9];
              
                prm[0] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar,15);
                prm[0].Value = Types.ConvertNullString(pvIdCodigoSilmax);

                prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar,20);
                prm[1].Value = Types.ConvertNullString(pvNumeroExpediente);

                prm[2] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[2].Value = piIdAsunto_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[3].Value = piIdAsesor_AreaGestion_TipoExpediente;

                prm[4] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int,4);
                prm[4].Value = piIdPersonaEmpresa;

                prm[5] = new SqlParameter("@dFechaInicioRegistroHonorario", SqlDbType.DateTime);
                prm[5].Value = pdFechaInicio;

                prm[6] = new SqlParameter("@dFechaFinRegistroHonorario", SqlDbType.DateTime);
                prm[6].Value = pdFechaFin;

                prm[7] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[7].Value = piIdAreaGestion_TipoExpediente;

                prm[8] = new SqlParameter("@eahec_iIdCodigoHonorarioEspecial", SqlDbType.Int,4);
                prm[8].Value = piIdCodigoHonorarioEspecial;
                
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

        public int Detalle()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
               
                string NombreProcedimiento = "SILSS_OBTENER_NBLOQUE_HONORARIO_ESPECIAL";

                    SqlParameter[] prm = null;
                    //Ejecutar Comando.
                    int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                    return retorno;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int RetornarCodigoPaquetePreFacturacion()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_RETORNAR_CODIGO_PAQUETE_PREFACTURACION";

                SqlParameter[] prm = null;
                //Ejecutar Comando.
                int retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
                
        #endregion


        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oHonorarioBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL_BLOQUE";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oHonorarioBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@eahec_vConcepto", SqlDbType.VarChar, 500);
                prm[1].Value = oHonorarioBE.Eahec_vConcepto;
                prm[2] = new SqlParameter("@eahec_iIdCodigoHonorarioEspecial", SqlDbType.Int);
                prm[2].Value = oHonorarioBE.Eahec_iIdCodigoHonorarioEspecial;
                prm[3] = new SqlParameter("@tablc_iIdCodigoFormaPago", SqlDbType.Int);
                prm[3].Value = oHonorarioBE.Tablc_iIdCodigoFormaPago;
                prm[4] = new SqlParameter("@eahec_nMontoAcordado", SqlDbType.Decimal, 22);
                prm[4].Value = oHonorarioBE.Eahec_nMontoAcordado;
                prm[5] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[5].Value = oHonorarioBE.Tablc_iIdCodigoMoneda;
                prm[6] = new SqlParameter("@eahec_dFechaAcuerdo", SqlDbType.DateTime);
                prm[6].Value = oHonorarioBE.Eahec_dFechaAcuerdo;
                prm[7] = new SqlParameter("@eahec_vCondicionPago", SqlDbType.VarChar, 1000);
                prm[7].Value = oHonorarioBE.Eahec_vCondicionPago;
                prm[8] = new SqlParameter("@eahec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[8].Value = oHonorarioBE.Eahec_iIdUsuarioRegistra;

                prm[9] = new SqlParameter("@eahec_vBloqueHonorarioEspecial", SqlDbType.VarChar, 10);
                prm[9].Value = Types.ConvertNullString(oHonorarioBE.Eahec_vBloqueHonorarioEspecial);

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

        //public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oHonorarioBE)
        //{
        //    try
        //    {
        //        string NombreProcedimiento = "SILSU_PREFACTURA";
        //        SqlParameter[] prm = new SqlParameter[3];
        //        prm[0] = new SqlParameter("@prefc_iIdPrefactura", SqlDbType.Int, 4);
        //        prm[0].Value = oHonorarioBE.Prefc_iIdPrefactura;
        //        prm[1] = new SqlParameter("@tablc_iIdCodigoEstadoPrefactura", SqlDbType.Int, 4);
        //        prm[1].Value = oHonorarioBE.Tablc_iIdCodigoEstadoPrefactura;
        //        prm[2] = new SqlParameter("@prefc_iIdUsuarioModifica", SqlDbType.Int, 4);
        //        prm[2].Value = oHonorarioBE.Prefc_iIdUsuarioModifica;
              
        //        //Ejecutar Comando.
        //        SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
        //        return 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public int Eliminar(int prefc_iIdPrefactura, int prefc_iIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_PREFACTURA";
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@prefc_iIdPrefactura", SqlDbType.Int, 4);
                prm[0].Value = prefc_iIdPrefactura;
                prm[1] = new SqlParameter("@prefc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = prefc_iIdUsuarioElimina;
               
                //Ejecutar Comando.
                int retorno=Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));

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
