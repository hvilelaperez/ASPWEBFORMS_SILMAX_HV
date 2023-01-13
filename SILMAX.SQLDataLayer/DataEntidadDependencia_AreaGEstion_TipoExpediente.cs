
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

    public sealed class DataEntidadDependencia_AreaGestion_TipoExpediente : ServicedComponent
    {
        public DataEntidadDependencia_AreaGestion_TipoExpediente()
        { 
        }

#region "No Transaccionales"

        public DataTable Listar()
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE_CONCILIACION";
                
                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento);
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

        public EntidadDependencia_AreaGestion_TipoExpedienteBE Detalle(int iIdEntidadDependencia_AreaGestion_TipoExpediente,int iIdAreaGestion_TipoExpediente,int iIdEntidadDependencia)
        {          
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[0].Value = iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[1].Value = iIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int,4);
                prm[2].Value = iIdEntidadDependencia;

                EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE = new EntidadDependencia_AreaGestion_TipoExpedienteBE();

                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()]);
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()]);
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Entic_iIdEntidadDependencia = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.entic_iIdEntidadDependencia.ToString()]);
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdUsuarioRegistra.ToString()]);
                    
                    return oEntidadDependencia_AreaGestion_TipoExpedienteBE;
                }

                dr.Close();

                return oEntidadDependencia_AreaGestion_TipoExpedienteBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente, int iIdEntidadDependencia)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int, 4);
                prm[2].Value = iIdEntidadDependencia;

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

        public int Insertar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)

        {            
            try
            {
                string NombreProcedimiento = "SILSI_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[5];
                                        
                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int, 4);
                prm[1].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Entic_iIdEntidadDependencia;
                
                prm[2] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[2].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[3] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[3].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[4] = new SqlParameter("@eatec_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[4].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdUsuarioRegistra; 
                               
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

        public int Modificar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[6];
    
                prm[0] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int, 4);
                prm[2].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Entic_iIdEntidadDependencia;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[3].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[4] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[4].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[5] = new SqlParameter("@eatec_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[5].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdUsuarioModifica; 
                                      
                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_ENTIDADDEPENDENCIA_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@eatec_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = oEntidadDependencia_AreaGestion_TipoExpedienteBE.Eatec_iIdUsuarioElimina; 
                        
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
