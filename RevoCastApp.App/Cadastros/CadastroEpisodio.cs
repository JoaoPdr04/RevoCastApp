using AutoMapper;
using RevoCastApp.App.Base;
using RevoCastApp.App.Models;
using RevoCastApp.Domain.Entities;
using RevoCastApp.Service.Base;
using RevoCastApp.Service.Validators;

namespace RevoCastApp.App.Cadastros
{
    public partial class CadastroEpisodio : CadastroBase
    {
        private readonly IBaseService<Episodio> _episodioService;
        private readonly IBaseService<Membro> _membroService;
        private readonly IBaseService<Convidado> _convidadoService;
        private readonly IMapper _mapper;

        private List<EpisodioViewModel>? episodios;
        private List<EquipeEpisodio> _equipeTemp = new();
        private List<ParticipacaoConvidado> _participacoesTemp = new();

        public CadastroEpisodio(
            IBaseService<Episodio> episodioService,
            IBaseService<Membro> membroService,
            IBaseService<Convidado> convidadoService,
            IMapper mapper)
        {
            _episodioService = episodioService;
            _membroService = membroService;
            _convidadoService = convidadoService;
            _mapper = mapper;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            cmbMembro.DataSource = _membroService.Get().ToList();
            cmbMembro.DisplayMember = "nome";
            cmbMembro.ValueMember = "Id";
            cmbMembro.SelectedIndex = -1;

            cmbConvidado.DataSource = _convidadoService.Get().ToList();
            cmbConvidado.DisplayMember = "nome";
            cmbConvidado.ValueMember = "Id";
            cmbConvidado.SelectedIndex = -1;
        }

        // --- CONTROLE DA EQUIPE EM MEMÓRIA ---

