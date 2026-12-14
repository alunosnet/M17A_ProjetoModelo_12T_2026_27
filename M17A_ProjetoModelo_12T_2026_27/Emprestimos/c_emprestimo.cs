using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M17A_ProjetoModelo_12T_2026_27.Emprestimos
{
    public class c_emprestimo : icrud
    {
        BaseDados bd;
        public int id;
        public int id_livro;
        public int id_leitor;
        public DateTime data_dev;
        public DateTime data_emp;
        public string obs;
        public bool estado;
        public c_emprestimo(BaseDados bd)
        {
            this.bd = bd;
        }

        public void adicionar()
        {
            string sql = @"INSERT INTO Emprestimos(id_livro,id_leitor,data_dev) 
                            VALUES (@id_livro,@id_leitor,@data_dev)";
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(new SqlParameter()
            {
                ParameterName="@id_livro",
                SqlDbType=SqlDbType.Int,
                Value=this.id_livro
            });
            parametros.Add(new SqlParameter()
            {
                ParameterName = "@id_leitor",
                SqlDbType = SqlDbType.Int,
                Value = this.id_leitor
            });
            parametros.Add(new SqlParameter()
            {
                ParameterName = "@data_dev",
                SqlDbType = SqlDbType.Date,
                Value = this.data_dev.Date
            });
            bd.ExecutarSQL(sql, parametros);
        }

        public void editar()
        {
            throw new NotImplementedException();
        }

        public void apagar()
        {
            throw new NotImplementedException();
        }

        public DataTable listar()
        {
            throw new NotImplementedException();
        }
    }
}
