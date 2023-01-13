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
    public class BeUbigeo: ServicedComponent
    {
        public BeUbigeo()
        {

        }
        #region "NoTransaccionales"

        public DataTable ListarDistritos(String psIdDepartamento, String psIdProvincia)
        {
            using (DataUbigeo oDataUbigeo = new DataUbigeo())
            {
                return oDataUbigeo.ListarDistritos(psIdDepartamento, psIdProvincia);
            }
        }

        public DataTable ListarDepartamentos(String psIdRegion )
        {
            using (DataUbigeo oDataUbigeo = new DataUbigeo())
            {
                return oDataUbigeo.ListarDepartamentos(psIdRegion);
            }
        }

        public DataTable ListarProvincias(String psIdDepartamento)
        {
            using (DataUbigeo oDataUbigeo = new DataUbigeo())
            {
                return oDataUbigeo.ListarProvincias(psIdDepartamento);
            }
        }

        public DataTable ListarRegiones()
        {
            using (DataUbigeo oDataUbigeo = new DataUbigeo())
            {
                return oDataUbigeo.ListarRegiones();
            }
        }

        #endregion "NoTransaccionales"



        #region "Transaccionales"
      

        #endregion "Transaccionales"

    }
}