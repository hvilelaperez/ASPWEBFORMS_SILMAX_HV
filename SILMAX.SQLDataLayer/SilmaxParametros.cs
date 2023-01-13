using System;
using System.Collections.Generic;
using System.Text;
using SILMAX.Common;

namespace SILMAX.SQLDataLayer
{
    internal sealed class SilmaxParametros
    {
        public SilmaxParametros()
        {
        }
        public string SQLDB_SilmaxUsuario
        {
            get { return Helper.RegeditObtenerParametro("SQLDB_SilmaxUsuario"); }
        }
        public string SQLDB_SilmaxPassword
        {
            get { return Helper.RegeditObtenerParametro("SQLDB_SilmaxPassword"); }
        }
        public string SQLDB_SilmaxDataBase
        {
            get { return Helper.RegeditObtenerParametro("SQLDB_SilmaxDataBase"); }
        }
        public string SQLDB_SilmaxServer
        {
            get { return Helper.RegeditObtenerParametro("SQLDB_SilmaxServer"); }
        }
    }
}
