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
    public class BeCompetencia: ServicedComponent
    {
        public BeCompetencia()
        {

        }
        #region "NoTransaccionales"

        public DataTable ListarCompetenciaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion)
        {
            using (DataCompetencia oDataCompetencia = new DataCompetencia())
            {
                return oDataCompetencia.ListarCompetenciaAreaGestionTipoExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion);
            }
        }

        public DataTable ListarCompetenciaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente)
        {
            using (DataCompetencia oDataCompetencia = new DataCompetencia())
            {
                return oDataCompetencia.ListarCompetenciaAreaGestionTipoExpediente(piIdAreaGestion_TipoExpediente);
            }
        }

        #endregion "NoTransaccionales"



        #region "Transaccionales"
      

        #endregion "Transaccionales"

    }
}
