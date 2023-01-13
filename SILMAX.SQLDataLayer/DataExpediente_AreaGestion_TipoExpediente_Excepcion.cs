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
    public sealed class DataExpediente_AreaGestion_TipoExpediente_Excepcion : ServicedComponent
    {
        public DataExpediente_AreaGestion_TipoExpediente_Excepcion()
        {
        }

        #region "No Transaccional"

        public Expediente_AreaGestion_TipoExpediente_ExcepcionBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
                prm[0].Value = piIdExpediente_AreaGestion_TipoExpediente_Excepcion;

                Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_AreaGestion_TipoExpediente_Excepcion = new Expediente_AreaGestion_TipoExpediente_ExcepcionBE();
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Ateec_iIdAreaGestion_TipoExpediente_Excepcion = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.ateec_iIdAreaGestion_TipoExpediente_Excepcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.expec_iIdExpediente.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion = Convert.ToDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_dFechaExcepcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaAbsolucion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_dFechaAbsolucion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdTablaCodigoResolucionExcepcion = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.tablc_iIdTablaCodigoResolucionExcepcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdCodigoResolucionExcepcion = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.tablc_iIdCodigoResolucionExcepcion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vNumeroResolucion = Types.ConvertNullString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_vNumeroResolucion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaApelacion = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIndPresentaApelacion.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaDefensa = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_iIndPresentaDefensa.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaPresentaDefensa = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_dFechaPresentaDefensa.ToString()]);
                    oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vObservacionExcepcion = Types.ConvertNullString(dr[Enumeradores.colExpediente_AreaGestion_TipoExpediente_Excepcion.eatec_vObservacionExcepcion.ToString()]);

                    return oExpediente_AreaGestion_TipoExpediente_Excepcion;

                }

                dr.Close();

                return oExpediente_AreaGestion_TipoExpediente_Excepcion;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";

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

        #endregion


        #region "Transaccionales"

        public int Insertar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@ateec_iIdAreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Ateec_iIdAreaGestion_TipoExpediente_Excepcion;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Expec_iIdExpediente;
                prm[2] = new SqlParameter("@eatec_dFechaExcepcion", SqlDbType.DateTime);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion;
                prm[3] = new SqlParameter("@eatec_dFechaAbsolucion", SqlDbType.DateTime);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaAbsolucion;
                prm[4] = new SqlParameter("tablc_iIdCodigoResolucionExcepcion", SqlDbType.Int);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdCodigoResolucionExcepcion;
                prm[5] = new SqlParameter("@eatec_vNumeroResolucion", SqlDbType.VarChar,20);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vNumeroResolucion;
                prm[6] = new SqlParameter("@eatec_iIndPresentaApelacion", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaApelacion;
                prm[7] = new SqlParameter("@eatec_iIndPresentaDefensa", SqlDbType.Int);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaDefensa;
                prm[8] = new SqlParameter("@eatec_dFechaPresentaDefensa", SqlDbType.DateTime);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaPresentaDefensa;
                prm[9] = new SqlParameter("@eatec_vObservacionExcepcion", SqlDbType.VarChar,2000);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vObservacionExcepcion;
                prm[10] = new SqlParameter("@eatec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioRegistra;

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

        public int Modificar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion;
                prm[1] = new SqlParameter("@eatec_dFechaExcepcion", SqlDbType.DateTime);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaExcepcion;
                prm[2] = new SqlParameter("@eatec_dFechaAbsolucion", SqlDbType.DateTime);
                prm[2].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaAbsolucion;
                prm[3] = new SqlParameter("@tablc_iIdCodigoResolucionExcepcion", SqlDbType.Int);
                prm[3].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Tablc_iIdCodigoResolucionExcepcion;
                prm[4] = new SqlParameter("@eatec_vNumeroResolucion", SqlDbType.VarChar,20);
                prm[4].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vNumeroResolucion;
                prm[5] = new SqlParameter("@eatec_iIndPresentaApelacion", SqlDbType.Int);
                prm[5].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaApelacion;
                prm[6] = new SqlParameter("@eatec_iIndPresentaDefensa", SqlDbType.Int);
                prm[6].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIndPresentaDefensa;
                prm[7] = new SqlParameter("@eatec_dFechaPresentaDefensa", SqlDbType.DateTime);
                prm[7].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_dFechaPresentaDefensa;
                prm[8] = new SqlParameter("@eatec_vObservacionExcepcion", SqlDbType.VarChar, 4000);
                prm[8].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_vObservacionExcepcion;
                prm[9] = new SqlParameter("@eatec_iIdUsuarioModifica", SqlDbType.Int);
                prm[9].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioModifica;
                prm[10] = new SqlParameter("@ateec_iIdAreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
                prm[10].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Ateec_iIdAreaGestion_TipoExpediente_Excepcion;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_AREAGESTION_TIPOEXPEDIENTE_EXCEPCION";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion", SqlDbType.Int);
                prm[0].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion;
                prm[1] = new SqlParameter("@eatec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_AreaGestion_TipoExpediente_Excepcion.Eatec_iIdUsuarioElimina;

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
