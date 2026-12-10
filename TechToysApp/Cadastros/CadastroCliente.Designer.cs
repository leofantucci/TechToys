namespace TechToysApp.Cadastros
{
    partial class CadastroCliente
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
            cboTipoCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNomeFantasia = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCPF = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCNPJ = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTelefone = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCEP = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtNumero = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtComplemento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtBairro = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEstado = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEmail = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboTipoCliente);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtNomeFantasia);
            tabPageCadastro.Controls.Add(txtCPF);
            tabPageCadastro.Controls.Add(txtCNPJ);
            tabPageCadastro.Controls.Add(txtTelefone);
            tabPageCadastro.Controls.Add(txtCEP);
            tabPageCadastro.Controls.Add(txtEndereco);
            tabPageCadastro.Controls.Add(txtNumero);
            tabPageCadastro.Controls.Add(txtComplemento);
            tabPageCadastro.Controls.Add(txtBairro);
            tabPageCadastro.Controls.Add(txtCidade);
            tabPageCadastro.Controls.Add(txtEstado);
            tabPageCadastro.Controls.Add(txtEmail);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTipoCliente, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNomeFantasia, 0);
            tabPageCadastro.Controls.SetChildIndex(txtCPF, 0);
            tabPageCadastro.Controls.SetChildIndex(txtCNPJ, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTelefone, 0);
            tabPageCadastro.Controls.SetChildIndex(txtCEP, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEndereco, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumero, 0);
            tabPageCadastro.Controls.SetChildIndex(txtComplemento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtBairro, 0);
            tabPageCadastro.Controls.SetChildIndex(txtCidade, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEstado, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEmail, 0);
            // 
            // cboTipoCliente
            // 
            cboTipoCliente.AutoResize = false;
            cboTipoCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboTipoCliente.Depth = 0;
            cboTipoCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboTipoCliente.DropDownHeight = 174;
            cboTipoCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoCliente.DropDownWidth = 260;
            cboTipoCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboTipoCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboTipoCliente.FormattingEnabled = true;
            cboTipoCliente.Hint = "Tipo de cliente";
            cboTipoCliente.IntegralHeight = false;
            cboTipoCliente.ItemHeight = 43;
            cboTipoCliente.Items.AddRange(new object[] { "PF - Pessoa Física", "PJ - Pessoa Jurídica" });
            cboTipoCliente.Location = new Point(118, 16);
            cboTipoCliente.MaxDropDownItems = 4;
            cboTipoCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboTipoCliente.Name = "cboTipoCliente";
            cboTipoCliente.Size = new Size(260, 49);
            cboTipoCliente.StartIndex = 0;
            cboTipoCliente.TabIndex = 10;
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
            txtNome.Hint = "Nome / Razão social";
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
            txtNome.TabIndex = 11;
            txtNome.TabStop = true;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtNomeFantasia
            // 
            txtNomeFantasia.AnimateReadOnly = false;
            txtNomeFantasia.AutoCompleteMode = AutoCompleteMode.None;
            txtNomeFantasia.AutoCompleteSource = AutoCompleteSource.None;
            txtNomeFantasia.BackgroundImageLayout = ImageLayout.None;
            txtNomeFantasia.CharacterCasing = CharacterCasing.Normal;
            txtNomeFantasia.Depth = 0;
            txtNomeFantasia.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNomeFantasia.HideSelection = true;
            txtNomeFantasia.Hint = "Nome fantasia";
            txtNomeFantasia.LeadingIcon = null;
            txtNomeFantasia.Location = new Point(458, 80);
            txtNomeFantasia.MaxLength = 100;
            txtNomeFantasia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNomeFantasia.Name = "txtNomeFantasia";
            txtNomeFantasia.PasswordChar = '\0';
            txtNomeFantasia.PrefixSuffixText = null;
            txtNomeFantasia.ReadOnly = false;
            txtNomeFantasia.RightToLeft = RightToLeft.No;
            txtNomeFantasia.SelectedText = "";
            txtNomeFantasia.SelectionLength = 0;
            txtNomeFantasia.SelectionStart = 0;
            txtNomeFantasia.ShortcutsEnabled = true;
            txtNomeFantasia.Size = new Size(420, 48);
            txtNomeFantasia.TabIndex = 12;
            txtNomeFantasia.TabStop = true;
            txtNomeFantasia.TextAlign = HorizontalAlignment.Left;
            txtNomeFantasia.TrailingIcon = null;
            txtNomeFantasia.UseSystemPasswordChar = false;
            // 
            // txtCPF
            // 
            txtCPF.AnimateReadOnly = false;
            txtCPF.AutoCompleteMode = AutoCompleteMode.None;
            txtCPF.AutoCompleteSource = AutoCompleteSource.None;
            txtCPF.BackgroundImageLayout = ImageLayout.None;
            txtCPF.CharacterCasing = CharacterCasing.Normal;
            txtCPF.Depth = 0;
            txtCPF.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCPF.HideSelection = true;
            txtCPF.Hint = "CPF";
            txtCPF.LeadingIcon = null;
            txtCPF.Location = new Point(18, 144);
            txtCPF.MaxLength = 14;
            txtCPF.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCPF.Name = "txtCPF";
            txtCPF.PasswordChar = '\0';
            txtCPF.PrefixSuffixText = null;
            txtCPF.ReadOnly = false;
            txtCPF.RightToLeft = RightToLeft.No;
            txtCPF.SelectedText = "";
            txtCPF.SelectionLength = 0;
            txtCPF.SelectionStart = 0;
            txtCPF.ShortcutsEnabled = true;
            txtCPF.Size = new Size(200, 48);
            txtCPF.TabIndex = 13;
            txtCPF.TabStop = true;
            txtCPF.TextAlign = HorizontalAlignment.Left;
            txtCPF.TrailingIcon = null;
            txtCPF.UseSystemPasswordChar = false;
            // 
            // txtCNPJ
            // 
            txtCNPJ.AnimateReadOnly = false;
            txtCNPJ.AutoCompleteMode = AutoCompleteMode.None;
            txtCNPJ.AutoCompleteSource = AutoCompleteSource.None;
            txtCNPJ.BackgroundImageLayout = ImageLayout.None;
            txtCNPJ.CharacterCasing = CharacterCasing.Normal;
            txtCNPJ.Depth = 0;
            txtCNPJ.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCNPJ.HideSelection = true;
            txtCNPJ.Hint = "CNPJ";
            txtCNPJ.LeadingIcon = null;
            txtCNPJ.Location = new Point(238, 144);
            txtCNPJ.MaxLength = 18;
            txtCNPJ.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCNPJ.Name = "txtCNPJ";
            txtCNPJ.PasswordChar = '\0';
            txtCNPJ.PrefixSuffixText = null;
            txtCNPJ.ReadOnly = false;
            txtCNPJ.RightToLeft = RightToLeft.No;
            txtCNPJ.SelectedText = "";
            txtCNPJ.SelectionLength = 0;
            txtCNPJ.SelectionStart = 0;
            txtCNPJ.ShortcutsEnabled = true;
            txtCNPJ.Size = new Size(200, 48);
            txtCNPJ.TabIndex = 14;
            txtCNPJ.TabStop = true;
            txtCNPJ.TextAlign = HorizontalAlignment.Left;
            txtCNPJ.TrailingIcon = null;
            txtCNPJ.UseSystemPasswordChar = false;
            // 
            // txtTelefone
            // 
            txtTelefone.AnimateReadOnly = false;
            txtTelefone.AutoCompleteMode = AutoCompleteMode.None;
            txtTelefone.AutoCompleteSource = AutoCompleteSource.None;
            txtTelefone.BackgroundImageLayout = ImageLayout.None;
            txtTelefone.CharacterCasing = CharacterCasing.Normal;
            txtTelefone.Depth = 0;
            txtTelefone.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTelefone.HideSelection = true;
            txtTelefone.Hint = "Telefone";
            txtTelefone.LeadingIcon = null;
            txtTelefone.Location = new Point(458, 144);
            txtTelefone.MaxLength = 20;
            txtTelefone.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PasswordChar = '\0';
            txtTelefone.PrefixSuffixText = null;
            txtTelefone.ReadOnly = false;
            txtTelefone.RightToLeft = RightToLeft.No;
            txtTelefone.SelectedText = "";
            txtTelefone.SelectionLength = 0;
            txtTelefone.SelectionStart = 0;
            txtTelefone.ShortcutsEnabled = true;
            txtTelefone.Size = new Size(200, 48);
            txtTelefone.TabIndex = 15;
            txtTelefone.TabStop = true;
            txtTelefone.TextAlign = HorizontalAlignment.Left;
            txtTelefone.TrailingIcon = null;
            txtTelefone.UseSystemPasswordChar = false;
            // 
            // txtCEP
            // 
            txtCEP.AnimateReadOnly = false;
            txtCEP.AutoCompleteMode = AutoCompleteMode.None;
            txtCEP.AutoCompleteSource = AutoCompleteSource.None;
            txtCEP.BackgroundImageLayout = ImageLayout.None;
            txtCEP.CharacterCasing = CharacterCasing.Normal;
            txtCEP.Depth = 0;
            txtCEP.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCEP.HideSelection = true;
            txtCEP.Hint = "CEP";
            txtCEP.LeadingIcon = null;
            txtCEP.Location = new Point(678, 144);
            txtCEP.MaxLength = 20;
            txtCEP.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCEP.Name = "txtCEP";
            txtCEP.PasswordChar = '\0';
            txtCEP.PrefixSuffixText = null;
            txtCEP.ReadOnly = false;
            txtCEP.RightToLeft = RightToLeft.No;
            txtCEP.SelectedText = "";
            txtCEP.SelectionLength = 0;
            txtCEP.SelectionStart = 0;
            txtCEP.ShortcutsEnabled = true;
            txtCEP.Size = new Size(200, 48);
            txtCEP.TabIndex = 16;
            txtCEP.TabStop = true;
            txtCEP.TextAlign = HorizontalAlignment.Left;
            txtCEP.TrailingIcon = null;
            txtCEP.UseSystemPasswordChar = false;
            // 
            // txtEndereco
            // 
            txtEndereco.AnimateReadOnly = false;
            txtEndereco.AutoCompleteMode = AutoCompleteMode.None;
            txtEndereco.AutoCompleteSource = AutoCompleteSource.None;
            txtEndereco.BackgroundImageLayout = ImageLayout.None;
            txtEndereco.CharacterCasing = CharacterCasing.Normal;
            txtEndereco.Depth = 0;
            txtEndereco.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEndereco.HideSelection = true;
            txtEndereco.Hint = "Endereço";
            txtEndereco.LeadingIcon = null;
            txtEndereco.Location = new Point(18, 208);
            txtEndereco.MaxLength = 200;
            txtEndereco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEndereco.Name = "txtEndereco";
            txtEndereco.PasswordChar = '\0';
            txtEndereco.PrefixSuffixText = null;
            txtEndereco.ReadOnly = false;
            txtEndereco.RightToLeft = RightToLeft.No;
            txtEndereco.SelectedText = "";
            txtEndereco.SelectionLength = 0;
            txtEndereco.SelectionStart = 0;
            txtEndereco.ShortcutsEnabled = true;
            txtEndereco.Size = new Size(640, 48);
            txtEndereco.TabIndex = 17;
            txtEndereco.TabStop = true;
            txtEndereco.TextAlign = HorizontalAlignment.Left;
            txtEndereco.TrailingIcon = null;
            txtEndereco.UseSystemPasswordChar = false;
            // 
            // txtNumero
            // 
            txtNumero.AnimateReadOnly = false;
            txtNumero.AutoCompleteMode = AutoCompleteMode.None;
            txtNumero.AutoCompleteSource = AutoCompleteSource.None;
            txtNumero.BackgroundImageLayout = ImageLayout.None;
            txtNumero.CharacterCasing = CharacterCasing.Normal;
            txtNumero.Depth = 0;
            txtNumero.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumero.HideSelection = true;
            txtNumero.Hint = "Número";
            txtNumero.LeadingIcon = null;
            txtNumero.Location = new Point(678, 208);
            txtNumero.MaxLength = 12;
            txtNumero.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumero.Name = "txtNumero";
            txtNumero.PasswordChar = '\0';
            txtNumero.PrefixSuffixText = null;
            txtNumero.ReadOnly = false;
            txtNumero.RightToLeft = RightToLeft.No;
            txtNumero.SelectedText = "";
            txtNumero.SelectionLength = 0;
            txtNumero.SelectionStart = 0;
            txtNumero.ShortcutsEnabled = true;
            txtNumero.Size = new Size(200, 48);
            txtNumero.TabIndex = 18;
            txtNumero.TabStop = true;
            txtNumero.TextAlign = HorizontalAlignment.Left;
            txtNumero.TrailingIcon = null;
            txtNumero.UseSystemPasswordChar = false;
            // 
            // txtComplemento
            // 
            txtComplemento.AnimateReadOnly = false;
            txtComplemento.AutoCompleteMode = AutoCompleteMode.None;
            txtComplemento.AutoCompleteSource = AutoCompleteSource.None;
            txtComplemento.BackgroundImageLayout = ImageLayout.None;
            txtComplemento.CharacterCasing = CharacterCasing.Normal;
            txtComplemento.Depth = 0;
            txtComplemento.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtComplemento.HideSelection = true;
            txtComplemento.Hint = "Complemento";
            txtComplemento.LeadingIcon = null;
            txtComplemento.Location = new Point(18, 272);
            txtComplemento.MaxLength = 100;
            txtComplemento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtComplemento.Name = "txtComplemento";
            txtComplemento.PasswordChar = '\0';
            txtComplemento.PrefixSuffixText = null;
            txtComplemento.ReadOnly = false;
            txtComplemento.RightToLeft = RightToLeft.No;
            txtComplemento.SelectedText = "";
            txtComplemento.SelectionLength = 0;
            txtComplemento.SelectionStart = 0;
            txtComplemento.ShortcutsEnabled = true;
            txtComplemento.Size = new Size(200, 48);
            txtComplemento.TabIndex = 19;
            txtComplemento.TabStop = true;
            txtComplemento.TextAlign = HorizontalAlignment.Left;
            txtComplemento.TrailingIcon = null;
            txtComplemento.UseSystemPasswordChar = false;
            // 
            // txtBairro
            // 
            txtBairro.AnimateReadOnly = false;
            txtBairro.AutoCompleteMode = AutoCompleteMode.None;
            txtBairro.AutoCompleteSource = AutoCompleteSource.None;
            txtBairro.BackgroundImageLayout = ImageLayout.None;
            txtBairro.CharacterCasing = CharacterCasing.Normal;
            txtBairro.Depth = 0;
            txtBairro.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBairro.HideSelection = true;
            txtBairro.Hint = "Bairro";
            txtBairro.LeadingIcon = null;
            txtBairro.Location = new Point(238, 272);
            txtBairro.MaxLength = 100;
            txtBairro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtBairro.Name = "txtBairro";
            txtBairro.PasswordChar = '\0';
            txtBairro.PrefixSuffixText = null;
            txtBairro.ReadOnly = false;
            txtBairro.RightToLeft = RightToLeft.No;
            txtBairro.SelectedText = "";
            txtBairro.SelectionLength = 0;
            txtBairro.SelectionStart = 0;
            txtBairro.ShortcutsEnabled = true;
            txtBairro.Size = new Size(200, 48);
            txtBairro.TabIndex = 20;
            txtBairro.TabStop = true;
            txtBairro.TextAlign = HorizontalAlignment.Left;
            txtBairro.TrailingIcon = null;
            txtBairro.UseSystemPasswordChar = false;
            // 
            // txtCidade
            // 
            txtCidade.AnimateReadOnly = false;
            txtCidade.AutoCompleteMode = AutoCompleteMode.None;
            txtCidade.AutoCompleteSource = AutoCompleteSource.None;
            txtCidade.BackgroundImageLayout = ImageLayout.None;
            txtCidade.CharacterCasing = CharacterCasing.Normal;
            txtCidade.Depth = 0;
            txtCidade.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCidade.HideSelection = true;
            txtCidade.Hint = "Cidade";
            txtCidade.LeadingIcon = null;
            txtCidade.Location = new Point(458, 272);
            txtCidade.MaxLength = 100;
            txtCidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCidade.Name = "txtCidade";
            txtCidade.PasswordChar = '\0';
            txtCidade.PrefixSuffixText = null;
            txtCidade.ReadOnly = false;
            txtCidade.RightToLeft = RightToLeft.No;
            txtCidade.SelectedText = "";
            txtCidade.SelectionLength = 0;
            txtCidade.SelectionStart = 0;
            txtCidade.ShortcutsEnabled = true;
            txtCidade.Size = new Size(200, 48);
            txtCidade.TabIndex = 21;
            txtCidade.TabStop = true;
            txtCidade.TextAlign = HorizontalAlignment.Left;
            txtCidade.TrailingIcon = null;
            txtCidade.UseSystemPasswordChar = false;
            // 
            // txtEstado
            // 
            txtEstado.AnimateReadOnly = false;
            txtEstado.AutoCompleteMode = AutoCompleteMode.None;
            txtEstado.AutoCompleteSource = AutoCompleteSource.None;
            txtEstado.BackgroundImageLayout = ImageLayout.None;
            txtEstado.CharacterCasing = CharacterCasing.Normal;
            txtEstado.Depth = 0;
            txtEstado.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEstado.HideSelection = true;
            txtEstado.Hint = "UF";
            txtEstado.LeadingIcon = null;
            txtEstado.Location = new Point(678, 272);
            txtEstado.MaxLength = 2;
            txtEstado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEstado.Name = "txtEstado";
            txtEstado.PasswordChar = '\0';
            txtEstado.PrefixSuffixText = null;
            txtEstado.ReadOnly = false;
            txtEstado.RightToLeft = RightToLeft.No;
            txtEstado.SelectedText = "";
            txtEstado.SelectionLength = 0;
            txtEstado.SelectionStart = 0;
            txtEstado.ShortcutsEnabled = true;
            txtEstado.Size = new Size(200, 48);
            txtEstado.TabIndex = 22;
            txtEstado.TabStop = true;
            txtEstado.TextAlign = HorizontalAlignment.Left;
            txtEstado.TrailingIcon = null;
            txtEstado.UseSystemPasswordChar = false;
            // 
            // txtEmail
            // 
            txtEmail.AnimateReadOnly = false;
            txtEmail.AutoCompleteMode = AutoCompleteMode.None;
            txtEmail.AutoCompleteSource = AutoCompleteSource.None;
            txtEmail.BackgroundImageLayout = ImageLayout.None;
            txtEmail.CharacterCasing = CharacterCasing.Normal;
            txtEmail.Depth = 0;
            txtEmail.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEmail.HideSelection = true;
            txtEmail.Hint = "E-mail";
            txtEmail.LeadingIcon = null;
            txtEmail.Location = new Point(18, 336);
            txtEmail.MaxLength = 150;
            txtEmail.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEmail.Name = "txtEmail";
            txtEmail.PasswordChar = '\0';
            txtEmail.PrefixSuffixText = null;
            txtEmail.ReadOnly = false;
            txtEmail.RightToLeft = RightToLeft.No;
            txtEmail.SelectedText = "";
            txtEmail.SelectionLength = 0;
            txtEmail.SelectionStart = 0;
            txtEmail.ShortcutsEnabled = true;
            txtEmail.Size = new Size(640, 48);
            txtEmail.TabIndex = 23;
            txtEmail.TabStop = true;
            txtEmail.TextAlign = HorizontalAlignment.Left;
            txtEmail.TrailingIcon = null;
            txtEmail.UseSystemPasswordChar = false;
            // 
            // CadastroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Location = new Point(0, 0);
            MinimumSize = new Size(900, 560);
            Name = "CadastroCliente";
            Text = "Clientes";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboTipoCliente;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNomeFantasia;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCPF;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCNPJ;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTelefone;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCEP;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEndereco;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumero;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtComplemento;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtBairro;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEstado;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEmail;
    }
}
