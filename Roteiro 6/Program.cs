/*using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Digite o nome do produto: ");
            string nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Erro: O nome do produto não pode estar em branco.");

            Console.Write("Digite o preço do produto: ");
            if (!double.TryParse(Console.ReadLine(), out double preco))
                throw new FormatException("Erro: O preço deve ser um número válido.");

            if (preco <= 0)
                throw new ArgumentException("Erro: O preço deve ser maior que zero.");

            Console.WriteLine("\nProduto cadastrado com sucesso!");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Preço: R$ {preco:F2}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocorreu um erro inesperado: " + ex.Message);
        }
    }
}


using System;

class Program
{
    static void Main()
    {
        float temperatura = LerTemperatura();
        Console.WriteLine($"\nTemperatura válida: {temperatura} °C");
    }

    static float ConverterParaCelsius(string entrada)
    {
        if (!float.TryParse(entrada, out float valor))
        {
            throw new FormatException("Entrada inválida! Digite um número válido para a temperatura.");
        }

        return valor;
    }

    static float LerTemperatura()
    {
        while (true)
        {
            try
            {
                Console.Write("Digite a temperatura em Celsius: ");
                string entrada = Console.ReadLine();

                return ConverterParaCelsius(entrada);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Tente novamente.\n");
            }
        }
    }
}



using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um número inteiro: ");
        string entrada = Console.ReadLine();

        try
        {
            int numero = int.Parse(entrada);
            Console.WriteLine($"Você digitou: {numero}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Valor inválido. Por favor, digite um número inteiro.");
        }
    }
}



using System;

class IdadeInvalidaException : Exception
{
    public IdadeInvalidaException(string mensagem) : base(mensagem)
    {
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Digite a idade: ");
        string entrada = Console.ReadLine();

        try
        {
            int idade = int.Parse(entrada); 
            VerificarIdade(idade);
        }
        catch (FormatException)
        {
            Console.WriteLine("Erro: Digite um número inteiro válido.");
        }
        catch (IdadeInvalidaException ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
        }
    }

    static void VerificarIdade(int idade)
    {
        if (idade < 18)
        {
            throw new IdadeInvalidaException("Idade mínima para acesso é 18 anos.");
        }

        Console.WriteLine("Acesso permitido.");
    }
}