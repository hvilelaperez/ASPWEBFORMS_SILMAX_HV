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
    public class BePersonaEmpresa
    {
        public BePersonaEmpresa()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int tablc_iIdCodigoPersonaEmpresa, string peemc_vNombrePersonaEmpresa, string peemc_vNumeroCodigoCIP, string peemc_vNumeroDocumentoIdentidad)
        {
            using (DataPersonaEmpresa oDataPersonaEmpresa = new DataPersonaEmpresa())
            {
                return oDataPersonaEmpresa.Listar(tablc_iIdCodigoPersonaEmpresa, peemc_vNombrePersonaEmpresa, peemc_vNumeroCodigoCIP, peemc_vNumeroDocumentoIdentidad);
            }
        }

        public DataTable ListarTipoPersona(int tablc_iIdTablaCodigoPersonaEmpresa, int tablc_iIdCodigoPersonaEmpresa)
        {
            using (DataPersonaEmpresa oDataPersonaEmpresa = new DataPersonaEmpresa())
            {
                return oDataPersonaEmpresa.ListarTipoPersona(tablc_iIdTablaCodigoPersonaEmpresa, tablc_iIdCodigoPersonaEmpresa);
            }
        }

        public DataTable ListarTipoPersonaFacturada()
        {
            using (DataPersonaEmpresa oDataPersonaEmpresa = new DataPersonaEmpresa())
            {
                return oDataPersonaEmpresa.ListarTipoPersonaFacturada();
            }           
        }
        public DataTable ListarEmpleadoPorEmpresa(int peemc_iIdPersonaEmpresa)
        {
            using (DataPersonaEmpresa ODataPersonaEmpresa = new DataPersonaEmpresa())
            {
                return ODataPersonaEmpresa.ListarEmpleadoPorEmpresa(peemc_iIdPersonaEmpresa);

            }

        }

        #endregion


    }
}
