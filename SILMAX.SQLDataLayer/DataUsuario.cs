using System;
using System.EnterpriseServices;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

using SILMAX.Common;
using SILMAX.Entity;

namespace SILMAX.SQLDataLayer
{
    [Transaction(TransactionOption.Supported)]
    public sealed class DataUsuario : ServicedComponent
    {
        public DataUsuario()
        {
        }
        
        #region "NoTransaccionales"

        //public UsuarioBE Detalle(int piIdUsuario)
        //{
        //    /* 
        //     * Objetivo	:	Permite obtener usuario por su Id.
        //     * Author	:	Comsa/CC
        //     * Fecha	:	17/07/2008
        //    */
        //    //Establecer la Conexion.           
        //    try
        //    {
        //        string NombreProcedimiento = "TGSG_DETALLE_USUARIO";

        //        SqlParameter[] prm=new SqlParameter[1];

        //        prm[0] = new SqlParameter("@usuac_iId_Usuario", SqlDbType.Int);
        //        prm[0].Value = piIdUsuario;

        //        UsuarioBE oUSUARIO = null;
        //        SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

        //        while (dr.Read())
        //        {
        //            oUSUARIO = new UsuarioBE();

        //            oUSUARIO.Usuac_iId_Usuario = Convert.ToInt32(dr[Enumeradores.USUARIO.usuac_iId_Usuario.ToString()]);
        //            oUSUARIO.Usuac_vApellido_Paterno = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vApellido_Paterno.ToString()]);
        //            oUSUARIO.Usuac_vApellido_Materno = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vApellido_Materno.ToString()]);
        //            oUSUARIO.Usuac_vNombre = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vNombre.ToString()]);
        //            oUSUARIO.Usuac_vCorreo_Responsable = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vCorreo_Responsable.ToString()]);
        //            oUSUARIO.Usuac_vLogin = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vLogin.ToString()]);
        //            oUSUARIO.Vtdoc_iIdTip_Doc = Convert.ToInt32(dr[Enumeradores.USUARIO.vtdoc_iIdTip_Doc.ToString()]);
        //            oUSUARIO.Usuac_vNum_Doc = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vNum_Doc.ToString()]);
        //            oUSUARIO.Usuac_vPassword = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vPassword.ToString()]);
        //            oUSUARIO.Usuac_vIp_Estacion = Convert.ToString(dr[Enumeradores.USUARIO.usuac_vIp_Estacion.ToString()]);
        //            oUSUARIO.Usuac_iNum_Intento_Accesos = Convert.ToInt32(dr[Enumeradores.USUARIO.usuac_iNum_Intento_Accesos.ToString()]);
        //            oUSUARIO.Usuac_iIdEstado_Usuario = Convert.ToInt32(dr[Enumeradores.USUARIO.usuac_iIdEstado_Usuario.ToString()]);
        //            oUSUARIO.Usuac_iIdEstado_Bloqueado = Convert.ToInt32(dr[Enumeradores.USUARIO.usuac_iIdEstado_Bloqueado.ToString()]);
        //            oUSUARIO.Turnc_iIdTurno = Convert.ToInt32(dr[Enumeradores.USUARIO.turnc_iIdTurno.ToString()]);
        //            oUSUARIO.Usuac_dFec_Ultimo_Acceso = Types.ConvertNullDateTime(dr[Enumeradores.USUARIO.usuac_dFec_Ultimo_Acceso.ToString()]);
        //            oUSUARIO.Usuac_dFec_Ultimo_Acceso_Fallido = Types.ConvertNullDateTime(dr[Enumeradores.USUARIO.usuac_dFec_Ultimo_Acceso_Fallido.ToString()]);

        //            return oUSUARIO;

        //        }

        //        dr.Close();

        //        return oUSUARIO;

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Detalle: " + ex.Message, ex);
        //    }
        //}

        #endregion "NoTransaccionales"

        #region "Transaccionales"

        //public int Insertar(UsuarioBE oUsuarioBE)
        //{
        //    return 1;
        //}

        //public int Modificar(UsuarioBE oUsuarioBE)
        //{
        //    return 1;
        //}

        //public int Eliminar(int IdUsuario,int IdUsuarioElimina)
        //{
        //    return 1;
        //}

        //public int ModeloLogicaNegocio(UsuarioBE oUsuarioBE, Transaccion oTransaccion)
        //{
        //    return 1;
        //}

        #endregion "Transaccionales"
    }
}
