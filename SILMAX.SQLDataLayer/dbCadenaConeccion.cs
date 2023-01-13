using System;
using System.Collections.Generic;
using System.Text;
using System.EnterpriseServices;

namespace SILMAX.SQLDataLayer
{
    public sealed class dbCadenaConeccion:ServicedComponent
    {
        public dbCadenaConeccion()
        {
        }

        public static string CadenaConeccionPrincipal()
        {
            SilmaxParametros oSilmaxParametros = new SilmaxParametros();

            //string sUsuario = oSilmaxParametros.SQLDB_SilmaxUsuario;
            //string sPassword = oSilmaxParametros.SQLDB_SilmaxPassword;
            //string sDatabase = oSilmaxParametros.SQLDB_SilmaxDataBase;
            //string sServer = oSilmaxParametros.SQLDB_SilmaxServer;

            //sUsuario = SILMAX.Common.Encript.DesencriptarCadena(sUsuario);
            //sPassword = SILMAX.Common.Encript.DesencriptarCadena(sPassword);

            //string cadena = "user id=" + sUsuario + ";password=" + sPassword + ";server=" + sServer + ";database=" + sDatabase;
            //string cadena = "user id=sa;password=manager;server=172.26.28.52;database=Prueba";
            string cadena = "user id=sa;password=andromeda;server=BUILDING;database=SILMAX";

            return cadena;
            
        }
    }
}
