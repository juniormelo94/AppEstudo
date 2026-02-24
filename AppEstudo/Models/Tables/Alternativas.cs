using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Tables
{
    public class Alternativas
    {
        public int id { get; set; }
        public string texto { get; set; }
        public string img { get; set; }
        [Required(ErrorMessage = "A resposta correta é obrigatória.")]
        public bool resposta_correta { get; set; }
        [Required(ErrorMessage = "A questão é obrigatória.")]
        public int questoes_id { get; set; }
        [Required(ErrorMessage = "O status é obrigatório.")]
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}
