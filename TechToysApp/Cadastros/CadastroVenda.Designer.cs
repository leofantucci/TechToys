namespace TechToysApp.Cadastros
{
    partial class CadastroVenda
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
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            lblData = new ReaLTaiizor.Controls.MaterialLabel();
            dtpData = new DateTimePicker();
            lblHora = new ReaLTaiizor.Controls.MaterialLabel();
            dtpHora = new DateTimePicker();
            groupBoxProdutos = new GroupBox();
            cboProduto = new ReaLTaiizor.Controls.MaterialComboBox();
            lblQuantidadeProduto = new ReaLTaiizor.Controls.MaterialLabel();
            nudQuantidadeProduto = new NumericUpDown();
            btnAdicionarProduto = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverProduto = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewProdutos = new DataGridView();
            groupBoxEmbalagens = new GroupBox();
            cboEmbalagem = new ReaLTaiizor.Controls.MaterialComboBox();
            lblQuantidadeEmbalagem = new ReaLTaiizor.Controls.MaterialLabel();
            nudQuantidadeEmbalagem = new NumericUpDown();
            btnAdicionarEmbalagem = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverEmbalagem = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewEmbalagens = new DataGridView();
            lblResumo = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            groupBoxProdutos.SuspendLayout();
            groupBoxEmbalagens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidadeProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProdutos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidadeEmbalagem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmbalagens).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Controls.Add(lblData);
            tabPageCadastro.Controls.Add(dtpData);
            tabPageCadastro.Controls.Add(lblHora);
            tabPageCadastro.Controls.Add(dtpHora);
            tabPageCadastro.Controls.Add(groupBoxProdutos);
            tabPageCadastro.Controls.Add(groupBoxEmbalagens);
            tabPageCadastro.Controls.Add(lblResumo);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCliente, 0);
            tabPageCadastro.Controls.SetChildIndex(lblData, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpData, 0);
            tabPageCadastro.Controls.SetChildIndex(lblHora, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpHora, 0);
            tabPageCadastro.Controls.SetChildIndex(groupBoxProdutos, 0);
            tabPageCadastro.Controls.SetChildIndex(groupBoxEmbalagens, 0);
            tabPageCadastro.Controls.SetChildIndex(lblResumo, 0);
            // 
            // cboCliente
            // 
            cboCliente.AutoResize = false;
            cboCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboCliente.Depth = 0;
            cboCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboCliente.DropDownHeight = 174;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.DropDownWidth = 440;
            cboCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente";
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 43;
            cboCliente.Location = new Point(118, 16);
            cboCliente.MaxDropDownItems = 4;
            cboCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(440, 49);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 10;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Depth = 0;
            lblData.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblData.Location = new Point(580, 10);
            lblData.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblData.Name = "lblData";
            lblData.Size = new Size(40, 19);
            lblData.TabIndex = 11;
            lblData.Text = "Data";
            // 
            // dtpData
            // 
            dtpData.Font = new Font("Segoe UI", 12F);
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(580, 32);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(140, 29);
            dtpData.TabIndex = 12;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Depth = 0;
            lblHora.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblHora.Location = new Point(740, 10);
            lblHora.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(40, 19);
            lblHora.TabIndex = 13;
            lblHora.Text = "Hora";
            // 
            // dtpHora
            // 
            dtpHora.CustomFormat = "HH:mm";
            dtpHora.Font = new Font("Segoe UI", 12F);
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.ShowUpDown = true;
            dtpHora.Location = new Point(740, 32);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(100, 29);
            dtpHora.TabIndex = 14;
            // 
            // groupBoxProdutos
            // 
            groupBoxProdutos.Controls.Add(cboProduto);
            groupBoxProdutos.Controls.Add(lblQuantidadeProduto);
            groupBoxProdutos.Controls.Add(nudQuantidadeProduto);
            groupBoxProdutos.Controls.Add(btnAdicionarProduto);
            groupBoxProdutos.Controls.Add(btnRemoverProduto);
            groupBoxProdutos.Controls.Add(dataGridViewProdutos);
            groupBoxProdutos.Location = new Point(18, 76);
            groupBoxProdutos.Name = "groupBoxProdutos";
            groupBoxProdutos.Size = new Size(940, 220);
            groupBoxProdutos.TabIndex = 15;
            groupBoxProdutos.TabStop = false;
            groupBoxProdutos.Text = "Produtos (dão baixa no estoque de produtos)";
            // 
            // cboProduto
            // 
            cboProduto.AutoResize = false;
            cboProduto.BackColor = Color.FromArgb(255, 255, 255);
            cboProduto.Depth = 0;
            cboProduto.DrawMode = DrawMode.OwnerDrawVariable;
            cboProduto.DropDownHeight = 174;
            cboProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduto.DropDownWidth = 420;
            cboProduto.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboProduto.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboProduto.FormattingEnabled = true;
            cboProduto.Hint = "Produto";
            cboProduto.IntegralHeight = false;
            cboProduto.ItemHeight = 43;
            cboProduto.Location = new Point(12, 26);
            cboProduto.MaxDropDownItems = 4;
            cboProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboProduto.Name = "cboProduto";
            cboProduto.Size = new Size(420, 49);
            cboProduto.StartIndex = 0;
            cboProduto.TabIndex = 16;
            // 
            // lblQuantidadeProduto
            // 
            lblQuantidadeProduto.AutoSize = true;
            lblQuantidadeProduto.Depth = 0;
            lblQuantidadeProduto.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadeProduto.Location = new Point(450, 22);
            lblQuantidadeProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblQuantidadeProduto.Name = "lblQuantidadeProduto";
            lblQuantidadeProduto.Size = new Size(120, 19);
            lblQuantidadeProduto.TabIndex = 17;
            lblQuantidadeProduto.Text = "Quantidade";
            // 
            // nudQuantidadeProduto
            // 
            nudQuantidadeProduto.DecimalPlaces = 0;
            nudQuantidadeProduto.Font = new Font("Segoe UI", 12F);
            nudQuantidadeProduto.Location = new Point(450, 46);
            nudQuantidadeProduto.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantidadeProduto.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidadeProduto.Name = "nudQuantidadeProduto";
            nudQuantidadeProduto.Size = new Size(140, 29);
            nudQuantidadeProduto.TabIndex = 18;
            nudQuantidadeProduto.TextAlign = HorizontalAlignment.Right;
            nudQuantidadeProduto.ThousandsSeparator = true;
            nudQuantidadeProduto.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionarProduto
            // 
            btnAdicionarProduto.AutoSize = false;
            btnAdicionarProduto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarProduto.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarProduto.Depth = 0;
            btnAdicionarProduto.HighEmphasis = true;
            btnAdicionarProduto.Icon = null;
            btnAdicionarProduto.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarProduto.Location = new Point(610, 38);
            btnAdicionarProduto.Margin = new Padding(4, 6, 4, 6);
            btnAdicionarProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarProduto.Name = "btnAdicionarProduto";
            btnAdicionarProduto.NoAccentTextColor = Color.Empty;
            btnAdicionarProduto.Size = new Size(110, 36);
            btnAdicionarProduto.TabIndex = 19;
            btnAdicionarProduto.Text = "Adicionar";
            btnAdicionarProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarProduto.UseAccentColor = false;
            btnAdicionarProduto.UseVisualStyleBackColor = true;
            btnAdicionarProduto.Click += btnAdicionarProduto_Click;
            // 
            // btnRemoverProduto
            // 
            btnRemoverProduto.AutoSize = false;
            btnRemoverProduto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverProduto.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverProduto.Depth = 0;
            btnRemoverProduto.HighEmphasis = true;
            btnRemoverProduto.Icon = null;
            btnRemoverProduto.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverProduto.Location = new Point(730, 38);
            btnRemoverProduto.Margin = new Padding(4, 6, 4, 6);
            btnRemoverProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverProduto.Name = "btnRemoverProduto";
            btnRemoverProduto.NoAccentTextColor = Color.Empty;
            btnRemoverProduto.Size = new Size(110, 36);
            btnRemoverProduto.TabIndex = 20;
            btnRemoverProduto.Text = "Remover";
            btnRemoverProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverProduto.UseAccentColor = false;
            btnRemoverProduto.UseVisualStyleBackColor = true;
            btnRemoverProduto.Click += btnRemoverProduto_Click;
            // 
            // dataGridViewProdutos
            // 
            dataGridViewProdutos.AllowUserToAddRows = false;
            dataGridViewProdutos.AllowUserToDeleteRows = false;
            dataGridViewProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProdutos.BackgroundColor = SystemColors.Window;
            dataGridViewProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProdutos.Location = new Point(12, 90);
            dataGridViewProdutos.MultiSelect = false;
            dataGridViewProdutos.Name = "dataGridViewProdutos";
            dataGridViewProdutos.ReadOnly = true;
            dataGridViewProdutos.RowHeadersVisible = false;
            dataGridViewProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProdutos.Size = new Size(916, 116);
            dataGridViewProdutos.TabIndex = 21;
            // 
            // groupBoxEmbalagens
            // 
            groupBoxEmbalagens.Controls.Add(cboEmbalagem);
            groupBoxEmbalagens.Controls.Add(lblQuantidadeEmbalagem);
            groupBoxEmbalagens.Controls.Add(nudQuantidadeEmbalagem);
            groupBoxEmbalagens.Controls.Add(btnAdicionarEmbalagem);
            groupBoxEmbalagens.Controls.Add(btnRemoverEmbalagem);
            groupBoxEmbalagens.Controls.Add(dataGridViewEmbalagens);
            groupBoxEmbalagens.Location = new Point(18, 304);
            groupBoxEmbalagens.Name = "groupBoxEmbalagens";
            groupBoxEmbalagens.Size = new Size(940, 220);
            groupBoxEmbalagens.TabIndex = 22;
            groupBoxEmbalagens.TabStop = false;
            groupBoxEmbalagens.Text = "Embalagens (opcional)";
            // 
            // cboEmbalagem
            // 
            cboEmbalagem.AutoResize = false;
            cboEmbalagem.BackColor = Color.FromArgb(255, 255, 255);
            cboEmbalagem.Depth = 0;
            cboEmbalagem.DrawMode = DrawMode.OwnerDrawVariable;
            cboEmbalagem.DropDownHeight = 174;
            cboEmbalagem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmbalagem.DropDownWidth = 420;
            cboEmbalagem.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboEmbalagem.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboEmbalagem.FormattingEnabled = true;
            cboEmbalagem.Hint = "Embalagem";
            cboEmbalagem.IntegralHeight = false;
            cboEmbalagem.ItemHeight = 43;
            cboEmbalagem.Location = new Point(12, 26);
            cboEmbalagem.MaxDropDownItems = 4;
            cboEmbalagem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboEmbalagem.Name = "cboEmbalagem";
            cboEmbalagem.Size = new Size(420, 49);
            cboEmbalagem.StartIndex = 0;
            cboEmbalagem.TabIndex = 23;
            // 
            // lblQuantidadeEmbalagem
            // 
            lblQuantidadeEmbalagem.AutoSize = true;
            lblQuantidadeEmbalagem.Depth = 0;
            lblQuantidadeEmbalagem.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidadeEmbalagem.Location = new Point(450, 22);
            lblQuantidadeEmbalagem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblQuantidadeEmbalagem.Name = "lblQuantidadeEmbalagem";
            lblQuantidadeEmbalagem.Size = new Size(120, 19);
            lblQuantidadeEmbalagem.TabIndex = 24;
            lblQuantidadeEmbalagem.Text = "Quantidade";
            // 
            // nudQuantidadeEmbalagem
            // 
            nudQuantidadeEmbalagem.DecimalPlaces = 0;
            nudQuantidadeEmbalagem.Font = new Font("Segoe UI", 12F);
            nudQuantidadeEmbalagem.Location = new Point(450, 46);
            nudQuantidadeEmbalagem.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantidadeEmbalagem.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidadeEmbalagem.Name = "nudQuantidadeEmbalagem";
            nudQuantidadeEmbalagem.Size = new Size(140, 29);
            nudQuantidadeEmbalagem.TabIndex = 25;
            nudQuantidadeEmbalagem.TextAlign = HorizontalAlignment.Right;
            nudQuantidadeEmbalagem.ThousandsSeparator = true;
            nudQuantidadeEmbalagem.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionarEmbalagem
            // 
            btnAdicionarEmbalagem.AutoSize = false;
            btnAdicionarEmbalagem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarEmbalagem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarEmbalagem.Depth = 0;
            btnAdicionarEmbalagem.HighEmphasis = true;
            btnAdicionarEmbalagem.Icon = null;
            btnAdicionarEmbalagem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarEmbalagem.Location = new Point(610, 38);
            btnAdicionarEmbalagem.Margin = new Padding(4, 6, 4, 6);
            btnAdicionarEmbalagem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarEmbalagem.Name = "btnAdicionarEmbalagem";
            btnAdicionarEmbalagem.NoAccentTextColor = Color.Empty;
            btnAdicionarEmbalagem.Size = new Size(110, 36);
            btnAdicionarEmbalagem.TabIndex = 26;
            btnAdicionarEmbalagem.Text = "Adicionar";
            btnAdicionarEmbalagem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarEmbalagem.UseAccentColor = false;
            btnAdicionarEmbalagem.UseVisualStyleBackColor = true;
            btnAdicionarEmbalagem.Click += btnAdicionarEmbalagem_Click;
            // 
            // btnRemoverEmbalagem
            // 
            btnRemoverEmbalagem.AutoSize = false;
            btnRemoverEmbalagem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverEmbalagem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverEmbalagem.Depth = 0;
            btnRemoverEmbalagem.HighEmphasis = true;
            btnRemoverEmbalagem.Icon = null;
            btnRemoverEmbalagem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverEmbalagem.Location = new Point(730, 38);
            btnRemoverEmbalagem.Margin = new Padding(4, 6, 4, 6);
            btnRemoverEmbalagem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverEmbalagem.Name = "btnRemoverEmbalagem";
            btnRemoverEmbalagem.NoAccentTextColor = Color.Empty;
            btnRemoverEmbalagem.Size = new Size(110, 36);
            btnRemoverEmbalagem.TabIndex = 27;
            btnRemoverEmbalagem.Text = "Remover";
            btnRemoverEmbalagem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverEmbalagem.UseAccentColor = false;
            btnRemoverEmbalagem.UseVisualStyleBackColor = true;
            btnRemoverEmbalagem.Click += btnRemoverEmbalagem_Click;
            // 
            // dataGridViewEmbalagens
            // 
            dataGridViewEmbalagens.AllowUserToAddRows = false;
            dataGridViewEmbalagens.AllowUserToDeleteRows = false;
            dataGridViewEmbalagens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmbalagens.BackgroundColor = SystemColors.Window;
            dataGridViewEmbalagens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmbalagens.Location = new Point(12, 90);
            dataGridViewEmbalagens.MultiSelect = false;
            dataGridViewEmbalagens.Name = "dataGridViewEmbalagens";
            dataGridViewEmbalagens.ReadOnly = true;
            dataGridViewEmbalagens.RowHeadersVisible = false;
            dataGridViewEmbalagens.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmbalagens.Size = new Size(916, 116);
            dataGridViewEmbalagens.TabIndex = 28;
            // 
            // lblResumo
            // 
            lblResumo.AutoSize = true;
            lblResumo.Depth = 0;
            lblResumo.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblResumo.Location = new Point(18, 534);
            lblResumo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(900, 19);
            lblResumo.TabIndex = 29;
            lblResumo.Text = "Total: R$ 0,00";
            // 
            // CadastroVenda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 740);
            Location = new Point(0, 0);
            MinimumSize = new Size(1000, 740);
            Name = "CadastroVenda";
            Text = "Vendas";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantidadeProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProdutos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidadeEmbalagem).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmbalagens).EndInit();
            groupBoxProdutos.ResumeLayout(false);
            groupBoxProdutos.PerformLayout();
            groupBoxEmbalagens.ResumeLayout(false);
            groupBoxEmbalagens.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboCliente;
        private ReaLTaiizor.Controls.MaterialLabel lblData;
        private DateTimePicker dtpData;
        private ReaLTaiizor.Controls.MaterialLabel lblHora;
        private DateTimePicker dtpHora;
        private GroupBox groupBoxProdutos;
        private ReaLTaiizor.Controls.MaterialComboBox cboProduto;
        private ReaLTaiizor.Controls.MaterialLabel lblQuantidadeProduto;
        private NumericUpDown nudQuantidadeProduto;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarProduto;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverProduto;
        private DataGridView dataGridViewProdutos;
        private GroupBox groupBoxEmbalagens;
        private ReaLTaiizor.Controls.MaterialComboBox cboEmbalagem;
        private ReaLTaiizor.Controls.MaterialLabel lblQuantidadeEmbalagem;
        private NumericUpDown nudQuantidadeEmbalagem;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarEmbalagem;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverEmbalagem;
        private DataGridView dataGridViewEmbalagens;
        private ReaLTaiizor.Controls.MaterialLabel lblResumo;
    }
}
