namespace RevoCastApp.App
{
    partial class FormPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            membrosToolStripMenuItem = new ToolStripMenuItem();
            cToolStripMenuItem = new ToolStripMenuItem();
            etapaProduçãoToolStripMenuItem = new ToolStripMenuItem();
            episódioToolStripMenuItem = new ToolStripMenuItem();
            corteToolStripMenuItem = new ToolStripMenuItem();
            tarefaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastroToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(794, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { membrosToolStripMenuItem, cToolStripMenuItem, episódioToolStripMenuItem, corteToolStripMenuItem, etapaProduçãoToolStripMenuItem, tarefaToolStripMenuItem });
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(66, 20);
            cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // membrosToolStripMenuItem
            // 
            membrosToolStripMenuItem.Name = "membrosToolStripMenuItem";
            membrosToolStripMenuItem.Size = new Size(180, 22);
            membrosToolStripMenuItem.Text = "Membro";
            membrosToolStripMenuItem.Click += membrosToolStripMenuItem_Click;
            // 
            // cToolStripMenuItem
            // 
            cToolStripMenuItem.Name = "cToolStripMenuItem";
            cToolStripMenuItem.Size = new Size(180, 22);
            cToolStripMenuItem.Text = "Convidado";
            cToolStripMenuItem.Click += cToolStripMenuItem_Click;
            // 
            // etapaProduçãoToolStripMenuItem
            // 
            etapaProduçãoToolStripMenuItem.Name = "etapaProduçãoToolStripMenuItem";
            etapaProduçãoToolStripMenuItem.Size = new Size(180, 22);
            etapaProduçãoToolStripMenuItem.Text = "Etapa Produção";
            etapaProduçãoToolStripMenuItem.Click += etapaProduçãoToolStripMenuItem_Click;
            // 
            // episódioToolStripMenuItem
            // 
            episódioToolStripMenuItem.Name = "episódioToolStripMenuItem";
            episódioToolStripMenuItem.Size = new Size(180, 22);
            episódioToolStripMenuItem.Text = "Episódio";
            episódioToolStripMenuItem.Click += episódioToolStripMenuItem_Click;
            // 
            // corteToolStripMenuItem
            // 
            corteToolStripMenuItem.Name = "corteToolStripMenuItem";
            corteToolStripMenuItem.Size = new Size(180, 22);
            corteToolStripMenuItem.Text = "Corte";
            corteToolStripMenuItem.Click += corteToolStripMenuItem_Click;
            // 
            // tarefaToolStripMenuItem
            // 
            tarefaToolStripMenuItem.Name = "tarefaToolStripMenuItem";
            tarefaToolStripMenuItem.Size = new Size(180, 22);
            tarefaToolStripMenuItem.Text = "Tarefa";
            tarefaToolStripMenuItem.Click += tarefaToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Gestão - RevoCast";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem membrosToolStripMenuItem;
        private ToolStripMenuItem cToolStripMenuItem;
        private ToolStripMenuItem etapaProduçãoToolStripMenuItem;
        private ToolStripMenuItem episódioToolStripMenuItem;
        private ToolStripMenuItem corteToolStripMenuItem;
        private ToolStripMenuItem tarefaToolStripMenuItem;
    }
}