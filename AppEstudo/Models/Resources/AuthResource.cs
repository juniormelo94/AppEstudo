using AppEstudo.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Resources
{
    public class AuthResource
    {
        public bool status { get; set; }
        public string? message { get; set; }
        public string? token_type { get; set; }
        public string? token { get; set; }
        public Users? data { get; set; }
    }
}
