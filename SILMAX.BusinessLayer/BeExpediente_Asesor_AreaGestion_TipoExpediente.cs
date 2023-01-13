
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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente : ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente()
            {
            }

        #region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpedienteBE Detalle(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente, iIdAsesor_AreaGestion_TipoExpediente, iIdExpediente);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Listar( iIdExpediente_Asesor_AreaGestion_TipoExpediente, iIdAsesor_AreaGestion_TipoExpediente, iIdExpediente);
            }
        }

        public DataTable ListarAsesores(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente.ListarAsesores(iIdExpediente_Asesor_AreaGestion_TipoExpediente, iIdAsesor_AreaGestion_TipoExpediente, iIdExpediente);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Insertar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE);
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Modificar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE);
        }

        public int InsertarDatosComunes(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaccion)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente.InsertarDatosComunes(oExpediente_Asesor_AreaGestion_TipoExpedienteBE, oTransaccion);
        }

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaccion)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Insertar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE, oTransaccion);
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaccion)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Modificar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE, oTransaccion);
        }
        
        //public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
        //{
        //    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
        //    return oDataExpediente_Asesor_AreaGestion_TipoExpediente.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE);
        //}

        #endregion


        }
}
