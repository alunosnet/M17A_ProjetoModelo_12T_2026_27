using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M17A_ProjetoModelo_12T_2026_27.Livros
{
    internal class c_livro : icrud
    {
        public int id;
        public string isbn;
        public string titulo;
        public string autor;
        public string tipo;
        public DateTime data_entrada;
        public string estado;
        public bool disponivel;
        BaseDados bd;
        public c_livro(BaseDados bd)
        {
            this.bd = bd;
        }

        /// <summary>
        /// Faz a validação dos dados do objeto.
        /// </summary>
        /// <returns>String vazia se os dados são válidos. Erros a mostrar ao utilizador.</returns>
        public string validar()
        {
            string erros = "";
            //ISBN
            if (isbn == "" || isbn.Length!=13)
                erros += "ISBN é obrigatório.";
            if (titulo == "" | titulo.Length<2)
                erros += "O titulo do livro é obrigatório.";
            if (autor == "" || autor.Length < 3)
                erros += "O autor é obrigatório e deve ter pelo menos 3 letras.";
            if (data_entrada.Date > DateTime.Now.Date)
                erros += "A data de entrada não pode ser superior à data atual.";
            //if (estado == "")
            //    estado = "Bom estado";
            return erros;
        }


        public void editar()
        {
            string sql = $@"UPDATE Livros SET ISBN=@ISBN,TITULO=@TITULO,AUTOR=@AUTOR
                            ,DATAENTRADA=@DATAENTRADA,TIPO=@TIPO,
                            DISPONIVEL=@DISPONIVEL,ESTADO=@ESTADO
                            WHERE ID=@ID";

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ISBN",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.isbn         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TITULO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.titulo         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@AUTOR",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.autor         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@DATAENTRADA",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,  //tipo de dados na bd
                    Value = this.data_entrada         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TIPO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.tipo         //valor a inserir
                }
            );
            parametros.Add(
                    new SqlParameter()
                    {
                        ParameterName = "@DISPONIVEL",  //Nome do parâmetro
                        SqlDbType = System.Data.SqlDbType.Bit,  //tipo de dados na bd
                        Value = this.disponivel         //valor a inserir
                    }
                );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ESTADO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = (this.estado == "" ? "Bom Estado" : this.estado)          //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ID",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Int,  //tipo de dados na bd
                    Value = this.id          //valor a inserir
                }
            );
            //executar comando insert
            bd.ExecutarSQL(sql, parametros);
        }


        public void adicionar()
        {

            string sql = $@"INSERT INTO Livros(ISBN,TITULO,AUTOR,DATAENTRADA,TIPO,DISPONIVEL,ESTADO)
                        VALUES (@ISBN,@TITULO,@AUTOR,@DATAENTRADA,@TIPO,@DISPONIVEL,@ESTADO)";

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ISBN",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.isbn         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TITULO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.titulo         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@AUTOR",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.autor         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@DATAENTRADA",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,  //tipo de dados na bd
                    Value = this.data_entrada         //valor a inserir
                }
            );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@TIPO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = this.tipo         //valor a inserir
                }
            );
            parametros.Add(
                    new SqlParameter()
                    {
                        ParameterName = "@DISPONIVEL",  //Nome do parâmetro
                        SqlDbType = System.Data.SqlDbType.Bit,  //tipo de dados na bd
                        Value = this.disponivel         //valor a inserir
                    }
                );
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@ESTADO",  //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,  //tipo de dados na bd
                    Value = (this.estado=="" ? "Bom Estado" : this.estado )          //valor a inserir
                }
);
            //executar comando insert
            bd.ExecutarSQL(sql, parametros);
        }

        public override string ToString()
        {
            return id + $" - {titulo}";
        }

        public void apagar()
        {
            string sql = "DELETE FROM Livros WHERE id=" + id;
            bd.ExecutarSQL(sql);
        }
        public void listar(int id)
        {
            string sql = "SELECT * FROM Livros WHERE id=" + id;
            DataTable dados = bd.consultaSQL(sql);
            this.id = id;
            this.isbn = dados.Rows[0]["isbn"].ToString();
            this.titulo = dados.Rows[0]["titulo"].ToString();
            this.autor = dados.Rows[0]["autor"].ToString();
            this.tipo = dados.Rows[0]["tipo"].ToString();
            this.data_entrada =DateTime.Parse(dados.Rows[0]["dataentrada"].ToString());
            this.estado = dados.Rows[0]["estado"].ToString();
            this.disponivel = bool.Parse(dados.Rows[0]["disponivel"].ToString());

        }
        //Devolve todos os livros
        public DataTable listar()
        {

            DataTable dados = bd.consultaSQL("SELECT * FROM Livros");
            return dados;
        }
        //Devolve os livros que estão disponíveis
        public DataTable listar_disponiveis()
        {

            DataTable dados = bd.consultaSQL("SELECT * FROM Livros WHERE disponivel=1");
            return dados;
        }
        //muda o estado do livro com base no id
        internal void mudarestado(bool novoestado)
        {
            string sql="UPDATE Livros SET disponivel="+(novoestado==true?1:0) + " WHERE id="+this.id;
            bd.ExecutarSQL(sql);
        }
    }
}
