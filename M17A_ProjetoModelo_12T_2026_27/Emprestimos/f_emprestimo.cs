using M17A_ProjetoModelo_12T_2026_27.Leitores;
using M17A_ProjetoModelo_12T_2026_27.Livros;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M17A_ProjetoModelo_12T_2026_27.Emprestimos
{
    public partial class f_emprestimo : Form
    {
        BaseDados bd;
        public f_emprestimo(BaseDados bd)
        {
            InitializeComponent();
            this.bd = bd;
            atualiza_cmb_livros();
            atualiza_cmb_leitores();
            //TODO: atualizar a datagridview dos livros (só devem aparecer livros emprestados)
            //TODO: mostrar a capa do livro quando é selecionado na combo
        }
        //Adicionar à combo os livros disponíveis a partir da bd
        void atualiza_cmb_livros()
        {
            c_livro t = new c_livro(bd);
            DataTable dados = t.listar_disponiveis();
            cmb_livro.Items.Clear();
            foreach (DataRow linha in dados.Rows)
            {
                c_livro l = new c_livro(bd);
                l.id = int.Parse(linha[0].ToString());
                l.titulo = linha[2].ToString();
                l.isbn = linha[1].ToString();
                cmb_livro.Items.Add(l);
            }
        }
        void atualiza_cmb_leitores()
        {
            c_leitor t = new c_leitor(bd);
            DataTable dados = t.listar_disponiveis();
            cmb_leitor.Items.Clear();
            foreach(DataRow linha in dados.Rows)
            {
                c_leitor c = new c_leitor(bd);
                c.id = int.Parse(linha[0].ToString());
                c.nome= linha[1].ToString();
                cmb_leitor.Items.Add(c);
            }
        }
        //Botão emprestar
        private void btn_emprestar_Click(object sender, EventArgs e)
        {
            if (cmb_leitor.SelectedItem == null)
            {
                MessageBox.Show("Tem de escolher o leitor");
                return;
            }
            if (cmb_livro.SelectedItem == null) 
            {
                MessageBox.Show("Tem de escolher o livro");
                return;
            }
            c_emprestimo emprestimo = new c_emprestimo(bd);
            c_leitor leitor =(c_leitor) cmb_leitor.SelectedItem;
            c_livro livro =(c_livro) cmb_livro.SelectedItem;
            emprestimo.id_livro = livro.id;
            emprestimo.id_leitor = leitor.id;
            emprestimo.data_dev = DateTime.Now.AddDays(5);
            emprestimo.adicionar();
            //mudar o estado do livro para não disponível
            livro.mudarestado(false);
            atualiza_cmb_livros();
            cmb_leitor.SelectedIndex = -1;
        }
        //Mostrar a imagem que corresponde ao livro selecionado
        private void cmb_livro_SelectedIndexChanged(object sender, EventArgs e)
        {
            pb_capa.Image = null;
            if (cmb_livro.SelectedItem == null) return;
            c_livro escolhido = (c_livro) cmb_livro.SelectedItem;

            string temp = Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + escolhido.isbn;
            if (File.Exists(temp) == false) return;
            Stream stream = File.Open(temp, FileMode.Open, FileAccess.Read, FileShare.Delete);

            pb_capa.Image = Image.FromStream(stream);
            stream.Close();
        }
    }
}
