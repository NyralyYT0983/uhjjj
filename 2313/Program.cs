using System.Globalization;

class ComplexNumber
{
    private double real;
    private double imaginary;

    public double Real
    {
        get { return real; }
        set { real = value; }
    }

    public double Imaginary
    {
        get { return imaginary; }
        set { imaginary = value; }
    }

    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public ComplexNumber Add(ComplexNumber other)
    {
        return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
    }

    public ComplexNumber Subtract(ComplexNumber other)
    {
        return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
    }

    public ComplexNumber Multiply(ComplexNumber other)
    {
        return new ComplexNumber(
            Real * other.Real - Imaginary * other.Imaginary,
            Real * other.Imaginary + Imaginary * other.Real);
    }

    public ComplexNumber Divide(ComplexNumber other)
    {
        double denominator =
            other.Real * other.Real +
            other.Imaginary * other.Imaginary;

        if (Math.Abs(denominator) < double.Epsilon)
            throw new DivideByZeroException("Деление на комплексный ноль невозможно!");

        return new ComplexNumber(
            (Real * other.Real + Imaginary * other.Imaginary) / denominator,
            (Imaginary * other.Real - Real * other.Imaginary) / denominator);
    }

    public ComplexNumber GetOpposite()
    {
        return new ComplexNumber(-Real, -Imaginary);
    }

    public double GetModule()
    {
        return Math.Sqrt(Real * Real + Imaginary * Imaginary);
    }

    public double GetArgument()
    {
        return Math.Atan2(Imaginary, Real);
    }

    public ComplexNumber GetConjugate()
    {
        return new ComplexNumber(Real, -Imaginary);
    }

    public ComplexNumber Square()
    {
        return Multiply(this);
    }

    public ComplexNumber Power(int exponent)
    {
        if (exponent == int.MinValue)
            throw new ArgumentOutOfRangeException(
                nameof(exponent),
                "Абсолютное значение степени слишком велико.");

        if (exponent == 0)
            return new ComplexNumber(1, 0);

        long exponentMagnitude = exponent > 0 ? exponent : -(long)exponent;
        ComplexNumber result = new ComplexNumber(1, 0);
        ComplexNumber baseValue = this;

        while (exponentMagnitude > 0)
        {
            if ((exponentMagnitude & 1) == 1)
                result = result.Multiply(baseValue);

            exponentMagnitude >>= 1;
            if (exponentMagnitude > 0)
                baseValue = baseValue.Multiply(baseValue);
        }

        return exponent < 0
            ? new ComplexNumber(1, 0).Divide(result)
            : result;
    }

    public bool IsEqual(ComplexNumber other)
    {
        return this == other;
    }

    public void Display()
    {
        Console.WriteLine(this);
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return a.Add(b);
    }

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
    {
        return a.Subtract(b);
    }

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
    {
        return a.Multiply(b);
    }

    public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)
    {
        return a.Divide(b);
    }

    public static bool operator ==(ComplexNumber? a, ComplexNumber? b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a is null || b is null)
            return false;

        return a.Real == b.Real && a.Imaginary == b.Imaginary;
    }

    public static bool operator !=(ComplexNumber? a, ComplexNumber? b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is ComplexNumber other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public override string ToString()
    {
        if (Imaginary == 0)
            return $"{Real.ToString(CultureInfo.InvariantCulture)}";

        if (Real == 0)
            return $"{Imaginary.ToString(CultureInfo.InvariantCulture)}i";

        string sign = Imaginary >= 0 ? "+" : "-";
        return $"({Real.ToString(CultureInfo.InvariantCulture)} {sign} " +
               $"{Math.Abs(Imaginary).ToString(CultureInfo.InvariantCulture)}i)";
    }
}

class Program
{
    private static readonly List<string> history = new();

