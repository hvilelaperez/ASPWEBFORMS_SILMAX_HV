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
    public sealed class DataExpediente_Litigante : ServicedComponent
    {
        public DataExpediente_Litigante()
        {
        }

        #region "No transaccionales"

        public DataTable Listar(int expec_iIdExpediente, int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdTablaCodigoLitigante, int tablc_iIdCodigoLitigante)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = expec_iIdExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = agtec_iIdAreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@tablc_iIdTablaCodigoLitigante", SqlDbType.Int);
                prm[2].Value = tablc_iIdTablaCodigoLitigante;
                prm[3] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[3].Value = tablc_iIdCodigoLitigante;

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

        public Expediente_LitiganteBE Detalle(int piIdExpediente_Litigante)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@exlic_iIdExpediente_Litigante", SqlDbType.Int);
                prm[0].Value = piIdExpediente_Litigante;

                Expediente_LitiganteBE oExpediente_Litigante = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {

                    oExpediente_Litigante = new Expediente_LitiganteBE();
                    oExpediente_Litigante.Exlic_iIdExpediente_Litigante = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()]);
                    oExpediente_Litigante.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString()]);
                    oExpediente_Litigante.Peemc_iIdPersonaEmpresa = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString()]);
                    oExpediente_Litigante.Atelc_iIdAreaGestion_TipoExpediente_Litigante = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()]);
                    oExpediente_Litigante.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpediente_Litigante.Tablc_iIdTablaCodigoContrata = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()]);
                    oExpediente_Litigante.Tablc_iIdCodigoContrata = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()]);
                    oExpediente_Litigante.Exlic_iIndTerceroResponsable = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()]);
                    oExpediente_Litigante.Exlic_vObservaciones = Convert.ToString(dr[Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString()]);
                    oExpediente_Litigante.Exlic_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString()]);
                    oExpediente_Litigante.Exlic_iIdUsuarioModifica = Convert.ToInt32(dr[Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioModifica.ToString()]);

                    return oExpediente_Litigante;

                }

                dr.Close();

                return oExpediente_Litigante;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Eliminar(int IdExpediente, int IdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = IdExpediente;
                prm[1] = new SqlParameter("@exlic_iIdUsuarioElimina", SqlDbType.Int);
                prm[1].Value = IdUsuarioElimina;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public int Modificar(Expediente_LitiganteBE oExpediente_Litigante, Transaccion oTransaction)
        {
            /* 
            * Objetivo	:	
            * Author	:	Comsa/CC
            * Fecha	:	17/07/2008
            */

            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@exlic_iIdExpediente_Litigante", SqlDbType.Int);
                prm[0].Value = oExpediente_Litigante.Exlic_iIdExpediente_Litigante;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_Litigante.Expec_iIdExpediente;
                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[2].Value = oExpediente_Litigante.Atelc_iIdAreaGestion_TipoExpediente_Litigante;
                prm[3] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[3].Value = oExpediente_Litigante.Atelc_iIdAreaGestion_TipoExpediente_Litigante;
                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[4].Value = oExpediente_Litigante.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[5] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[5].Value = oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro;
                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoContrata", SqlDbType.Int);
                prm[6].Value = oExpediente_Litigante.Tablc_iIdTablaCodigoContrata;
                prm[7] = new SqlParameter("@tablc_iIdCodigoContrata", SqlDbType.VarChar, 150);
                prm[7].Value = oExpediente_Litigante.Tablc_iIdCodigoContrata;
                prm[8] = new SqlParameter("@exlic_iIndTerceroResponsable", SqlDbType.VarChar, 150);
                prm[8].Value = oExpediente_Litigante.Exlic_iIndTerceroResponsable;
                prm[9] = new SqlParameter("@exlic_vObservaciones", SqlDbType.VarChar, 2000);
                prm[9].Value = oExpediente_Litigante.Exlic_vObservaciones;
                prm[10] = new SqlParameter("@exlic_iIdUsuarioModifica", SqlDbType.Int);
                prm[10].Value = oExpediente_Litigante.Exlic_iIdUsuarioModifica;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaction == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaction.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_LitiganteBE oExpediente_Litigante, Transaccion oTransaction)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@exlic_iIdExpediente_Litigante", SqlDbType.Int);
                prm[0].Value = oExpediente_Litigante.Exlic_iIdExpediente_Litigante;
                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[1].Value = oExpediente_Litigante.Expec_iIdExpediente;
                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[2].Value = oExpediente_Litigante.Peemc_iIdPersonaEmpresa;
                prm[3] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[3].Value = oExpediente_Litigante.Atelc_iIdAreaGestion_TipoExpediente_Litigante;
                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[4].Value = oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro;
                prm[5] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[5].Value = oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro;
                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoContrata", SqlDbType.Int);
                prm[6].Value = oExpediente_Litigante.Tablc_iIdTablaCodigoContrata;
                prm[7] = new SqlParameter("@tablc_iIdCodigoContrata", SqlDbType.Int);
                prm[7].Value = oExpediente_Litigante.Tablc_iIdCodigoContrata;
                prm[8] = new SqlParameter("@exlic_iIndTerceroResponsable", SqlDbType.VarChar, 150);
                prm[8].Value = oExpediente_Litigante.Exlic_iIndTerceroResponsable;
                prm[9] = new SqlParameter("@exlic_vObservaciones", SqlDbType.VarChar, 150);
                prm[9].Value = oExpediente_Litigante.Exlic_vObservaciones;
                prm[10] = new SqlParameter("@exlic_iIdUsuarioRegistra", SqlDbType.Int);
                prm[10].Value = oExpediente_Litigante.Exlic_iIdUsuarioRegistra;

                //Ejecutar Comando.
                int retorno = 0;

                if (oTransaction == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaction.Transaction, NombreProcedimiento, prm));
                }
                return retorno;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int Insertar(Expediente_LitiganteBE oExpediente_Litigante)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */

            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[10];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = oExpediente_Litigante.Expec_iIdExpediente;
                prm[1] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[1].Value = oExpediente_Litigante.Peemc_iIdPersonaEmpresa;
                prm[2] = new SqlParameter("@atelc_iIdAreaGestion_TipoExpediente_Litigante", SqlDbType.Int);
                prm[2].Value = oExpediente_Litigante.Atelc_iIdAreaGestion_TipoExpediente_Litigante;
                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[3].Value = oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro;
                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[4].Value = oExpediente_Litigante.Tablc_iIdCodigoEstadoRegistro;
                prm[5] = new SqlParameter("@tablc_iIdTablaCodigoContrata", SqlDbType.Int);
                prm[5].Value = oExpediente_Litigante.Tablc_iIdTablaCodigoContrata;
                prm[6] = new SqlParameter("@tablc_iIdCodigoContrata", SqlDbType.Int);
                prm[6].Value = oExpediente_Litigante.Tablc_iIdCodigoContrata;
                prm[7] = new SqlParameter("@exlic_iIndTerceroResponsable", SqlDbType.VarChar, 150);
                prm[7].Value = oExpediente_Litigante.Exlic_iIndTerceroResponsable;
                prm[8] = new SqlParameter("@exlic_vObservaciones", SqlDbType.VarChar, 150);
                prm[8].Value = oExpediente_Litigante.Exlic_vObservaciones;
                prm[9] = new SqlParameter("@exlic_iIdUsuarioRegistra", SqlDbType.Int);
                prm[9].Value = oExpediente_Litigante.Exlic_iIdUsuarioRegistra;
               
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
