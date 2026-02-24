using AppEstudo.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Resources
{
    public class QuestoesResource
    {
        public bool status { get; set; }
        public string? message { get; set; }
        public DisciplinasErros? erros { get; set; }
        public Questoes? data { get; set; }
    }

    public class QuestoesErros
    {
        public List<string>? id { get; set; }
        public List<string>? texto { get; set; }
        public List<string>? img { get; set; }
        public List<string>? disciplinas_id { get; set; }
        public List<string>? status { get; set; }
        public List<string>? created_at { get; set; }
        public List<string>? updated_at { get; set; }
    }
}
