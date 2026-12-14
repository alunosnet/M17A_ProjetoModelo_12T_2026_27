namespace M17A_ProjetoModelo_12T_2026_27.Livros
{
    partial class f_livro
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
            this.btn_editar = new System.Windows.Forms.Button();
            this.btn_apagar = new System.Windows.Forms.Button();
            this.dgv_livros = new System.Windows.Forms.DataGridView();
            this.btn_adicionar = new System.Windows.Forms.Button();
            this.ckb_disponivel = new System.Windows.Forms.CheckBox();
            this.dtp_data_entrada = new System.Windows.Forms.DateTimePicker();
            this.cmb_tipo = new System.Windows.Forms.ComboBox();
            this.tb_estado = new System.Windows.Forms.TextBox();
            this.tb_autor = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_titulo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_isbn = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pb_capa = new System.Windows.Forms.PictureBox();
            this.btn_procurar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_livros)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_capa)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_editar
            // 
            this.btn_editar.Location = new System.Drawing.Point(812, 354);
            this.btn_editar.Name = "btn_editar";
            this.btn_editar.Size = new System.Drawing.Size(154, 35);
            this.btn_editar.TabIndex = 26;
            this.btn_editar.Text = "Editar";
            this.btn_editar.UseVisualStyleBackColor = true;
            this.btn_editar.Click += new System.EventHandler(this.btn_editar_Click);
            // 
            // btn_apagar
            // 
            this.btn_apagar.Location = new System.Drawing.Point(609, 354);
            this.btn_apagar.Name = "btn_apagar";
            this.btn_apagar.Size = new System.Drawing.Size(188, 35);
            this.btn_apagar.TabIndex = 25;
            this.btn_apagar.Text = "Apagar";
            this.btn_apagar.UseVisualStyleBackColor = true;
            this.btn_apagar.Click += new System.EventHandler(this.btn_apagar_Click);
            // 
            // dgv_livros
            // 
            this.dgv_livros.AllowUserToAddRows = false;
            this.dgv_livros.AllowUserToDeleteRows = false;
            this.dgv_livros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_livros.Location = new System.Drawing.Point(379, 56);
            this.dgv_livros.Name = "dgv_livros";
            this.dgv_livros.ReadOnly = true;
            this.dgv_livros.RowHeadersVisible = false;
            this.dgv_livros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_livros.Size = new System.Drawing.Size(587, 246);
            this.dgv_livros.TabIndex = 24;
            // 
            // btn_adicionar
            // 
            this.btn_adicionar.Location = new System.Drawing.Point(379, 354);
            this.btn_adicionar.Name = "btn_adicionar";
            this.btn_adicionar.Size = new System.Drawing.Size(203, 34);
            this.btn_adicionar.TabIndex = 23;
            this.btn_adicionar.Text = "Adicionar";
            this.btn_adicionar.UseVisualStyleBackColor = true;
            this.btn_adicionar.Click += new System.EventHandler(this.btn_adicionar_Click);
            // 
            // ckb_disponivel
            // 
            this.ckb_disponivel.AutoSize = true;
            this.ckb_disponivel.Checked = true;
            this.ckb_disponivel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_disponivel.Location = new System.Drawing.Point(121, 290);
            this.ckb_disponivel.Name = "ckb_disponivel";
            this.ckb_disponivel.Size = new System.Drawing.Size(77, 17);
            this.ckb_disponivel.TabIndex = 22;
            this.ckb_disponivel.Text = "Disponível";
            this.ckb_disponivel.UseVisualStyleBackColor = true;
            // 
            // dtp_data_entrada
            // 
            this.dtp_data_entrada.Location = new System.Drawing.Point(121, 207);
            this.dtp_data_entrada.Name = "dtp_data_entrada";
            this.dtp_data_entrada.Size = new System.Drawing.Size(199, 20);
            this.dtp_data_entrada.TabIndex = 21;
            // 
            // cmb_tipo
            // 
            this.cmb_tipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_tipo.FormattingEnabled = true;
            this.cmb_tipo.Items.AddRange(new object[] {
            "Manual Escolar",
            "Romance",
            "BD",
            "Ação",
            "Outros"});
            this.cmb_tipo.Location = new System.Drawing.Point(121, 166);
            this.cmb_tipo.Name = "cmb_tipo";
            this.cmb_tipo.Size = new System.Drawing.Size(192, 21);
            this.cmb_tipo.TabIndex = 20;
            // 
            // tb_estado
            // 
            this.tb_estado.Location = new System.Drawing.Point(121, 251);
            this.tb_estado.MaxLength = 50;
            this.tb_estado.Multiline = true;
            this.tb_estado.Name = "tb_estado";
            this.tb_estado.Size = new System.Drawing.Size(210, 33);
            this.tb_estado.TabIndex = 19;
            // 
            // tb_autor
            // 
            this.tb_autor.Location = new System.Drawing.Point(121, 126);
            this.tb_autor.MaxLength = 40;
            this.tb_autor.Name = "tb_autor";
            this.tb_autor.Size = new System.Drawing.Size(176, 20);
            this.tb_autor.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(27, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Estado";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Data Entrada";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Tipo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Autor";
            // 
            // tb_titulo
            // 
            this.tb_titulo.Location = new System.Drawing.Point(121, 86);
            this.tb_titulo.MaxLength = 30;
            this.tb_titulo.Name = "tb_titulo";
            this.tb_titulo.Size = new System.Drawing.Size(176, 20);
            this.tb_titulo.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Título";
            // 
            // tb_isbn
            // 
            this.tb_isbn.Location = new System.Drawing.Point(121, 46);
            this.tb_isbn.MaxLength = 13;
            this.tb_isbn.Name = "tb_isbn";
            this.tb_isbn.Size = new System.Drawing.Size(176, 20);
            this.tb_isbn.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "ISBN";
            // 
            // pb_capa
            // 
            this.pb_capa.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pb_capa.Location = new System.Drawing.Point(30, 319);
            this.pb_capa.Name = "pb_capa";
            this.pb_capa.Size = new System.Drawing.Size(127, 85);
            this.pb_capa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_capa.TabIndex = 27;
            this.pb_capa.TabStop = false;
            // 
            // btn_procurar
            // 
            this.btn_procurar.Location = new System.Drawing.Point(202, 385);
            this.btn_procurar.Name = "btn_procurar";
            this.btn_procurar.Size = new System.Drawing.Size(118, 20);
            this.btn_procurar.TabIndex = 28;
            this.btn_procurar.Text = "...";
            this.btn_procurar.UseVisualStyleBackColor = true;
            this.btn_procurar.Click += new System.EventHandler(this.btn_procurar_Click);
            // 
            // f_livro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(997, 417);
            this.Controls.Add(this.btn_procurar);
            this.Controls.Add(this.pb_capa);
            this.Controls.Add(this.btn_editar);
            this.Controls.Add(this.btn_apagar);
            this.Controls.Add(this.dgv_livros);
            this.Controls.Add(this.btn_adicionar);
            this.Controls.Add(this.ckb_disponivel);
            this.Controls.Add(this.dtp_data_entrada);
            this.Controls.Add(this.cmb_tipo);
            this.Controls.Add(this.tb_estado);
            this.Controls.Add(this.tb_autor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_titulo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_isbn);
            this.Controls.Add(this.label1);
            this.Name = "f_livro";
            this.Text = "f_livro";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_livros)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_capa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_editar;
        private System.Windows.Forms.Button btn_apagar;
        private System.Windows.Forms.DataGridView dgv_livros;
        private System.Windows.Forms.Button btn_adicionar;
        private System.Windows.Forms.CheckBox ckb_disponivel;
        private System.Windows.Forms.DateTimePicker dtp_data_entrada;
        private System.Windows.Forms.ComboBox cmb_tipo;
        private System.Windows.Forms.TextBox tb_estado;
        private System.Windows.Forms.TextBox tb_autor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_titulo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_isbn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pb_capa;
        private System.Windows.Forms.Button btn_procurar;
    }
}