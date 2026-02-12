using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "🎮 Trivia Pro - Preguntados";

        Console.WriteLine("🎮 TRIVIA PRO - TIPO PREGUNTADOS 🎮\n");

        Console.Write("Ingresá tu nombre: ");
        string jugador = Console.ReadLine();

        int vidas = 3;
        int puntaje = 0;
        int tiempoPorPregunta = 10;

        List<Pregunta> preguntas = CrearPreguntas();
        Random rnd = new Random();
        preguntas = preguntas.OrderBy(x => rnd.Next()).ToList();

        Console.WriteLine("\n📚 Categorías disponibles:");
        var categorias = preguntas.Select(p => p.Categoria).Distinct();
        foreach (var c in categorias)
            Console.WriteLine("- " + c);

        Console.Write("\nElegí una categoría: ");
        string categoriaElegida = Console.ReadLine();

        var preguntasFiltradas = preguntas.Where(p =>
            p.Categoria.Equals(categoriaElegida, StringComparison.OrdinalIgnoreCase)).ToList();

        if (preguntasFiltradas.Count == 0)
        {
            Console.WriteLine("❌ Categoría inválida. Se usarán todas.");
            preguntasFiltradas = preguntas;
        }

        int numeroPregunta = 1;

        foreach (var pregunta in preguntasFiltradas)
        {
            if (vidas == 0)
                break;

            Console.Clear();
            Console.WriteLine($"❤️ Vidas: {vidas} | ⭐ Puntaje: {puntaje}");
            Console.WriteLine($"\n📘 Pregunta {numeroPregunta}");
            Console.WriteLine($"🗂 Categoría: {pregunta.Categoria}\n");

            Console.WriteLine(pregunta.Texto);

            for (int i = 0; i < pregunta.Opciones.Length; i++)
                Console.WriteLine($"{i + 1}) {pregunta.Opciones[i]}");

            Console.WriteLine($"\n⏳ Tenés {tiempoPorPregunta} segundos para responder...");

            string respuesta = LeerConTiempo(tiempoPorPregunta);

            if (respuesta == null)
            {
                Console.WriteLine("\n⏱ Tiempo agotado!");
                vidas--;
            }
            else if (int.TryParse(respuesta, out int opcion) && opcion == pregunta.RespuestaCorrecta)
            {
                Console.WriteLine("\n✅ ¡Correcto!");
                puntaje += 10;
            }
            else
            {
                Console.WriteLine($"\n❌ Incorrecto. Respuesta correcta: {pregunta.Opciones[pregunta.RespuestaCorrecta - 1]}");
                vidas--;
            }

            numeroPregunta++;
            Thread.Sleep(1500);
        }

        Console.Clear();
        Console.WriteLine("\n🏁 JUEGO TERMINADO");
        Console.WriteLine($"⭐ Puntaje final: {puntaje}");

        RankingManager.GuardarPuntaje(jugador, puntaje);

        Console.WriteLine("\n🏆 Ranking:");
        foreach (var linea in RankingManager.LeerRanking())
            Console.WriteLine(linea);

        Console.WriteLine("\nPresioná una tecla para salir...");
        Console.ReadKey();
    }

    static string LeerConTiempo(int segundos)
    {
        DateTime inicio = DateTime.Now;

        while ((DateTime.Now - inicio).TotalSeconds < segundos)
        {
            if (Console.KeyAvailable)
                return Console.ReadLine();
        }

        return null;
    }

    static List<Pregunta> CrearPreguntas()
    {
        return new List<Pregunta>()
        {
            new Pregunta("¿Capital de Argentina?",
                new string[] { "Lima", "Montevideo", "Buenos Aires", "Santiago" }, 3, "Geografía"),

            new Pregunta("¿Quién pintó la Mona Lisa?",
                new string[] { "Da Vinci", "Van Gogh", "Picasso", "Goya" }, 1, "Arte"),

            new Pregunta("¿Planeta más grande del sistema solar?",
                new string[] { "Marte", "Júpiter", "Saturno", "Venus" }, 2, "Ciencia"),

            new Pregunta("¿Año llegada a la Luna?",
                new string[] { "1969", "1972", "1958", "1980" }, 1, "Historia"),

            new Pregunta("¿Lenguaje web principal?",
                new string[] { "C++", "Python", "HTML", "Java" }, 3, "Tecnología"),

            new Pregunta("¿Cuántos jugadores tiene un equipo de fútbol?",
                new string[] { "9", "10", "11", "12" }, 3, "Deportes"),

            new Pregunta("¿Qué país ganó el mundial 2022?",
                new string[] { "Francia", "Brasil", "Argentina", "Alemania" }, 3, "Deportes")
        };
    }
}

