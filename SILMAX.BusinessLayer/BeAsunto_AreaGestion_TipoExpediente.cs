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
    public class BeAsunto_AreaGestion_TipoExpediente : ServicedComponent
    {
        public BeAsunto_AreaGestion_TipoExpediente()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
            {
                return oDataAsunto_AreaGestion_TipoExpediente.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcionAsunto, int piOpcion)
        {
            using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
            {
                return oDataAsunto_AreaGestion_TipoExpediente.Listar(piIdAreaGestion_TipoExpediente, psDescripcionAsunto, piOpcion);
            }
        
        }

        //INICIO
        //Colocado los metodos para Probar: FALLANDO las clases BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros y Data
        public DataTable Listar1(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            //using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros())
            //{
            //    return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Listar(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso);
            //}
            using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
            {
                return oDataAsunto_AreaGestion_TipoExpediente.Listar1(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso);
            }

        }

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE Detalle1(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
        {
            //using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros())
            //{
            //    return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Detalle(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros);
            //}
            using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
            {
                return oDataAsunto_AreaGestion_TipoExpediente.Detalle1(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros);
            }
        }

        public int Insertar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            //DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            //return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
            DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente();
            return oDataAsunto_AreaGestion_TipoExpediente.Insertar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }

        public int Eliminar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            //DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            //return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
            DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente();
            return oDataAsunto_AreaGestion_TipoExpediente.Eliminar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }

        public int Modificar1(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            //DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            //return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
            DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente();
            return oDataAsunto_AreaGestion_TipoExpediente.Modificar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }
        //FIN

        #endregion "NoTransaccionales"


        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<Asunto_AreaGestion_TipoExpedienteBE> oAsunto_AreaGestion_TipoExpedienteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAsunto_AreaGestion_TipoExpedienteBE != null) && (oAsunto_AreaGestion_TipoExpedienteBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
                    {
                        foreach (Asunto_AreaGestion_TipoExpedienteBE BE in oAsunto_AreaGestion_TipoExpedienteBE)
                        {
                            retorno = oDataAsunto_AreaGestion_TipoExpediente.Insertar(BE, oTransaccion);
                            if (retorno < 0) break;
                        }
                        if (retorno >= 0)
                        {
                            oTransaccion.Commit();
                        }
                        else
                        {
                            oTransaccion.Rollback();
                        }

                        return retorno;
                    }
                }

                return retorno;
            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }

        }


        public int Eliminar(int piAgtec_iIdAreaGestion_TipoExpediente, int piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piAatec_iIdUsuarioElimina)
        {
            using (DataAsunto_AreaGestion_TipoExpediente oDataAsunto_AreaGestion_TipoExpediente = new DataAsunto_AreaGestion_TipoExpediente())
            {
                return oDataAsunto_AreaGestion_TipoExpediente.Eliminar(piAgtec_iIdAreaGestion_TipoExpediente, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piAatec_iIdUsuarioElimina);
            }
        }

        #endregion "Transaccionales"
    }
}
