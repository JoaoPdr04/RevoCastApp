namespace RevoCastApp.App.Models
{
    public class ParticipacaoConvidadoViewModel
    {
        public int Id { get; set; }
        public int ConvidadoId { get; set; }
        public string NomeConvidado { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
    }
}