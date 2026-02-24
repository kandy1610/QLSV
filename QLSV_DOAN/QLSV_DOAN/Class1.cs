using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace QLNHANSU
{
    public static class Global
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString;
            }
        }
    }
}