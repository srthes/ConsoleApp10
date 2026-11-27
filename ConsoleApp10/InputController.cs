/// <summary>
/// класс контроля ввода
/// </summary>
static class InputController
{
    /// <summary>
    /// метод ввода целого значения
    /// </summary>
    /// <returns>обрабоотанное вводимое пользователем значение</returns>
    public static int inputInt()
    {
        int answer;
        while (!int.TryParse(Console.ReadLine(), out answer))
        {
            Console.Write("Некорректный ввод, попробуйте снова:");
        }
        return answer;
    }
    /// <summary>
    /// метод ввода дробного значения
    /// </summary>
    /// <returns>обрабоотанное вводимое пользователем значение</returns>
    public static double inputDouble()
    {
        double answer;
        while (!double.TryParse(Console.ReadLine(), out answer))
        {
            Console.Write("Некорректный ввод, попробуйте снова:");
        }
        return answer;
    }
    /// <summary>
    /// метод ввода целого значения для меню программы
    /// </summary>
    /// <returns>обрабоотанное вводимое пользователем значение</returns>
    public static int inputIntForMenu(ref bool a)
    {
        int answer;
        if (!int.TryParse(Console.ReadLine(), out answer))
        {
            Console.Write("Некорректный ввод, попробуйте снова:");
            a = true;
        }
        return answer;
    }
    /// <summary>
    /// метод ввода целого значения с дополнительной проверкой для функции (значение переменной a)
    /// </summary>
    /// <returns>обрабоотанное вводимое пользователем значение переменной a</returns>
    public static double inputFunctionDoubleA()
    {
        double a;
        while (!double.TryParse(Console.ReadLine(), out a) || Math.Cos(a * Math.PI / 180) == 1)
        {
            Console.Write("Неверный ввод. Попробуйте снова:");
        }
        return a;
    }
    /// <summary>
    /// метод ввода целого значения с дополнительной проверкой для функции (значение переменной b)
    /// </summary>
    /// <returns>обрабоотанное вводимое пользователем значение переменной b</returns>
    public static double inputFunctionDoubleB()
    {
        double b;
        while (!double.TryParse(Console.ReadLine(), out b) || b == 0)
        {
            Console.Write("Неверный ввод. Попробуйте снова:");
        }
        return b;
    }
}