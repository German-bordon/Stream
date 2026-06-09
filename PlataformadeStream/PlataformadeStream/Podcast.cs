using PlataformadeStream;
using System;

public class Podcast : ContenidoMultimedia, IReproducible
{
    public string Presentador { get; set; }

    public Podcast(string titulo, bool disponible, string presentador)
        : base(titulo, disponible)
    {
        Presentador = presentador;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Podcast: {Titulo}, Presentador: {Presentador}");
    }

    public void Reproducir()
    {
        if (!Disponible)
            throw new ContenidoNoDisponibleException($"El podcast '{Titulo}' no está disponible.");
        Console.WriteLine($"Reproduciendo podcast: {Titulo}");
    }
}
