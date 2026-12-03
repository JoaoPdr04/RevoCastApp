using AutoMapper;
using RevoCastApp.App.Base;
using RevoCastApp.App.Models;
using RevoCastApp.App.Base;
using RevoCastApp.Domain.Entities;
using RevoCastApp.App.Models;
using RevoCastApp.Service.Base;
using RevoCastApp.Service.Validators;

namespace RevoCastApp.App.Cadastros
{
    public partial class CadastroEtapaProducao : CadastroBase
    {
        private readonly IBaseService<EtapaProducao> _etapaProducaoService;
        private readonly IMapper _mapper;
        private List<EtapaProducaoViewModel>? etapasProducao;

        public CadastroEtapaProducao(IBaseService<EtapaProducao> etapaProducaoService, IMapper mapper)
        {
            _etapaProducaoService = etapaProducaoService;
            _mapper = mapper;
            InitializeComponent();
        }

        private void PreencheObjeto(EtapaProducao etapaProducao)
        {
            etapaProducao.etapa = txtEtapa.Text;
            etapaProducao.ordem = int.Parse(txtOrdem.Text);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var etapaProducao = _etapaProducaoService.GetById(id);
                        PreencheObjeto(etapaProducao);
                        _etapaProducaoService.Update<EtapaProducaoValidator>(etapaProducao);
                        MessageBox.Show("Etapa de produção atualizada com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var etapaProducao = new EtapaProducao();
                    PreencheObjeto(etapaProducao);
                    _etapaProducaoService.Add<EtapaProducaoValidator>(etapaProducao);
                    MessageBox.Show("Etapa de produção salva com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Excluir(int id)
        {
            try
            {
                _etapaProducaoService.Delete(id);
                MessageBox.Show("Etapa de produção deletada com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _etapaProducaoService.Get().OrderBy(ep => ep.ordem).ToList();
            etapasProducao = _mapper.Map<List<EtapaProducaoViewModel>>(listaBanco);
            dataGridViewConsulta.DataSource = etapasProducao;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            txtId.Text = linha?.Cells["Id"].Value?.ToString();
            txtEtapa.Text = linha?.Cells["Etapa"].Value?.ToString();
            txtOrdem.Text = linha?.Cells["Ordem"].Value?.ToString();
        }
    }
}