using AutoMapper;
using RevoCastApp.App.Base;
using RevoCastApp.App.Models;
using RevoCastApp.Domain.Entities;
using RevoCastApp.Service.Base;
using RevoCastApp.Service.Validators;

namespace RevoCastApp.App.Cadastros
{
    public partial class CadastroConvidado : CadastroBase
    {
        private readonly IBaseService<Convidado> _convidadoService;
        private readonly IMapper _mapper;
        private List<ConvidadoViewModel>? convidados;

        public CadastroConvidado(IBaseService<Convidado> convidadoService, IMapper mapper)
        {
            _convidadoService = convidadoService;
            _mapper = mapper;
            InitializeComponent();
        }

        private void PreencheObjeto(Convidado convidado)
        {
            convidado.nome = txtNome.Text;
            convidado.email = txtEmail.Text;
            convidado.especialidade = txtEspecialidade.Text;
            convidado.vinculo_institucional = txtVinculoInstitucional.Text;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var convidado = _convidadoService.GetById(id);
                        PreencheObjeto(convidado);
                        _convidadoService.Update<ConvidadoValidator>(convidado);
                        MessageBox.Show("Convidado atualizado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var convidado = new Convidado();
                    PreencheObjeto(convidado);
                    _convidadoService.Add<ConvidadoValidator>(convidado);
                    MessageBox.Show("Convidado salvo com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                _convidadoService.Delete(id);
                MessageBox.Show("Convidado deletado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _convidadoService.Get().ToList();
            convidados = _mapper.Map<List<ConvidadoViewModel>>(listaBanco);
            dataGridViewConsulta.DataSource = convidados;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            txtId.Text = linha?.Cells["Id"].Value?.ToString();
            txtNome.Text = linha?.Cells["nome"].Value?.ToString();
            txtEmail.Text = linha?.Cells["email"].Value?.ToString();
            txtEspecialidade.Text = linha?.Cells["especialidade"].Value?.ToString();
            txtVinculoInstitucional.Text = linha?.Cells["vinculo_institucional"].Value?.ToString();
        }
    }
}