namespace TechToysApp.Cadastros
{
    partial class CadastroImpressora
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
            txtModelo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            lblKwh = new ReaLTaiizor.Controls.MaterialLabel();
            nudKwh = new NumericUpDown();
            lblCusto = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKwh).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtModelo);
            tabPageCadastro.Controls.Add(lblKwh);
            tabPageCadastro.Controls.Add(nudKwh);
            tabPageCadastro.Controls.Add(lblCusto);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtModelo, 0);
            tabPageCadastro.Controls.SetChildIndex(lblKwh, 0);
            tabPageCadastro.Controls.SetChildIndex(nudKwh, 0);
            tabPageCadastro.Controls.SetChildIndex(lblCusto, 0);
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
            txtNome.Size = new Size(640, 48);
            txtNome.TabIndex = 10;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtModelo
            // 
            txtModelo.AnimateReadOnly = false;
            txtModelo.AutoCompleteMode = AutoCompleteMode.None;
            txtModelo.AutoCompleteSource = AutoCompleteSource.None;
            txtModelo.BackgroundImageLayout = ImageLayout.None;
            txtModelo.CharacterCasing = CharacterCasing.Normal;
            txtModelo.Depth = 0;
            txtModelo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtModelo.HideSelection = true;
            txtModelo.Hint = "Modelo";
            txtModelo.LeadingIcon = null;
            txtModelo.Location = new Point(18, 144);
            txtModelo.MaxLength = 100;
            txtModelo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtModelo.Name = "txtModelo";
            txtModelo.PasswordChar = '\0';
            txtModelo.PrefixSuffixText = null;
            txtModelo.ReadOnly = false;
            txtModelo.RightToLeft = RightToLeft.No;
            txtModelo.SelectedText = "";
            txtModelo.SelectionLength = 0;
            txtModelo.SelectionStart = 0;
            txtModelo.ShortcutsEnabled = true;
            txtModelo.Size = new Size(640, 48);
            txtModelo.TabIndex = 11;
            txtModelo.TabStop = true;
            txtModelo.TextAlign = HorizontalAlignment.Left;
            txtModelo.TrailingIcon = null;
            txtModelo.UseSystemPasswordChar = false;
            // 
            // lblKwh
            // 
            lblKwh.AutoSize = true;
            lblKwh.Depth = 0;
            lblKwh.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblKwh.Location = new Point(18, 208);
            lblKwh.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblKwh.Name = "lblKwh";
            lblKwh.Size = new Size(220, 19);
            lblKwh.TabIndex = 12;
            lblKwh.Text = "Consumo da impressora (kWh)";
            // 
            // nudKwh
            // 
            nudKwh.DecimalPlaces = 3;
            nudKwh.Font = new Font("Segoe UI", 12F);
            nudKwh.Increment = new decimal(new int[] { 1, 0, 0, 2 });
            nudKwh.Location = new Point(18, 232);
            nudKwh.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudKwh.Name = "nudKwh";
            nudKwh.Size = new Size(140, 29);
            nudKwh.TabIndex = 13;
            nudKwh.TextAlign = HorizontalAlignment.Right;
            nudKwh.ThousandsSeparator = true;
            // 
            // lblCusto
            // 
            lblCusto.AutoSize = true;
            lblCusto.Depth = 0;
            lblCusto.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCusto.Location = new Point(180, 236);
            lblCusto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblCusto.Name = "lblCusto";
            lblCusto.Size = new Size(300, 19);
            lblCusto.TabIndex = 14;
            lblCusto.Text = "Custo da energia: R$ 0,789 por kWh";
            // 
            // CadastroImpressora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 480);
            Location = new Point(0, 0);
            MinimumSize = new Size(700, 480);
            Name = "CadastroImpressora";
            Text = "Impressoras";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudKwh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtModelo;
        private ReaLTaiizor.Controls.MaterialLabel lblKwh;
        private NumericUpDown nudKwh;
        private ReaLTaiizor.Controls.MaterialLabel lblCusto;
    }
}
