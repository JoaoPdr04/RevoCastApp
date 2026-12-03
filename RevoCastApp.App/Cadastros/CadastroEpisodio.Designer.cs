namespace RevoCastApp.App.Cadastros
{
    partial class CadastroEpisodio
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
            txtNumeroEpisodio = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTitulo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtFormato = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            dtpDataGravacao = new DateTimePicker();
            lblDataGravacao = new Label();
            txtStatus = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtDescricao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cmbMembro = new ReaLTaiizor.Controls.MaterialComboBox();
            txtFuncao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnAddMembro = new ReaLTaiizor.Controls.MaterialButton();
            btnEditarMembro = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverMembro = new ReaLTaiizor.Controls.MaterialButton();
            dgvEquipe = new DataGridView();
            cmbConvidado = new ReaLTaiizor.Controls.MaterialComboBox();
            txtStatusConvidado = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnAddConvidado = new ReaLTaiizor.Controls.MaterialButton();
            btnEditarConvidado = new ReaLTaiizor.Controls.MaterialButton();
            btnRemoverConvidado = new ReaLTaiizor.Controls.MaterialButton();
            dgvConvidado = new DataGridView();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvConvidado).BeginInit();
            SuspendLayout();
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(920, 620);
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Controls.Add(txtNumeroEpisodio);
            tabPageCadastro.Controls.Add(txtTitulo);
            tabPageCadastro.Controls.Add(txtFormato);
            tabPageCadastro.Controls.Add(lblDataGravacao);
            tabPageCadastro.Controls.Add(dtpDataGravacao);
            tabPageCadastro.Controls.Add(txtStatus);
            tabPageCadastro.Controls.Add(txtDescricao);
            tabPageCadastro.Controls.Add(cmbMembro);
            tabPageCadastro.Controls.Add(txtFuncao);
            tabPageCadastro.Controls.Add(btnAddMembro);
            tabPageCadastro.Controls.Add(dgvEquipe);
            tabPageCadastro.Controls.Add(btnEditarMembro);
            tabPageCadastro.Controls.Add(btnRemoverMembro);
            tabPageCadastro.Controls.Add(cmbConvidado);
            tabPageCadastro.Controls.Add(txtStatusConvidado);
            tabPageCadastro.Controls.Add(btnAddConvidado);
            tabPageCadastro.Controls.Add(dgvConvidado);
            tabPageCadastro.Controls.Add(btnEditarConvidado);
            tabPageCadastro.Controls.Add(btnRemoverConvidado);
            tabPageCadastro.Size = new Size(912, 592);
            tabPageCadastro.Controls.SetChildIndex(btnRemoverConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(btnEditarConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(dgvConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(btnAddConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(txtStatusConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbConvidado, 0);
            tabPageCadastro.Controls.SetChildIndex(btnRemoverMembro, 0);
            tabPageCadastro.Controls.SetChildIndex(btnEditarMembro, 0);
            tabPageCadastro.Controls.SetChildIndex(dgvEquipe, 0);
            tabPageCadastro.Controls.SetChildIndex(btnAddMembro, 0);
            tabPageCadastro.Controls.SetChildIndex(txtFuncao, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbMembro, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDescricao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpDataGravacao, 0);
            tabPageCadastro.Controls.SetChildIndex(lblDataGravacao, 0);
            tabPageCadastro.Controls.SetChildIndex(txtFormato, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTitulo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNumeroEpisodio, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(btnCancelar, 0);
            tabPageCadastro.Controls.SetChildIndex(btnSalvar, 0);
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(775, 525);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(665, 525);
            // 
            // txtId
            // 
            txtId.AnimateReadOnly = false;
            txtId.AutoCompleteMode = AutoCompleteMode.None;
            txtId.AutoCompleteSource = AutoCompleteSource.None;
            txtId.BackgroundImageLayout = ImageLayout.None;
            txtId.CharacterCasing = CharacterCasing.Normal;
            txtId.Depth = 0;
            txtId.Enabled = false;
            txtId.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtId.HideSelection = true;
            txtId.Hint = "Id";
            txtId.LeadingIcon = null;
            txtId.Location = new Point(30, 20);
            txtId.MaxLength = 32767;
            txtId.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtId.Name = "txtId";
            txtId.PasswordChar = '\0';
            txtId.PrefixSuffixText = null;
            txtId.ReadOnly = true;
            txtId.RightToLeft = RightToLeft.No;
            txtId.SelectedText = "";
            txtId.SelectionLength = 0;
            txtId.SelectionStart = 0;
            txtId.ShortcutsEnabled = true;
            txtId.Size = new Size(70, 48);
            txtId.TabIndex = 3;
            txtId.TabStop = false;
            txtId.TextAlign = HorizontalAlignment.Left;
            txtId.TrailingIcon = null;
            txtId.UseSystemPasswordChar = false;
            // 
            // txtNumeroEpisodio
            // 
            txtNumeroEpisodio.AnimateReadOnly = false;
            txtNumeroEpisodio.AutoCompleteMode = AutoCompleteMode.None;
            txtNumeroEpisodio.AutoCompleteSource = AutoCompleteSource.None;
            txtNumeroEpisodio.BackgroundImageLayout = ImageLayout.None;
            txtNumeroEpisodio.CharacterCasing = CharacterCasing.Normal;
            txtNumeroEpisodio.Depth = 0;
            txtNumeroEpisodio.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroEpisodio.HideSelection = true;
            txtNumeroEpisodio.Hint = "Nº Ep";
            txtNumeroEpisodio.LeadingIcon = null;
            txtNumeroEpisodio.Location = new Point(110, 20);
            txtNumeroEpisodio.MaxLength = 32767;
            txtNumeroEpisodio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroEpisodio.Name = "txtNumeroEpisodio";
            txtNumeroEpisodio.PasswordChar = '\0';
            txtNumeroEpisodio.PrefixSuffixText = null;
            txtNumeroEpisodio.ReadOnly = false;
            txtNumeroEpisodio.RightToLeft = RightToLeft.No;
            txtNumeroEpisodio.SelectedText = "";
            txtNumeroEpisodio.SelectionLength = 0;
            txtNumeroEpisodio.SelectionStart = 0;
            txtNumeroEpisodio.ShortcutsEnabled = true;
            txtNumeroEpisodio.Size = new Size(90, 48);
            txtNumeroEpisodio.TabIndex = 4;
            txtNumeroEpisodio.TabStop = false;
            txtNumeroEpisodio.TextAlign = HorizontalAlignment.Left;
            txtNumeroEpisodio.TrailingIcon = null;
            txtNumeroEpisodio.UseSystemPasswordChar = false;
            // 
            // txtTitulo
            // 
            txtTitulo.AnimateReadOnly = false;
            txtTitulo.AutoCompleteMode = AutoCompleteMode.None;
            txtTitulo.AutoCompleteSource = AutoCompleteSource.None;
            txtTitulo.BackgroundImageLayout = ImageLayout.None;
            txtTitulo.CharacterCasing = CharacterCasing.Normal;
            txtTitulo.Depth = 0;
            txtTitulo.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTitulo.HideSelection = true;
            txtTitulo.Hint = "Título do Episódio";
            txtTitulo.LeadingIcon = null;
            txtTitulo.Location = new Point(210, 20);
            txtTitulo.MaxLength = 32767;
            txtTitulo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PasswordChar = '\0';
            txtTitulo.PrefixSuffixText = null;
            txtTitulo.ReadOnly = false;
            txtTitulo.RightToLeft = RightToLeft.No;
            txtTitulo.SelectedText = "";
            txtTitulo.SelectionLength = 0;
            txtTitulo.SelectionStart = 0;
            txtTitulo.ShortcutsEnabled = true;
            txtTitulo.Size = new Size(440, 48);
            txtTitulo.TabIndex = 5;
            txtTitulo.TabStop = false;
            txtTitulo.TextAlign = HorizontalAlignment.Left;
            txtTitulo.TrailingIcon = null;
            txtTitulo.UseSystemPasswordChar = false;
            // 
            // txtFormato
            // 
            txtFormato.AnimateReadOnly = false;
            txtFormato.AutoCompleteMode = AutoCompleteMode.None;
            txtFormato.AutoCompleteSource = AutoCompleteSource.None;
            txtFormato.BackgroundImageLayout = ImageLayout.None;
            txtFormato.CharacterCasing = CharacterCasing.Normal;
            txtFormato.Depth = 0;
            txtFormato.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFormato.HideSelection = true;
            txtFormato.Hint = "Formato (ex: Presencial)";
            txtFormato.LeadingIcon = null;
            txtFormato.Location = new Point(30, 80);
            txtFormato.MaxLength = 32767;
            txtFormato.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtFormato.Name = "txtFormato";
            txtFormato.PasswordChar = '\0';
            txtFormato.PrefixSuffixText = null;
            txtFormato.ReadOnly = false;
            txtFormato.RightToLeft = RightToLeft.No;
            txtFormato.SelectedText = "";
            txtFormato.SelectionLength = 0;
            txtFormato.SelectionStart = 0;
            txtFormato.ShortcutsEnabled = true;
            txtFormato.Size = new Size(210, 48);
            txtFormato.TabIndex = 6;
            txtFormato.TabStop = false;
            txtFormato.TextAlign = HorizontalAlignment.Left;
            txtFormato.TrailingIcon = null;
            txtFormato.UseSystemPasswordChar = false;
            // 
            // dtpDataGravacao
            // 
            dtpDataGravacao.Font = new Font("Segoe UI", 11F);
            dtpDataGravacao.Format = DateTimePickerFormat.Short;
            dtpDataGravacao.Location = new Point(255, 102);
            dtpDataGravacao.Name = "dtpDataGravacao";
            dtpDataGravacao.Size = new Size(145, 27);
            dtpDataGravacao.TabIndex = 8;
            // 
            // lblDataGravacao
            // 
            lblDataGravacao.AutoSize = true;
            lblDataGravacao.Font = new Font("Segoe UI", 9F);
            lblDataGravacao.ForeColor = Color.DimGray;
            lblDataGravacao.Location = new Point(255, 82);
            lblDataGravacao.Name = "lblDataGravacao";
            lblDataGravacao.Size = new Size(99, 15);
            lblDataGravacao.TabIndex = 7;
            lblDataGravacao.Text = "Data da Gravação";
            // 
            // txtStatus
            // 
            txtStatus.AnimateReadOnly = false;
            txtStatus.AutoCompleteMode = AutoCompleteMode.None;
            txtStatus.AutoCompleteSource = AutoCompleteSource.None;
            txtStatus.BackgroundImageLayout = ImageLayout.None;
            txtStatus.CharacterCasing = CharacterCasing.Normal;
            txtStatus.Depth = 0;
            txtStatus.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtStatus.HideSelection = true;
            txtStatus.Hint = "Status do Ep";
            txtStatus.LeadingIcon = null;
            txtStatus.Location = new Point(660, 20);
            txtStatus.MaxLength = 32767;
            txtStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtStatus.Name = "txtStatus";
            txtStatus.PasswordChar = '\0';
            txtStatus.PrefixSuffixText = null;
            txtStatus.ReadOnly = false;
            txtStatus.RightToLeft = RightToLeft.No;
            txtStatus.SelectedText = "";
            txtStatus.SelectionLength = 0;
            txtStatus.SelectionStart = 0;
            txtStatus.ShortcutsEnabled = true;
            txtStatus.Size = new Size(210, 48);
            txtStatus.TabIndex = 9;
            txtStatus.TabStop = false;
            txtStatus.TextAlign = HorizontalAlignment.Left;
            txtStatus.TrailingIcon = null;
            txtStatus.UseSystemPasswordChar = false;
            // 
            // txtDescricao
            // 
            txtDescricao.AnimateReadOnly = false;
            txtDescricao.AutoCompleteMode = AutoCompleteMode.None;
            txtDescricao.AutoCompleteSource = AutoCompleteSource.None;
            txtDescricao.BackgroundImageLayout = ImageLayout.None;
            txtDescricao.CharacterCasing = CharacterCasing.Normal;
            txtDescricao.Depth = 0;
            txtDescricao.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDescricao.HideSelection = true;
            txtDescricao.Hint = "Descrição";
            txtDescricao.LeadingIcon = null;
            txtDescricao.Location = new Point(415, 80);
            txtDescricao.MaxLength = 32767;
            txtDescricao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.PasswordChar = '\0';
            txtDescricao.PrefixSuffixText = null;
            txtDescricao.ReadOnly = false;
            txtDescricao.RightToLeft = RightToLeft.No;
            txtDescricao.SelectedText = "";
            txtDescricao.SelectionLength = 0;
            txtDescricao.SelectionStart = 0;
            txtDescricao.ShortcutsEnabled = true;
            txtDescricao.Size = new Size(455, 48);
            txtDescricao.TabIndex = 10;
            txtDescricao.TabStop = false;
            txtDescricao.TextAlign = HorizontalAlignment.Left;
            txtDescricao.TrailingIcon = null;
            txtDescricao.UseSystemPasswordChar = false;
            // 
            // cmbMembro
            // 
            cmbMembro.AutoResize = false;
            cmbMembro.BackColor = Color.FromArgb(255, 255, 255);
            cmbMembro.Depth = 0;
            cmbMembro.DrawMode = DrawMode.OwnerDrawVariable;
            cmbMembro.DropDownHeight = 174;
            cmbMembro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMembro.DropDownWidth = 121;
            cmbMembro.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbMembro.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbMembro.Hint = "Membro da Equipe";
            cmbMembro.IntegralHeight = false;
            cmbMembro.ItemHeight = 43;
            cmbMembro.Location = new Point(30, 155);
            cmbMembro.MaxDropDownItems = 4;
            cmbMembro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbMembro.Name = "cmbMembro";
            cmbMembro.Size = new Size(235, 49);
            cmbMembro.StartIndex = 0;
            cmbMembro.TabIndex = 11;
            // 
            // txtFuncao
            // 
            txtFuncao.AnimateReadOnly = false;
            txtFuncao.AutoCompleteMode = AutoCompleteMode.None;
            txtFuncao.AutoCompleteSource = AutoCompleteSource.None;
            txtFuncao.BackgroundImageLayout = ImageLayout.None;
            txtFuncao.CharacterCasing = CharacterCasing.Normal;
            txtFuncao.Depth = 0;
            txtFuncao.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFuncao.HideSelection = true;
            txtFuncao.Hint = "Função (ex: Host)";
            txtFuncao.LeadingIcon = null;
            txtFuncao.Location = new Point(30, 212);
            txtFuncao.MaxLength = 32767;
            txtFuncao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtFuncao.Name = "txtFuncao";
            txtFuncao.PasswordChar = '\0';
            txtFuncao.PrefixSuffixText = null;
            txtFuncao.ReadOnly = false;
            txtFuncao.RightToLeft = RightToLeft.No;
            txtFuncao.SelectedText = "";
            txtFuncao.SelectionLength = 0;
            txtFuncao.SelectionStart = 0;
            txtFuncao.ShortcutsEnabled = true;
            txtFuncao.Size = new Size(235, 48);
            txtFuncao.TabIndex = 12;
            txtFuncao.TabStop = false;
            txtFuncao.TextAlign = HorizontalAlignment.Left;
            txtFuncao.TrailingIcon = null;
            txtFuncao.UseSystemPasswordChar = false;
            // 
            // btnAddMembro
            // 
            btnAddMembro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddMembro.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAddMembro.Depth = 0;
            btnAddMembro.HighEmphasis = true;
            btnAddMembro.Icon = null;
            btnAddMembro.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAddMembro.Location = new Point(291, 218);
            btnAddMembro.Margin = new Padding(4, 6, 4, 6);
            btnAddMembro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAddMembro.Name = "btnAddMembro";
            btnAddMembro.NoAccentTextColor = Color.Empty;
            btnAddMembro.Size = new Size(129, 36);
            btnAddMembro.TabIndex = 13;
            btnAddMembro.Text = "+ Add Membro";
            btnAddMembro.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAddMembro.UseAccentColor = false;
            btnAddMembro.UseVisualStyleBackColor = true;
            btnAddMembro.Click += btnAddMembro_Click;
            // 
            // btnEditarMembro
            // 
            btnEditarMembro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditarMembro.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEditarMembro.Depth = 0;
            btnEditarMembro.HighEmphasis = true;
            btnEditarMembro.Icon = null;
            btnEditarMembro.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnEditarMembro.Location = new Point(129, 470);
            btnEditarMembro.Margin = new Padding(4, 6, 4, 6);
            btnEditarMembro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnEditarMembro.Name = "btnEditarMembro";
            btnEditarMembro.NoAccentTextColor = Color.Empty;
            btnEditarMembro.Size = new Size(71, 36);
            btnEditarMembro.TabIndex = 15;
            btnEditarMembro.Text = "Editar";
            btnEditarMembro.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnEditarMembro.UseAccentColor = false;
            btnEditarMembro.UseVisualStyleBackColor = true;
            btnEditarMembro.Click += btnEditarMembro_Click;
            // 
            // btnRemoverMembro
            // 
            btnRemoverMembro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverMembro.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverMembro.Depth = 0;
            btnRemoverMembro.HighEmphasis = true;
            btnRemoverMembro.Icon = null;
            btnRemoverMembro.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverMembro.Location = new Point(255, 470);
            btnRemoverMembro.Margin = new Padding(4, 6, 4, 6);
            btnRemoverMembro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverMembro.Name = "btnRemoverMembro";
            btnRemoverMembro.NoAccentTextColor = Color.Empty;
            btnRemoverMembro.Size = new Size(89, 36);
            btnRemoverMembro.TabIndex = 16;
            btnRemoverMembro.Text = "Remover";
            btnRemoverMembro.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnRemoverMembro.UseAccentColor = false;
            btnRemoverMembro.UseVisualStyleBackColor = true;
            btnRemoverMembro.Click += btnRemoverMembro_Click;
            // 
            // dgvEquipe
            // 
            dgvEquipe.AllowUserToAddRows = false;
            dgvEquipe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipe.Location = new Point(30, 272);
            dgvEquipe.Name = "dgvEquipe";
            dgvEquipe.ReadOnly = true;
            dgvEquipe.RowHeadersVisible = false;
            dgvEquipe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipe.Size = new Size(390, 190);
            dgvEquipe.TabIndex = 14;
            dgvEquipe.CellDoubleClick += dgvEquipe_CellDoubleClick;
            // 
            // cmbConvidado
            // 
            cmbConvidado.AutoResize = false;
            cmbConvidado.BackColor = Color.FromArgb(255, 255, 255);
            cmbConvidado.Depth = 0;
            cmbConvidado.DrawMode = DrawMode.OwnerDrawVariable;
            cmbConvidado.DropDownHeight = 174;
            cmbConvidado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConvidado.DropDownWidth = 121;
            cmbConvidado.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbConvidado.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbConvidado.Hint = "Convidado";
            cmbConvidado.IntegralHeight = false;
            cmbConvidado.ItemHeight = 43;
            cmbConvidado.Location = new Point(460, 155);
            cmbConvidado.MaxDropDownItems = 4;
            cmbConvidado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbConvidado.Name = "cmbConvidado";
            cmbConvidado.Size = new Size(235, 49);
            cmbConvidado.StartIndex = 0;
            cmbConvidado.TabIndex = 17;
            // 
            // txtStatusConvidado
            // 
            txtStatusConvidado.AnimateReadOnly = false;
            txtStatusConvidado.AutoCompleteMode = AutoCompleteMode.None;
            txtStatusConvidado.AutoCompleteSource = AutoCompleteSource.None;
            txtStatusConvidado.BackgroundImageLayout = ImageLayout.None;
            txtStatusConvidado.CharacterCasing = CharacterCasing.Normal;
            txtStatusConvidado.Depth = 0;
            txtStatusConvidado.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtStatusConvidado.HideSelection = true;
            txtStatusConvidado.Hint = "Status (ex: Confirmado)";
            txtStatusConvidado.LeadingIcon = null;
            txtStatusConvidado.Location = new Point(460, 212);
            txtStatusConvidado.MaxLength = 32767;
            txtStatusConvidado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtStatusConvidado.Name = "txtStatusConvidado";
            txtStatusConvidado.PasswordChar = '\0';
            txtStatusConvidado.PrefixSuffixText = null;
            txtStatusConvidado.ReadOnly = false;
            txtStatusConvidado.RightToLeft = RightToLeft.No;
            txtStatusConvidado.SelectedText = "";
            txtStatusConvidado.SelectionLength = 0;
            txtStatusConvidado.SelectionStart = 0;
            txtStatusConvidado.ShortcutsEnabled = true;
            txtStatusConvidado.Size = new Size(235, 48);
            txtStatusConvidado.TabIndex = 18;
            txtStatusConvidado.TabStop = false;
            txtStatusConvidado.TextAlign = HorizontalAlignment.Left;
            txtStatusConvidado.TrailingIcon = null;
            txtStatusConvidado.UseSystemPasswordChar = false;
            // 
            // btnAddConvidado
            // 
            btnAddConvidado.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddConvidado.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAddConvidado.Depth = 0;
            btnAddConvidado.HighEmphasis = true;
            btnAddConvidado.Icon = null;
            btnAddConvidado.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAddConvidado.Location = new Point(705, 218);
            btnAddConvidado.Margin = new Padding(4, 6, 4, 6);
            btnAddConvidado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAddConvidado.Name = "btnAddConvidado";
            btnAddConvidado.NoAccentTextColor = Color.Empty;
            btnAddConvidado.Size = new Size(149, 36);
            btnAddConvidado.TabIndex = 19;
            btnAddConvidado.Text = "+ Add Convidado";
            btnAddConvidado.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAddConvidado.UseAccentColor = false;
            btnAddConvidado.UseVisualStyleBackColor = true;
            btnAddConvidado.Click += btnAddConvidado_Click;
            // 
            // btnEditarConvidado
            // 
            btnEditarConvidado.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEditarConvidado.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEditarConvidado.Depth = 0;
            btnEditarConvidado.HighEmphasis = true;
            btnEditarConvidado.Icon = null;
            btnEditarConvidado.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnEditarConvidado.Location = new Point(579, 470);
            btnEditarConvidado.Margin = new Padding(4, 6, 4, 6);
            btnEditarConvidado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnEditarConvidado.Name = "btnEditarConvidado";
            btnEditarConvidado.NoAccentTextColor = Color.Empty;
            btnEditarConvidado.Size = new Size(71, 36);
            btnEditarConvidado.TabIndex = 21;
            btnEditarConvidado.Text = "Editar";
            btnEditarConvidado.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnEditarConvidado.UseAccentColor = false;
            btnEditarConvidado.UseVisualStyleBackColor = true;
            btnEditarConvidado.Click += btnEditarConvidado_Click;
            // 
            // btnRemoverConvidado
            // 
            btnRemoverConvidado.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverConvidado.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverConvidado.Depth = 0;
            btnRemoverConvidado.HighEmphasis = true;
            btnRemoverConvidado.Icon = null;
            btnRemoverConvidado.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverConvidado.Location = new Point(705, 470);
            btnRemoverConvidado.Margin = new Padding(4, 6, 4, 6);
            btnRemoverConvidado.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverConvidado.Name = "btnRemoverConvidado";
            btnRemoverConvidado.NoAccentTextColor = Color.Empty;
            btnRemoverConvidado.Size = new Size(89, 36);
            btnRemoverConvidado.TabIndex = 22;
            btnRemoverConvidado.Text = "Remover";
            btnRemoverConvidado.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnRemoverConvidado.UseAccentColor = false;
            btnRemoverConvidado.UseVisualStyleBackColor = true;
            btnRemoverConvidado.Click += btnRemoverConvidado_Click;
            // 
            // dgvConvidado
            // 
            dgvConvidado.AllowUserToAddRows = false;
            dgvConvidado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConvidado.Location = new Point(460, 272);
            dgvConvidado.Name = "dgvConvidado";
            dgvConvidado.ReadOnly = true;
            dgvConvidado.RowHeadersVisible = false;
            dgvConvidado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConvidado.Size = new Size(410, 190);
            dgvConvidado.TabIndex = 20;
            dgvConvidado.CellDoubleClick += dgvConvidado_CellDoubleClick;
            // 
            // CadastroEpisodio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            ClientSize = new Size(920, 620);
            Location = new Point(0, 0);
            Name = "CadastroEpisodio";
            Text = "CadastroEpisodio";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipe).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvConvidado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroEpisodio;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTitulo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtFormato;
        private DateTimePicker dtpDataGravacao;
        private Label lblDataGravacao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtStatus;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDescricao;
        private ReaLTaiizor.Controls.MaterialComboBox cmbMembro;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtFuncao;
        private ReaLTaiizor.Controls.MaterialButton btnAddMembro;
        private ReaLTaiizor.Controls.MaterialButton btnEditarMembro;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverMembro;
        private DataGridView dgvEquipe;
        private ReaLTaiizor.Controls.MaterialComboBox cmbConvidado;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtStatusConvidado;
        private ReaLTaiizor.Controls.MaterialButton btnAddConvidado;
        private ReaLTaiizor.Controls.MaterialButton btnEditarConvidado;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverConvidado;
        private DataGridView dgvConvidado;
    }
}