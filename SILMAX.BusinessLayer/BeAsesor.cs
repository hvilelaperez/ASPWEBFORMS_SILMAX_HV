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
    public class BeAsesor: ServicedComponent
    {
        public BeAsesor()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar()
        {
            using (DataAsesor oDataAsesor = new DataAsesor())
            {
                return oDataAsesor.Listar();
            }
        }


        /// <summary>
        /// Autor       : Gustavo Cuentas
        /// FEcha       : 26/03/2009
        /// </summary>
        /// <param name="agtec_iIdareaGestion_TipoExpediente"></param>
        /// <param name="ubigc_vIdDistrito"></param>
        /// <returns></returns>
        public DataTable ListarAsesorPorTipoExpediente(int agtec_iIdareaGestion_TipoExpediente, string ubigc_vIdDistrito)
        {
            try
            {
                using (DataAsesor oData = new DataAsesor())
                {
                    return oData.ListarAsesorPorTipoExpediente(agtec_iIdareaGestion_TipoExpediente, ubigc_vIdDistrito);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        #endregion "NoTransaccionales"



        #region "Transaccionales"
      

        #endregion "Transaccionales"

    }
}
