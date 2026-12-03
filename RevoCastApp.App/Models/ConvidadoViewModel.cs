using System;
using System.Collections.Generic;
using System.Text;

namespace RevoCastApp.App.Models
{
    public class ConvidadoViewModel 
    {
        public int Id { get; set; }
        public string nome { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string especialidade { get; set; } = string.Empty;
        public string vinculo_institucional { get; set; } = string.Empty;

    }
}
