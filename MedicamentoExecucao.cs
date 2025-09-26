using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmaciaPOO
{
    public class MedicamentoExecucao
    {
        private List<Medicamento> listaMedicamentos = new List<Medicamento>();

        public void Adicionar(Medicamento medicamento)
        {
            listaMedicamentos.Add(medicamento);
        }

        public void Remover(Medicamento medicamento)
        {
            listaMedicamentos.Remove(medicamento);
        }

        public List<Medicamento> Listar()
        {
            return listaMedicamentos;
        }
    }
}
