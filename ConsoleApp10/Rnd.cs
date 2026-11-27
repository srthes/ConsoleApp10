
namespace ConsoleApp10
{
    /// <summary>
    /// класс для части "угадай число"
    /// </summary>
    public static class Rnd
    {
        static double getF(double a, double b)
        {
            return (Math.Pow(Math.Log(b), 2)) / (Math.Cos(a * Math.PI / 180) - 1);
        }
        /// <summary>
        /// главный исполняемый метод
        /// </summary>
        public static void rnd()
        {
            bool isCurrect = false;


            Console.WriteLine("Введите a:");
            double a = InputController.inputFunctionDoubleA();
            Console.WriteLine("Введите b:");
            double b = InputController.inputFunctionDoubleA();

            double f = getF(a, b);
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Попытка " + i);

                Console.WriteLine("Угадайте значение функции:");

                double attempt = InputController.inputDouble();

                if (attempt == f)
                {
                    Console.WriteLine("Вы угадали!");
                    break;
                }
                else
                {
                    if (i != 3)
                    {
                        Console.WriteLine("Вы не угадали");
                    }
                    else
                    {
                        Console.WriteLine("Вы истратили все попытки. Значение функции: " + f);
                    }
                }
            }
        }
    }
}
