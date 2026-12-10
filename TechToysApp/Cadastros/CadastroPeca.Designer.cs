namespace TechToysApp.Cadastros
{
    partial class CadastroPeca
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
            cboImpressora = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPeso = new ReaLTaiizor.Controls.MaterialLabel();
            nudPeso = new NumericUpDown();
            lblTempo = new ReaLTaiizor.Controls.MaterialLabel();
            nudTempo = new NumericUpDown();
            lblLargura = new ReaLTaiizor.Controls.MaterialLabel();
            nudLargura = new NumericUpDown();
            lblComprimento = new ReaLTaiizor.Controls.MaterialLabel();
            nudComprimento = new NumericUpDown();
            lblAltura = new ReaLTaiizor.Controls.MaterialLabel();
            nudAltura = new NumericUpDown();
            lblEstoqueInicial = new ReaLTaiizor.Controls.MaterialLabel();
            nudEstoqueInicial = new NumericUpDown();
            groupBoxMaterias = new GroupBox();
            cboMateriaPrima = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPesoMateria = new ReaLTaiizor.Controls.MaterialLabel();
            nudPesoMateria = new NumericUpDown();
            btnAdicionarMateria = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverMateria = new ReaLTaiizor.Controls.MaterialButton();
            dataGridViewMaterias = new DataGridView();
            lblResumo = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            groupBoxMaterias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPeso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLargura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudComprimento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAltura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPesoMateria).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterias).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(chkAtivo);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(cboImpressora);
            tabPageCadastro.Controls.Add(lblPeso);
            tabPageCadastro.Controls.Add(nudPeso);
            tabPageCadastro.Controls.Add(lblTempo);
            tabPageCadastro.Controls.Add(nudTempo);
            tabPageCadastro.Controls.Add(lblLargura);
            tabPageCadastro.Controls.Add(nudLargura);
            tabPageCadastro.Controls.Add(lblComprimento);
            tabPageCadastro.Controls.Add(nudComprimento);
            tabPageCadastro.Controls.Add(lblAltura);
            tabPageCadastro.Controls.Add(nudAltura);
            tabPageCadastro.Controls.Add(lblEstoqueInicial);
            tabPageCadastro.Controls.Add(nudEstoqueInicial);
            tabPageCadastro.Controls.Add(groupBoxMaterias);
            tabPageCadastro.Controls.Add(lblResumo);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(chkAtivo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(cboImpressora, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPeso, 0);
            tabPageCadastro.Controls.SetChildIndex(nudPeso, 0);
            tabPageCadastro.Controls.SetChildIndex(lblTempo, 0);
            tabPageCadastro.Controls.SetChildIndex(nudTempo, 0);
            tabPageCadastro.Controls.SetChildIndex(lblLargura, 0);
            tabPageCadastro.Controls.SetChildIndex(nudLargura, 0);
            tabPageCadastro.Controls.SetChildIndex(lblComprimento, 0);
            tabPageCadastro.Controls.SetChildIndex(nudComprimento, 0);
            tabPageCadastro.Controls.SetChildIndex(lblAltura, 0);
            tabPageCadastro.Controls.SetChildIndex(nudAltura, 0);
            tabPageCadastro.Controls.SetChildIndex(lblEstoqueInicial, 0);
            tabPageCadastro.Controls.SetChildIndex(nudEstoqueInicial, 0);
            tabPageCadastro.Controls.SetChildIndex(groupBoxMaterias, 0);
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
            txtNome.Hint = "Nome da peça";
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
            txtNome.Size = new Size(460, 48);
            txtNome.TabIndex = 11;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // cboImpressora
            // 
            cboImpressora.AutoResize = false;
            cboImpressora.BackColor = Color.FromArgb(255, 255, 255);
            cboImpressora.Depth = 0;
            cboImpressora.DrawMode = DrawMode.OwnerDrawVariable;
            cboImpressora.DropDownHeight = 174;
            cboImpressora.DropDownStyle = ComboBoxStyle.DropDownList;
            cboImpressora.DropDownWidth = 460;
            cboImpressora.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboImpressora.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboImpressora.FormattingEnabled = true;
            cboImpressora.Hint = "Impressora";
            cboImpressora.IntegralHeight = false;
            cboImpressora.ItemHeight = 43;
            cboImpressora.Location = new Point(498, 80);
            cboImpressora.MaxDropDownItems = 4;
            cboImpressora.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboImpressora.Name = "cboImpressora";
            cboImpressora.Size = new Size(460, 49);
            cboImpressora.StartIndex = 0;
            cboImpressora.TabIndex = 12;
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Depth = 0;
            lblPeso.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPeso.Location = new Point(18, 144);
            lblPeso.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(120, 19);
            lblPeso.TabIndex = 13;
            lblPeso.Text = "Peso total (g)";
            // 
            // nudPeso
            // 
            nudPeso.DecimalPlaces = 3;
            nudPeso.Font = new Font("Segoe UI", 12F);
            nudPeso.Location = new Point(18, 168);
            nudPeso.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPeso.Name = "nudPeso";
            nudPeso.Size = new Size(140, 29);
            nudPeso.TabIndex = 14;
            nudPeso.TextAlign = HorizontalAlignment.Right;
            nudPeso.ThousandsSeparator = true;
            // 
            // lblTempo
            // 
            lblTempo.AutoSize = true;
            lblTempo.Depth = 0;
            lblTempo.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTempo.Location = new Point(178, 144);
            lblTempo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(120, 19);
            lblTempo.TabIndex = 15;
            lblTempo.Text = "Tempo (min)";
            // 
            // nudTempo
            // 
            nudTempo.DecimalPlaces = 2;
            nudTempo.Font = new Font("Segoe UI", 12F);
            nudTempo.Location = new Point(178, 168);
            nudTempo.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTempo.Name = "nudTempo";
            nudTempo.Size = new Size(140, 29);
            nudTempo.TabIndex = 16;
            nudTempo.TextAlign = HorizontalAlignment.Right;
            nudTempo.ThousandsSeparator = true;
            // 
            // lblLargura
            // 
            lblLargura.AutoSize = true;
            lblLargura.Depth = 0;
            lblLargura.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLargura.Location = new Point(338, 144);
            lblLargura.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblLargura.Name = "lblLargura";
            lblLargura.Size = new Size(120, 19);
            lblLargura.TabIndex = 17;
            lblLargura.Text = "Largura (mm)";
            // 
            // nudLargura
            // 
            nudLargura.DecimalPlaces = 2;
            nudLargura.Font = new Font("Segoe UI", 12F);
            nudLargura.Location = new Point(338, 168);
            nudLargura.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudLargura.Name = "nudLargura";
            nudLargura.Size = new Size(140, 29);
            nudLargura.TabIndex = 18;
            nudLargura.TextAlign = HorizontalAlignment.Right;
            nudLargura.ThousandsSeparator = true;
            // 
            // lblComprimento
            // 
            lblComprimento.AutoSize = true;
            lblComprimento.Depth = 0;
            lblComprimento.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblComprimento.Location = new Point(498, 144);
            lblComprimento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblComprimento.Name = "lblComprimento";
            lblComprimento.Size = new Size(140, 19);
            lblComprimento.TabIndex = 19;
            lblComprimento.Text = "Comprimento (mm)";
            // 
            // nudComprimento
            // 
            nudComprimento.DecimalPlaces = 2;
            nudComprimento.Font = new Font("Segoe UI", 12F);
            nudComprimento.Location = new Point(498, 168);
            nudComprimento.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudComprimento.Name = "nudComprimento";
            nudComprimento.Size = new Size(140, 29);
            nudComprimento.TabIndex = 20;
            nudComprimento.TextAlign = HorizontalAlignment.Right;
            nudComprimento.ThousandsSeparator = true;
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Depth = 0;
            lblAltura.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAltura.Location = new Point(658, 144);
            lblAltura.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(120, 19);
            lblAltura.TabIndex = 21;
            lblAltura.Text = "Altura (mm)";
            // 
            // nudAltura
            // 
            nudAltura.DecimalPlaces = 2;
            nudAltura.Font = new Font("Segoe UI", 12F);
            nudAltura.Location = new Point(658, 168);
            nudAltura.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAltura.Name = "nudAltura";
            nudAltura.Size = new Size(140, 29);
            nudAltura.TabIndex = 22;
            nudAltura.TextAlign = HorizontalAlignment.Right;
            nudAltura.ThousandsSeparator = true;
            // 
            // lblEstoqueInicial
            // 
            lblEstoqueInicial.AutoSize = true;
            lblEstoqueInicial.Depth = 0;
            lblEstoqueInicial.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEstoqueInicial.Location = new Point(818, 144);
            lblEstoqueInicial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblEstoqueInicial.Name = "lblEstoqueInicial";
            lblEstoqueInicial.Size = new Size(150, 19);
            lblEstoqueInicial.TabIndex = 23;
            lblEstoqueInicial.Text = "Estoque inicial (UN)";
            // 
            // nudEstoqueInicial
            // 
            nudEstoqueInicial.DecimalPlaces = 0;
            nudEstoqueInicial.Font = new Font("Segoe UI", 12F);
            nudEstoqueInicial.Location = new Point(818, 168);
            nudEstoqueInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudEstoqueInicial.Name = "nudEstoqueInicial";
            nudEstoqueInicial.Size = new Size(140, 29);
            nudEstoqueInicial.TabIndex = 24;
            nudEstoqueInicial.TextAlign = HorizontalAlignment.Right;
            nudEstoqueInicial.ThousandsSeparator = true;
            // 
            // groupBoxMaterias
            // 
            groupBoxMaterias.Controls.Add(cboMateriaPrima);
            groupBoxMaterias.Controls.Add(lblPesoMateria);
            groupBoxMaterias.Controls.Add(nudPesoMateria);
            groupBoxMaterias.Controls.Add(btnAdicionarMateria);
            groupBoxMaterias.Controls.Add(btnRemoverMateria);
            groupBoxMaterias.Controls.Add(dataGridViewMaterias);
            groupBoxMaterias.Location = new Point(18, 212);
            groupBoxMaterias.Name = "groupBoxMaterias";
            groupBoxMaterias.Size = new Size(940, 300);
            groupBoxMaterias.TabIndex = 25;
            groupBoxMaterias.TabStop = false;
            groupBoxMaterias.Text = "Matérias-primas usadas na peça (a soma dos pesos deve ser igual ao peso total)";
            // 
            // cboMateriaPrima
            // 
            cboMateriaPrima.AutoResize = false;
            cboMateriaPrima.BackColor = Color.FromArgb(255, 255, 255);
            cboMateriaPrima.Depth = 0;
            cboMateriaPrima.DrawMode = DrawMode.OwnerDrawVariable;
            cboMateriaPrima.DropDownHeight = 174;
            cboMateriaPrima.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMateriaPrima.DropDownWidth = 420;
            cboMateriaPrima.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboMateriaPrima.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboMateriaPrima.FormattingEnabled = true;
            cboMateriaPrima.Hint = "Matéria-prima / cor";
            cboMateriaPrima.IntegralHeight = false;
            cboMateriaPrima.ItemHeight = 43;
            cboMateriaPrima.Location = new Point(12, 26);
            cboMateriaPrima.MaxDropDownItems = 4;
            cboMateriaPrima.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboMateriaPrima.Name = "cboMateriaPrima";
            cboMateriaPrima.Size = new Size(420, 49);
            cboMateriaPrima.StartIndex = 0;
            cboMateriaPrima.TabIndex = 26;
            // 
            // lblPesoMateria
            // 
            lblPesoMateria.AutoSize = true;
            lblPesoMateria.Depth = 0;
            lblPesoMateria.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPesoMateria.Location = new Point(450, 22);
            lblPesoMateria.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPesoMateria.Name = "lblPesoMateria";
            lblPesoMateria.Size = new Size(140, 19);
            lblPesoMateria.TabIndex = 27;
            lblPesoMateria.Text = "Peso utilizado (g)";
            // 
            // nudPesoMateria
            // 
            nudPesoMateria.DecimalPlaces = 3;
            nudPesoMateria.Font = new Font("Segoe UI", 12F);
            nudPesoMateria.Location = new Point(450, 46);
            nudPesoMateria.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPesoMateria.Name = "nudPesoMateria";
            nudPesoMateria.Size = new Size(140, 29);
            nudPesoMateria.TabIndex = 28;
            nudPesoMateria.TextAlign = HorizontalAlignment.Right;
            nudPesoMateria.ThousandsSeparator = true;
            // 
            // btnAdicionarMateria
            // 
            btnAdicionarMateria.AutoSize = false;
            btnAdicionarMateria.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarMateria.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarMateria.Depth = 0;
            btnAdicionarMateria.HighEmphasis = true;
            btnAdicionarMateria.Icon = null;
            btnAdicionarMateria.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarMateria.Location = new Point(610, 38);
            btnAdicionarMateria.Margin = new Padding(4, 6, 4, 6);
            btnAdicionarMateria.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarMateria.Name = "btnAdicionarMateria";
            btnAdicionarMateria.NoAccentTextColor = Color.Empty;
            btnAdicionarMateria.Size = new Size(110, 36);
            btnAdicionarMateria.TabIndex = 29;
            btnAdicionarMateria.Text = "Adicionar";
            btnAdicionarMateria.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarMateria.UseAccentColor = false;
            btnAdicionarMateria.UseVisualStyleBackColor = true;
            btnAdicionarMateria.Click += btnAdicionarMateria_Click;
            // 
            // btnRemoverMateria
            // 
            btnRemoverMateria.AutoSize = false;
            btnRemoverMateria.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverMateria.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverMateria.Depth = 0;
            btnRemoverMateria.HighEmphasis = true;
            btnRemoverMateria.Icon = null;
            btnRemoverMateria.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverMateria.Location = new Point(730, 38);
            btnRemoverMateria.Margin = new Padding(4, 6, 4, 6);
            btnRemoverMateria.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverMateria.Name = "btnRemoverMateria";
            btnRemoverMateria.NoAccentTextColor = Color.Empty;
            btnRemoverMateria.Size = new Size(110, 36);
            btnRemoverMateria.TabIndex = 30;
            btnRemoverMateria.Text = "Remover";
            btnRemoverMateria.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverMateria.UseAccentColor = false;
            btnRemoverMateria.UseVisualStyleBackColor = true;
            btnRemoverMateria.Click += btnRemoverMateria_Click;
            // 
            // dataGridViewMaterias
            // 
            dataGridViewMaterias.AllowUserToAddRows = false;
            dataGridViewMaterias.AllowUserToDeleteRows = false;
            dataGridViewMaterias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMaterias.BackgroundColor = SystemColors.Window;
            dataGridViewMaterias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMaterias.Location = new Point(12, 90);
            dataGridViewMaterias.MultiSelect = false;
            dataGridViewMaterias.Name = "dataGridViewMaterias";
            dataGridViewMaterias.ReadOnly = true;
            dataGridViewMaterias.RowHeadersVisible = false;
            dataGridViewMaterias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMaterias.Size = new Size(916, 196);
            dataGridViewMaterias.TabIndex = 31;
            // 
            // lblResumo
            // 
            lblResumo.AutoSize = true;
            lblResumo.Depth = 0;
            lblResumo.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblResumo.Location = new Point(18, 522);
            lblResumo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(600, 19);
            lblResumo.TabIndex = 32;
            lblResumo.Text = "Custo estimado: R$ 0,00";
            // 
            // CadastroPeca
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 720);
            Location = new Point(0, 0);
            MinimumSize = new Size(1000, 720);
            Name = "CadastroPeca";
            Text = "Peças";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudPeso).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLargura).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudComprimento).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAltura).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEstoqueInicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPesoMateria).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterias).EndInit();
            groupBoxMaterias.ResumeLayout(false);
            groupBoxMaterias.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialCheckBox chkAtivo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialComboBox cboImpressora;
        private ReaLTaiizor.Controls.MaterialLabel lblPeso;
        private NumericUpDown nudPeso;
        private ReaLTaiizor.Controls.MaterialLabel lblTempo;
        private NumericUpDown nudTempo;
        private ReaLTaiizor.Controls.MaterialLabel lblLargura;
        private NumericUpDown nudLargura;
        private ReaLTaiizor.Controls.MaterialLabel lblComprimento;
        private NumericUpDown nudComprimento;
        private ReaLTaiizor.Controls.MaterialLabel lblAltura;
        private NumericUpDown nudAltura;
        private ReaLTaiizor.Controls.MaterialLabel lblEstoqueInicial;
        private NumericUpDown nudEstoqueInicial;
        private GroupBox groupBoxMaterias;
        private ReaLTaiizor.Controls.MaterialComboBox cboMateriaPrima;
        private ReaLTaiizor.Controls.MaterialLabel lblPesoMateria;
        private NumericUpDown nudPesoMateria;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarMateria;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverMateria;
        private DataGridView dataGridViewMaterias;
        private ReaLTaiizor.Controls.MaterialLabel lblResumo;
    }
}
