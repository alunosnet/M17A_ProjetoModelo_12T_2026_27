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
            string erros = novo.validar();
            if (erros != "")
            {
                MessageBox.Show(erros, "Erro ao preencher livro");
                return;
            }
            novo.adicionar();
            AtualizaGrid();
            //limpar form
            //guardar capa
            if (pb_capa.Tag.ToString()!="")
            {
                string pasta = Utils.PastaDoPrograma("M17A_12T_TrabalhoModelo") + @"\" + novo.isbn;

            }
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

        private void f_livro_Load(object sender, EventArgs e)
        {

        }
    }
}
