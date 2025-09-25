using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        int secretNumber = random.Next(1, 101);
        int guess = 0;
        int numberOfGuesses = 0;

        Console.WriteLine("Угадай секретный номер между 1 и 100.");

        while (guess != secretNumber)
        {
            Console.Write("Введите число: ");
            guess = Convert.ToInt32(Console.ReadLine());

            if (guess < secretNumber)
            {
                Console.WriteLine("Ваше число слишком маленькое. Попробуйте ещё.");
            }
            else if (guess > secretNumber)
            {
                Console.WriteLine("Ваше число слишком большое. Попробуйте еще");
            }

            numberOfGuesses++;
        }

        Console.WriteLine("Поздравляю!. Вы угадали число из {0} попыток.", numberOfGuesses);
        Console.ReadKey();
    }
}