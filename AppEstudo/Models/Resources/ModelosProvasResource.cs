using AppEstudo.Models.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Resources
{
    public class ModelosProvasResource
    {
        public bool status { get; set; }
        public string? message { get; set; }
        public Dictionary<string, List<string>>? erros { get; set; }

        //public ModelosProvasErros? erros { get; set; }
        public ModelosProvas? data { get; set; }
    }

    public class ModelosProvasErros
    {
        public List<string>? id { get; set; }
        public List<string>? nome { get; set; }
        public List<string>? status { get; set; }
        public List<string>? created_at { get; set; }
        public List<string>? updated_at { get; set; }
        public List<ModelosProvasDisciplinasErros>? modelos_provas_disciplinas { get; set; }
    }

    public class ModelosProvasDisciplinasErros
    {
        public List<string>? id { get; set; }
        public List<string>? modelos_provas_id { get; set; }
        public List<string>? disciplinas_id { get; set; }
        public List<string>? qtd_questoes { get; set; }
        public List<string>? status { get; set; }
        public List<string>? created_at { get; set; }
        public List<string>? updated_at { get; set; }
    }
}
