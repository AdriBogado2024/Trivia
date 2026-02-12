class Pregunta
{
    public string Texto { get; set; }
    public string[] Opciones { get; set; }
    public int RespuestaCorrecta { get; set; }
    public string Categoria { get; set; }

    public Pregunta(string texto, string[] opciones, int respuestaCorrecta, string categoria)
    {
        Texto = texto;
        Opciones = opciones;
        RespuestaCorrecta = respuestaCorrecta;
        Categoria = categoria;
    }
}
