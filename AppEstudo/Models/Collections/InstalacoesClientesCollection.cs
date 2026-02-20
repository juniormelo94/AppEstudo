using AppEstudo.Models.Pagination;
using AppEstudo.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Models.Collections
{
    public class InstalacoesClientesCollection
    {
        public bool status { get; set; }
        public string? message { get; set; }
        public List<InstalacoesClientes>? data { get; set; }
        public LinksPagination? links { get; set; }
        public MetaPagination? meta { get; set; }
    }
}
