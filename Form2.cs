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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        MedicamentoExecucao medicamentoExecucao = new MedicamentoExecucao();

        void AtualizarListBox()
        {
            lstMedicamentos.DataSource = null;

            lstMedicamentos.DataSource = medicamentoExecucao.Listar();
            lstMedicamentos.DisplayMember = "CodBarDescCatNF";
        }

        Medicamento ExtrairMedicameto()
        {
            return lstMedicamentos.SelectedItem as Medicamento;
        }

        public bool validacaoCampos()
        {
            if
            (
                string.IsNullOrEmpty(txtCategoria.Text)&&
                string.IsNullOrEmpty(txtCNPJ.Text) &&
                string.IsNullOrEmpty(txtCodigoBarras.Text) &&
                string.IsNullOrEmpty(txtDescricao.Text) &&
                string.IsNullOrEmpty(txtIndicacao.Text) &&
                string.IsNullOrEmpty(txtMedicamentoControlado.Text) &&
                string.IsNullOrEmpty(txtNF.Text) &&
                string.IsNullOrEmpty(txtPreco.Text) &&
                string.IsNullOrEmpty(txtRazaoSocial.Text)
            )
            {
                MessageBox.Show("Preencha todos os campos!");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            Medicamento medicamento = new Medicamento();
            if (validacaoCampos())
            {
                medicamento.CNPJ = txtCNPJ.Text;
                medicamento.NomeFantasia = txtNF.Text;
                medicamento.RazaoSocial = txtRazaoSocial.Text;
                medicamento.Descricao = txtDescricao.Text;
                medicamento.Indicacao = txtIndicacao.Text;
                medicamento.CodBarra = txtCodigoBarras.Text;
                medicamento.Preco = Convert.ToDecimal(txtPreco.Text);
                medicamento.Categoria = txtCategoria.Text;
                medicamento.MedicamentoControl = txtMedicamentoControlado.Text;
            }

            medicamentoExecucao.Adicionar(medicamento);

            AtualizarListBox();

            txtCNPJ.Clear();
            txtNF.Clear(); ;
            txtRazaoSocial.Clear(); ;
            txtDescricao.Clear(); ;
            txtIndicacao.Clear(); ;
            txtCodigoBarras.Clear(); ;
            txtPreco.Clear(); ;
            txtCategoria.Clear(); ;
            txtMedicamentoControlado.Clear();

        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            medicamentoExecucao.Remover(ExtrairMedicameto());
            AtualizarListBox();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Medicamento medicamentoSelecionado = ExtrairMedicameto();
            Form3 frm = new Form3(ExtrairMedicameto());
            frm.Show();

        }
    }
}
