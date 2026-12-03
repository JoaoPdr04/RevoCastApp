namespace RevoCastApp.App.Cadastros
{
    partial class CadastroCorte
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTitulo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtStatus = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cmbEpisodio = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbMembro = new ReaLTaiizor.Controls.MaterialComboBox();

            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();

            // tabPageCadastro
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Controls.Add(txtTitulo);
            tabPageCadastro.Controls.Add(txtStatus);
            tabPageCadastro.Controls.Add(cmbEpisodio);
            tabPageCadastro.Controls.Add(cmbMembro);

            // txtId
            txtId.Enabled = false;
            txtId.ReadOnly = true;
            txtId.Hint = "Id";
            txtId.Location = new Point(50, 30);
            txtId.Name = "txtId";
            txtId.Size = new Size(80, 48);

            // txtTitulo
            txtTitulo.Hint = "Título do Corte";
            txtTitulo.Location = new Point(145, 30);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(465, 48);

            // cmbEpisodio
            cmbEpisodio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEpisodio.Hint = "Episódio de Origem";
            cmbEpisodio.Location = new Point(50, 95);
            cmbEpisodio.Name = "cmbEpisodio";
            cmbEpisodio.Size = new Size(560, 49);

            // cmbMembro
            cmbMembro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembro.Hint = "Membro Responsável";
            cmbMembro.Location = new Point(50, 160);
            cmbMembro.Name = "cmbMembro";
            cmbMembro.Size = new Size(340, 49);

            // txtStatus
            txtStatus.Hint = "Status (ex: Editando, Postado)";
            txtStatus.Location = new Point(405, 160);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(205, 48);

            // Botões Salvar e Cancelar
            btnCancelar.Location = new Point(400, 240);
            btnSalvar.Location = new Point(510, 240);

            // CadastroCorte
            Name = "CadastroCorte";
            Text = "CadastroCorte";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTitulo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtStatus;
        private ReaLTaiizor.Controls.MaterialComboBox cmbEpisodio;
        private ReaLTaiizor.Controls.MaterialComboBox cmbMembro;
    }
}