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
    public partial class CadastroMembro : CadastroBase
    {
        private readonly IBaseService<Membro> _membroService;
        private readonly IMapper _mapper;
        private List<MembroViewModel>? membros;

        public CadastroMembro(IBaseService<Membro> membroService, IMapper mapper)
        {
            _membroService = membroService;
            _mapper = mapper;
            InitializeComponent();
        }

        private void PreencheObjeto(Membro membro)
        {
            membro.nome = txtNome.Text;
            membro.curso = txtCurso.Text;
            membro.prontuario = txtProntuario.Text;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsAlteracao)
                {
                    if (int.TryParse(txtId.Text, out var id))
                    {
                        var membro = _membroService.GetById(id);
                        PreencheObjeto(membro);
                        _membroService.Update<MembroValidator>(membro);
                        MessageBox.Show("Membro atualizado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var membro = new Membro();
                    PreencheObjeto(membro);
                    _membroService.Add<MembroValidator>(membro);
                    MessageBox.Show("Membro salvo com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                _membroService.Delete(id);
                MessageBox.Show("Membro deletado com sucesso!", "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "RevoCast", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            var listaBanco = _membroService.Get().OrderBy(m => m.nome).ToList();
            membros = _mapper.Map<List<MembroViewModel>>(listaBanco);
            dataGridViewConsulta.DataSource = membros;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewConsulta.ClearSelection();
        }

        protected override void CarregaRegistro(DataGridViewRow? linha)
        {
            txtId.Text = linha?.Cells["Id"].Value?.ToString();
            txtNome.Text = linha?.Cells["nome"].Value?.ToString();
            txtCurso.Text = linha?.Cells["curso"].Value?.ToString();
            txtProntuario.Text = linha?.Cells["prontuario"].Value?.ToString();
        }
    }
}