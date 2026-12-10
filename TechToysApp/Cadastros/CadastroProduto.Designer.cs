namespace TechToysApp.Cadastros
{
    partial class CadastroProduto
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
            chkAtivo = new ReaLTaiizor.Controls.MaterialCheckBox();
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblValorVenda = new ReaLTaiizor.Controls.MaterialLabel();
            nudValorVenda = new NumericUpDown();
            lblEstoqueInicial = new ReaLTaiizor.Controls.MaterialLabel();
            nudEstoqueInicial = new NumericUpDown();
            groupBoxComposicao = new GroupBox();
            cboPeca = new ReaLTaiizor.Controls.MaterialComboBox();
            lblQuantidadePeca = new ReaLTaiizor.Controls.MaterialLabel();
            nudQuantidadePeca = new NumericUpDown();
            btnAdicionarPeca = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverPeca = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewComposicao = new DataGridView();
            lblResumo = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            groupBoxComposicao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorVenda).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidadePeca).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComposicao).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(chkAtivo);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(lblValorVenda);
            tabPageCadastro.Controls.Add(nudValorVenda);
            tabPageCadastro.Controls.Add(lblEstoqueInicial);
            tabPageCadastro.Controls.Add(nudEstoqueInicial);
            tabPageCadastro.Controls.Add(groupBoxComposicao);
            tabPageCadastro.Controls.Add(lblResumo);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(chkAtivo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(lblValorVenda, 0);
            tabPageCadastro.Controls.SetChildIndex(nudValorVenda, 0);
            tabPageCadastro.Controls.SetChildIndex(lblEstoqueInicial, 0);
            tabPageCadastro.Controls.SetChildIndex(nudEstoqueInicial, 0);
            tabPageCadastro.Controls.SetChildIndex(groupBoxComposicao, 0);
            tabPageCadastro.Controls.SetChildIndex(lblResumo, 0);
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Depth = 0;
            chkAtivo.Location = new Point(118, 22);
            chkAtivo.Margin = new Padding(0);
            chkAtivo.MouseLocation = new Point(-1, -1);
            chkAtivo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            chkAtivo.Name = "chkAtivo";
            chkAtivo.ReadOnly = false;
            chkAtivo.Ripple = true;
            chkAtivo.Size = new Size(80, 37);
            chkAtivo.TabIndex = 10;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseAccentColor = false;
            chkAtivo.UseVisualStyleBackColor = true;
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
            txtNome.Hint = "Nome do produto";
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
            txtNome.Size = new Size(560, 48);
            txtNome.TabIndex = 11;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // lblValorVenda
            // 
            lblValorVenda.AutoSize = true;
            lblValorVenda.Depth = 0;
            lblValorVenda.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblValorVenda.Location = new Point(598, 76);
            lblValorVenda.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblValorVenda.Name = "lblValorVenda";
            lblValorVenda.Size = new Size(150, 19);
            lblValorVenda.TabIndex = 12;
            lblValorVenda.Text = "Valor de venda (R$)";
            // 
            // nudValorVenda
            // 
            nudValorVenda.DecimalPlaces = 2;
            nudValorVenda.Font = new Font("Segoe UI", 12F);
            nudValorVenda.Location = new Point(598, 100);
            nudValorVenda.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudValorVenda.Name = "nudValorVenda";
            nudValorVenda.Size = new Size(160, 29);
            nudValorVenda.TabIndex = 13;
            nudValorVenda.TextAlign = HorizontalAlignment.Right;
            nudValorVenda.ThousandsSeparator = true;
            // 
            // lblEstoqueInicial
            // 
            lblEstoqueInicial.AutoSize = true;
            lblEstoqueInicial.Depth = 0;
            lblEstoqueInicial.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEstoqueInicial.Location = new Point(778, 76);
            lblEstoqueInicial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblEstoqueInicial.Name = "lblEstoqueInicial";
            lblEstoqueInicial.Size = new Size(150, 19);
            lblEstoqueInicial.TabIndex = 14;
            lblEstoqueInicial.Text = "Estoque inicial (UN)";
            // 
            // nudEstoqueInicial
            // 
            nudEstoqueInicial.DecimalPlaces = 0;
            nudEstoqueInicial.Font = new Font("Segoe UI", 12F);
            nudEstoqueInicial.Location = new Point(778, 100);
            nudEstoqueInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudEstoqueInicial.Name = "nudEstoqueInicial";
            nudEstoqueInicial.Size = new Size(160, 29);
            nudEstoqueInicial.TabIndex = 15;
            nudEstoqueInicial.TextAlign = HorizontalAlignment.Right;
            nudEstoqueInicial.ThousandsSeparator = true;
            // 
            // groupBoxComposicao
            // 
            groupBoxComposicao.Controls.Add(cboPeca);
            groupBoxComposicao.Controls.Add(lblQuantidadePeca);
            groupBoxComposicao.Controls.Add(nudQuantidadePeca);
            groupBoxComposicao.Controls.Add(btnAdicionarPeca);
            groupBoxComposicao.Controls.Add(btnRemoverPeca);
            groupBoxComposicao.Controls.Add(dataGridViewComposicao);
            groupBoxComposicao.Location = new Point(18, 144);
            groupBoxComposicao.Name = "groupBoxComposicao";
            groupBoxComposicao.Size = new Size(940, 320);
            groupBoxComposicao.TabIndex = 16;
            groupBoxComposicao.TabStop = false;
            groupBoxComposicao.Text = "Composição: peças usadas em 1 unidade do produto";
            // 
            // cboPeca
            // 
            cboPeca.AutoResize = false;
            cboPeca.BackColor = Color.FromArgb(255, 255, 255);
            cboPeca.Depth = 0;
            cboPeca.DrawMode = DrawMode.OwnerDrawVariable;
            cboPeca.DropDownHeight = 174;
            cboPeca.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeca.DropDownWidth = 420;
            cboPeca.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboPeca.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboPeca.FormattingEnabled = true;
            cboPeca.Hint = "Peça";
            cboPeca.IntegralHeight = false;
            cboPeca.ItemHeight = 43;
            cboPeca.Location = new Point(12, 26);
            cboPeca.MaxDropDownItems = 4;
            cboPeca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboPeca.Name = "cboPeca";
            cboPeca.Size = new Size(420, 49);
            cboPeca.StartIndex = 0;
            cboPeca.TabIndex = 17;
            // 
            // lblQuantidadePeca
            // 
            lblQuantidadePeca.AutoSize = true;
            lblQuantidadePeca.Depth = 0;
            lblQuantidadePeca.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadePeca.Location = new Point(450, 22);
            lblQuantidadePeca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblQuantidadePeca.Name = "lblQuantidadePeca";
            lblQuantidadePeca.Size = new Size(120, 19);
            lblQuantidadePeca.TabIndex = 18;
            lblQuantidadePeca.Text = "Quantidade";
            // 
            // nudQuantidadePeca
            // 
            nudQuantidadePeca.DecimalPlaces = 0;
            nudQuantidadePeca.Font = new Font("Segoe UI", 12F);
            nudQuantidadePeca.Location = new Point(450, 46);
            nudQuantidadePeca.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantidadePeca.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidadePeca.Name = "nudQuantidadePeca";
            nudQuantidadePeca.Size = new Size(140, 29);
            nudQuantidadePeca.TabIndex = 19;
            nudQuantidadePeca.TextAlign = HorizontalAlignment.Right;
            nudQuantidadePeca.ThousandsSeparator = true;
            nudQuantidadePeca.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionarPeca
            // 
            btnAdicionarPeca.AutoSize = false;
            btnAdicionarPeca.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarPeca.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarPeca.Depth = 0;
            btnAdicionarPeca.HighEmphasis = true;
            btnAdicionarPeca.Icon = null;
            btnAdicionarPeca.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarPeca.Location = new Point(610, 38);
            btnAdicionarPeca.Margin = new Padding(4, 6, 4, 6);
            btnAdicionarPeca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarPeca.Name = "btnAdicionarPeca";
            btnAdicionarPeca.NoAccentTextColor = Color.Empty;
            btnAdicionarPeca.Size = new Size(110, 36);
            btnAdicionarPeca.TabIndex = 20;
            btnAdicionarPeca.Text = "Adicionar";
            btnAdicionarPeca.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarPeca.UseAccentColor = false;
            btnAdicionarPeca.UseVisualStyleBackColor = true;
            btnAdicionarPeca.Click += btnAdicionarPeca_Click;
            // 
            // btnRemoverPeca
            // 
            btnRemoverPeca.AutoSize = false;
            btnRemoverPeca.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverPeca.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverPeca.Depth = 0;
            btnRemoverPeca.HighEmphasis = true;
            btnRemoverPeca.Icon = null;
            btnRemoverPeca.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverPeca.Location = new Point(730, 38);
            btnRemoverPeca.Margin = new Padding(4, 6, 4, 6);
            btnRemoverPeca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverPeca.Name = "btnRemoverPeca";
            btnRemoverPeca.NoAccentTextColor = Color.Empty;
            btnRemoverPeca.Size = new Size(110, 36);
            btnRemoverPeca.TabIndex = 21;
            btnRemoverPeca.Text = "Remover";
            btnRemoverPeca.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverPeca.UseAccentColor = false;
            btnRemoverPeca.UseVisualStyleBackColor = true;
            btnRemoverPeca.Click += btnRemoverPeca_Click;
            // 
            // dataGridViewComposicao
            // 
            dataGridViewComposicao.AllowUserToAddRows = false;
            dataGridViewComposicao.AllowUserToDeleteRows = false;
            dataGridViewComposicao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComposicao.BackgroundColor = SystemColors.Window;
            dataGridViewComposicao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComposicao.Location = new Point(12, 90);
            dataGridViewComposicao.MultiSelect = false;
            dataGridViewComposicao.Name = "dataGridViewComposicao";
            dataGridViewComposicao.ReadOnly = true;
            dataGridViewComposicao.RowHeadersVisible = false;
            dataGridViewComposicao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComposicao.Size = new Size(916, 216);
            dataGridViewComposicao.TabIndex = 22;
            // 
            // lblResumo
            // 
            lblResumo.AutoSize = true;
            lblResumo.Depth = 0;
            lblResumo.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblResumo.Location = new Point(18, 474);
            lblResumo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(600, 19);
            lblResumo.TabIndex = 23;
            lblResumo.Text = "Custo: R$ 0,00 | Lucro: R$ 0,00";
            // 
            // CadastroProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 700);
            Location = new Point(0, 0);
            MinimumSize = new Size(1000, 700);
            Name = "CadastroProduto";
            Text = "Produtos";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudValorVenda).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidadePeca).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComposicao).EndInit();
            groupBoxComposicao.ResumeLayout(false);
            groupBoxComposicao.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialCheckBox chkAtivo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialLabel lblValorVenda;
        private NumericUpDown nudValorVenda;
        private ReaLTaiizor.Controls.MaterialLabel lblEstoqueInicial;
        private NumericUpDown nudEstoqueInicial;
        private GroupBox groupBoxComposicao;
        private ReaLTaiizor.Controls.MaterialComboBox cboPeca;
        private ReaLTaiizor.Controls.MaterialLabel lblQuantidadePeca;
        private NumericUpDown nudQuantidadePeca;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarPeca;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverPeca;
        private DataGridView dataGridViewComposicao;
        private ReaLTaiizor.Controls.MaterialLabel lblResumo;
    }
}
