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
            //10-12-2026: erro corrigido
            novo.disponivel=ckb_disponivel.Checked;
            string erros = novo.validar();
            if (erros != "")
            {
                MessageBox.Show(erros, "Erro ao preencher livro");
                return;
            }
            novo.adicionar();
            AtualizaGrid();
            //guardar capa
            if (pb_capa.Tag!=null)
            {
                string nome_ficheiro= Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + novo.isbn;
                //verificar se existe um ficheiro para o mesmo isbn
                if (File.Exists(nome_ficheiro))
                {
                    if (MessageBox.Show("Já existe uma capa com esse isbn. Pretende substituir?",
                        "Confirmar",MessageBoxButtons.YesNo)== DialogResult.No)
                    {
                        return;
                    }
                }
                File.Copy(pb_capa.Tag.ToString(), nome_ficheiro, true);
            }
            LimparForm();
        }
        void AtualizaGrid()
        {

            dgv_livros.DataSource = new c_livro(bd).listar();
        }
        //Botão para escolher ficheiro para a capa do livro
        private void btn_procurar_Click(object sender, EventArgs e)
        {
            //Janela para selecionar o ficheiro
            OpenFileDialog ficheiro = new OpenFileDialog();
            ficheiro.Filter = "Imagens |*.jpg;*.jpeg;*.png;*.bmp | Todos os ficheiros |*.*";
            ficheiro.Multiselect = false;
            ficheiro.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if (ficheiro.ShowDialog() == DialogResult.OK)
            {
                //carregar a imagem para picture box
                string temp = ficheiro.FileName;
                if (File.Exists(temp)) {
                    Stream stream = File.Open(temp, FileMode.Open, FileAccess.Read, FileShare.Delete);

                    pb_capa.Image = Image.FromStream(stream);
                    stream.Close();
                    pb_capa.Tag= temp;
                }
            }
        }
        //Limpar os controlos do formulário
        void LimparForm()
        {
            tb_autor.Clear();
            tb_estado.Clear();
            tb_isbn.Clear();
            tb_titulo.Clear();
            cmb_tipo.SelectedIndex = -1;
            pb_capa.Image = null;
            pb_capa.Tag = null;
            dtp_data_entrada.Value = DateTime.Now;
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            //Verificar selecionou livro a editar
            if (dgv_livros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um livro");
                return;
            }
            int id = int.Parse(dgv_livros.SelectedRows[0].Cells[0].Value.ToString());
            c_livro livro = new c_livro(bd);
            livro.listar(id);
            f_editar_livro f = new f_editar_livro();
            f.tb_autor.Text = livro.autor;
            f.tb_estado.Text = livro.estado;
            f.tb_isbn.Text = livro.isbn;
            f.tb_titulo.Text = livro.titulo;
            f.dtp_data_entrada.Value = livro.data_entrada;
            f.ckb_disponivel.Checked = livro.disponivel;
            f.cmb_tipo.Text = livro.tipo;
            string nome_ficheiro = Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + livro.isbn;
            if (File.Exists(nome_ficheiro))
            {
                Stream stream = File.Open(nome_ficheiro, FileMode.Open, FileAccess.Read, FileShare.Delete);

                f.pb_capa.Image = Image.FromStream(stream);
                stream.Close();
                f.pb_capa.Tag = nome_ficheiro;
            }
            if (f.ShowDialog() == DialogResult.OK)  //abre o form em modo modal
                guardar_dados(f,id);
        }
        void guardar_dados(f_editar_livro f,int id)
        {
            c_livro editar = new c_livro(bd);
            editar.id = id;
            editar.autor = f.tb_autor.Text;
            editar.data_entrada = f.dtp_data_entrada.Value;
            editar.disponivel = f.ckb_disponivel.Checked;
            editar.estado = f.tb_estado.Text;
            editar.isbn= f.tb_isbn.Text;
            editar.tipo=f.cmb_tipo.Text;
            editar.titulo=f.tb_titulo.Text;
            string erros = editar.validar();
            if (erros !="")
            {
                MessageBox.Show(erros, "Erros");
                return;
            }
            editar.editar();
            if (f.pb_capa.Tag!=null)
            {
                string temp=f.pb_capa.Tag.ToString();
                string ficheiro = Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + editar.isbn;
                if (File.Exists(temp))
                {
                    //dá erro se a capa existir e não mudar de capa
                    if (temp!=ficheiro)
                        File.Copy(temp, ficheiro, true);  
                }
            }
            AtualizaGrid();
        }

        private void btn_apagar_Click(object sender, EventArgs e)
        {
            //Verificar selecionou livro a editar
            if (dgv_livros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um livro");
                return;
            }
            int id = int.Parse(dgv_livros.SelectedRows[0].Cells[0].Value.ToString());
            //confirmar com messagebox que pretende apagar?
            if (MessageBox.Show("Tem a certeza que predente apagar o livro com id=" + id, "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;
            c_livro livro = new c_livro(bd);
            livro.id = id;
            livro.listar(id);
            livro.apagar();
            //apagar capa
            string capa = Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + livro.isbn;
            if (File.Exists(capa))
                File.Delete(capa);
            AtualizaGrid();
        }
    }
}
