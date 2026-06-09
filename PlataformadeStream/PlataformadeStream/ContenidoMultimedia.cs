using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlataformadeStream
{
    public abstract class ContenidoMultimedia
    {
        private string titulo;
        private bool disponible;

        public string Titulo { get { return titulo; } set { titulo = value; } }
        public bool Disponible {  get { return disponible; } set { disponible = value; } }

        public ContenidoMultimedia(string titulo, bool  disponible )
        
        { }

    }
}
