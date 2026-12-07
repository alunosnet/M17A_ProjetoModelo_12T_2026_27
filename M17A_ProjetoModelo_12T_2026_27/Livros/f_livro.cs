using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M17A_ProjetoModelo_12T_2026_27.Livros
{
    public partial class f_livro : Form
    {
        BaseDados bd;
        public f_livro(BaseDados bd)
        {
            InitializeComponent();
            this.bd = bd;
            AtualizaGrid();
        }
        //botão adicionar
        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            c_livro novo = new c_livro(bd);
            novo.isbn = tb_isbn.Text;
            novo.titulo = tb_titulo.Text;
            novo.autor = tb_autor.Text;
            novo.tipo = cmb_tipo.Text;
            novo.data_entrada = dtp_data_entrada.Value;
            novo.estado = tb_estado.Text;
            string erros = novo.validar();
            if (erros != "")
            {
                MessageBox.Show(erros, "Erro ao preencher livro");
                return;
            }
            novo.adicionar();
            AtualizaGrid();
        }
        void AtualizaGrid()
        {

            dgv_livros.DataSource = new c_livro(bd).listar();
        }
    }
}
