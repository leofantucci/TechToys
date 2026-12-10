namespace TechToysApp.Consultas
{
    partial class ConsultaMovimentacoes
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
            dataGridViewConsulta = new DataGridView();
            btnAtualizar = new ReaLTaiizor.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)dataGridViewConsulta).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewConsulta
            // 
            dataGridViewConsulta.AllowUserToAddRows = false;
            dataGridViewConsulta.AllowUserToDeleteRows = false;
            dataGridViewConsulta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewConsulta.BackgroundColor = SystemColors.Window;
            dataGridViewConsulta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewConsulta.Location = new Point(6, 70);
            dataGridViewConsulta.MultiSelect = false;
            dataGridViewConsulta.Name = "dataGridViewConsulta";
            dataGridViewConsulta.ReadOnly = true;
            dataGridViewConsulta.RowHeadersVisible = false;
            dataGridViewConsulta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewConsulta.Size = new Size(988, 474);
            dataGridViewConsulta.TabIndex = 10;
            // 
            // btnAtualizar
            // 
            btnAtualizar.AutoSize = false;
            btnAtualizar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAtualizar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAtualizar.Depth = 0;
            btnAtualizar.HighEmphasis = true;
            btnAtualizar.Icon = null;
            btnAtualizar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAtualizar.Location = new Point(884, 554);
            btnAtualizar.Margin = new Padding(4, 6, 4, 6);
            btnAtualizar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.NoAccentTextColor = Color.Empty;
            btnAtualizar.Size = new Size(110, 36);
            btnAtualizar.TabIndex = 11;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAtualizar.UseAccentColor = false;
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            btnAtualizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            // 
            // ConsultaMovimentacoes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(dataGridViewConsulta);
            Controls.Add(btnAtualizar);
            MinimumSize = new Size(700, 400);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "ConsultaMovimentacoes";
            Text = "Histórico de movimentações de estoque";
            Load += ConsultaMovimentacoes_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewConsulta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewConsulta;
        private ReaLTaiizor.Controls.MaterialButton btnAtualizar;
    }
}
