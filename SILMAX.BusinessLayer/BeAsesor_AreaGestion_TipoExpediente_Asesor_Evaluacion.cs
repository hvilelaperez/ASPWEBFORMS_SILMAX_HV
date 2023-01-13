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
    public class BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion : ServicedComponent
    {
        public BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion() { }

        public DataTable ListaEvaluacionAsesor(int peatc_iIdPeriodo_AreaGestion_TipoExpediente, int aagtc_iIdAsesor_AreaGestion_TipoExpediente)
        {
            try
            {
                using (DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion oData = new DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion())
                {
                    return oData.ListaEvaluacionAsesor(peatc_iIdPeriodo_AreaGestion_TipoExpediente, aagtc_iIdAsesor_AreaGestion_TipoExpediente);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(SILMAX.Entity.Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE oEntidad)
        {
            int retorno = 0;
            if (oEntidad != null)
            {
                Transaccion oTrans = new Transaccion();
                try
                {
                    using (DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion oData = new DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion())
                    {

                        retorno = oData.InsertarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(oEntidad, oTrans);
                        if (retorno >= 0)
                        {
                            oTrans.Commit();
                        }
                        else
                        {
                            oTrans.Rollback();
                        }
                    }

                }

                catch (Exception ex)
                {
                    oTrans.Rollback();
                    throw ex;
                }
            }
            return retorno;
        }

        public int ActualizarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(SILMAX.Entity.Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE oEntidad)
        {
            int retorno = 0;
            if (oEntidad != null)
            {
                Transaccion oTrans = new Transaccion();
                try
                {
                    using (DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion oData = new DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion())
                    {

                        retorno = oData.ActualizarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion (oEntidad, oTrans);
                        if (retorno >= 0)
                        {
                            oTrans.Commit();
                        }
                        else
                        {
                            oTrans.Rollback();
                        }
                    }

                }
                catch (Exception ex)
                {
                    oTrans.Rollback();
                    throw ex;
                }
            }
            return retorno;
        }

        public int EliminarAsesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE(int ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion, int atipc_iIdUsuarioElimina)
        {

            int retorno = 0;
            Transaccion oTrans = new Transaccion();
            try
            {
                using (DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion oData = new DataAsesor_AreaGestion_TipoExpediente_AsesorEvaluacion())
                {

                    retorno = oData.EliminarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion, atipc_iIdUsuarioElimina, oTrans);
                    if (retorno >= 0)
                    {
                        oTrans.Commit();
                    }
                    else
                    {
                        oTrans.Rollback();
                    }
                }
                return retorno;
            }
            catch (Exception ex)
            {
                oTrans.Rollback();
                throw ex;
            }

        }

    }
}
