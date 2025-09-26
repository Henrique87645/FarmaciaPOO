using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaPOO
{
    public partial class Form3 : Form
    {
        public Form3(Medicamento medicamento)
        {
            InitializeComponent();

            txtVizFabricante.Text = medicamento.CNPJNFRAZAO;
            txtVizCodigoBarras.Text = medicamento.CodBarra;
            txtVizPreco.Text = Convert.ToString(medicamento.Preco);
            txtVizDescricao.Text = medicamento.Descricao;
            txtVizCategoria.Text = medicamento.Categoria;
            txtVizMedicamentoControlado.Text = medicamento.MedicamentoControl;
            txtVizIndicacao.Text = medicamento.Indicacao;
        }
    }
}
