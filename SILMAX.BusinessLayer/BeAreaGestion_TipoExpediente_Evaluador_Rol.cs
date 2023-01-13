using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.EnterpriseServices;
using SILMAX.Common;
using SILMAX.Entity;
using SILMAX.SQLDataLayer;

namespace SILMAX.BusinessLayer
{
    /// <summary>
    /// Clase intermediaria entre la interface y Acceso a Datos
    /// Autor           : Gustavo Cuentas
    /// </summary>
    public class BeAreaGestion_TipoExpediente_Evaluador_Rol : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Evaluador_Rol() {  }

        #region "No Transaccionales"
        /// <summary>
        /// Obtiene una lista de la distribuciones 
        /// porcentuales por Roles
        /// Autor           : Gustavo Cuentas
        /// FEcha Creacion  : 19/03/2009
        /// </summary>
        /// <param name="atevc_iIdAreaGestion_TipoExpediente_Evaluador">Codigo del Evaluador</param>
        /// <returns>DataTable</returns>
        public DataTable ListarDistribuciondeRoles(int atevc_iIdAreaGestion_TipoExpediente_Evaluador)
        {
            try
            {
                using (DataAreaGestion_TipoExpediente_Evaluador_Rol oData = new DataAreaGestion_TipoExpediente_Evaluador_Rol())
                {
                    return oData.ListarDistribuciondeRoles(atevc_iIdAreaGestion_TipoExpediente_Evaluador, null);
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }
        public DataTable ListarDistribuciondeRoles2(int atevc_iIdAreaGestion_TipoExpediente_Evaluador, int atevc_nListaTotal)
        {
            try
            {
                using (DataAreaGestion_TipoExpediente_Evaluador_Rol oData = new DataAreaGestion_TipoExpediente_Evaluador_Rol())
                {
                    return oData.ListarDistribuciondeRoles(atevc_iIdAreaGestion_TipoExpediente_Evaluador, atevc_nListaTotal);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ListarRolConPersonas(int atevc_iIdAreaGestion_TipoExpediente_Evaluador)
        {
            try
            {
                DataSet dts = new DataSet(); 
                DataTable dtRol = new DataTable("evaluador_rol"); 
                DataTable dtPersona = new DataTable("evaluador_periodo");

           
                                
                using (DataAreaGestion_TipoExpediente_Evaluador_Rol oData = new DataAreaGestion_TipoExpediente_Evaluador_Rol())
                {
                    dts.Tables.Add ((oData.ListarDistribuciondeRoles(atevc_iIdAreaGestion_TipoExpediente_Evaluador, 1)).Copy());
                    dts.Tables[0].TableName = "evaluador_rol";     
                }
                using (DataAreaGestion_TipoExpediente_Evaluador_Periodo oData = new DataAreaGestion_TipoExpediente_Evaluador_Periodo()) {
                     dts.Tables.Add ((oData.ListarEvaluadorPeriodoPersona(atevc_iIdAreaGestion_TipoExpediente_Evaluador, null)).Copy());
                     dts.Tables[1].TableName = "evaluador_periodo";   
                }

                ////dts.Tables.Add(dtRol);
                ////dts.Tables.Add(dtPersona);
                if (dts.Tables["evaluador_rol"] != null && dts.Tables["evaluador_periodo"] != null)
                {
                    DataColumn dcParentRol = dts.Tables["evaluador_rol"].Columns["aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol"];
                    DataColumn dcChildPersona = dts.Tables["evaluador_periodo"].Columns["aterc_iIdAreaGestion_TipoExpediente_Evaluador_Rol"];   
                    DataRelation drRelacion = new DataRelation("RolPersona", dcParentRol, dcChildPersona);
                    dts.Relations.Add(drRelacion);    
                }
                return dts;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarPersonasPorRol(int tablc_iIdCodigoRol){
            
            try
            {
                using (DataAreaGestion_TipoExpediente_Evaluador_Rol oData = new DataAreaGestion_TipoExpediente_Evaluador_Rol())
                {
                    return oData.ListarPersonasPorRol(tablc_iIdCodigoRol);
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }

        #endregion

    }
}
