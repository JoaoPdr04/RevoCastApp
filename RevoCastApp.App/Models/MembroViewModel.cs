using System;
using System.Collections.Generic;
using System.Text;

namespace RevoCastApp.App.Models
{
    public class MembroViewModel
    {
        public int Id { get; set; }
        public string nome { get; set; } = string.Empty;
        public string curso { get; set; } = string.Empty;
        public string prontuario { get; set; } = string.Empty;
    }
}