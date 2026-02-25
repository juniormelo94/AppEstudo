using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Tables
{
    public class ModelosProvasDisciplinas
    {
        public int id { get; set; }
        [Required(ErrorMessage = "O modelo de prova é obrigatório.")]
        public int modelos_provas_id { get; set; }
        [Required(ErrorMessage = "A disciplina é obrigatória.")]
        public int disciplinas_id { get; set; }
        [Required(ErrorMessage = "A quantidade de questões é obrigatória.")]
        public int qtd_questoes { get; set; }
        [Required(ErrorMessage = "O status é obrigatório.")]
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public Disciplinas? disciplina { get; set; }

    }
}
