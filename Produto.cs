using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaPOO
{
    public class Produto : Fabricante
    {
        public string CodBarra { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }

        public string CodBarDesc
        {
            get
            {
                return CodBarra + " - " + Descricao;
            }
        }


    }
}
