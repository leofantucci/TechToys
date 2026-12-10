namespace TechToysApp
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            fornecedoresToolStripMenuItem = new ToolStripMenuItem();
            impressorasToolStripMenuItem = new ToolStripMenuItem();
            materiasPrimasToolStripMenuItem = new ToolStripMenuItem();
            embalagensToolStripMenuItem = new ToolStripMenuItem();
            producaoToolStripMenuItem = new ToolStripMenuItem();
            pecasToolStripMenuItem = new ToolStripMenuItem();
            produtosToolStripMenuItem = new ToolStripMenuItem();
            estoqueToolStripMenuItem = new ToolStripMenuItem();
            saldoEstoqueToolStripMenuItem = new ToolStripMenuItem();
            historicoEstoqueToolStripMenuItem = new ToolStripMenuItem();
            vendaToolStripMenuItem = new ToolStripMenuItem();
            vendasToolStripMenuItem = new ToolStripMenuItem();
            administracaoToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            auditoriaToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, producaoToolStripMenuItem, estoqueToolStripMenuItem, vendaToolStripMenuItem, administracaoToolStripMenuItem, sairToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(794, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clientesToolStripMenuItem, fornecedoresToolStripMenuItem, impressorasToolStripMenuItem, materiasPrimasToolStripMenuItem, embalagensToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(90, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(180, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            // 
            // fornecedoresToolStripMenuItem
            // 
            fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            fornecedoresToolStripMenuItem.Size = new Size(180, 22);
            fornecedoresToolStripMenuItem.Text = "Fornecedores";
            fornecedoresToolStripMenuItem.Click += fornecedoresToolStripMenuItem_Click;
            // 
            // impressorasToolStripMenuItem
            // 
            impressorasToolStripMenuItem.Name = "impressorasToolStripMenuItem";
            impressorasToolStripMenuItem.Size = new Size(180, 22);
            impressorasToolStripMenuItem.Text = "Impressoras";
            impressorasToolStripMenuItem.Click += impressorasToolStripMenuItem_Click;
            // 
            // materiasPrimasToolStripMenuItem
            // 
            materiasPrimasToolStripMenuItem.Name = "materiasPrimasToolStripMenuItem";
            materiasPrimasToolStripMenuItem.Size = new Size(180, 22);
            materiasPrimasToolStripMenuItem.Text = "Matérias-primas";
            materiasPrimasToolStripMenuItem.Click += materiasPrimasToolStripMenuItem_Click;
            // 
            // embalagensToolStripMenuItem
            // 
            embalagensToolStripMenuItem.Name = "embalagensToolStripMenuItem";
            embalagensToolStripMenuItem.Size = new Size(180, 22);
            embalagensToolStripMenuItem.Text = "Embalagens";
            embalagensToolStripMenuItem.Click += embalagensToolStripMenuItem_Click;
            // 
            // producaoToolStripMenuItem
            // 
            producaoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pecasToolStripMenuItem, produtosToolStripMenuItem });
            producaoToolStripMenuItem.Name = "producaoToolStripMenuItem";
            producaoToolStripMenuItem.Size = new Size(90, 20);
            producaoToolStripMenuItem.Text = "Produção";
            // 
            // pecasToolStripMenuItem
            // 
            pecasToolStripMenuItem.Name = "pecasToolStripMenuItem";
            pecasToolStripMenuItem.Size = new Size(180, 22);
            pecasToolStripMenuItem.Text = "Peças";
            pecasToolStripMenuItem.Click += pecasToolStripMenuItem_Click;
            // 
            // produtosToolStripMenuItem
            // 
            produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            produtosToolStripMenuItem.Size = new Size(180, 22);
            produtosToolStripMenuItem.Text = "Produtos";
            produtosToolStripMenuItem.Click += produtosToolStripMenuItem_Click;
            // 
            // estoqueToolStripMenuItem
            // 
            estoqueToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saldoEstoqueToolStripMenuItem, historicoEstoqueToolStripMenuItem });
            estoqueToolStripMenuItem.Name = "estoqueToolStripMenuItem";
            estoqueToolStripMenuItem.Size = new Size(90, 20);
            estoqueToolStripMenuItem.Text = "Estoque";
            // 
            // saldoEstoqueToolStripMenuItem
            // 
            saldoEstoqueToolStripMenuItem.Name = "saldoEstoqueToolStripMenuItem";
            saldoEstoqueToolStripMenuItem.Size = new Size(180, 22);
            saldoEstoqueToolStripMenuItem.Text = "Saldo e movimentação";
            saldoEstoqueToolStripMenuItem.Click += saldoEstoqueToolStripMenuItem_Click;
            // 
            // historicoEstoqueToolStripMenuItem
            // 
            historicoEstoqueToolStripMenuItem.Name = "historicoEstoqueToolStripMenuItem";
            historicoEstoqueToolStripMenuItem.Size = new Size(180, 22);
            historicoEstoqueToolStripMenuItem.Text = "Histórico de movimentações";
            historicoEstoqueToolStripMenuItem.Click += historicoEstoqueToolStripMenuItem_Click;
            // 
            // vendaToolStripMenuItem
            // 
            vendaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { vendasToolStripMenuItem });
            vendaToolStripMenuItem.Name = "vendaToolStripMenuItem";
            vendaToolStripMenuItem.Size = new Size(90, 20);
            vendaToolStripMenuItem.Text = "Venda";
            // 
            // vendasToolStripMenuItem
            // 
            vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            vendasToolStripMenuItem.Size = new Size(180, 22);
            vendasToolStripMenuItem.Text = "Vendas";
            vendasToolStripMenuItem.Click += vendasToolStripMenuItem_Click;
            // 
            // administracaoToolStripMenuItem
            // 
            administracaoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usuariosToolStripMenuItem, auditoriaToolStripMenuItem });
            administracaoToolStripMenuItem.Name = "administracaoToolStripMenuItem";
            administracaoToolStripMenuItem.Size = new Size(90, 20);
            administracaoToolStripMenuItem.Text = "Administração";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(180, 22);
            usuariosToolStripMenuItem.Text = "Usuários";
            usuariosToolStripMenuItem.Click += usuariosToolStripMenuItem_Click;
            // 
            // auditoriaToolStripMenuItem
            // 
            auditoriaToolStripMenuItem.Name = "auditoriaToolStripMenuItem";
            auditoriaToolStripMenuItem.Size = new Size(180, 22);
            auditoriaToolStripMenuItem.Text = "Auditoria";
            auditoriaToolStripMenuItem.Click += auditoriaToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(90, 20);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Infinity Soluções - Gestão";
            WindowState = FormWindowState.Maximized;
            FormClosing += FormPrincipal_FormClosing;
            Load += FormPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripMenuItem impressorasToolStripMenuItem;
        private ToolStripMenuItem materiasPrimasToolStripMenuItem;
        private ToolStripMenuItem embalagensToolStripMenuItem;
        private ToolStripMenuItem producaoToolStripMenuItem;
        private ToolStripMenuItem pecasToolStripMenuItem;
        private ToolStripMenuItem produtosToolStripMenuItem;
        private ToolStripMenuItem estoqueToolStripMenuItem;
        private ToolStripMenuItem saldoEstoqueToolStripMenuItem;
        private ToolStripMenuItem historicoEstoqueToolStripMenuItem;
        private ToolStripMenuItem vendaToolStripMenuItem;
        private ToolStripMenuItem vendasToolStripMenuItem;
        private ToolStripMenuItem administracaoToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem auditoriaToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
    }
}
