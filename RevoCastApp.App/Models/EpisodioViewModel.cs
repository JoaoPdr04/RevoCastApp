using System;
using System.Collections.Generic;
using System.Text;
using RevoCastApp.Domain.Base;
using RevoCastApp.Domain.Entities;

namespace RevoCastApp.App.Models
{
    public class EpisodioViewModel
    {
        public int Id { get; set; }
        public int numero_ep { get; set; }
        public string titulo { get; set; } = string.Empty;
        public string descricao { get; set; } = string.Empty;
        public string formato { get; set; } = string.Empty;
        public DateTime data_gravacao { get; set; }
        public string status { get; set; } = string.Empty;
        public string Equipe { get; set; } = string.Empty;
        public string Convidados { get; set; } = string.Empty;
    }
}