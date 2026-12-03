using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace RevoCastApp.App.Base
{
    public partial class CadastroBase : MaterialForm
    {
        protected bool IsAlteracao = false;

        public CadastroBase()
        {
            InitializeComponent();
        }

        public void LimpaCampos()
        {
            IsAlteracao = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                {
                    textBox.Clear();
                }
                if (control is MaterialMaskedTextBox maskedTextBox)
                {
                    maskedTextBox.Clear();
                }
            }
        }

        protected virtual void CarregaRegistro(DataGridViewRow? linha)
        {
        }

        protected virtual void Salvar()
        {
        }

        protected virtual void Editar()
        {
            if (dataGridViewConsulta.SelectedRows.Count > 0)
            {
                IsAlteracao = true;
                var linha = dataGridViewConsulta.SelectedRows[0];
                CarregaRegistro(linha);
                tabControlCadastro.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Selecione algum registro!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected virtual void Excluir(int id)
        {
        }

        protected virtual void CarregaGrid()
        {
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 0;
            tabControlCadastro.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente cancelar?", "RevoCast", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
        }

        private void bntSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
            CarregaGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsulta.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Deseja realmente deletar?", "RevoCast", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = (int)dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value;
                    Excluir(id);
                    CarregaGrid();
                }
            }
            else
            {
                MessageBox.Show("Selecione algum registro!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            CarregaGrid();
        }

        private void dataGridViewConsulta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Editar();
        }

        private void tabControlCadastro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlCadastro.SelectedIndex == 1)
            {
                CarregaGrid();
                dataGridViewConsulta.ClearSelection();
            }
            else if (tabControlCadastro.SelectedIndex == 0 && !IsAlteracao)
            {
                LimpaCampos();
            }
        }
    }
}
