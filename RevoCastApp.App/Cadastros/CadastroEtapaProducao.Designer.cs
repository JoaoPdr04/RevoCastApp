namespace RevoCastApp.App.Cadastros
{
    partial class CadastroEtapaProducao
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
            txtId = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtEtapa = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtOrdem = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtOrdem);
            tabPageCadastro.Controls.Add(txtEtapa);
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Controls.SetChildIndex(btnCancelar, 0);
            tabPageCadastro.Controls.SetChildIndex(btnSalvar, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtEtapa, 0);
            tabPageCadastro.Controls.SetChildIndex(txtOrdem, 0);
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
            txtId.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtId.HideSelection = true;
            txtId.Hint = "Id";
            txtId.LeadingIcon = null;
            txtId.Location = new Point(73, 22);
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
            txtId.Size = new Size(71, 48);
            txtId.TabIndex = 3;
            txtId.TabStop = false;
            txtId.TextAlign = HorizontalAlignment.Right;
            txtId.TrailingIcon = null;
            txtId.UseSystemPasswordChar = false;
            // 
            // txtEtapa
            // 
            txtEtapa.AnimateReadOnly = false;
            txtEtapa.AutoCompleteMode = AutoCompleteMode.None;
            txtEtapa.AutoCompleteSource = AutoCompleteSource.None;
            txtEtapa.BackgroundImageLayout = ImageLayout.None;
            txtEtapa.CharacterCasing = CharacterCasing.Normal;
            txtEtapa.Depth = 0;
            txtEtapa.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEtapa.HideSelection = true;
            txtEtapa.Hint = "Etapa";
            txtEtapa.LeadingIcon = null;
            txtEtapa.Location = new Point(73, 84);
            txtEtapa.MaxLength = 32767;
            txtEtapa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtEtapa.Name = "txtEtapa";
            txtEtapa.PasswordChar = '\0';
            txtEtapa.PrefixSuffixText = null;
            txtEtapa.ReadOnly = false;
            txtEtapa.RightToLeft = RightToLeft.No;
            txtEtapa.SelectedText = "";
            txtEtapa.SelectionLength = 0;
            txtEtapa.SelectionStart = 0;
            txtEtapa.ShortcutsEnabled = true;
            txtEtapa.Size = new Size(250, 48);
            txtEtapa.TabIndex = 6;
            txtEtapa.TabStop = false;
            txtEtapa.TextAlign = HorizontalAlignment.Left;
            txtEtapa.TrailingIcon = null;
            txtEtapa.UseSystemPasswordChar = false;
            // 
            // txtOrdem
            // 
            txtOrdem.AnimateReadOnly = false;
            txtOrdem.AutoCompleteMode = AutoCompleteMode.None;
            txtOrdem.AutoCompleteSource = AutoCompleteSource.None;
            txtOrdem.BackgroundImageLayout = ImageLayout.None;
            txtOrdem.CharacterCasing = CharacterCasing.Normal;
            txtOrdem.Depth = 0;
            txtOrdem.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtOrdem.HideSelection = true;
            txtOrdem.Hint = "Ordem";
            txtOrdem.LeadingIcon = null;
            txtOrdem.Location = new Point(73, 141);
            txtOrdem.MaxLength = 32767;
            txtOrdem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtOrdem.Name = "txtOrdem";
            txtOrdem.PasswordChar = '\0';
            txtOrdem.PrefixSuffixText = null;
            txtOrdem.ReadOnly = false;
            txtOrdem.RightToLeft = RightToLeft.No;
            txtOrdem.SelectedText = "";
            txtOrdem.SelectionLength = 0;
            txtOrdem.SelectionStart = 0;
            txtOrdem.ShortcutsEnabled = true;
            txtOrdem.Size = new Size(250, 48);
            txtOrdem.TabIndex = 5;
            txtOrdem.TabStop = false;
            txtOrdem.TextAlign = HorizontalAlignment.Left;
            txtOrdem.TrailingIcon = null;
            txtOrdem.UseSystemPasswordChar = false;
            // 
            // CadastroEtapaProducao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroEtapaProducao";
            Text = "CadastroMembro";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtOrdem;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtEtapa;
    }
}