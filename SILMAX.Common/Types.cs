using System;
//using System.Collections.Generic;
//using System.Text;

namespace SILMAX.Common
{
    public class Types
    {
        private static bool IsNull(object s)
        {
            if (Convert.IsDBNull(s))
            {
                return true;
            }
            if (s == null)
            {
                return true;
            }

            return false;
        }
        public static int? ConvertNullInt32(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            return Convert.ToInt32(s);
        }
        public static int? ConvertNullInt32(string s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else if (s.Trim().Length == 0)
            {
                return null;
            }
            else if (Convert.ToInt32(s) == -1)
            {
                return null;
            }
            return Convert.ToInt32(s);
        }
        public static DateTime? ConvertNullDateTime(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            return Convert.ToDateTime(s);
        }
        public static DateTime? ConvertNullDateTime(string s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else if (s.Trim().Length == 0)
            {
                return null;
            }
            return Convert.ToDateTime(s);
        }
        public static decimal? ConvertNullDecimal(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            return Convert.ToDecimal(s);
        }
        public static decimal? ConvertNullDecimal(string s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else if (s.Trim().Length == 0)
            {
                return null;
            }
            return Convert.ToDecimal(s);
        }
        public static double? ConvertNullDouble(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            return Convert.ToDouble(s);
        }
        public static double? ConvertNullDouble(string s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else if (s.Trim().Length == 0)
            {
                return null;
            }
            return Convert.ToDouble(s);
        }
        public static string ConvertNullString(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            return Convert.ToString(s);
        }
        public static string ConvertNullString(string s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else if (s.Trim().Length == 0)
            {
                return null;
            }
            return Convert.ToString(s);
        }
        public static string ConvertNullStringTrim(object s)
        {
            if (IsNull(s) == true)
            {
                return null;
            }
            else
            {
                if (Convert.ToString(s).Trim().Length == 0)
                {
                    return null;
                }
            }
            return Convert.ToString(s).Trim();
        }
    }
}
