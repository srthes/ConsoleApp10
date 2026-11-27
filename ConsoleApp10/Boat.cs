public class Boat
{
    int[,] coordsOfParts;
    bool isVertical;
    bool isSingle = false;
    /// <summary>
    /// конструктор
    /// </summary>
    /// <param name="numberOfParts">количество палуб</param>
    public Boat(int numberOfParts)
    {
        coordsOfParts = new int[numberOfParts, 3];
    }
    public bool getSingle()
    {
        return isSingle;
    }
    public void setSingle(bool isSingle)
    {
        this.isSingle = isSingle;
    }
    public bool getVertical()
    {
        return isVertical;
    }
    public void setVertical(bool isVertical)
    {
        this.isVertical = isVertical;
    }
    public int[,] getCoords()
    {
        return coordsOfParts;
    }
    /// <summary>
    /// метод для добавления части корабля
    /// </summary>
    /// <param name="x">координата части по x</param>
    /// <param name="y">координата части по y</param>
    public void addPart(int x, int y)
    {
        int i = 0;
        while (coordsOfParts[i, 0] == 1)
        {
            i++;
        }
        coordsOfParts[i, 0] = 1;
        coordsOfParts[i, 1] = x;
        coordsOfParts[i, 2] = y;
    }
    /// <summary>
    /// метод, который проверяет, есть ли часть коробля на координатах x,y
    /// </summary>
    /// <param name="x">координата x</param>
    /// <param name="y">координата y</param>
    /// <returns>true если да, false если нет</returns>
    public bool containsPart(int x, int y)
    {
        for (int i = 0; i < coordsOfParts.GetLength(0); i++)
        {
            if (coordsOfParts[i, 1] == x && coordsOfParts[i, 2] == y)
            {
                return true;
            }
        }
        return false;
    }
}