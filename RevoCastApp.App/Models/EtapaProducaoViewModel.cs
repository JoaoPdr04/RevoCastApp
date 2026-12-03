using System;
using System.Collections.Generic;
using System.Text;

namespace RevoCastApp.App.Models
{
    public class EtapaProducaoViewModel
    {
        public int Id { get; set; }
        public string etapa { get; set; } = string.Empty;
        public int ordem { get; set; } = 0;
    }
}