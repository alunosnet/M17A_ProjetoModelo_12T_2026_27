using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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
            //Seleciona o campo de pesquisa
            cmb_pesquisar.SelectedIndex = 0;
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
        //Botão apagar leitor
        private void btn_apagar_Click(object sender, EventArgs e)
        {
            apagar();
        }
        private void apagar()
        {
            if (dgv_leitores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Tem de selecionar o registo a apagar na grelha.");
                return;
            }
            //linha do registo selecionado na grid
            //id dessa linha
            int id = int.Parse(dgv_leitores.SelectedRows[0].Cells[0].Value.ToString());
            //confirmar com o utilizador a operação
            if (MessageBox.Show("Tem a certeza que pretende eliminar o leitor com o id " + id,
                "Confirmar o apagar", MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            //criar o objeto
            c_leitor leitor = new c_leitor(bd);
            //preencher o id do leitor
            leitor.id = id;
            //executar a função apagar
            leitor.apagar();
            AtualizarGrid();
        }
        //Context Menu Editar
        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mostrar_registo();
        }
        //Context menu apagar
        private void apagarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            apagar();
        }
        //Mostrar os dados do leitor selecionado para editar
        private void mostrar_registo()
        {
            int id = int.Parse(dgv_leitores.SelectedRows[0].Cells[0].Value.ToString());
            c_leitor editar = new c_leitor(bd);
            DataTable dados = editar.listar(id);
            f_editar_leitor f_editar = new f_editar_leitor();
            //utiliza a primeira linha e o segundo campo do datatable
            f_editar.tb_nome.Text = dados.Rows[0][1].ToString();
            f_editar.tb_email.Text = dados.Rows[0][2].ToString();
            f_editar.dtp_data_nasc.Value = DateTime.Parse(dados.Rows[0][3].ToString());
            f_editar.chk_estado.Checked = bool.Parse(dados.Rows[0][4].ToString());
            lb_id.Text = id.ToString();
            if (f_editar.ShowDialog()==DialogResult.OK) 
                guardar_registo(f_editar);
        }
        //Guardar na bd os dados do leitor editado
        private void guardar_registo(f_editar_leitor f)
        {
            c_leitor novo = new c_leitor(bd);
            //Debug.Write(f.tb_nome.Text);
            //return;
            //recolher os dados do form
            novo.nome = f.tb_nome.Text;
            novo.data_nasc = f.dtp_data_nasc.Value;
            novo.email = f.tb_email.Text;
            novo.estado = f.chk_estado.Checked;
            novo.id = int.Parse(lb_id.Text);
            //validar os dados do form
            string erros = novo.ValidarDados();
            if (string.IsNullOrEmpty(erros) == false)
            {
                MessageBox.Show(erros, "Validação dos dados");
                return;
            }

            //inserir na base de dados
            novo.editar();
            //verificar o sucesso da operação
            AtualizarGrid();
        }
        //Pesquisar
        private void btn_pesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
        //Pesquisa um leitor com base no campo escolhido e o texto introduzido
        private void Pesquisar()
        {
            string campo = cmb_pesquisar.Text;
            string texto = tb_pesquisar.Text;
            c_leitor pesquisar= new c_leitor(bd);
            dgv_leitores.DataSource = pesquisar.pesquisar(campo, texto);
        }
        //Faz o refresh da pesquisa quando altera o texto da textbox
        private void tb_pesquisar_TextChanged(object sender, EventArgs e)
        {
            Pesquisar();   
        }
        //Faz o refresh da pesquisa quando altera o campo na combobox
        private void cmb_pesquisar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pesquisar();
        }

        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            printDocument1.DefaultPageSettings.Landscape = true;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Impressora i = new Impressora();
            i.imprimeGrelha(printDocument1, e, dgv_leitores);
        }
    }
}
