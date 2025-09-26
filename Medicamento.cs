using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaPOO
{
    public class Medicamento:Produto
    {
        public string Categoria { get; set; }
        public string MedicamentoControl { get; set; }
        public string Indicacao { get; set; }
        public string CodBarDescCat
        {
            get
            {
                return CodBarDesc + " - " + Categoria;
            }
        }

        public string CodBarDescCatNF
        {
            get
            {
                return CodBarDescCat + " - " + NomeFantasia;
            }
        }
    }
}
