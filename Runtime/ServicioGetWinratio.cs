using System;
using System.Collections.Generic;
using Bounds.Conexiones;

namespace Bounds.Construccion {

    public class ServicioGetWinratio : ServicioBounds<ServicioGetWinratio.Entrada, ServicioGetWinratio.Salida> {

        private static readonly string METODO = "GET";
        private static readonly string SERVICIO = "/api/winratio";

        public ServicioGetWinratio() : base(METODO, SERVICIO) {

            entrada = new Entrada { };
        }

        [Serializable]
        public class Salida {
            public List<int> top_mejores;
            public List<int> top_peores;
            public List<int> top_menos_jugadas;
        }

        [Serializable]
        public class Entrada {
        }

    }

}