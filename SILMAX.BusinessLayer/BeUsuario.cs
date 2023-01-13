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
    public class BeUsuario: ServicedComponent
    {
        public BeUsuario()
        {

        }
        #region "NoTransaccionales"
        //public UsuarioBE DetalleUsuario(int IdUsuario)
        //{
        //    return null;
        //}

        #endregion "NoTransaccionales"

        #region "Transaccionales"
        //public int Insertar(UsuarioBE oUsuarioBE)
        //{
        //    DataUsuario oDataUsuario = new DataUsuario();
        //    return oDataUsuario.Insertar(oUsuarioBE);
        //}


        //public int ModeloLogicaNegocio(UsuarioBE oUsuarioBE)
        //{
        //    Transaccion oTransaccion = null;
        //    try
        //    {
        //        oTransaccion = new Transaccion();
        //        // Implemtar el codigo de la logica de negocio a implementar.
        //        oTransaccion.Commit();
        //        return 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (oTransaccion != null)
        //        {
        //            oTransaccion.Rollback();
        //        }
        //        throw new Exception(ex.Message);
        //    }
        //    finally
        //    {
        //        oTransaccion = null;
        //    }
        //}

        #endregion "Transaccionales"

    }
}
