
/// <summary>
/// класс робота
/// </summary>
class Robot
{
    private Random random = new Random();
    private char[,] field = new char[5, 5];
    private char[,] playersField = new char[5, 5];
    private Boat[] boats = new Boat[0];
    private int countOfNotShooted = 25;
    /// <summary>
    /// конструктор робота, заполняет его поля начальными значениями
    /// </summary>
    public Robot()
    {
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                field[x, y] = '.';
                playersField[x, y] = '?';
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
    /// <summary>
    /// вывод поля робота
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
    /// получение всех кораблей робота
    /// </summary>
    /// <returns>массив кораблей робота</returns>
    public Boat[] getBoats()
    {
        return boats;
    }
    /// <summary>
    /// метод постановки корабля роботом
    /// </summary>
    /// <param name="numberOfParts">количество палуб</param>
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
        int x;
        int y;
        do
        {
            x = random.Next(5);
            y = random.Next(5);
        } while ((x < 0 || y < 0 || x >= 5 || y >= 5 || (x != 0 && field[x - 1, y] == '*') || (y != 0 && field[x, y - 1] == '*') || (y != 4 && field[x, y + 1] == '*') || (x != 4 && field[x + 1, y] == '*')) || !(canPutUp(x, y, numberOfParts) || canPutDown(x, y, numberOfParts) || canPutLeft(x, y, numberOfParts) || canPutRight(x, y, numberOfParts)) || (field[x, y] == '*'));
        int i = 0;
        int[] arr = { -1, -1, -1, -1 };
        if (canPutUp(x, y, numberOfParts))
        {
            i++;
            arr[0] = i;
        }
        if (canPutDown(x, y, numberOfParts))
        {
            i++;
            arr[1] = i;
        }
        if (canPutLeft(x, y, numberOfParts))
        {
            i++;
            arr[2] = i;
        }
        if (canPutRight(x, y, numberOfParts))
        {
            i++;
            arr[3] = i;
        }
        int c;
        do
        {
            c = random.Next(1, 5);
        }
        while (!arr.Contains(c));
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
    /// <summary>
    /// метод добавления корабля в массив короаблей робота
    /// </summary>
    /// <param name="boat">корабль, который надо добавить</param>
    /// <returns></returns>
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
    /// метод выстрела робота по игрооку
    /// </summary>
    /// <param name="player">игрок, с которым играет робот</param>
    /// <returns>true если попал, false если промазал</returns>
    public bool shoot(Player player)
    {
        bool check;
        int countOfSteps = random.Next(0, countOfNotShooted + 1);
        int x = 0;
        int y = 0;
        int countBuf = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (playersField[j, i] == '?')
                {
                    countBuf++;
                }
                if (countBuf == countOfSteps)
                {
                    x = j;
                    y = i;
                }
            }
        }
        char[,] pf = player.getField();
        if (player.getField()[x, y] == '*')
        {
            playersField[x, y] = 'x';
            pf[x, y] = 'x';
            check = true;
            Boat[] robotsBoats = player.getBoats();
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
                Console.WriteLine("Робот убил!");
                fillAround(currentBoat);
            }
            else
            {
                Console.WriteLine("робот ранил!");
            }
        }
        else
        {
            playersField[x, y] = 'o';
            pf[x, y] = 'o';
            check = false;
        }
        player.setField(pf);
        countOfNotShooted--;
        return check;
    }
    private bool isDead(Boat boat)
    {
        int[,] boatsCoords = boat.getCoords();
        for (int i = 0; i < boatsCoords.GetLength(0); i++)
        {
            if (playersField[boatsCoords[i, 1], boatsCoords[i, 2]] == '?')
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
                playersField[x - 1, y] = '.';
                countOfNotShooted--;
            }
            if (x < 4)
            {
                playersField[x + 1, y] = '.';
                countOfNotShooted--;
            }
            if (y > 0)
            {
                playersField[x, y - 1] = '.';
                countOfNotShooted--;
            }
            if (y < 4)
            {
                playersField[x, y + 1] = '.';
                countOfNotShooted--;
            }
        }
        else
        {
            if (boat.getVertical())
            {
                int x = coords[0, 1];
                int y = coords[0, 2];
                if (y > 0 && playersField[x, y - 1] != 'x')
                {
                    playersField[x, y - 1] = '.';
                    countOfNotShooted--;
                }
                if (y < 4 && playersField[x, y + 1] != 'x')
                {
                    playersField[x, y + 1] = '.';
                    countOfNotShooted--;
                }
                for (int i = 0; i < coords.GetLength(0); i++)
                {
                    x = coords[i, 1];
                    y = coords[i, 2];
                    if (x > 0)
                    {
                        playersField[x - 1, y] = '.';
                        countOfNotShooted--;
                    }
                    if (x < 4)
                    {
                        playersField[x + 1, y] = '.';
                        countOfNotShooted--;
                    }
                }
                x = coords[coords.GetLength(0) - 1, 1];
                y = coords[coords.GetLength(0) - 1, 2];
                if (y > 0 && playersField[x, y - 1] != 'x')
                {
                    playersField[x, y - 1] = '.';
                    countOfNotShooted--;
                }
                if (y < 4 && playersField[x, y + 1] != 'x')
                {
                    playersField[x, y + 1] = '.';
                    countOfNotShooted--;
                }
            }
            else
            {
                int x = coords[0, 1];
                int y = coords[0, 2];
                if (x > 0 && playersField[x - 1, y] != 'x')
                {
                    playersField[x - 1, y] = '.';
                    countOfNotShooted--;
                }
                if (x < 4 && playersField[x + 1, y] != 'x')
                {
                    playersField[x + 1, y] = '.';
                    countOfNotShooted--;
                }
                for (int i = 0; i < coords.GetLength(0); i++)
                {
                    x = coords[i, 1];
                    y = coords[i, 2];
                    if (y > 0)
                    {
                        playersField[x, y - 1] = '.';
                        countOfNotShooted--;
                    }
                    if (y < 4)
                    {
                        playersField[x, y + 1] = '.';
                        countOfNotShooted--;
                    }
                }
                x = coords[coords.GetLength(0) - 1, 1];
                y = coords[coords.GetLength(0) - 1, 2];
                if (x > 0 && playersField[x - 1, y] != 'x')
                {
                    playersField[x - 1, y] = '.';
                    countOfNotShooted--;
                }
                if (x < 4 && playersField[x + 1, y] != 'x')
                {
                    playersField[x + 1, y] = '.';
                    countOfNotShooted--;
                    
                }
            }
        }
    }
    /// <summary>
    /// метод для проверки завершения игры
    /// </summary>
    /// <param name="player">игрок, с которым играет робот</param>
    /// <returns>true если робот победил игрока, false если нет</returns>
    public bool isWin(Player player)
    {
        char[,] pf = player.getField();
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (pf[i, j] == '*')
                {
                    return false;
                }
            }
        }
        return true;
    }
}