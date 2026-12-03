namespace RevoCastApp.App.Models
{
    public class CorteViewModel
    {
        public int Id { get; set; }
        public string titulo { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public int EpisodioId { get; set; }
        public string Episodio { get; set; } = string.Empty;
        public int MembroId { get; set; }
        public string Membro { get; set; } = string.Empty;
    }
}