namespace RevoCastApp.App.Models
{
    public class EquipeEpisodioViewModel
    {
        public int Id { get; set; }
        public int MembroId { get; set; }
        public string NomeMembro { get; set; } = string.Empty;
        public string funcao { get; set; } = string.Empty;
    }
}