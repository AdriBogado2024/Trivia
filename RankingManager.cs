using System.IO;
using System.Collections.Generic;

class RankingManager
{
    private static string archivo = "ranking.txt";

    public static void GuardarPuntaje(string nombre, int puntaje)
    {
        File.AppendAllText(archivo, $"{nombre} - {puntaje} puntos\n");
    }

    public static List<string> LeerRanking()
    {
        if (!File.Exists(archivo))
            return new List<string>();

        return new List<string>(File.ReadAllLines(archivo));
    }
}
