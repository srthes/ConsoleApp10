/// <summary>
///класс игрока
/// </summary>
class Player
{
    private char[,] field = new char[5, 5];
    private char[,] robotsField = new char[5, 5];
    private Boat[] boats = new Boat[0];
    /// <summary>
    /// конструктор, который заполняет поле начальным значением
    /// </summary>
    public Player()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                field[i, j] = '.';
                robotsField[i, j] = '?';
            }
        }
    }
    public char[,] getField()
    {
        return field;
    }
    public void setField(char[,] field)
    {
        this.field = field;
    }
    public Boat[] getBoats()
    {
        return boats;
    }
    /// <summary>
    /// метод установки корабля
    /// </summary>
    /// <param name="numberOfParts">количество палуб корабля</param>
    public void setBoat(int numberOfParts)
    {
        if (numberOfParts <= 0)
        {
            Console.WriteLine("Неверное количество частей корабля");
            return;
        }
        Boat boat = new Boat(numberOfParts);
        if (numberOfParts == 1)
        {
            boat.setSingle(true);
        }
        Console.WriteLine("Длина корабля, который вы ставите: " + numberOfParts);
        int x;
        int y;

        do
        {
            Console.Write("Введите координату точки начала корабля(x):");
            x = InputController.inputInt();

            Console.Write("Введите координату точки начала корабля(y):");
            y = InputController.inputInt();
            if ((x < 0 || y < 0 || x >= 5 || y >= 5 || (x != 0 && field[x - 1, y] == '*') || (y != 0 && field[x, y - 1] == '*') || (y != 4 && field[x, y + 1] == '*') || (x != 4 && field[x + 1, y] == '*')) || !(canPutUp(x, y, numberOfParts) || canPutDown(x, y, numberOfParts) || canPutLeft(x, y, numberOfParts) || canPutRight(x, y, numberOfParts)) || (field[x, y] == '*'))
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            }
        } while ((x < 0 || y < 0 || x >= 5 || y >= 5 || (x != 0 && field[x - 1, y] == '*') || (y != 0 && field[x, y - 1] == '*') || (y != 4 && field[x, y + 1] == '*') || (x != 4 && field[x + 1, y] == '*')) || !(canPutUp(x, y, numberOfParts) || canPutDown(x, y, numberOfParts) || canPutLeft(x, y, numberOfParts) || canPutRight(x, y, numberOfParts)) || (field[x, y] == '*'));
        Console.WriteLine("Выберите направление:");
        int i = 0;
        int[] arr = { -1, -1, -1, -1 };
        if (canPutUp(x, y, numberOfParts))
        {
            i++;
            Console.WriteLine($"[{i}] Вверх");
            arr[0] = i;
        }
        if (canPutDown(x, y, numberOfParts))
        {
            i++;
            Console.WriteLine($"[{i}] Вниз");
            arr[1] = i;
        }
        if (canPutLeft(x, y, numberOfParts))
        {
            i++;
            Console.WriteLine($"[{i}] Влево");
            arr[2] = i;
        }
        if (canPutRight(x, y, numberOfParts))
        {
            i++;
            Console.WriteLine($"[{i}] Вправо");
            arr[3] = i;
        }
        Console.Write(":");
        int c;
        while (!int.TryParse(Console.ReadLine(), out c) || !arr.Contains(c) || c < 1)
        {
            Console.Write("Некорректный ввод, попробуйте снова:");
        }
        if (c == arr[0])
        {
            boat.setVertical(true);
            for (int i1 = 0; i1 < numberOfParts; i1++)
            {
                boat.addPart(x, y - i1);
                field[x, y - i1] = '*';
            }
        }
        if (c == arr[1])
        {
            boat.setVertical(true);
            for (int i1 = 0; i1 < numberOfParts; i1++)
            {
                boat.addPart(x, y + i1);
                field[x, y + i1] = '*';
            }
        }
        if (c == arr[2])
        {
            boat.setVertical(false);
            for (int i1 = 0; i1 < numberOfParts; i1++)
            {
                boat.addPart(x - i1, y);
                field[x - i1, y] = '*';
            }
        }
        if (c == arr[3])
        {
            boat.setVertical(false);
            for (int i1 = 0; i1 < numberOfParts; i1++)
            {
                boat.addPart(x + i1, y);
                field[x + i1, y] = '*';
            }
        }
        boats = addBoat(boat);
        Console.WriteLine("Корабль поставлен успешно.");
    }
    public Boat[] addBoat(Boat boat)
    {
        Boat[] extendedBoats = new Boat[boats.Length + 1];
        Array.Copy(boats, extendedBoats, boats.Length);
        extendedBoats[extendedBoats.Length - 1] = boat;
        return extendedBoats;
    }
    private bool canPutUp(int x, int y, int count)
    {
        try
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x, y - i] == '*')
                {
                    return false;
                }
            }
        }
        catch (Exception e)
        {
            return false;
        }
        if (x > 0)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x - 1, y - i] == '*')
                {
                    return false;
                }
            }
        }
        if (x < 4)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x + 1, y - i] == '*')
                {
                    return false;
                }
            }
        }
        if (y - count >= 0)
        {
            if (field[x, y - count] == '*')
            {
                return false;
            }
        }
        return true;
    }
    private bool canPutDown(int x, int y, int count)
    {
        try
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x, y + i] == '*')
                {
                    return false;
                }
            }

        }
        catch (Exception e)
        {
            return false;
        }
        if (x > 0)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x - 1, y + i] == '*')
                {
                    return false;
                }
            }
        }
        if (x < 4)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x + 1, y + i] == '*')
                {
                    return false;
                }
            }
        }
        if (y + count <= 4)
        {
            if (field[x, y + count] == '*')
            {
                return false;
            }
        }
        return true;
    }
    private bool canPutRight(int x, int y, int count)
    {
        try
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x + i, y] == '*')
                {
                    return false;
                }
            }
        }
        catch (Exception e)
        {
            return false;
        }
        if (y > 0)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x + i, y - 1] == '*')
                {
                    return false;
                }
            }
        }
        if (y < 4)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x + i, y + 1] == '*')
                {
                    return false;
                }
            }
        }
        if (x + count <= 4)
        {
            if (field[x + count, y] == '*')
            {
                return false;
            }
        }
        return true;
    }
    private bool canPutLeft(int x, int y, int count)
    {
        try
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x - i, y] == '*')
                {
                    return false;
                }
            }

        }
        catch (Exception e)
        {
            return false;
        }
        if (y > 0)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x - i, y - 1] == '*')
                {
                    return false;
                }
            }
        }
        if (y < 4)
        {
            for (int i = 1; i < count; i++)
            {
                if (field[x - i, y + 1] == '*')
                {
                    return false;
                }
            }
        }
        if (x - count >= 0)
        {
            if (field[x - count, y] == '*')
            {
                return false;
            }
        }
        return true;
    }
    /// <summary>
    /// метод выстрела игрока по роботу
    /// </summary>
    /// <param name="robot">робот, с которым играет игрок</param>
    /// <returns>true если попал, false если промазал</returns>
    public bool shoot(Robot robot)
    {
        bool check;
        int x, y;
        do
        {
            Console.WriteLine("Введите координаты выстрела.");
            Console.Write("x:");
            x = InputController.inputInt();
            Console.Write("y:");
            y = InputController.inputInt();
            if (x < 0 || x > 4 || y < 0 || y > 4)
            {
                Console.WriteLine("Некорректный ввод, попробуйте снова.");
            }
            else
            {
                if (robotsField[x, y] != '?')
                {
                    Console.WriteLine("Вы уже сюда попали. Выберите другие координаты.");
                }
            }
        } while (x < 0 || x > 4 || y < 0 || y > 4 || robotsField[x, y] != '?');
        char[,] bf = robot.getField();

        if (robot.getField()[x, y] == '*')
        {
            robotsField[x, y] = 'x';
            bf[x, y] = 'x';
            check = true;
            Boat[] robotsBoats = robot.getBoats();
            //ищем корабль (пишу чтобы не запутаться)
            Boat currentBoat = null;
            for (int i = 0; i < robotsBoats.Length; i++)
            {
                if (robotsBoats[i].containsPart(x, y))
                {
                    currentBoat = robotsBoats[i];
                    break;
                }
            }
            if (isDead(currentBoat))
            {
                Console.WriteLine("Убил!");
                fillAround(currentBoat);
            }
            else
            {
                Console.WriteLine("Ранил!");
            }
        }
        else
        {
            check = false;
            bf[x, y] = 'o';
            robotsField[x, y] = 'o';
        }
        robot.setField(bf);
        return check;
    }
    private bool isDead(Boat boat)
    {
        int[,] boatsCoords = boat.getCoords();
        for (int i = 0; i < boatsCoords.GetLength(0); i++)
        {
            if (robotsField[boatsCoords[i, 1], boatsCoords[i, 2]] == '?')
            {
                return false;
            }
        }
        return true;
    }

    private void fillAround(Boat boat)
    {
        int[,] coords = boat.getCoords();
        if (boat.getSingle())
        {
            int x = coords[0, 1];
            int y = coords[0, 2];
            if (x > 0)
            {
                robotsField[x - 1, y] = '.';
            }
            if (x < 4)
            {
                robotsField[x + 1, y] = '.';
            }
            if (y > 0)
            {
                robotsField[x, y - 1] = '.';
            }
            if (y < 4)
            {
                robotsField[x, y + 1] = '.';
            }
        }
        else
        {
            if (boat.getVertical())
            {
                int x = coords[0, 1];
                int y = coords[0, 2];
                if (y > 0 && robotsField[x, y - 1] != 'x')
                {
                    robotsField[x, y - 1] = '.';
                }
                if (y < 4 && robotsField[x, y + 1] != 'x')
                {
                    robotsField[x, y + 1] = '.';
                }
                for (int i = 0; i < coords.GetLength(0); i++)
                {
                    x = coords[i, 1];
                    y = coords[i, 2];
                    if (x > 0)
                    {
                        robotsField[x - 1, y] = '.';
                    }
                    if (x < 4)
                    {
                        robotsField[x + 1, y] = '.';
                    }
                }
                x = coords[coords.GetLength(0) - 1, 1];
                y = coords[coords.GetLength(0) - 1, 2];
                if (y > 0 && robotsField[x, y - 1] != 'x')
                {
                    robotsField[x, y - 1] = '.';
                }
                if (y < 4 && robotsField[x, y + 1] != 'x')
                {
                    robotsField[x, y + 1] = '.';
                }
            }
            else
            {
                int x = coords[0, 1];
                int y = coords[0, 2];
                if (x > 0 && robotsField[x - 1, y] != 'x')
                {
                    robotsField[x - 1, y] = '.';
                }
                if (x < 4 && robotsField[x + 1, y] != 'x')
                {
                    robotsField[x + 1, y] = '.';
                }
                for (int i = 0; i < coords.GetLength(0); i++)
                {
                    x = coords[i, 1];
                    y = coords[i, 2];
                    if (y > 0)
                    {
                        robotsField[x, y - 1] = '.';
                    }
                    if (y < 4)
                    {
                        robotsField[x, y + 1] = '.';
                    }
                }
                x = coords[coords.GetLength(0) - 1, 1];
                y = coords[coords.GetLength(0) - 1, 2];
                if (x > 0 && robotsField[x - 1, y] != 'x')
                {
                    robotsField[x - 1, y] = '.';
                }
                if (x < 4 && robotsField[x + 1, y] != 'x')
                {
                    robotsField[x + 1, y] = '.';
                }
            }
        }
    }
    /// <summary>
    /// метод для отслеживания завершения игры
    /// </summary>
    /// <param name="robot">робот, с котором играет игрок</param>
    /// <returns>true если игрок победил, false если нет</returns>
    public bool isWin(Robot robot)
    {
        char[,] rf = robot.getField();
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (rf[i, j] == '*')
                {
                    return false;
                }
            }
        }
        return true;
    }
    /// <summary>
    /// метод вывода поля игрока
    /// </summary>
    public void printField()
    {
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                Console.Write(field[x, y]);
            }
            Console.WriteLine();
        }
    }
    /// <summary>
    /// метод вывода любого поля
    /// </summary>
    /// <param name="field1">поле, которое надо вывести</param>
    public void printField(char[,] field1)
    {
        for (int y = 0; y < field1.GetLength(0); y++)
        {
            for (int x = 0; x < field1.GetLength(1); x++)
            {
                Console.Write(field1[x, y]);
            }
            Console.WriteLine();
        }
    }
    /// <summary>
    /// вывод представления поля робота
    /// </summary>
    public void printRobotsField()
    {
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                Console.Write(robotsField[x, y]);
            }
            Console.WriteLine();
        }
    }
}