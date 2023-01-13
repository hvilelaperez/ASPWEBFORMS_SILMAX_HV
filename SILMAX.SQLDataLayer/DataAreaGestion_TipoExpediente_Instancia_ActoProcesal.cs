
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

    public sealed class DataAreaGestion_TipoExpediente_Instancia_ActoProcesal : ServicedComponent
    {
        public DataAreaGestion_TipoExpediente_Instancia_ActoProcesal()
        { 
        }

#region "No Transaccionales"

        public AreaGestion_TipoExpediente_Instancia_ActoProcesalBE Detalle(int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal)
        {          
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "[SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_ACTOPROCESAL]";
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[0].Value = iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
                AreaGestion_TipoExpediente_Instancia_ActoProcesalBE oAreaGestion_TipoExpediente_ActoProcesalBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                while (dr.Read())
                {
                   oAreaGestion_TipoExpediente_ActoProcesalBE = new AreaGestion_TipoExpediente_Instancia_ActoProcesalBE();
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal  =  Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoActoProcesal = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdTablaCodigoActoProcesal.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoActoProcesal = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdCodigoActoProcesal.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoTipoActoProcesal = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdTablaCodigoTipoActoProcesal.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoTipoActoProcesal = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdCodigoTipoActoProcesal.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIndRequiereResolucion = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIndRequiereResolucion.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.tablc_iIdCodigoEstadoRegistro.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdUsuarioRegistra.ToString()]);
                   oAreaGestion_TipoExpediente_ActoProcesalBE.Atapc_dFechaRegistra = Convert.ToDateTime(dr[Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_dFechaRegistra.ToString()]);
                   return oAreaGestion_TipoExpediente_ActoProcesalBE;
                }
                dr.Close();
                return oAreaGestion_TipoExpediente_ActoProcesalBE;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal,	int iIdAreaGestion_TipoExpediente_Instancia)
        {           
            try
            {
                string NombreProcedimiento = "[SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_ACTOPROCESAL]";
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[0].Value = iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[1] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[1].Value = iIdAreaGestion_TipoExpediente_Instancia;                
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
        public DataTable listar_ActosProcesales(int? ateic_iIdareaGestion_TipoExpediente_instancia)
        {
            try
            {
                string NombreProcedimiento = "[SILSS_LISTA_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_PROCESAL]";
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ateic_iIdareaGestion_TipoExpediente_instancia", SqlDbType.Int, 4);
                prm[0].Value = ateic_iIdareaGestion_TipoExpediente_instancia;

                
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
        public int Eliminar(AreaGestion_TipoExpediente_Instancia_ActoProcesalBE oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE)
        {
            try
            {
                string NombreProcedimiento = "SILSD_AREAGESTION_TIPOEXPEDIENTE_INSTANCIA_ACTOPROCESAL";
                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int);
                prm[0].Value = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
                prm[1] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int);
                prm[1].Value = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia;
                prm[2] = new SqlParameter("@Atapc_iIdUsuarioElimina", SqlDbType.Int);
                prm[2].Value = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Atapc_iIdUsuarioElimina;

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
