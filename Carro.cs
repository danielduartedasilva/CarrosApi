using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarrosApi
{
    public class Carro
    {
        public String Nome { get; set; }
        public String Marca { get; set; }
        public int Ano { get; set; }
        public Double Preco { get; set; }
        public String Cor { get; set; }
        public int km { get; set; }
    }
}