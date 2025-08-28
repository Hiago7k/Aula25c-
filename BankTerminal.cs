using System.Diagnostics;

namespace Aula25

           
{
    public class BankTerminal
    {
    // instancia da classe bankoperation
    BankOperation bankOperation = new BankOperation();

    public void Start()
        {
            var InExecuting = true;

            while (true)  // Loop infinito que funciona quando a variavel for tre
            {                  // Como estamos na mesma classe nao precisamos criar uma instancia 
                DisplayMenu(); // Chamando a classe do menu
                string option = Console.ReadLine(); // Lendo a opcao do usuario

                if (option == "1")
                {
                    bankOperation.CheckBalane(); // Chamando o metodo de checar saldo
                }
                else if (option == "2")
                {
                    bankOperation.DepositBalance();
                }
                else if (option == "3")
                {
                    // realizar validacao para nao deixar o usuario sacar mais do que
                        bankOperation.WithdrawBalance();
                }
                else if (option == "4")
                {
                    InExecuting = false;
                    break;
                }
            }
        
        }


        
        public void DisplayMenu()
        {
            Console.WriteLine("====$BANK$====");
            Console.WriteLine("1. - Checar saldo");
            Console.WriteLine("2. - Depositar");
            Console.WriteLine("3. - Sacar");
            Console.WriteLine("4. - Sair");
        }
    }
}
