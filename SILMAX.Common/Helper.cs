using System;
using System.Collections.Generic;
using System.Text;

namespace SILMAX.Common
{
    public class Helper
    {
        public static bool IsDate(string anyString)
        {
            if (anyString == null)
            {
                anyString = "";
            }
            if (anyString.Trim().Length > 0)
            {
                try
                {
                    DateTime dummyDate = DateTime.Parse(anyString);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public static DateTime ConvertToDateTime(string valueFecha)
        {
            System.IFormatProvider format = new System.Globalization.CultureInfo("es-PE", true);
            DateTime dFecha = Convert.ToDateTime(valueFecha, format);

            return dFecha;
        }

        public static string MateObtenerNumerosRando(int NumeroCaracteres)
        {
            string cadena = "";
            Random rando = new Random();
            for (int i = 0; i < NumeroCaracteres; i++)
            {
                cadena = string.Concat(cadena, rando.Next(9).ToString());
            }
            return cadena;
        }

        public static System.Data.DataTable ConvertToDataTable(System.Data.DataView dw)
        {
            if (dw.Count > 0)
            {
                System.Data.DataTable dt = dw.Table.Clone();

                foreach (System.Data.DataRowView drw in dw)
                {
                    System.Data.DataRow drN = dt.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        drN[i] = drw.Row[i];
                    }
                    dt.Rows.Add(drN);
                }
                return dt;
            }

            return null;
        }

  
        public static int ArchivoGrabarServidor(string RutaGrabarNombreArchivo, byte[] Buffer)
        {
            System.IO.FileStream newFile = new System.IO.FileStream(RutaGrabarNombreArchivo, System.IO.FileMode.Create);
            newFile.Write(Buffer, 0, Buffer.Length);
            newFile.Close();
            return 1;
        }

        public static string RegeditObtenerParametro(string KeyParametro)
        {
            const string msSubKeyDataBase = "Software\\TdP.WebSILMAX_CCP";

            Microsoft.Win32.RegistryKey rkLocalMachine = Microsoft.Win32.Registry.LocalMachine;
            Microsoft.Win32.RegistryKey rkSubKeyDataBase = rkLocalMachine.OpenSubKey(msSubKeyDataBase);
            try
            {
                return Convert.ToString(rkSubKeyDataBase.GetValue(KeyParametro));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                rkSubKeyDataBase.Close();
                rkLocalMachine.Close();
            }

        }
    }
}
