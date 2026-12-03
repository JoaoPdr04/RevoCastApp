namespace RevoCastApp.App.Cadastros
{
    partial class CadastroMembro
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCurso = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtProntuario = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtProntuario);
            tabPageCadastro.Controls.Add(txtCurso);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtId);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtCurso, 0);
            tabPageCadastro.Controls.SetChildIndex(txtProntuario, 0);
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
            txtNome.Location = new Point(73, 84);
            txtNome.MaxLength = 32767;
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
            txtNome.Size = new Size(466, 48);
            txtNome.TabIndex = 4;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtCurso
            // 
            txtCurso.AnimateReadOnly = false;
            txtCurso.AutoCompleteMode = AutoCompleteMode.None;
            txtCurso.AutoCompleteSource = AutoCompleteSource.None;
            txtCurso.BackgroundImageLayout = ImageLayout.None;
            txtCurso.CharacterCasing = CharacterCasing.Normal;
            txtCurso.Depth = 0;
            txtCurso.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCurso.HideSelection = true;
            txtCurso.Hint = "Curso";
            txtCurso.LeadingIcon = null;
            txtCurso.Location = new Point(73, 141);
            txtCurso.MaxLength = 32767;
            txtCurso.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCurso.Name = "txtCurso";
            txtCurso.PasswordChar = '\0';
            txtCurso.PrefixSuffixText = null;
            txtCurso.ReadOnly = false;
            txtCurso.RightToLeft = RightToLeft.No;
            txtCurso.SelectedText = "";
            txtCurso.SelectionLength = 0;
            txtCurso.SelectionStart = 0;
            txtCurso.ShortcutsEnabled = true;
            txtCurso.Size = new Size(466, 48);
            txtCurso.TabIndex = 5;
            txtCurso.TabStop = false;
            txtCurso.TextAlign = HorizontalAlignment.Left;
            txtCurso.TrailingIcon = null;
            txtCurso.UseSystemPasswordChar = false;
            // 
            // txtProntuario
            // 
            txtProntuario.AnimateReadOnly = false;
            txtProntuario.AutoCompleteMode = AutoCompleteMode.None;
            txtProntuario.AutoCompleteSource = AutoCompleteSource.None;
            txtProntuario.BackgroundImageLayout = ImageLayout.None;
            txtProntuario.CharacterCasing = CharacterCasing.Normal;
            txtProntuario.Depth = 0;
            txtProntuario.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtProntuario.HideSelection = true;
            txtProntuario.Hint = "Prontuário (BIXXXXXXX)";
            txtProntuario.LeadingIcon = null;
            txtProntuario.Location = new Point(73, 197);
            txtProntuario.MaxLength = 32767;
            txtProntuario.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtProntuario.Name = "txtProntuario";
            txtProntuario.PasswordChar = '\0';
            txtProntuario.PrefixSuffixText = null;
            txtProntuario.ReadOnly = false;
            txtProntuario.RightToLeft = RightToLeft.No;
            txtProntuario.SelectedText = "";
            txtProntuario.SelectionLength = 0;
            txtProntuario.SelectionStart = 0;
            txtProntuario.ShortcutsEnabled = true;
            txtProntuario.Size = new Size(466, 48);
            txtProntuario.TabIndex = 6;
            txtProntuario.TabStop = false;
            txtProntuario.TextAlign = HorizontalAlignment.Left;
            txtProntuario.TrailingIcon = null;
            txtProntuario.UseSystemPasswordChar = false;
            // 
            // CadastroMembro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "CadastroMembro";
            Text = "CadastroMembro";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtId;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtProntuario;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCurso;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
    }
}