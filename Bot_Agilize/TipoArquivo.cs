using System;
using System.Collections.Generic;
using System.Text;

namespace Bot_Agilize
{
    public class TipoArquivo
    {
        public string Tag { get; set; }
        public int Tipo { get; set; } // 1 = 1223, 2 = 1224, 0 = nenhum
        public string Caminho { get; set; }
        public bool JaExiste { get; set; }
    }

}
