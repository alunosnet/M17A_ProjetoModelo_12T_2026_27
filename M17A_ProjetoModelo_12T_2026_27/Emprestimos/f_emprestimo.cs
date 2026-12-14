using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace M17A_ProjetoModelo_12T_2026_27.Emprestimos
{
    public partial class f_emprestimo : Form
    {
        public f_emprestimo()
        {
            InitializeComponent();
            //TODO: atualizar a combo dos livros (só deve aparecer livros disponíveis)
            //TODO: atualizar a combo dos leitores (só devem aparecer leitores estado=1)
            //TODO: atualizar a datagridview dos livros (só devem aparecer livros emprestados)
            //TODO: mostrar a capa do livro quando é selecionado na combo
        }
        //Adicionar à combo os livros disponíveis a partir da bd
        void atualiza_cb_livros()
        {

        }
    }
}
