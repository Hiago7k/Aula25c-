namespace Aula25
{
    public class BankOperation 
    {
        decimal balance = 1000; 
        decimal deposit;
        public void CheckBalane() // Metodo de mostrar o saldo para o usuario na tela
        {
            Console.WriteLine($"seu Saldo e de R${balance}");
        }

        // Metodo de Deposito
        public void DepositBalance() 
        {
            Console.WriteLine("Digita o valor que quer depositar");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0) // Validacao do valor digitado
            {
                balance += amount;
            }
            else
            {
                Console.WriteLine("Erro valor invalido");
            }
            Console.WriteLine(balance);
        }

        public void WithdrawBalance() // Metodo de saque
        {
            Console.WriteLine("Digite o valor que dseja sacar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amountWithdraw) && amountWithdraw > 0)
            {
               
                balance -= amountWithdraw; // Condicao de saque
            }
            else 
            {
                Console.WriteLine("Erro valor invalido"); // Validacao do valor
            }
            Console.WriteLine($"seu saldo apos o saque e de R$ {balance}");// Mostrando o resulado
        }
      
    }
}