    private static double ReadDouble(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (input is null)
                throw new InvalidOperationException("Поток ввода завершен.");

            if (double.TryParse(
                    input?.Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double value) &&
                !double.IsInfinity(value) &&
                !double.IsNaN(value))
            {
                return value;
            }

            Console.WriteLine("Ошибка! Введите корректное конечное число.");
        }
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (input is null)
                throw new InvalidOperationException("Поток ввода завершен.");

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Ошибка! Введите целое число.");
        }
    }

    private static ComplexNumber ReadComplex(string name)
    {
        Console.WriteLine($"\n{name}:");
        double real = ReadDouble("Real = ");
        double imaginary = ReadDouble("Imaginary = ");
        return new ComplexNumber(real, imaginary);
    }

    private static void SaveHistory(string operation)
    {
        history.Add(operation);
    }

    private static void ShowHistory()
    {
        Console.WriteLine("\n=== ИСТОРИЯ ОПЕРАЦИЙ ===");
        if (history.Count == 0)
        {
            Console.WriteLine("История пуста.");
            return;
        }

        for (int i = 0; i < history.Count; i++)
            Console.WriteLine($"{i + 1}. {history[i]}");
    }

    private static void Main()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("   КОМПЛЕКСНЫЙ КАЛЬКУЛЯТОР");
        Console.WriteLine("==============================");

        while (true)
        {
            try
            {
                ComplexNumber z1 = ReadComplex("Первое число");
            ComplexNumber z2 = ReadComplex("Второе число");

            Console.WriteLine("\nВЫБЕРИТЕ ОПЕРАЦИЮ:");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Модуль первого числа");
            Console.WriteLine("6. Аргумент первого числа");
            Console.WriteLine("7. Сопряженное число");
            Console.WriteLine("8. Квадрат первого числа");
            Console.WriteLine("9. Возведение в степень");
            Console.WriteLine("10. Противоположное число");
            Console.WriteLine("11. Сравнение чисел");
            Console.WriteLine("12. История операций");
            Console.WriteLine("13. Выход");

            int choice = ReadInt("\nВаш выбор: ");

            try
            {
                switch (choice)
                {
                    case 1:
                    {
                        ComplexNumber result = z1 + z2;
                        Console.WriteLine($"\nРезультат:\n{z1} + {z2} = {result}");
                        SaveHistory($"{z1} + {z2} = {result}");
                        break;
                    }
                    case 2:
                    {
                        ComplexNumber result = z1 - z2;
                        Console.WriteLine($"\nРезультат:\n{z1} - {z2} = {result}");
                        SaveHistory($"{z1} - {z2} = {result}");
                        break;
                    }
                    case 3:
                    {
                        ComplexNumber result = z1 * z2;
                        Console.WriteLine($"\nРезультат:\n{z1} * {z2} = {result}");
                        SaveHistory($"{z1} * {z2} = {result}");
                        break;
                    }
                    case 4:
                    {
                        ComplexNumber result = z1 / z2;
                        Console.WriteLine($"\nРезультат:\n{z1} / {z2} = {result}");
                        SaveHistory($"{z1} / {z2} = {result}");
                        break;
                    }
                    case 5:
                    {
                        double result = z1.GetModule();
                        Console.WriteLine($"\nМодуль: |{z1}| = {result}");
                        SaveHistory($"Модуль |{z1}| = {result}");
                        break;
                    }
                    case 6:
                    {
                        double radians = z1.GetArgument();
                        double degrees = radians * 180 / Math.PI;
                        Console.WriteLine($"\nАргумент: {radians} рад. ({degrees} градусов)");
                        SaveHistory($"Аргумент {z1} = {radians} рад.");
                        break;
                    }
                    case 7:
                    {
                        ComplexNumber result = z1.GetConjugate();
                        Console.WriteLine($"\nСопряженное число: {result}");
                        SaveHistory($"Сопряженное число {z1} = {result}");
                        break;
                    }
                    case 8:
                    {
                        ComplexNumber result = z1.Square();
                        Console.WriteLine($"\nКвадрат: {z1}² = {result}");
                        SaveHistory($"Квадрат {z1} = {result}");
                        break;
                    }
                    case 9:
                    {
                        int exponent = ReadInt("Введите степень: ");
                        ComplexNumber result = z1.Power(exponent);
                        Console.WriteLine($"\nРезультат:\n{z1}^{exponent} = {result}");
                        SaveHistory($"{z1}^{exponent} = {result}");
                        break;
                    }
                    case 10:
                    {
                        ComplexNumber result = z1.GetOpposite();
                        Console.WriteLine($"\nПротивоположное число: {result}");
                        SaveHistory($"Противоположное число {z1} = {result}");
                        break;
                    }
                    case 11:
                    {
                        bool equal = z1.IsEqual(z2);
                        Console.WriteLine(equal ? "\nЧисла равны." : "\nЧисла не равны.");
                        Console.WriteLine("Через оператор != : " + (z1 != z2));
                        SaveHistory($"Сравнение {z1} и {z2}: {equal}");
                        break;
                    }
                    case 12:
                        ShowHistory();
                        break;
                    case 13:
                        Console.WriteLine("\nПрограмма завершена.");
                        return;
                    default:
                        Console.WriteLine("\nНеверный пункт меню!");
                        break;
                }
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("\nОшибка: " + ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("\nОшибка: " + ex.Message);
            }

                Console.WriteLine("\n------------------------------");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("\n" + ex.Message);
                return;
            }
        }
    }
}
