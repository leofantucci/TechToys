namespace TechToysApp.Cadastros
{
    partial class CadastroMateriaPrima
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboFornecedor = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPesoCompra = new ReaLTaiizor.Controls.MaterialLabel();
            nudPesoCompra = new NumericUpDown();
            lblPrecoCompra = new ReaLTaiizor.Controls.MaterialLabel();
            nudPrecoCompra = new NumericUpDown();
            lblEstoqueInicial = new ReaLTaiizor.Controls.MaterialLabel();
            nudEstoqueInicial = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPesoCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecoCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(cboFornecedor);
            tabPageCadastro.Controls.Add(lblPesoCompra);
            tabPageCadastro.Controls.Add(nudPesoCompra);
            tabPageCadastro.Controls.Add(lblPrecoCompra);
            tabPageCadastro.Controls.Add(nudPrecoCompra);
            tabPageCadastro.Controls.Add(lblEstoqueInicial);
            tabPageCadastro.Controls.Add(nudEstoqueInicial);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFornecedor, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPesoCompra, 0);
            tabPageCadastro.Controls.SetChildIndex(nudPesoCompra, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPrecoCompra, 0);
            tabPageCadastro.Controls.SetChildIndex(nudPrecoCompra, 0);
            tabPageCadastro.Controls.SetChildIndex(lblEstoqueInicial, 0);
            tabPageCadastro.Controls.SetChildIndex(nudEstoqueInicial, 0);
            // 
            // txtNome
            // 
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome (ex.: PLA Preto)";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(18, 80);
            txtNome.MaxLength = 100;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(640, 48);
            txtNome.TabIndex = 10;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // cboFornecedor
            // 
            cboFornecedor.AutoResize = false;
            cboFornecedor.BackColor = Color.FromArgb(255, 255, 255);
            cboFornecedor.Depth = 0;
            cboFornecedor.DrawMode = DrawMode.OwnerDrawVariable;
            cboFornecedor.DropDownHeight = 174;
            cboFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFornecedor.DropDownWidth = 640;
            cboFornecedor.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFornecedor.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFornecedor.FormattingEnabled = true;
            cboFornecedor.Hint = "Fornecedor";
            cboFornecedor.IntegralHeight = false;
            cboFornecedor.ItemHeight = 43;
            cboFornecedor.Location = new Point(18, 144);
            cboFornecedor.MaxDropDownItems = 4;
            cboFornecedor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFornecedor.Name = "cboFornecedor";
            cboFornecedor.Size = new Size(640, 49);
            cboFornecedor.StartIndex = 0;
            cboFornecedor.TabIndex = 11;
            // 
            // lblPesoCompra
            // 
            lblPesoCompra.AutoSize = true;
            lblPesoCompra.Depth = 0;
            lblPesoCompra.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPesoCompra.Location = new Point(18, 208);
            lblPesoCompra.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPesoCompra.Name = "lblPesoCompra";
            lblPesoCompra.Size = new Size(150, 19);
            lblPesoCompra.TabIndex = 12;
            lblPesoCompra.Text = "Peso de compra (g)";
            // 
            // nudPesoCompra
            // 
            nudPesoCompra.DecimalPlaces = 0;
            nudPesoCompra.Font = new Font("Segoe UI", 12F);
            nudPesoCompra.Location = new Point(18, 232);
            nudPesoCompra.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPesoCompra.Name = "nudPesoCompra";
            nudPesoCompra.Size = new Size(180, 29);
            nudPesoCompra.TabIndex = 13;
            nudPesoCompra.TextAlign = HorizontalAlignment.Right;
            nudPesoCompra.ThousandsSeparator = true;
            // 
            // lblPrecoCompra
            // 
            lblPrecoCompra.AutoSize = true;
            lblPrecoCompra.Depth = 0;
            lblPrecoCompra.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPrecoCompra.Location = new Point(230, 208);
            lblPrecoCompra.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPrecoCompra.Name = "lblPrecoCompra";
            lblPrecoCompra.Size = new Size(160, 19);
            lblPrecoCompra.TabIndex = 14;
            lblPrecoCompra.Text = "Preço de compra (R$)";
            // 
            // nudPrecoCompra
            // 
            nudPrecoCompra.DecimalPlaces = 2;
            nudPrecoCompra.Font = new Font("Segoe UI", 12F);
            nudPrecoCompra.Location = new Point(230, 232);
            nudPrecoCompra.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrecoCompra.Name = "nudPrecoCompra";
            nudPrecoCompra.Size = new Size(180, 29);
            nudPrecoCompra.TabIndex = 15;
            nudPrecoCompra.TextAlign = HorizontalAlignment.Right;
            nudPrecoCompra.ThousandsSeparator = true;
            // 
            // lblEstoqueInicial
            // 
            lblEstoqueInicial.AutoSize = true;
            lblEstoqueInicial.Depth = 0;
            lblEstoqueInicial.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEstoqueInicial.Location = new Point(442, 208);
            lblEstoqueInicial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblEstoqueInicial.Name = "lblEstoqueInicial";
            lblEstoqueInicial.Size = new Size(150, 19);
            lblEstoqueInicial.TabIndex = 16;
            lblEstoqueInicial.Text = "Estoque inicial (g)";
            // 
            // nudEstoqueInicial
            // 
            nudEstoqueInicial.DecimalPlaces = 0;
            nudEstoqueInicial.Font = new Font("Segoe UI", 12F);
            nudEstoqueInicial.Location = new Point(442, 232);
            nudEstoqueInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudEstoqueInicial.Name = "nudEstoqueInicial";
            nudEstoqueInicial.Size = new Size(180, 29);
            nudEstoqueInicial.TabIndex = 17;
            nudEstoqueInicial.TextAlign = HorizontalAlignment.Right;
            nudEstoqueInicial.ThousandsSeparator = true;
            // 
            // CadastroMateriaPrima
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 500);
            Location = new Point(0, 0);
            MinimumSize = new Size(700, 500);
            Name = "CadastroMateriaPrima";
            Text = "Matérias-primas";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudPesoCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecoCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialComboBox cboFornecedor;
        private ReaLTaiizor.Controls.MaterialLabel lblPesoCompra;
        private NumericUpDown nudPesoCompra;
        private ReaLTaiizor.Controls.MaterialLabel lblPrecoCompra;
        private NumericUpDown nudPrecoCompra;
        private ReaLTaiizor.Controls.MaterialLabel lblEstoqueInicial;
        private NumericUpDown nudEstoqueInicial;
    }
}