        private void btnAddMembro_Click(object sender, EventArgs e)
        {
            if (cmbMembro.SelectedItem is not Membro membroSelecionado)
            {
                MessageBox.Show("Selecione um membro.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFuncao.Text))
            {
                MessageBox.Show("Informe a função do membro.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_equipeTemp.Any(x => x.membro.Id == membroSelecionado.Id))
            {
                MessageBox.Show("Este membro já está na equipe deste episódio.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _equipeTemp.Add(new EquipeEpisodio
            {
                membro = membroSelecionado,
                funcao = txtFuncao.Text
            });

            AtualizaGridEquipe();
            cmbMembro.SelectedIndex = -1;
            txtFuncao.Clear();
        }

        private void AtualizaGridEquipe()
        {
            var viewModel = _mapper.Map<List<EquipeEpisodioViewModel>>(_equipeTemp);
            dgvEquipe.DataSource = null;
            dgvEquipe.DataSource = viewModel;
            if (dgvEquipe.Columns["Id"] != null) dgvEquipe.Columns["Id"].Visible = false;
            dgvEquipe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipe.ClearSelection();
        }

        private void dgvEquipe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _equipeTemp.Count)
            {
                _equipeTemp.RemoveAt(e.RowIndex);
                AtualizaGridEquipe();
            }
        }

        // --- CONTROLE DOS CONVIDADOS EM MEMÓRIA ---

        private void btnAddConvidado_Click(object sender, EventArgs e)
        {
            if (cmbConvidado.SelectedItem is not Convidado convidadoSelecionado)
            {
                MessageBox.Show("Selecione um convidado.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStatusConvidado.Text))
            {
                MessageBox.Show("Informe o status do convidado.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_participacoesTemp.Any(x => x.convidado.Id == convidadoSelecionado.Id))
            {
                MessageBox.Show("Este convidado já foi adicionado a este episódio.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _participacoesTemp.Add(new ParticipacaoConvidado
            {
                convidado = convidadoSelecionado,
                status = txtStatusConvidado.Text
            });

            AtualizaGridConvidados();
            cmbConvidado.SelectedIndex = -1;
            txtStatusConvidado.Clear();
        }

        private void AtualizaGridConvidados()
        {
            var viewModel = _mapper.Map<List<ParticipacaoConvidadoViewModel>>(_participacoesTemp);
            dgvConvidado.DataSource = null;
            dgvConvidado.DataSource = viewModel;
            if (dgvConvidado.Columns["Id"] != null) dgvConvidado.Columns["Id"].Visible = false; 
            dgvConvidado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConvidado.ClearSelection();
        }

        private void dgvConvidado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _participacoesTemp.Count)
            {
                _participacoesTemp.RemoveAt(e.RowIndex);
                AtualizaGridConvidados();
            }
        }

        // --- OPERAÇÕES CRUD DO EPISÓDIO ---

        private void PreencheObjeto(Episodio episodio)
        {
            int.TryParse(txtNumeroEpisodio.Text, out int numeroEp);
            episodio.numero_ep = numeroEp;
            episodio.titulo = txtTitulo.Text;
            episodio.descricao = txtDescricao.Text;
            episodio.formato = txtFormato.Text;
            episodio.status = txtStatus.Text;

            episodio.data_gravacao = DateTime.SpecifyKind(dtpDataGravacao.Value.Date, DateTimeKind.Utc);

            episodio.EquipeEpisodios.Clear();
            foreach (var item in _equipeTemp)
            {
                _episodioService.AttachObject(item.membro);
                episodio.EquipeEpisodios.Add(new EquipeEpisodio
                {
                    episodio = episodio,
                    membro = item.membro,
                    funcao = item.funcao
                });
            }

            // Sincroniza Participacoes anexando cada Convidado existente
            episodio.Participacoes ??= new List<ParticipacaoConvidado>();
            episodio.Participacoes.Clear();
            foreach (var item in _participacoesTemp)
            {
                _episodioService.AttachObject(item.convidado);
                episodio.Participacoes.Add(new ParticipacaoConvidado
                {
                    episodio = episodio,
                    convidado = item.convidado,
                    status = item.status
                });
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
                        var episodio = _episodioService.GetById(id, new[] { "EquipeEpisodios", "Participacoes" });
                        PreencheObjeto(episodio);
                        _episodioService.Update<EpisodioValidator>(episodio);
                        MessageBox.Show("Episódio atualizado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var episodio = new Episodio();
                    PreencheObjeto(episodio);
                    _episodioService.Add<EpisodioValidator>(episodio);
                    MessageBox.Show("Episódio salvo com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpaTelaCompleta();
                CarregaGrid();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpaTelaCompleta()
        {
            LimpaCampos();
            _equipeTemp.Clear();
            _participacoesTemp.Clear();
            AtualizaGridEquipe();
            AtualizaGridConvidados();
            cmbMembro.SelectedIndex = -1;
            cmbConvidado.SelectedIndex = -1;
        }

        protected override void Excluir(int id)
        {
            try
            {
                _episodioService.Delete(id);
                MessageBox.Show("Episódio deletado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _episodioService.Get(new[] { "EquipeEpisodios.membro", "Participacoes.convidado" }).ToList();
            episodios = _mapper.Map<List<EpisodioViewModel>>(listaBanco);

            dataGridViewConsulta.DataSource = episodios;

            // 1. Permite quebra de linha nas células e ajusta a altura da linha automaticamente
            dataGridViewConsulta.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewConsulta.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // 2. Melhora os títulos e distribui o espaço de forma inteligente (sem cortar Equipe/Convidados)
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridViewConsulta.Columns["Id"] != null)
                dataGridViewConsulta.Columns["Id"].Visible = false; // Esconde o Id interno para sobrar mais espaço

            if (dataGridViewConsulta.Columns["numero_ep"] != null)
            {
                dataGridViewConsulta.Columns["numero_ep"].HeaderText = "Nº";
                dataGridViewConsulta.Columns["numero_ep"].FillWeight = 35;
            }

            if (dataGridViewConsulta.Columns["titulo"] != null)
            {
                dataGridViewConsulta.Columns["titulo"].HeaderText = "Título";
                dataGridViewConsulta.Columns["titulo"].FillWeight = 90;
            }

            if (dataGridViewConsulta.Columns["descricao"] != null)
            {
                dataGridViewConsulta.Columns["descricao"].HeaderText = "Descrição";
                dataGridViewConsulta.Columns["descricao"].FillWeight = 110;
            }

            if (dataGridViewConsulta.Columns["formato"] != null)
            {
                dataGridViewConsulta.Columns["formato"].HeaderText = "Formato";
                dataGridViewConsulta.Columns["formato"].FillWeight = 65;
            }

            if (dataGridViewConsulta.Columns["data_gravacao"] != null)
            {
                dataGridViewConsulta.Columns["data_gravacao"].HeaderText = "Gravação";
                dataGridViewConsulta.Columns["data_gravacao"].FillWeight = 70;
            }

            if (dataGridViewConsulta.Columns["status"] != null)
            {
                dataGridViewConsulta.Columns["status"].HeaderText = "Status";
                dataGridViewConsulta.Columns["status"].FillWeight = 75;
            }

            if (dataGridViewConsulta.Columns["Equipe"] != null)
                dataGridViewConsulta.Columns["Equipe"].FillWeight = 150; // Bem largo para caber nome + função

            if (dataGridViewConsulta.Columns["Convidados"] != null)
                dataGridViewConsulta.Columns["Convidados"].FillWeight = 140; // Bem largo para caber nome + status

            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            if (linha == null || !int.TryParse(linha.Cells["Id"].Value?.ToString(), out int id))
                return;

            var episodioCompleto = _episodioService.GetById(id, new[] { "EquipeEpisodios.membro", "Participacoes.convidado" });

            txtId.Text = episodioCompleto.Id.ToString();
            txtNumeroEpisodio.Text = episodioCompleto.numero_ep.ToString();
            txtTitulo.Text = episodioCompleto.titulo;
            txtDescricao.Text = episodioCompleto.descricao;
            txtFormato.Text = episodioCompleto.formato;
            txtStatus.Text = episodioCompleto.status;
            dtpDataGravacao.Value = episodioCompleto.data_gravacao.ToLocalTime();

            _equipeTemp = episodioCompleto.EquipeEpisodios?.ToList() ?? new();
            _participacoesTemp = episodioCompleto.Participacoes?.ToList() ?? new();

            AtualizaGridEquipe();
            AtualizaGridConvidados();
        }
        // --- EDITAR E REMOVER MEMBRO ---

        private void btnEditarMembro_Click(object sender, EventArgs e)
        {
            if (dgvEquipe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um membro na lista para editar.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvEquipe.SelectedRows[0].Index;
            var item = _equipeTemp[index];

            cmbMembro.SelectedValue = item.membro.Id;
            txtFuncao.Text = item.funcao;

            _equipeTemp.RemoveAt(index);
            AtualizaGridEquipe();
            txtFuncao.Focus();
        }

        private void btnRemoverMembro_Click(object sender, EventArgs e)
        {
            if (dgvEquipe.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um membro na lista para remover.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvEquipe.SelectedRows[0].Index;
            _equipeTemp.RemoveAt(index);
            AtualizaGridEquipe();
        }

        // --- EDITAR E REMOVER CONVIDADO ---

        private void btnEditarConvidado_Click(object sender, EventArgs e)
        {
            if (dgvConvidado.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um convidado na lista para editar.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvConvidado.SelectedRows[0].Index;
            var item = _participacoesTemp[index];

            cmbConvidado.SelectedValue = item.convidado.Id;
            txtStatusConvidado.Text = item.status;

            _participacoesTemp.RemoveAt(index);
            AtualizaGridConvidados();
            txtStatusConvidado.Focus();
        }

        private void btnRemoverConvidado_Click(object sender, EventArgs e)
        {
            if (dgvConvidado.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um convidado na lista para remover.", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvConvidado.SelectedRows[0].Index;
            _participacoesTemp.RemoveAt(index);
            AtualizaGridConvidados();
        }
    }
}