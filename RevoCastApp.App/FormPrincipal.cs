using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using RevoCastApp.App.Cadastros;
using RevoCastApp.Infra;

namespace RevoCastApp.App
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void ExibeFormulario<TForm>() where TForm : Form
        {
            var cad = ConfigureDI.ServicesProvider!.GetService<TForm>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
        }

        private void membrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroMembro = scope.ServiceProvider.GetRequiredService<CadastroMembro>();
            cadastroMembro.ShowDialog();
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroConvidado = scope.ServiceProvider.GetRequiredService<CadastroConvidado>();
            cadastroConvidado.ShowDialog();
        }

        private void etapaProduçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroEtapaProducao = scope.ServiceProvider.GetRequiredService<CadastroEtapaProducao>();
            cadastroEtapaProducao.ShowDialog();
        }

        private void episódioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroEpisodio = scope.ServiceProvider.GetRequiredService<CadastroEpisodio>();
            cadastroEpisodio.ShowDialog();
        }

        private void corteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroCorte = scope.ServiceProvider.GetRequiredService<CadastroCorte>();
            cadastroCorte.ShowDialog();
        }

        private void tarefaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = ConfigureDI.ServicesProvider.CreateScope();
            var cadastroTarefa = scope.ServiceProvider.GetRequiredService<CadastroTarefa>();
            cadastroTarefa.ShowDialog();
        }
    }
}
