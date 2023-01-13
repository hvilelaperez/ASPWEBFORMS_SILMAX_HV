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
    public sealed class DataExpediente_Seguimiento : ServicedComponent
    {
        public DataExpediente_Seguimiento()
        {
        }

        #region "No transaccionales"
        public DataTable Listar(int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_SEGUIMIENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento,prm);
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

        public Expediente_SeguimientoBE Detalle(int piIdExpediente_Seguimiento)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_SEGUIMIENTO";
               
                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@exsec_iIdExpediente_Seguimiento", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Seguimiento;

                Expediente_SeguimientoBE oExpediente_Seguimiento = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Seguimiento = new Expediente_SeguimientoBE();
                    oExpediente_Seguimiento.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Seguimiento.expec_iIdExpediente.ToString()]);
                    oExpediente_Seguimiento.Exsec_dFechaElimina = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Seguimiento.exsec_dFechaElimina.ToString()]);
                    oExpediente_Seguimiento.Exsec_dFechaModifica = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente_Seguimiento.exsec_dFechaModifica.ToString()]);
                    oExpediente_Seguimiento.Exsec_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colExpediente_Seguimiento.exsec_dFechaRegistra.ToString()]);
                    oExpediente_Seguimiento.Exsec_dFechaSeguimiento = Convert.ToDateTime(dr[Enumeradores.colExpediente_Seguimiento.exsec_dFechaSeguimiento.ToString()]);
                    oExpediente_Seguimiento.Exsec_iIdExpediente_Seguimiento = Convert.ToInt32(dr[Enumeradores.colExpediente_Seguimiento.exsec_iIdExpediente_Seguimiento.ToString()]);
                    oExpediente_Seguimiento.Exsec_iIdUsuarioElimina = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Seguimiento.exsec_iIdUsuarioElimina.ToString()]);
                    oExpediente_Seguimiento.Exsec_iIdUsuarioModifica = Types.ConvertNullInt32(dr[Enumeradores.colExpediente_Seguimiento.exsec_iIdUsuarioModifica.ToString()]);
                    oExpediente_Seguimiento.Exsec_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Seguimiento.exsec_iIdUsuarioRegistra.ToString()]);
                    oExpediente_Seguimiento.Exsec_vDescripcionSeguimiento = Convert.ToString(dr[Enumeradores.colExpediente_Seguimiento.exsec_vDescripcionSeguimiento.ToString()]);
                    oExpediente_Seguimiento.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Seguimiento.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpediente_Seguimiento.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Seguimiento.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);

                    return oExpediente_Seguimiento;

                }

                dr.Close();

                return oExpediente_Seguimiento;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Eliminar(Expediente_SeguimientoBE oExpediente_Seguimiento)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_SEGUIMIENTO";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@exsec_iIdExpediente_Seguimiento", SqlDbType.Int);
                prm[0].Value = oExpediente_Seguimiento.Exsec_iIdExpediente_Seguimiento;
                prm[1] = new SqlParameter("@exsec_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = oExpediente_Seguimiento.Exsec_iIdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_SeguimientoBE oExpediente_Seguimiento)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_SEGUIMIENTO";

                SqlParameter[] prm = new SqlParameter[6];		

                prm[0] = new SqlParameter("@exsec_iIdExpediente_Seguimiento", SqlDbType.Int);
                prm[0].Value = oExpediente_Seguimiento.Exsec_iIdExpediente_Seguimiento;
                prm[1] = new SqlParameter("@exsec_dFechaSeguimiento", SqlDbType.DateTime);
                prm[1].Value = oExpediente_Seguimiento.Exsec_dFechaSeguimiento;
                prm[2] = new SqlParameter("@exsec_vDescripcionSeguimiento", SqlDbType.VarChar, 4000);
                prm[2].Value = oExpediente_Seguimiento.Exsec_vDescripcionSeguimiento;
                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[3].Value = oExpediente_Seguimiento.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[4].Value = oExpediente_Seguimiento.Tablc_iIdCodigoEstadoRegistro;
                prm[5] = new SqlParameter("@exsec_iIdUsuarioModifica", SqlDbType.Int);
                prm[5].Value = oExpediente_Seguimiento.Exsec_iIdUsuarioModifica;
                

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_SeguimientoBE oExpediente_Seguimiento)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_SEGUIMIENTO";

                SqlParameter[] prm = new SqlParameter[6];
        
                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_Seguimiento.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@exsec_dFechaSeguimiento", SqlDbType.DateTime);
                prm[1].Value = oExpediente_Seguimiento.Exsec_dFechaSeguimiento;
                prm[2] = new SqlParameter("@exsec_vDescripcionSeguimiento", SqlDbType.VarChar, 4000);
                prm[2].Value = oExpediente_Seguimiento.Exsec_vDescripcionSeguimiento;
                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[3].Value = oExpediente_Seguimiento.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[4].Value = oExpediente_Seguimiento.Tablc_iIdCodigoEstadoRegistro;
                prm[5] = new SqlParameter("@exsec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[5].Value = oExpediente_Seguimiento.Exsec_iIdUsuarioRegistra;                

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
