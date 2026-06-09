using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlataformadeStream
{
    public class Stream : ContenidoMultimedia,IReproducible
    {
        public string Plataforma {  get; set; }
        public Stream (string titulo,bool disponible, string plataforma)
            :base (titulo , disponible )
        {
            Plataforma = plataforma;
        }
    }
}
