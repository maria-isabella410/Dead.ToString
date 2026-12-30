namespace rpgValidacaoInput;

public class ValidacaoInput
{
    private bool ValidarInputInt(string input)
    {
        return int.TryParse(input, out int _);       
    }      
    private int TransformarEmInt(string input)
    {
        int.TryParse(input, out int inputTransformado);
        return inputTransformado;
    }     
    private bool ValidarOpcaoEscolhida(int opcaoEscolhida, int qtdOpcoes)
    {
        return opcaoEscolhida >= 0 && opcaoEscolhida <= qtdOpcoes;
    }

    public int OpcaoValidada(int qtdOpcoes)
    {
        while (true)
        {
            Console.Write("\n--> ");
            string input = Console.ReadLine() ?? "";
            Console.Write("\n");

            if(!ValidarInputInt(input))
            {
                CorConsole.EscreverLinha("Entrada inválida! Digite apenas números.", ConsoleColor.Red);
                continue;
            }
            int opcaoCorreta = TransformarEmInt(input);

            if(!ValidarOpcaoEscolhida(opcaoCorreta, qtdOpcoes))
            {
                CorConsole.EscreverLinha($"Opção inválida! Escolha um número entre 0 e {qtdOpcoes}.", ConsoleColor.Red);
                continue;
            }
            
            return opcaoCorreta;    
        }

    }
}