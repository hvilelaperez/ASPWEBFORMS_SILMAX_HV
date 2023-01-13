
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
    public class BeAreaGestion_TipoExpediente_Instancia_ActoProcesal : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Instancia_ActoProcesal()
            {
            }

        #region "No Transaccionales"

        public AreaGestion_TipoExpediente_Instancia_ActoProcesalBE Detalle(int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal)
        {
            using (DataAreaGestion_TipoExpediente_Instancia_ActoProcesal oDataAreaGestion_TipoExpediente_ActoProcesal = new DataAreaGestion_TipoExpediente_Instancia_ActoProcesal())
            {
                return oDataAreaGestion_TipoExpediente_ActoProcesal.Detalle(iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal);
            }
        }

        public DataTable Listar(int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, int iIdAreaGestion_TipoExpediente_Instancia)
        {
            using (DataAreaGestion_TipoExpediente_Instancia_ActoProcesal oDataAreaGestion_TipoExpediente_ActoProcesal = new DataAreaGestion_TipoExpediente_Instancia_ActoProcesal())
            {
                return oDataAreaGestion_TipoExpediente_ActoProcesal.Listar(iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, iIdAreaGestion_TipoExpediente_Instancia);
            }
        }
        public DataTable listar_ActosProcesales(int? ateic_iIdareaGestion_TipoExpediente_instancia)
        {
            using(DataAreaGestion_TipoExpediente_Instancia_ActoProcesal oDataAreaGestion_TipoEXpediente_Instancia_ActoProcesal= new DataAreaGestion_TipoExpediente_Instancia_ActoProcesal())
            {
                return oDataAreaGestion_TipoEXpediente_Instancia_ActoProcesal.listar_ActosProcesales(ateic_iIdareaGestion_TipoExpediente_instancia);
 
             }
        }

        #endregion

        #region "Transaccionales"

        //public int Insertar(AreaGestion_TipoExpediente_Instancia_ActoProcesalBE oAreaGestion_TipoExpediente_ActoProcesalBE)
        //{
        //    DataAreaGestion_TipoExpediente_ActoProcesal oDataAreaGestion_TipoExpediente_ActoProcesal = new DataAreaGestion_TipoExpediente_ActoProcesal();
        //    return oDataAreaGestion_TipoExpediente_ActoProcesal.Insertar(oAreaGestion_TipoExpediente_ActoProcesalBE);
        //}

        //public int Modificar(AreaGestion_TipoExpediente_Instancia_ActoProcesalBE oAreaGestion_TipoExpediente_ActoProcesalBE)
        //{
        //    DataAreaGestion_TipoExpediente_ActoProcesal oDataAreaGestion_TipoExpediente_ActoProcesal = new DataAreaGestion_TipoExpediente_ActoProcesal();
        //    return oDataAreaGestion_TipoExpediente_ActoProcesal.Modificar(oAreaGestion_TipoExpediente_ActoProcesalBE);
        //}

        public int Eliminar(AreaGestion_TipoExpediente_Instancia_ActoProcesalBE oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE)
        { 
            DataAreaGestion_TipoExpediente_Instancia_ActoProcesal oDataAreaGestion_TipoExpediente_Instancia_ACtoProcesal = new DataAreaGestion_TipoExpediente_Instancia_ActoProcesal();
            return oDataAreaGestion_TipoExpediente_Instancia_ACtoProcesal.Eliminar(oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE);
        }

        #endregion


        }
}

