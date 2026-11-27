/// <summary>
/// класс для части "угадай число"
/// </summary>
public class ArraySorter
{
    private int n;
    /// <summary>
    /// конструктор без параметров
    /// </summary>
    public ArraySorter()
    {
        n = 10;
    }
    /// <summary>
    /// конструктор с параметром
    /// </summary>
    /// <param name="n">длина массива</param>
    public ArraySorter(int n)
    {
        this.n = n;
    }
    /// <summary>
    /// главный исполняемый метод
    /// </summary>
    public void sorts()
    {
        int[] a = new int[n];
        Random random = new Random();
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = random.Next(0, 101);
        }
        Console.Write("[");
        for (int i = 0; i < a.Length; i++)
        {
            if (i != a.Length - 1)
            {
                Console.Write(a[i] + ", ");
            }
            else
            {
                Console.WriteLine(a[i] + "]");
            }
        }
        int[] b = (int[])a.Clone();
        Console.WriteLine("Сортировка пузырьком");
        int start1 = DateTime.Now.Millisecond;
        bool isAllRight = false;
        while (!isAllRight)
        {
            isAllRight = true;
            for (int i = 0; i < a.Length - 1; i++)
            {
                if (a[i] > a[i + 1])
                {
                    isAllRight = false;
                    int buf = a[i];
                    a[i] = a[i + 1];
                    a[i + 1] = buf;
                }
            }
        }
        Console.Write("[");
        for (int i = 0; i < a.Length; i++)
        {
            if (i != a.Length - 1)
            {
                Console.Write(a[i] + ", ");
            }
            else
            {
                Console.WriteLine(a[i] + "]");
            }
        }
        Console.WriteLine("Время:" + (DateTime.Now.Millisecond - start1) + "мс");
        Console.WriteLine("Сортировка перемешиванием");
        int start = DateTime.Now.Millisecond;
        int left = 0;
        int right = b.Length - 1;
        for (int i = 0; i < b.Length / 2; i++)
        {
            for (int j = left; j <= right - 1; j++)
            {
                if (b[j + 1] < b[j])
                {
                    int buf = b[j];
                    b[j] = b[j + 1];
                    b[j + 1] = buf;
                }
            }
            right--;
            for (int j = right; j >= left + 1; j--)
            {
                if (b[j] < b[j - 1])
                {
                    int buf = b[j];
                    b[j] = b[j - 1];
                    b[j - 1] = buf;
                }

            }
            left++;
        }
        Console.Write("[");
        for (int i = 0; i < b.Length; i++)
        {
            if (i != b.Length - 1)
            {
                Console.Write(b[i] + ", ");
            }
            else
            {
                Console.WriteLine(b[i] + "]");
            }
        }
        Console.WriteLine("Время: " + (DateTime.Now.Millisecond - start) + "мс");
    }
}