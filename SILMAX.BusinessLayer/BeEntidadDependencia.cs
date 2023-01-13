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
    public class BeEntidadDependencia : ServicedComponent
    {
        public BeEntidadDependencia() 
        {
        }

        #region "NoTransaccionales"

        public DataTable Listar() 
        {
            using (DataEntidadDependencia oDataEntidadDependencia = new DataEntidadDependencia()) 
            {
                return oDataEntidadDependencia.Listar();
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"
        #endregion "Transaccionales"
    }
}
