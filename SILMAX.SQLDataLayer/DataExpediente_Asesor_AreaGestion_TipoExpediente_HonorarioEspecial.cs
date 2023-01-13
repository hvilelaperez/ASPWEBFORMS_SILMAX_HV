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
    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial()
        {
        }
        
        #region "NoTransaccionales"
         
        public DataTable Listar(int piIdAreaGestion_TipoExpediente_MedidaCautelar, int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente_MedidaCautelar;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = piIdExpediente;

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


        public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial)
        {
            /* 
             * Objetivo	:	Permite obtener una medida cautelar del expediente
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;

                Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE = new Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE();
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_vConcepto.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdTablaCodigoHonorarioEspecial = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdTablaCodigoHonorarioEspecial.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdCodigoHonorarioEspecial.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdTablaCodigoFormaPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.tablc_iIdTablaCodigoFormaPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.tablc_iIdCodigoFormaPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_nMontoAcordado.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdTablaCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.tablc_iIdTablaCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.tablc_iIdCodigoMoneda.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_dFechaAcuerdo.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordadoSoles = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_nMontoAcordadoSoles.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordadoDolares = Convert.ToDecimal(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_nMontoAcordadoDolares.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_vCondicionPago.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdUsuarioRegistra.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioModifica = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdUsuarioModifica.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_dFechaRegistra.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaModifica = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_dFechaModifica.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vBloqueHonorarioEspecial = Types.ConvertNullString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_vBloqueHonorarioEspecial.ToString()]);
                    
                    return oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE;

                }

                dr.Close();

                return oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Eliminar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, int piIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
                prm[1] = new SqlParameter("@eahec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = piIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, Transaccion oTransaccion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
                prm[1] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@eahec_vConcepto", SqlDbType.VarChar, 500);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto;
                prm[3] = new SqlParameter("@eahec_iIdCodigoHonorarioEspecial", SqlDbType.Int);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial;
                prm[4] = new SqlParameter("@tablc_iIdCodigoFormaPago", SqlDbType.Int);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago;
                prm[5] = new SqlParameter("@eahec_nMontoAcordado", SqlDbType.Decimal, 22);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado;
                prm[6] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda;
                prm[7] = new SqlParameter("@eahec_dFechaAcuerdo", SqlDbType.DateTime);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo;
                prm[8] = new SqlParameter("@eahec_vCondicionPago", SqlDbType.VarChar, 1000);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago;
                prm[9] = new SqlParameter("@eahec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioRegistra;

                prm[10] = new SqlParameter("@eahec_vBloqueHonorarioEspecial", SqlDbType.VarChar, 10);
                prm[10].Value = Types.ConvertNullString(oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vBloqueHonorarioEspecial);
                //Ejecutar Comando.
                //int retorno = 0;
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

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, Transaccion oTransaccion)
        {            
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_HONORARIOESPECIAL";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@eahec_vConcepto", SqlDbType.VarChar,500);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto;
                prm[2] = new SqlParameter("@eahec_iIdCodigoHonorarioEspecial", SqlDbType.Int);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial;
                prm[3] = new SqlParameter("@tablc_iIdCodigoFormaPago", SqlDbType.Int);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago;
                prm[4] = new SqlParameter("@eahec_nMontoAcordado", SqlDbType.Decimal, 22);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado;
                prm[5] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda;
                prm[6] = new SqlParameter("@eahec_dFechaAcuerdo", SqlDbType.DateTime);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo;
                prm[7] = new SqlParameter("@eahec_vCondicionPago", SqlDbType.VarChar,1000);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago;
                prm[8] = new SqlParameter("@eahec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioRegistra;

                prm[9] = new SqlParameter("@eahec_vBloqueHonorarioEspecial", SqlDbType.VarChar, 10);
                prm[9].Value = Types.ConvertNullString(oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vBloqueHonorarioEspecial);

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

        #endregion "Transaccionales"
    }
}

