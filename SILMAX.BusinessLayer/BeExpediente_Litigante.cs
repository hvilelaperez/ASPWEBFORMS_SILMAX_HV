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
    public class BeExpediente_Litigante : ServicedComponent    
    {
        public BeExpediente_Litigante()
        {
        }

        #region "No Transaccionales"

        public Expediente_LitiganteBE Detalle(int piIdExpediente_Litigante)
        {
            using (DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante())
            {
                return oDataExpediente_Litigante.Detalle(piIdExpediente_Litigante);
            }
        }

        public DataTable Listar(int expec_iIdExpediente, int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdTablaCodigoLitigante, int tablc_iIdCodigoLitigante)
        {
            using (DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante())
            {
                return oDataExpediente_Litigante.Listar(expec_iIdExpediente, agtec_iIdAreaGestion_TipoExpediente, tablc_iIdTablaCodigoLitigante, tablc_iIdCodigoLitigante);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_LitiganteBE oExpediente_LitiganteBE)
        {
            DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
            return oDataExpediente_Litigante.Insertar(oExpediente_LitiganteBE);
        }

        //public int Eliminar(Expediente_LitiganteBE oExpediente_Litigante)
        //{
        //    DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
        //    return oDataExpediente_Litigante.Eliminar(oExpediente_Litigante);
        //}

        //public int Modificar(Expediente_LitiganteBE oExpediente_LitiganteBE)
        //{
        //    DataExpediente_Litigante oDataExpediente_Litigante = new DataExpediente_Litigante();
        //    return oDataExpediente_Litigante.Modificar(oDataExpediente_Litigante);
        //}

        #endregion

    }
}
