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
            int documentos = 3; 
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

            //ACABARAM OS DOCUMENTOS
           Console.WriteLine(" JÁ NÃO TEM DOCUMENTOS");
           Console.WriteLine(" AINDA TEM ATIVIDADE");

           //variavel do tipo booleana
           //== comparação ; = atribuição

            bool temAtividade = false; // podem mudar para false
        

            if (temAtividade == true)
            {
                Console.WriteLine("SIM TEM ATIVIDADE");     
            }
            else
            {
                Console.WriteLine("NÃO TEM ATIVIDADE");
            }

            // bloco do fim

            Console.WriteLine("6. FIM");    


            Console.WriteLine("\n ****FIM DO PROGRAMA****");




                        
        }// metodo Main

        
    }// fim program
    
}// fim namespace