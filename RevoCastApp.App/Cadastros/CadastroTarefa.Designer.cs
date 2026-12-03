namespace RevoCastApp.App.Cadastros
{
    partial class CadastroTarefa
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
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtStatus = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cmbEpisodio = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbEtapa = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbMembro = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPrazo = new Label();
            dtpPrazo = new DateTimePicker();
            lblDataConclusao = new Label();
            dtpDataConclusao = new DateTimePicker();

            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();

            // tabControlCadastro
            tabControlCadastro.Size = new Size(760, 460);

            // tabPageCadastro
            tabPageCadastro.Size = new Size(752, 432);
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Controls.Add(txtDescricao);
            tabPageCadastro.Controls.Add(cmbEpisodio);
            tabPageCadastro.Controls.Add(cmbEtapa);
            tabPageCadastro.Controls.Add(cmbMembro);
            tabPageCadastro.Controls.Add(txtStatus);
            tabPageCadastro.Controls.Add(lblPrazo);
            tabPageCadastro.Controls.Add(dtpPrazo);
            tabPageCadastro.Controls.Add(lblDataConclusao);
            tabPageCadastro.Controls.Add(dtpDataConclusao);

            // Botões Salvar e Cancelar
            btnCancelar.Location = new Point(495, 345);
            btnSalvar.Location = new Point(605, 345);

            // txtId
            txtId.Enabled = false;
            txtId.ReadOnly = true;
            txtId.Hint = "Id";
            txtId.Location = new Point(40, 25);
            txtId.Name = "txtId";
            txtId.Size = new Size(80, 48);

            // txtDescricao
            txtDescricao.Hint = "Descrição da Tarefa";
            txtDescricao.Location = new Point(135, 25);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(575, 48);

            // cmbEpisodio
            cmbEpisodio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEpisodio.Hint = "Episódio";
            cmbEpisodio.Location = new Point(40, 90);
            cmbEpisodio.Name = "cmbEpisodio";
            cmbEpisodio.Size = new Size(670, 49);

            // cmbEtapa
            cmbEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEtapa.Hint = "Etapa de Produção";
            cmbEtapa.Location = new Point(40, 155);
            cmbEtapa.Name = "cmbEtapa";
            cmbEtapa.Size = new Size(325, 49);

            // cmbMembro
            cmbMembro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembro.Hint = "Membro Responsável";
            cmbMembro.Location = new Point(385, 155);
            cmbMembro.Name = "cmbMembro";
            cmbMembro.Size = new Size(325, 49);

            // txtStatus
            txtStatus.Hint = "Status (ex: Pendente, Concluída)";
            txtStatus.Location = new Point(40, 225);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(260, 48);

            // lblPrazo
            lblPrazo.AutoSize = true;
            lblPrazo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPrazo.ForeColor = Color.DimGray;
            lblPrazo.Location = new Point(325, 225);
            lblPrazo.Name = "lblPrazo";
            lblPrazo.Text = "Prazo";

            // dtpPrazo
            dtpPrazo.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            dtpPrazo.Format = DateTimePickerFormat.Short;
            dtpPrazo.Location = new Point(325, 245);
            dtpPrazo.Name = "dtpPrazo";
            dtpPrazo.Size = new Size(165, 27);

            // lblDataConclusao
            lblDataConclusao.AutoSize = true;
            lblDataConclusao.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblDataConclusao.ForeColor = Color.DimGray;
            lblDataConclusao.Location = new Point(515, 225);
            lblDataConclusao.Name = "lblDataConclusao";
            lblDataConclusao.Text = "Data Conclusão (marque se concluída)";

            // dtpDataConclusao (ShowCheckBox permite deixar null quando desmarcado!)
            dtpDataConclusao.Checked = false;
            dtpDataConclusao.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            dtpDataConclusao.Format = DateTimePickerFormat.Short;
            dtpDataConclusao.Location = new Point(515, 245);
            dtpDataConclusao.Name = "dtpDataConclusao";
            dtpDataConclusao.ShowCheckBox = true;
            dtpDataConclusao.Size = new Size(195, 27);

            // CadastroTarefa
            ClientSize = new Size(760, 460);
            Name = "CadastroTarefa";
            Text = "CadastroTarefa";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtStatus;
        private ReaLTaiizor.Controls.MaterialComboBox cmbEpisodio;
        private ReaLTaiizor.Controls.MaterialComboBox cmbEtapa;
        private ReaLTaiizor.Controls.MaterialComboBox cmbMembro;
        private Label lblPrazo;
        private DateTimePicker dtpPrazo;
        private Label lblDataConclusao;
        private DateTimePicker dtpDataConclusao;
    }
}