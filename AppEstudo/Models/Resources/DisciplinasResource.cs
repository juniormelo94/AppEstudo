using AppEstudo.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Resources
{
    public class DisciplinasResource
    {
        public bool status { get; set; }
        public string? message { get; set; }
        public DisciplinasErros? erros { get; set; }
        public Disciplinas? data { get; set; }
    }

    public class DisciplinasErros
    {
        public List<string>? id { get; set; }
        public List<string>? nome { get; set; }
        public List<string>? descricao { get; set; }
        public List<string>? abreviacao { get; set; }
        public List<string>? status { get; set; }
        public List<string>? created_at { get; set; }
        public List<string>? updated_at { get; set; }
    }
}
