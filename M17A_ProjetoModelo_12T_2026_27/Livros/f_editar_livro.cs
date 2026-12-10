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
    public partial class f_editar_livro : Form
    {
        public f_editar_livro()
        {
            InitializeComponent();
        }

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
                if (File.Exists(temp))
                {
                    Stream stream = File.Open(temp, FileMode.Open, FileAccess.Read, FileShare.Delete);

                    pb_capa.Image = Image.FromStream(stream);
                    stream.Close();
                    pb_capa.Tag = temp;
                }
            }

        }
    }
}
