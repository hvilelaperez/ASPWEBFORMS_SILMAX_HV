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
    public class BeTipoCambio : ServicedComponent
    {

        #region "No Transaccionales"

        public DataTable Listar(
                DateTime pidFechaRegistra,
                int piIdCodigoEstadoTipoCambio,
                int piIdCodigoMoneda)
        {
            using (DataTipoCambio oDataTipoCambio = new DataTipoCambio())
            {
                return oDataTipoCambio.Listar(pidFechaRegistra, piIdCodigoEstadoTipoCambio, piIdCodigoMoneda);
            }
        }

        public DataTable Listar(DateTime pidFechaRegistra, int piIdCodigoEstadoTipoCambio)
        {
            using (DataTipoCambio oDataTipoCambio = new DataTipoCambio())
            {
                return oDataTipoCambio.Listar(pidFechaRegistra, piIdCodigoEstadoTipoCambio);
            }
        }

        public DataTable Listar(int piIdCodigoMoneda)
        {
            using (DataTipoCambio oDataTipoCambio = new DataTipoCambio())
            {
                return oDataTipoCambio.Listar(piIdCodigoMoneda);
            }
        }

        #endregion

        #region "Transaccionales"
        #endregion


    }
}
