namespace RevoCastApp.App.Models
{
    public class TarefaViewModel
    {
        public int Id { get; set; }
        public string descricao { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public DateTime prazo { get; set; }
        public DateTime? data_conclusao { get; set; }

        public int EpisodioId { get; set; }
        public string Episodio { get; set; } = string.Empty;

        public int EtapaId { get; set; }
        public string Etapa { get; set; } = string.Empty;

        public int MembroId { get; set; }
        public string Membro { get; set; } = string.Empty;
    }
}