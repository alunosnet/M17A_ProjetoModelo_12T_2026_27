using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M17A_ProjetoModelo_12T_2026_27.Leitores
{
    public partial class f_leitor : Form
    {
        BaseDados bd;
        public f_leitor(BaseDados bd)
        {
            InitializeComponent();
            this.bd = bd;
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            c_leitor t = new c_leitor(bd);
            dgv_leitores.DataSource = t.listar();
        }

        /// <summary>
        /// Clique no botão para guardar o leitor na base de dados
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            c_leitor novo = new c_leitor(bd);

            //recolher os dados do form
            novo.nome = tb_nome.Text;
            novo.data_nasc = dtp_data_nasc.Value;
            novo.email = tb_email.Text;
            novo.estado = true;
            //validar os dados do form
            string erros = novo.ValidarDados();
            if (string.IsNullOrEmpty(erros) == false)
            {
                MessageBox.Show(erros, "Validação dos dados");
                return;
            }

            //inserir na base de dados
            novo.adicionar();
            //verificar o sucesso da operação
            AtualizarGrid();
        }
    }
}
