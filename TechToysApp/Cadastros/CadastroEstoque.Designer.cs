namespace TechToysApp.Cadastros
{
    partial class CadastroEstoque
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
            cboTipoItem = new ReaLTaiizor.Controls.MaterialComboBox();
            cboItem = new ReaLTaiizor.Controls.MaterialComboBox();
            cboOperacao = new ReaLTaiizor.Controls.MaterialComboBox();
            lblQuantidade = new ReaLTaiizor.Controls.MaterialLabel();
            nudQuantidade = new NumericUpDown();
            lblAjuda = new ReaLTaiizor.Controls.MaterialLabel();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(cboTipoItem);
            tabPageCadastro.Controls.Add(cboItem);
            tabPageCadastro.Controls.Add(cboOperacao);
            tabPageCadastro.Controls.Add(lblQuantidade);
            tabPageCadastro.Controls.Add(nudQuantidade);
            tabPageCadastro.Controls.Add(lblAjuda);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cboTipoItem, 0);
            tabPageCadastro.Controls.SetChildIndex(cboItem, 0);
            tabPageCadastro.Controls.SetChildIndex(cboOperacao, 0);
            tabPageCadastro.Controls.SetChildIndex(lblQuantidade, 0);
            tabPageCadastro.Controls.SetChildIndex(nudQuantidade, 0);
            tabPageCadastro.Controls.SetChildIndex(lblAjuda, 0);
            // 
            // cboTipoItem
            // 
            cboTipoItem.AutoResize = false;
            cboTipoItem.BackColor = Color.FromArgb(255, 255, 255);
            cboTipoItem.Depth = 0;
            cboTipoItem.DrawMode = DrawMode.OwnerDrawVariable;
            cboTipoItem.DropDownHeight = 174;
            cboTipoItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoItem.DropDownWidth = 300;
            cboTipoItem.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboTipoItem.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboTipoItem.FormattingEnabled = true;
            cboTipoItem.Hint = "Tipo do item";
            cboTipoItem.IntegralHeight = false;
            cboTipoItem.ItemHeight = 43;
            cboTipoItem.Items.AddRange(new object[] { "Matéria-prima", "Embalagem", "Peça", "Produto" });
            cboTipoItem.Location = new Point(18, 80);
            cboTipoItem.MaxDropDownItems = 4;
            cboTipoItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboTipoItem.Name = "cboTipoItem";
            cboTipoItem.Size = new Size(300, 49);
            cboTipoItem.StartIndex = 0;
            cboTipoItem.TabIndex = 10;
            // 
            // cboItem
            // 
            cboItem.AutoResize = false;
            cboItem.BackColor = Color.FromArgb(255, 255, 255);
            cboItem.Depth = 0;
            cboItem.DrawMode = DrawMode.OwnerDrawVariable;
            cboItem.DropDownHeight = 174;
            cboItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cboItem.DropDownWidth = 420;
            cboItem.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboItem.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboItem.FormattingEnabled = true;
            cboItem.Hint = "Item";
            cboItem.IntegralHeight = false;
            cboItem.ItemHeight = 43;
            cboItem.Location = new Point(338, 80);
            cboItem.MaxDropDownItems = 4;
            cboItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboItem.Name = "cboItem";
            cboItem.Size = new Size(420, 49);
            cboItem.StartIndex = 0;
            cboItem.TabIndex = 11;
            // 
            // cboOperacao
            // 
            cboOperacao.AutoResize = false;
            cboOperacao.BackColor = Color.FromArgb(255, 255, 255);
            cboOperacao.Depth = 0;
            cboOperacao.DrawMode = DrawMode.OwnerDrawVariable;
            cboOperacao.DropDownHeight = 174;
            cboOperacao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOperacao.DropDownWidth = 300;
            cboOperacao.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboOperacao.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboOperacao.FormattingEnabled = true;
            cboOperacao.Hint = "Operação";
            cboOperacao.IntegralHeight = false;
            cboOperacao.ItemHeight = 43;
            cboOperacao.Items.AddRange(new object[] { "Adicionar ao estoque", "Remover do estoque" });
            cboOperacao.Location = new Point(18, 144);
            cboOperacao.MaxDropDownItems = 4;
            cboOperacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboOperacao.Name = "cboOperacao";
            cboOperacao.Size = new Size(300, 49);
            cboOperacao.StartIndex = 0;
            cboOperacao.TabIndex = 12;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Depth = 0;
            lblQuantidade.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblQuantidade.Location = new Point(338, 140);
            lblQuantidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(120, 19);
            lblQuantidade.TabIndex = 13;
            lblQuantidade.Text = "Quantidade";
            // 
            // nudQuantidade
            // 
            nudQuantidade.DecimalPlaces = 0;
            nudQuantidade.Font = new Font("Segoe UI", 12F);
            nudQuantidade.Location = new Point(338, 164);
            nudQuantidade.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(160, 29);
            nudQuantidade.TabIndex = 14;
            nudQuantidade.TextAlign = HorizontalAlignment.Right;
            nudQuantidade.ThousandsSeparator = true;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblAjuda
            // 
            lblAjuda.AutoSize = true;
            lblAjuda.Depth = 0;
            lblAjuda.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAjuda.Location = new Point(18, 216);
            lblAjuda.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblAjuda.Name = "lblAjuda";
            lblAjuda.Size = new Size(740, 19);
            lblAjuda.TabIndex = 15;
            lblAjuda.Text = "Entrada de peça = produção (consome matéria-prima). Entrada de produto = fabricação (consome peças).";
            lblAjuda.MaximumSize = new Size(740, 0);
            // 
            // CadastroEstoque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 480);
            Location = new Point(0, 0);
            MinimumSize = new Size(800, 480);
            Name = "CadastroEstoque";
            Text = "Estoque";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboTipoItem;
        private ReaLTaiizor.Controls.MaterialComboBox cboItem;
        private ReaLTaiizor.Controls.MaterialComboBox cboOperacao;
        private ReaLTaiizor.Controls.MaterialLabel lblQuantidade;
        private NumericUpDown nudQuantidade;
        private ReaLTaiizor.Controls.MaterialLabel lblAjuda;
    }
}
