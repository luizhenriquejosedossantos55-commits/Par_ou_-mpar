using System;

namespace parOuimpar;

public class Par_impar
{
    public int Numero { get; set; }

    public void Verificar()
    {
    
        if (Numero % 2 == 0)
        {
            Console.WriteLine("Este número é par.");
        }

         else if(Numero == 0)
        {
            Console.WriteLine("Este é o número zero");
        }

        else
        {
            Console.WriteLine("Este número é ímpar.");
        }

     }

    public void Teste()
    {
        if(Numero > 0)
        {
            Console.WriteLine("Este número é positivo");
        }

        else if(Numero == 0)
        {
            Console.WriteLine("Este é o número zero");
        }

        else
        {
            Console.WriteLine(" Este número e Negativo");
        }
        
    
    }
}