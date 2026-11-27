using ConsoleApp10;

/// <summary>
/// главный класс программы
/// </summary>
class Program
{
    //Проверка корректности расстановки
    //выводите поле противника
    //добавить комментарии типа "ранил-убил"
    static void Main(string[] args)
    {
        bool check = false;
        while (!check)
        {
            bool check1 = false;
            Console.WriteLine("Выберите вариант:");
            Console.WriteLine("1. Отгадать ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Морской бой");
            Console.WriteLine("5. Выход");
            Console.Write(":");
            int c = InputController.inputIntForMenu(ref check1);
            if (!check1)
            {
                switch (c)
                {
                    case 1:
                        Rnd.rnd();
                        break;
                    case 2:
                        about();
                        break;
                    case 3:
                        Console.Write("Введите длину массива: ");
                        int n = InputController.inputInt();
                        ArraySorter sorter = new ArraySorter(n);
                        sorter.sorts();
                        break;
                    case 4:
                        game();
                        break;
                }
                if (c == 5)
                {
                    check = isExit();
                }
            }
        }
    }
    /// <summary>
    /// метод для вывода данных о человеке
    /// </summary>
    static void about()
    {
        Console.WriteLine("Автор:Сидоров Александр\nГруппа:6105-090301D");
    }
    /// <summary>
    /// метод основных событий игры
    /// </summary>
    static void game()
    {
        Random random = new Random();
        Player player = new Player();
        Console.WriteLine("Морской бой");
        Console.WriteLine("Обозначения: . - пустая ячейка, * - часть корабля, ? - неизвестная ячейка, o - промах, x - попадание");
        Console.WriteLine("Примечания: отсчёт начинается с 0, ось y инвертирована");
        Console.WriteLine("Вы имеете: 1 однопалубный, 1 двухпалубный и 1 трёхпалубный корабль");
        player.printField();
        player.setBoat(1);
        player.printField();
        player.setBoat(2);
        player.printField();
        player.setBoat(3);
        player.printField();
        Console.WriteLine("Поле готово.");
        Robot robot = new Robot();
        Console.WriteLine("Робот создаёт поле...");
        robot.setBoat(1);
        robot.setBoat(2);
        robot.setBoat(3);
        robot.printField();
        Console.WriteLine("Робот создал поле. Игра начинается");
        int turn = random.Next(2);
        while (!robot.isWin(player) && !player.isWin(robot))
        {

            if (turn == 0)
            {
                Console.WriteLine("Ходит игрок");
                player.printRobotsField();
                turn = player.shoot(robot) ? 0 : 1;
                player.printRobotsField();

            }
            else
            {
                Console.WriteLine("Ходит робот");
                turn = robot.shoot(player) ? 1 : 0;
                player.printField();
            }
        }
        if (player.isWin(robot))
        {
            Console.WriteLine("Вы победили!");
        }
        else
        {
            Console.WriteLine("Победил робот");
        }
    }
    /// <summary>
    /// метоод для выхода из программы
    /// </summary>
    /// <returns></returns>
    static bool isExit()
    {
        Console.WriteLine("Вы точно хоитие выйти?(д/н)");
        Console.Write(":");
        String c1 = Console.ReadLine();
        while (!c1.Equals("д") && !c1.Equals("н"))
        {
            Console.Write("Неверный ввод. Попробуйте снова:");
            c1 = Console.ReadLine();
        }
        if (c1.Equals("д"))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
