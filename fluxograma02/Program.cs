namespace Fluxograma02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== FLUXOGRAMA DE TRABALHO ===\n");

            //inicio
            Console.WriteLine("1. INICIO");
            
            //comecei a trabalhar

            Console.WriteLine("2. COMECEI A TRABALHAR");

            //RECEBI 10 DOCUMENTOS

            Console.WriteLine("3. RECEBI 10 DOCUMENTOS");
            int documentos = 10; 
            int contador = 0;

            //REPETIDOR -- FOR, WHILE E DO WHILE

            Console.WriteLine("4. AINDA TEM DOCUMENTOS PARA AUDITAR E ASSINAR?");

            while (contador < documentos)
            {
                Console.WriteLine(" SIM -> AUDITADO E ASSINADO");
                Console.WriteLine($" DOCUMENTOS {contador + 1} CONCLUIDO");
                contador++;

                //contador++ = contador + 1

            }//fim do while
                        
        }// metodo Main

        
    }// fim program
    
}// fim namespace