namespace TechToysApp.Cadastros
{
    partial class CadastroEmbalagem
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
            txtTipo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboFornecedor = new ReaLTaiizor.Controls.MaterialComboBox();
            lblLargura = new ReaLTaiizor.Controls.MaterialLabel();
            nudLargura = new NumericUpDown();
            lblComprimento = new ReaLTaiizor.Controls.MaterialLabel();
            nudComprimento = new NumericUpDown();
            lblAltura = new ReaLTaiizor.Controls.MaterialLabel();
            nudAltura = new NumericUpDown();
            lblPreco = new ReaLTaiizor.Controls.MaterialLabel();
            nudPreco = new NumericUpDown();
            lblEstoqueInicial = new ReaLTaiizor.Controls.MaterialLabel();
            nudEstoqueInicial = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLargura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudComprimento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAltura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPreco).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtTipo);
            tabPageCadastro.Controls.Add(cboFornecedor);
            tabPageCadastro.Controls.Add(lblLargura);
            tabPageCadastro.Controls.Add(nudLargura);
            tabPageCadastro.Controls.Add(lblComprimento);
            tabPageCadastro.Controls.Add(nudComprimento);
            tabPageCadastro.Controls.Add(lblAltura);
            tabPageCadastro.Controls.Add(nudAltura);
            tabPageCadastro.Controls.Add(lblPreco);
            tabPageCadastro.Controls.Add(nudPreco);
            tabPageCadastro.Controls.Add(lblEstoqueInicial);
            tabPageCadastro.Controls.Add(nudEstoqueInicial);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTipo, 0);
            tabPageCadastro.Controls.SetChildIndex(cboFornecedor, 0);
            tabPageCadastro.Controls.SetChildIndex(lblLargura, 0);
            tabPageCadastro.Controls.SetChildIndex(nudLargura, 0);
            tabPageCadastro.Controls.SetChildIndex(lblComprimento, 0);
            tabPageCadastro.Controls.SetChildIndex(nudComprimento, 0);
            tabPageCadastro.Controls.SetChildIndex(lblAltura, 0);
            tabPageCadastro.Controls.SetChildIndex(nudAltura, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPreco, 0);
            tabPageCadastro.Controls.SetChildIndex(nudPreco, 0);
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
            txtNome.Hint = "Nome";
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
            txtNome.Size = new Size(420, 48);
            txtNome.TabIndex = 10;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtTipo
            // 
            txtTipo.AnimateReadOnly = false;
            txtTipo.AutoCompleteMode = AutoCompleteMode.None;
            txtTipo.AutoCompleteSource = AutoCompleteSource.None;
            txtTipo.BackgroundImageLayout = ImageLayout.None;
            txtTipo.CharacterCasing = CharacterCasing.Normal;
            txtTipo.Depth = 0;
            txtTipo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTipo.HideSelection = true;
            txtTipo.Hint = "Tipo (ex.: Caixa)";
            txtTipo.LeadingIcon = null;
            txtTipo.Location = new Point(458, 80);
            txtTipo.MaxLength = 100;
            txtTipo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTipo.Name = "txtTipo";
            txtTipo.PasswordChar = '\0';
            txtTipo.PrefixSuffixText = null;
            txtTipo.ReadOnly = false;
            txtTipo.RightToLeft = RightToLeft.No;
            txtTipo.SelectedText = "";
            txtTipo.SelectionLength = 0;
            txtTipo.SelectionStart = 0;
            txtTipo.ShortcutsEnabled = true;
            txtTipo.Size = new Size(200, 48);
            txtTipo.TabIndex = 11;
            txtTipo.TabStop = true;
            txtTipo.TextAlign = HorizontalAlignment.Left;
            txtTipo.TrailingIcon = null;
            txtTipo.UseSystemPasswordChar = false;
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
            cboFornecedor.Hint = "Fornecedor (opcional)";
            cboFornecedor.IntegralHeight = false;
            cboFornecedor.ItemHeight = 43;
            cboFornecedor.Location = new Point(18, 144);
            cboFornecedor.MaxDropDownItems = 4;
            cboFornecedor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFornecedor.Name = "cboFornecedor";
            cboFornecedor.Size = new Size(640, 49);
            cboFornecedor.StartIndex = 0;
            cboFornecedor.TabIndex = 12;
            // 
            // lblLargura
            // 
            lblLargura.AutoSize = true;
            lblLargura.Depth = 0;
            lblLargura.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLargura.Location = new Point(18, 208);
            lblLargura.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblLargura.Name = "lblLargura";
            lblLargura.Size = new Size(120, 19);
            lblLargura.TabIndex = 13;
            lblLargura.Text = "Largura (mm)";
            // 
            // nudLargura
            // 
            nudLargura.DecimalPlaces = 2;
            nudLargura.Font = new Font("Segoe UI", 12F);
            nudLargura.Location = new Point(18, 232);
            nudLargura.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudLargura.Name = "nudLargura";
            nudLargura.Size = new Size(140, 29);
            nudLargura.TabIndex = 14;
            nudLargura.TextAlign = HorizontalAlignment.Right;
            nudLargura.ThousandsSeparator = true;
            // 
            // lblComprimento
            // 
            lblComprimento.AutoSize = true;
            lblComprimento.Depth = 0;
            lblComprimento.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblComprimento.Location = new Point(178, 208);
            lblComprimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblComprimento.Name = "lblComprimento";
            lblComprimento.Size = new Size(140, 19);
            lblComprimento.TabIndex = 15;
            lblComprimento.Text = "Comprimento (mm)";
            // 
            // nudComprimento
            // 
            nudComprimento.DecimalPlaces = 2;
            nudComprimento.Font = new Font("Segoe UI", 12F);
            nudComprimento.Location = new Point(178, 232);
            nudComprimento.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudComprimento.Name = "nudComprimento";
            nudComprimento.Size = new Size(140, 29);
            nudComprimento.TabIndex = 16;
            nudComprimento.TextAlign = HorizontalAlignment.Right;
            nudComprimento.ThousandsSeparator = true;
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Depth = 0;
            lblAltura.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAltura.Location = new Point(338, 208);
            lblAltura.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(120, 19);
            lblAltura.TabIndex = 17;
            lblAltura.Text = "Altura (mm)";
            // 
            // nudAltura
            // 
            nudAltura.DecimalPlaces = 2;
            nudAltura.Font = new Font("Segoe UI", 12F);
            nudAltura.Location = new Point(338, 232);
            nudAltura.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAltura.Name = "nudAltura";
            nudAltura.Size = new Size(140, 29);
            nudAltura.TabIndex = 18;
            nudAltura.TextAlign = HorizontalAlignment.Right;
            nudAltura.ThousandsSeparator = true;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Depth = 0;
            lblPreco.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPreco.Location = new Point(18, 276);
            lblPreco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(120, 19);
            lblPreco.TabIndex = 19;
            lblPreco.Text = "Preço (R$)";
            // 
            // nudPreco
            // 
            nudPreco.DecimalPlaces = 2;
            nudPreco.Font = new Font("Segoe UI", 12F);
            nudPreco.Location = new Point(18, 300);
            nudPreco.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPreco.Name = "nudPreco";
            nudPreco.Size = new Size(140, 29);
            nudPreco.TabIndex = 20;
            nudPreco.TextAlign = HorizontalAlignment.Right;
            nudPreco.ThousandsSeparator = true;
            // 
            // lblEstoqueInicial
            // 
            lblEstoqueInicial.AutoSize = true;
            lblEstoqueInicial.Depth = 0;
            lblEstoqueInicial.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEstoqueInicial.Location = new Point(178, 276);
            lblEstoqueInicial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblEstoqueInicial.Name = "lblEstoqueInicial";
            lblEstoqueInicial.Size = new Size(150, 19);
            lblEstoqueInicial.TabIndex = 21;
            lblEstoqueInicial.Text = "Estoque inicial (UN)";
            // 
            // nudEstoqueInicial
            // 
            nudEstoqueInicial.DecimalPlaces = 0;
            nudEstoqueInicial.Font = new Font("Segoe UI", 12F);
            nudEstoqueInicial.Location = new Point(178, 300);
            nudEstoqueInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudEstoqueInicial.Name = "nudEstoqueInicial";
            nudEstoqueInicial.Size = new Size(140, 29);
            nudEstoqueInicial.TabIndex = 22;
            nudEstoqueInicial.TextAlign = HorizontalAlignment.Right;
            nudEstoqueInicial.ThousandsSeparator = true;
            // 
            // CadastroEmbalagem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 540);
            Location = new Point(0, 0);
            MinimumSize = new Size(700, 540);
            Name = "CadastroEmbalagem";
            Text = "Embalagens";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudLargura).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudComprimento).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAltura).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPreco).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTipo;
        private ReaLTaiizor.Controls.MaterialComboBox cboFornecedor;
        private ReaLTaiizor.Controls.MaterialLabel lblLargura;
        private NumericUpDown nudLargura;
        private ReaLTaiizor.Controls.MaterialLabel lblComprimento;
        private NumericUpDown nudComprimento;
        private ReaLTaiizor.Controls.MaterialLabel lblAltura;
        private NumericUpDown nudAltura;
        private ReaLTaiizor.Controls.MaterialLabel lblPreco;
        private NumericUpDown nudPreco;
        private ReaLTaiizor.Controls.MaterialLabel lblEstoqueInicial;
        private NumericUpDown nudEstoqueInicial;
    }
}
