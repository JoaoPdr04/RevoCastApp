using AutoMapper;
using RevoCastApp.App.Base;
using RevoCastApp.App.Models;
using RevoCastApp.Domain.Entities;
using RevoCastApp.Service.Base;
using RevoCastApp.Service.Validators;

namespace RevoCastApp.App.Cadastros
{
    public partial class CadastroTarefa : CadastroBase
    {
        private readonly IBaseService<Tarefa> _tarefaService;
        private readonly IBaseService<Episodio> _episodioService;
        private readonly IBaseService<EtapaProducao> _etapaService;
        private readonly IBaseService<Membro> _membroService;
        private readonly IMapper _mapper;
        private List<TarefaViewModel>? tarefas;

        public CadastroTarefa(
            IBaseService<Tarefa> tarefaService,
            IBaseService<Episodio> episodioService,
            IBaseService<EtapaProducao> etapaService,
            IBaseService<Membro> membroService,
            IMapper mapper)
        {
            _tarefaService = tarefaService;
            _episodioService = episodioService;
            _etapaService = etapaService;
            _membroService = membroService;
            _mapper = mapper;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cmbEpisodio.DataSource = _episodioService.Get().ToList();
            cmbEpisodio.ValueMember = "Id";
            cmbEpisodio.FormattingEnabled = true;
            cmbEpisodio.Format += (s, e) =>
            {
                if (e.ListItem is Episodio ep)
                    e.Value = $"Ep. {ep.numero_ep} - {ep.titulo}";
            };
            cmbEpisodio.SelectedIndex = -1;

            cmbEtapa.DataSource = _etapaService.Get().ToList();
            cmbEtapa.DisplayMember = "nome";
            cmbEtapa.ValueMember = "Id";
            cmbEtapa.SelectedIndex = -1;

            cmbMembro.DataSource = _membroService.Get().ToList();
            cmbMembro.DisplayMember = "nome";
            cmbMembro.ValueMember = "Id";
            cmbMembro.SelectedIndex = -1;
        }

        private void PreencheObjeto(Tarefa tarefa)
        {
            tarefa.descricao = txtDescricao.Text;
            tarefa.status = txtStatus.Text;
            tarefa.prazo = DateTime.SpecifyKind(dtpPrazo.Value.Date, DateTimeKind.Utc);

            tarefa.data_conclusao = dtpDataConclusao.Checked
                ? DateTime.SpecifyKind(dtpDataConclusao.Value.Date, DateTimeKind.Utc)
                : null;

            if (cmbEpisodio.SelectedItem is Episodio epSelecionado)
            {
                _tarefaService.AttachObject(epSelecionado);
                tarefa.episodio = epSelecionado;
            }
            else
            {
                tarefa.episodio = null!;
            }

            if (cmbEtapa.SelectedItem is EtapaProducao etapaSelecionada)
            {
                _tarefaService.AttachObject(etapaSelecionada);
                tarefa.etapa = etapaSelecionada;
            }
            else
            {
                tarefa.etapa = null!;
            }

            if (cmbMembro.SelectedItem is Membro membroSelecionado)
            {
                _tarefaService.AttachObject(membroSelecionado);
                tarefa.membro = membroSelecionado;
            }
            else
            {
                tarefa.membro = null!;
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
                        var tarefa = _tarefaService.GetById(id, new[] { "episodio", "etapa", "membro" });
                        PreencheObjeto(tarefa);
                        _tarefaService.Update<TarefaValidator>(tarefa);
                        MessageBox.Show("Tarefa atualizada com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var tarefa = new Tarefa();
                    PreencheObjeto(tarefa);
                    _tarefaService.Add<TarefaValidator>(tarefa);
                    MessageBox.Show("Tarefa salva com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpaCampos();
                cmbEpisodio.SelectedIndex = -1;
                cmbEtapa.SelectedIndex = -1;
                cmbMembro.SelectedIndex = -1;
                dtpPrazo.Value = DateTime.Today;
                dtpDataConclusao.Value = DateTime.Today;
                dtpDataConclusao.Checked = false;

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
                _tarefaService.Delete(id);
                MessageBox.Show("Tarefa deletada com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _tarefaService.Get(new[] { "episodio", "etapa", "membro" }).ToList();
            tarefas = _mapper.Map<List<TarefaViewModel>>(listaBanco);
            dataGridViewConsulta.DataSource = tarefas;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridViewConsulta.Columns["Id"] != null)
                dataGridViewConsulta.Columns["Id"].Visible = false;
            if (dataGridViewConsulta.Columns["EpisodioId"] != null)
                dataGridViewConsulta.Columns["EpisodioId"].Visible = false;
            if (dataGridViewConsulta.Columns["EtapaId"] != null)
                dataGridViewConsulta.Columns["EtapaId"].Visible = false;
            if (dataGridViewConsulta.Columns["MembroId"] != null)
                dataGridViewConsulta.Columns["MembroId"].Visible = false;

            if (dataGridViewConsulta.Columns["descricao"] != null)
                dataGridViewConsulta.Columns["descricao"].HeaderText = "Tarefa";
            if (dataGridViewConsulta.Columns["Episodio"] != null)
                dataGridViewConsulta.Columns["Episodio"].HeaderText = "Episódio";
            if (dataGridViewConsulta.Columns["Etapa"] != null)
                dataGridViewConsulta.Columns["Etapa"].HeaderText = "Etapa";
            if (dataGridViewConsulta.Columns["Membro"] != null)
                dataGridViewConsulta.Columns["Membro"].HeaderText = "Responsável";
            if (dataGridViewConsulta.Columns["prazo"] != null)
                dataGridViewConsulta.Columns["prazo"].HeaderText = "Prazo";
            if (dataGridViewConsulta.Columns["status"] != null)
                dataGridViewConsulta.Columns["status"].HeaderText = "Status";
            if (dataGridViewConsulta.Columns["data_conclusao"] != null)
                dataGridViewConsulta.Columns["data_conclusao"].HeaderText = "Conclusão";

            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null) return;

            txtId.Text = linha.Cells["Id"].Value?.ToString();
            txtDescricao.Text = linha.Cells["descricao"].Value?.ToString();
            txtStatus.Text = linha.Cells["status"].Value?.ToString();

            if (DateTime.TryParse(linha.Cells["prazo"].Value?.ToString(), out DateTime prazo))
                dtpPrazo.Value = prazo.ToLocalTime();

            if (DateTime.TryParse(linha.Cells["data_conclusao"].Value?.ToString(), out DateTime conclusao))
            {
                dtpDataConclusao.Value = conclusao.ToLocalTime();
                dtpDataConclusao.Checked = true;
            }
            else
            {
                dtpDataConclusao.Value = DateTime.Today;
                dtpDataConclusao.Checked = false;
            }

            if (int.TryParse(linha.Cells["EpisodioId"].Value?.ToString(), out int epId))
                cmbEpisodio.SelectedValue = epId;

            if (int.TryParse(linha.Cells["EtapaId"].Value?.ToString(), out int etapaId))
                cmbEtapa.SelectedValue = etapaId;

            if (int.TryParse(linha.Cells["MembroId"].Value?.ToString(), out int membroId))
                cmbMembro.SelectedValue = membroId;
        }
    }
}