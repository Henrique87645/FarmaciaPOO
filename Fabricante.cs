using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaPOO
{
    public class Fabricante
    {
        public string CNPJ { get; set; }
        public string NomeFantasia { get; set; }
        public string RazaoSocial { get; set; }


        public string CNPJNF
        {
            get
            {
                return CNPJ + " - " + NomeFantasia;
            }
        }

        public string CNPJNFRAZAO
        {
            get
            {
                return CNPJ + " - " + NomeFantasia + " - " + RazaoSocial;
            }
        }
    }
}
