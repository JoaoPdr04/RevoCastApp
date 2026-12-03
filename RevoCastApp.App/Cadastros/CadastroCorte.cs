using AutoMapper;
using RevoCastApp.App.Base;
using RevoCastApp.App.Models;
using RevoCastApp.Domain.Entities;
using RevoCastApp.Service.Base;
using RevoCastApp.Service.Validators;

namespace RevoCastApp.App.Cadastros
{
    public partial class CadastroCorte : CadastroBase
    {
        private readonly IBaseService<Corte> _corteService;
        private readonly IBaseService<Episodio> _episodioService;
        private readonly IBaseService<Membro> _membroService;
        private readonly IMapper _mapper;
        private List<CorteViewModel>? cortes;

        public CadastroCorte(
            IBaseService<Corte> corteService,
            IBaseService<Episodio> episodioService,
            IBaseService<Membro> membroService,
            IMapper mapper)
        {
            _corteService = corteService;
            _episodioService = episodioService;
            _membroService = membroService;
            _mapper = mapper;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            var episodios = _episodioService.Get().ToList();
            cmbEpisodio.DataSource = episodios;
            cmbEpisodio.ValueMember = "Id";
            cmbEpisodio.FormattingEnabled = true;
            cmbEpisodio.Format += (s, e) =>
            {
                if (e.ListItem is Episodio ep)
                    e.Value = $"Ep. {ep.numero_ep} - {ep.titulo}";
            };
            cmbEpisodio.SelectedIndex = -1;

            var membros = _membroService.Get().ToList();
            cmbMembro.DataSource = membros;
            cmbMembro.DisplayMember = "nome";
            cmbMembro.ValueMember = "Id";
            cmbMembro.SelectedIndex = -1;
        }

        private void PreencheObjeto(Corte corte)
        {
            corte.titulo = txtTitulo.Text;
            corte.status = txtStatus.Text;

            if (cmbEpisodio.SelectedItem is Episodio epSelecionado)
            {
                _corteService.AttachObject(epSelecionado);
                corte.episodio = epSelecionado;
            }
            else
            {
                corte.episodio = null!;
            }

            if (cmbMembro.SelectedItem is Membro membroSelecionado)
            {
                _corteService.AttachObject(membroSelecionado);
                corte.membro = membroSelecionado;
            }
            else
            {
                corte.membro = null!;
            }
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var corte = _corteService.GetById(id, new[] { "episodio", "membro" });
                        PreencheObjeto(corte);
                        _corteService.Update<CorteValidator>(corte);
                        MessageBox.Show("Corte atualizado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var corte = new Corte();
                    PreencheObjeto(corte);
                    _corteService.Add<CorteValidator>(corte);
                    MessageBox.Show("Corte salvo com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpaCampos();
                cmbEpisodio.SelectedIndex = -1;
                cmbMembro.SelectedIndex = -1;
                CarregaGrid();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Excluir(int id)
        {
            try
            {
                _corteService.Delete(id);
                MessageBox.Show("Corte deletado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _corteService.Get(new[] { "episodio", "membro" }).ToList();
            cortes = _mapper.Map<List<CorteViewModel>>(listaBanco);
            dataGridViewConsulta.DataSource = cortes;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridViewConsulta.Columns["Id"] != null)
                dataGridViewConsulta.Columns["Id"].Visible = false;
            if (dataGridViewConsulta.Columns["EpisodioId"] != null)
                dataGridViewConsulta.Columns["EpisodioId"].Visible = false;
            if (dataGridViewConsulta.Columns["MembroId"] != null)
                dataGridViewConsulta.Columns["MembroId"].Visible = false;

            if (dataGridViewConsulta.Columns["titulo"] != null)
                dataGridViewConsulta.Columns["titulo"].HeaderText = "Título do Corte";
            if (dataGridViewConsulta.Columns["status"] != null)
                dataGridViewConsulta.Columns["status"].HeaderText = "Status";
            if (dataGridViewConsulta.Columns["Episodio"] != null)
                dataGridViewConsulta.Columns["Episodio"].HeaderText = "Episódio";
            if (dataGridViewConsulta.Columns["Membro"] != null)
                dataGridViewConsulta.Columns["Membro"].HeaderText = "Responsável";

            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtTitulo.Text = linha.Cells["titulo"].Value?.ToString();
            txtStatus.Text = linha.Cells["status"].Value?.ToString();

            if (int.TryParse(linha.Cells["EpisodioId"].Value?.ToString(), out int epId))
                cmbEpisodio.SelectedValue = epId;

            if (int.TryParse(linha.Cells["MembroId"].Value?.ToString(), out int membroId))
                cmbMembro.SelectedValue = membroId;
        }
    }
}