namespace Update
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
            txtProduto = new TextBox();
            txtPreco = new TextBox();
            btsSalvar = new Button();
            btnDelete = new Button();
            btnAtualizar = new Button();
            dgvProduto = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProduto).BeginInit();
            SuspendLayout();
            // 
            // txtProduto
            // 
            txtProduto.Location = new Point(93, 74);
            txtProduto.Name = "txtProduto";
            txtProduto.Size = new Size(128, 23);
            txtProduto.TabIndex = 0;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(264, 74);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(126, 23);
            txtPreco.TabIndex = 1;
            // 
            // btsSalvar
            // 
            btsSalvar.Location = new Point(315, 113);
            btsSalvar.Name = "btsSalvar";
            btsSalvar.Size = new Size(75, 23);
            btsSalvar.TabIndex = 2;
            btsSalvar.Text = "Salvar";
            btsSalvar.UseVisualStyleBackColor = true;
            btsSalvar.Click += btsSalvar_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(93, 371);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Deletar";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(315, 371);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 4;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // dgvProduto
            // 
            dgvProduto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduto.Location = new Point(93, 159);
            dgvProduto.Name = "dgvProduto";
            dgvProduto.Size = new Size(297, 185);
            dgvProduto.TabIndex = 5;
            dgvProduto.CellClick += dgvProduto_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(93, 44);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 6;
            label1.Text = "Produto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(264, 44);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 7;
            label2.Text = "Preço";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvProduto);
            Controls.Add(btnAtualizar);
            Controls.Add(btnDelete);
            Controls.Add(btsSalvar);
            Controls.Add(txtPreco);
            Controls.Add(txtProduto);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProduto;
        private TextBox txtPreco;
        private Button btsSalvar;
        private Button btnDelete;
        private Button btnAtualizar;
        private DataGridView dgvProduto;
        private Label label1;
        private Label label2;
    }
}
