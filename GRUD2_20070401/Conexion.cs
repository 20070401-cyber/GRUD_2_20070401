using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRUD2_20070401
{
        internal class conexion
        {
            public string servidor, usuario, clave, db;
            public string cadena;

            public void conec()
            {
                servidor = "DESKTOP-GLJR0B3\\SQLEXPRESS";
                db = "BASED_20070401";
                usuario = "sa";
                clave = "123456";

                cadena = "server=" + servidor +
                         ";uid=" + usuario +
                         ";pwd=" + clave +
                         ";database=" + db;
            }
        }
    }
