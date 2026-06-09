using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlataformadeStream
{
    public class Articulo : ContenidoMultimedia 
    {
        public string Autor {  get; set; }
        public Articulo(string titulo, bool disponible ,string autor )
            :base (titulo,disponible)
            { Autor = autor; }
    }
}
