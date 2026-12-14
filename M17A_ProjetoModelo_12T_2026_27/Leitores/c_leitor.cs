using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M17A_ProjetoModelo_12T_2026_27.Leitores
{
    /// <summary>
    /// Responsável pelo CRUD na tabela leitores
    /// Implementa pesquisa do leitor por nome e email
    /// </summary>
    public class c_leitor : icrud
    {
        public int id;
        public string nome;
        public string email;
        public DateTime data_nasc;
        public bool estado;        //0-bloqueado 1-ativo
        BaseDados bd;
        public c_leitor(BaseDados bd)
        {
            this.bd = bd;
        }
        /// <summary>
        /// Função para validar os dados antes de inserir na bd
        /// </summary>
        /// <returns>String vazia se não tiver erros ou mensagem com erros</returns>
        public string ValidarDados()
        {
            string erros = "";
            //nome deve ter pelo menos 3 letras
            if (string.IsNullOrEmpty(nome) || nome.Length < 3)
                erros += "O nome é obrigatório e deve ter pelo menos 3 letras. ";
            //o email deve ser no formato blabla@bla.bla
            if (string.IsNullOrEmpty(email) || email.Contains("@") == false || email.Contains(".") == false)
                erros += "O email é de preenchimento obrigatório e deve ter um formato email@dominio.pais";
            //data de nascimento deve ser inferior à data atual
            if (data_nasc.Date >= DateTime.Now.Date)
                erros += "A data de nascimento deve ser anterior à data de hoje.";
            return erros;
        }
        //CRUD
        public void adicionar()
        {
            string sql = $@"INSERT INTO Leitores(nome,email,datanascimento) 
                        VALUES (@nome,@email,@datanascimento)";
            //definir os valores dos parâmetros
            List<SqlParameter> parametros = new List<SqlParameter>();
            //nome
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@nome",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,    //Tipo de dados na bd
                    Value = this.nome                             //Valor do parâmetro
                }
             );
            //email
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@email",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,    //Tipo de dados na bd
                    Value = this.email                             //Valor do parâmetro
                }
             );
            //datanascimento
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@datanascimento",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,    //Tipo de dados na bd
                    Value = this.data_nasc                             //Valor do parâmetro
                }
             );
            //executar comando sql na base de dados
            bd.ExecutarSQL(sql, parametros);
        }

        public void apagar()
        {
            string sql = "DELETE FROM Leitores WHERE id=" + id;
            bd.ExecutarSQL(sql);
        }

        public void editar()
        {
            string sql = $@"UPDATE Leitores SET nome=@nome,email=@email,datanascimento=@datanascimento, 
                        estado=@estado 
                        WHERE id=@id";
            //definir os valores dos parâmetros
            List<SqlParameter> parametros = new List<SqlParameter>();
            //nome
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@nome",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,    //Tipo de dados na bd
                    Value = this.nome                             //Valor do parâmetro
                }
             );
            //email
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@email",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.VarChar,    //Tipo de dados na bd
                    Value = this.email                             //Valor do parâmetro
                }
             );
            //datanascimento
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@datanascimento",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Date,    //Tipo de dados na bd
                    Value = this.data_nasc                             //Valor do parâmetro
                }
             );
            //estado
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@estado",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Bit,    //Tipo de dados na bd
                    Value = this.estado                             //Valor do parâmetro
                }
             );
            //id
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName = "@id",                    //Nome do parâmetro
                    SqlDbType = System.Data.SqlDbType.Int,    //Tipo de dados na bd
                    Value = this.id                             //Valor do parâmetro
                }
             );
            //executar comando sql na base de dados
            bd.ExecutarSQL(sql, parametros);

        }

        public DataTable listar()
        {
            string sql = "SELECT * FROM Leitores";
            DataTable dados=bd.consultaSQL(sql);
            return dados;
        }
        /// <summary>
        /// Devolve um datatable com os dados do leitor com o id recebido pela função
        /// </summary>
        /// <param name="id">id do leitor</param>
        /// <returns>Datatable com os dados do leitor</returns>
        public DataTable listar(int id)
        {
            string sql = "SELECT * FROM Leitores WHERE id="+id;
            DataTable dados = bd.consultaSQL(sql);
            return dados;
        }

        public DataTable pesquisar(string campo,string texto)
        {
            string sql = $"SELECT * FROM Leitores WHERE {campo} LIKE @pesquisa";
            List<SqlParameter> parametros = new List<SqlParameter>();
            //parâmetro pesquisa
            parametros.Add(
                new SqlParameter()
                {
                    ParameterName="@pesquisa",
                    SqlDbType = SqlDbType.VarChar,
                    Value = $"%{texto}%"
                }
                );
            return bd.consultaSQL(sql, parametros);
        }

        /// <summary>
        /// Para mostrar o nome e o id do leitor na combo box
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return nome + $" - {id}";
        }

        internal DataTable listar_disponiveis()
        {
            string sql = "SELECT * FROM Leitores WHERE Estado=1";
            DataTable dados = bd.consultaSQL(sql);
            return dados;
        }
    }
}
