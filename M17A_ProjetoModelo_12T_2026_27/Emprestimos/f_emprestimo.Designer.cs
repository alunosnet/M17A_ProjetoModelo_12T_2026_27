namespace M17A_ProjetoModelo_12T_2026_27.Emprestimos
{
    partial class f_emprestimo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_emprestar = new System.Windows.Forms.Button();
            this.pb_capa = new System.Windows.Forms.PictureBox();
            this.cmb_leitor = new System.Windows.Forms.ComboBox();
            this.cmb_livro = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_devolver = new System.Windows.Forms.Button();
            this.dgv_livros = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_capa)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_livros)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_emprestar);
            this.groupBox1.Controls.Add(this.pb_capa);
            this.groupBox1.Controls.Add(this.cmb_leitor);
            this.groupBox1.Controls.Add(this.cmb_livro);
            this.groupBox1.Location = new System.Drawing.Point(58, 46);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(422, 368);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Empréstimo";
            // 
            // btn_emprestar
            // 
            this.btn_emprestar.Location = new System.Drawing.Point(57, 289);
            this.btn_emprestar.Name = "btn_emprestar";
            this.btn_emprestar.Size = new System.Drawing.Size(284, 28);
            this.btn_emprestar.TabIndex = 3;
            this.btn_emprestar.Text = "Emprestar";
            this.btn_emprestar.UseVisualStyleBackColor = true;
            this.btn_emprestar.Click += new System.EventHandler(this.btn_emprestar_Click);
            // 
            // pb_capa
            // 
            this.pb_capa.Location = new System.Drawing.Point(117, 101);
            this.pb_capa.Name = "pb_capa";
            this.pb_capa.Size = new System.Drawing.Size(146, 103);
            this.pb_capa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_capa.TabIndex = 2;
            this.pb_capa.TabStop = false;
            // 
            // cmb_leitor
            // 
            this.cmb_leitor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_leitor.FormattingEnabled = true;
            this.cmb_leitor.Location = new System.Drawing.Point(42, 217);
            this.cmb_leitor.Name = "cmb_leitor";
            this.cmb_leitor.Size = new System.Drawing.Size(311, 21);
            this.cmb_leitor.TabIndex = 1;
            // 
            // cmb_livro
            // 
            this.cmb_livro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_livro.FormattingEnabled = true;
            this.cmb_livro.Location = new System.Drawing.Point(33, 61);
            this.cmb_livro.Name = "cmb_livro";
            this.cmb_livro.Size = new System.Drawing.Size(321, 21);
            this.cmb_livro.TabIndex = 0;
            this.cmb_livro.SelectedIndexChanged += new System.EventHandler(this.cmb_livro_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_devolver);
            this.groupBox2.Controls.Add(this.dgv_livros);
            this.groupBox2.Location = new System.Drawing.Point(518, 46);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(499, 368);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Devolução";
            // 
            // btn_devolver
            // 
            this.btn_devolver.Location = new System.Drawing.Point(34, 317);
            this.btn_devolver.Name = "btn_devolver";
            this.btn_devolver.Size = new System.Drawing.Size(449, 37);
            this.btn_devolver.TabIndex = 1;
            this.btn_devolver.Text = "Devolver";
            this.btn_devolver.UseVisualStyleBackColor = true;
            // 
            // dgv_livros
            // 
            this.dgv_livros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_livros.Location = new System.Drawing.Point(37, 43);
            this.dgv_livros.Name = "dgv_livros";
            this.dgv_livros.Size = new System.Drawing.Size(447, 252);
            this.dgv_livros.TabIndex = 0;
            // 
            // f_emprestimo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 456);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "f_emprestimo";
            this.Text = "Empréstimos e devoluções";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_capa)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_livros)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgv_livros;
        private System.Windows.Forms.Button btn_emprestar;
        private System.Windows.Forms.PictureBox pb_capa;
        private System.Windows.Forms.ComboBox cmb_leitor;
        private System.Windows.Forms.ComboBox cmb_livro;
        private System.Windows.Forms.Button btn_devolver;
    }
}