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
    public sealed class DataProvisiones : ServicedComponent
    {
        public DataProvisiones()
        {
        }

        #region "No transaccionales"

        public DataTable Listar(int IdAreaGestion, int pagtec_TipoProceso, DateTime? peric_dFechaInicioN, DateTime? peric_dFechaFinN, string pvNumExpediente, int? piAsunto, int? piAsesor, string piDepartamento, string piProvincia, string demandante, string demandado, int? EntidadAdm, int? idPretension)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PROVISIONES_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[13];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = pagtec_TipoProceso;

                prm[1] = new SqlParameter("@peric_dFechaInicioNotif", SqlDbType.DateTime);
                prm[1].Value = peric_dFechaInicioN;

                prm[2] = new SqlParameter("@peric_dFechaFinNotif", SqlDbType.DateTime);
                prm[2].Value = peric_dFechaFinN;

                prm[3] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar);
                prm[3].Value = pvNumExpediente;

                prm[4] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[4].Value = piAsunto;

                prm[5] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = piAsesor;

                prm[6] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar);
                prm[6].Value = piDepartamento;

                prm[7] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar);
                prm[7].Value = piProvincia;

                //prm[8] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                //prm[8].Value = -1;

                prm[8] = new SqlParameter("@IdAreaGestion", SqlDbType.Int);
                prm[8].Value = IdAreaGestion;

                prm[9] = new SqlParameter("@demandante", SqlDbType.VarChar);
                prm[9].Value = demandante;

                prm[10] = new SqlParameter("@demandado", SqlDbType.VarChar);
                prm[10].Value = demandado;

                prm[11] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[11].Value = EntidadAdm;

                prm[12] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[12].Value = idPretension;

                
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

        public PrefacturaBE Detalle(int piPrefc_iIdPreFactura)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSS_LISTA_PREFACTURA_POR_TIPO_PREFACTURA_DETALLE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@prefc_iIdPreFactura", SqlDbType.Int);
                prm[0].Value = piPrefc_iIdPreFactura ;

                PrefacturaBE oPrefacturaBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oPrefacturaBE = new PrefacturaBE();
                    
                    //oPrefacturaBE.Prefc_iIdPrefactura = Convert.ToInt32(dr[Enumeradores.colPrefactura.tipoPrefactura.ToString()]);
                    oPrefacturaBE.Prefc_iIdPrefactura = Convert.ToInt32(dr[Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString()]);
                    oPrefacturaBE.Prefc_iPaquetePrefactura = Convert.ToInt32(dr[Enumeradores.colPrefactura.prefc_iPaquetePrefactura.ToString()]);
                    oPrefacturaBE.Prefc_dFechaPrefactura = Convert.ToDateTime(dr[Enumeradores.colPrefactura.prefc_dFechaPrefactura.ToString()]);
                    oPrefacturaBE.Peric_dFechaInicioPeriodo = Types.ConvertNullDateTime(dr[Enumeradores.colPeriodo.peric_dFechaInicioPeriodo.ToString()]);
                    oPrefacturaBE.Peric_dFechaFinPeriodo = Types.ConvertNullDateTime(dr[Enumeradores.colPeriodo.peric_dFechaFinPeriodo.ToString()]);
                    oPrefacturaBE.Asesc_vNombreAsesor = Convert.ToString(dr[Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()]);
                    oPrefacturaBE.Peemc_vNombrePersonaEmpresa = Convert.ToString(dr[Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()]);
                    oPrefacturaBE.AbreviaturaMoneda = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()]);
                    oPrefacturaBE.Prefc_nMontoPrefatura = Convert.ToDecimal(dr[Enumeradores.colPrefactura.prefc_nMontoPrefatura.ToString()]);
                    oPrefacturaBE.Tablc_iIdTablaCodigoEstadoPrefactura = Convert.ToInt32(dr[Enumeradores.colPrefactura.tablc_iIdTablaCodigoEstadoPrefactura.ToString()]);
                    oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(dr[Enumeradores.colPrefactura.tablc_iIdCodigoEstadoPrefactura.ToString()]);
                }
                dr.Close();
                return oPrefacturaBE;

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

        public int Insertar(PrefacturaBE oPrefacturaBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSI_PREFACTURA";
                SqlParameter[] prm = new SqlParameter[9];
                prm[0] = new SqlParameter("@tablc_iIdCodigoPrefactura", SqlDbType.Int, 4);
                prm[0].Value = oPrefacturaBE.Tablc_iIdCodigoPrefactura;
                prm[1] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = oPrefacturaBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;
                prm[2] = new SqlParameter("@eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento", SqlDbType.Int, 4);
                prm[2].Value = oPrefacturaBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
                prm[3] = new SqlParameter("@ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros", SqlDbType.Int, 4);
                prm[3].Value = oPrefacturaBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
                prm[4] = new SqlParameter("@peatc_iIdPeriodo_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[4].Value = oPrefacturaBE.Peatc_iIdPeriodo_AreaGestion_TipoExpediente;
                prm[5] = new SqlParameter("@prefc_nMontoPrefatura", SqlDbType.Decimal);
                prm[5].Value = oPrefacturaBE.Prefc_nMontoPrefatura;
                prm[6] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int, 4);
                prm[6].Value = oPrefacturaBE.Tablc_iIdCodigoMoneda;
                prm[7] = new SqlParameter("@prefc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[7].Value = oPrefacturaBE.Prefc_iIdUsuarioRegistra;
                prm[8] = new SqlParameter("@prefc_iPaquetePrefactura", SqlDbType.Int, 4);
                prm[8].Value = oPrefacturaBE.Prefc_iPaquetePrefactura;
                    
                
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

        public int Modificar(PrefacturaBE oPrefacturaBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_PREFACTURA";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@prefc_iIdPrefactura", SqlDbType.Int, 4);
                prm[0].Value = oPrefacturaBE.Prefc_iIdPrefactura;
                prm[1] = new SqlParameter("@tablc_iIdCodigoEstadoPrefactura", SqlDbType.Int, 4);
                prm[1].Value = oPrefacturaBE.Tablc_iIdCodigoEstadoPrefactura;
                prm[2] = new SqlParameter("@prefc_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[2].Value = oPrefacturaBE.Prefc_iIdUsuarioModifica;
              
                //Ejecutar Comando.
                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                return 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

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
