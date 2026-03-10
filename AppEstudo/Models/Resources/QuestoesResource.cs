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
        public Dictionary<string, List<string>>? erros { get; set; }
        public Questoes? data { get; set; }
    }
}
