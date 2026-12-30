public static class CorConsole
{
    public static void EscreverLinha(string texto, ConsoleColor cor)
    {
        var corAnterior = Console.ForegroundColor;

        Console.ForegroundColor = cor;

        Console.WriteLine(texto);

        Console.ForegroundColor = corAnterior;
    }

    public static void Escrever(string texto, ConsoleColor cor)
    {
        var corAnterior = Console.ForegroundColor;

        Console.ForegroundColor = cor;

        Console.Write(texto);

        Console.ForegroundColor = corAnterior;
    }

    public static void EscreverLinhaNpc(string texto)
    {
        var corAnterior = Console.ForegroundColor;

        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine(texto);

        Console.ForegroundColor = corAnterior;
    }

    public static void EscreverLinhaJogador(string texto)
    {
        var corAnterior = Console.ForegroundColor;

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine(texto);

        Console.ForegroundColor = corAnterior;
    }
}