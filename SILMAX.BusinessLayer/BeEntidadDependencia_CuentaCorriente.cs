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
    public class BeEntidadDependencia_CuentaCorriente : ServicedComponent
    {
        public BeEntidadDependencia_CuentaCorriente() 
        { 
        }

        #region "No Transaccionales"

        public DataTable Listar(int pintentic_iIdEntidadDependencia)
        {
            using (DataEntidadDependencia_CuentaCorriente oDataEntidadDependencia_CuentaCorriente = new DataEntidadDependencia_CuentaCorriente()) 
            {
                return oDataEntidadDependencia_CuentaCorriente.Listar(pintentic_iIdEntidadDependencia);
            }
        }

        #endregion

        #region "Transaccionales"
        #endregion
    }
}
