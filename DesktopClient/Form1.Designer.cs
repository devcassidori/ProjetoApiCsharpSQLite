namespace DesktopClient


{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            dgvProdutos = new Button();
            cbCategorias = new ComboBox();
            txtNome = new TextBox();
            txtPreco = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnExcluir = new Button();
            btnAtualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(25, 47);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(789, 409);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // dgvProdutos
            // 
            dgvProdutos.Location = new Point(634, 401);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(148, 23);
            dgvProdutos.TabIndex = 1;
            dgvProdutos.Text = "Adicionar Produto";
            dgvProdutos.UseVisualStyleBackColor = true;
            dgvProdutos.Click += button1_Click;
            // 
            // cbCategorias
            // 
            cbCategorias.FormattingEnabled = true;
            cbCategorias.Location = new Point(60, 402);
            cbCategorias.Name = "cbCategorias";
            cbCategorias.Size = new Size(130, 23);
            cbCategorias.TabIndex = 2;
            cbCategorias.Text = "Categoria";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(60, 290);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(136, 23);
            txtNome.TabIndex = 3;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(60, 352);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(100, 23);
            txtPreco.TabIndex = 4;
            txtPreco.TextChanged += txtPreco_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 272);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 5;
            label1.Text = "Nome do Produto:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 334);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 6;
            label2.Text = "Preço:";
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(275, 402);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(148, 23);
            btnExcluir.TabIndex = 7;
            btnExcluir.Text = "Excluir Produto";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(452, 401);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(148, 23);
            btnAtualizar.TabIndex = 8;
            btnAtualizar.Text = "Atualizar Produto";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 502);
            Controls.Add(btnAtualizar);
            Controls.Add(btnExcluir);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPreco);
            Controls.Add(txtNome);
            Controls.Add(cbCategorias);
            Controls.Add(dgvProdutos);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button dgvProdutos;
        private ComboBox cbCategorias;
        private TextBox txtNome;
        private TextBox txtPreco;
        private Label label1;
        private Label label2;
        private Button btnExcluir;
        private Button btnAtualizar;
    }
}
