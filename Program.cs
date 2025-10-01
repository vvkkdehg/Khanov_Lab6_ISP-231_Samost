//Задание 1.
#pragma warning disable
try
{
    Console.WriteLine("Добро пожаловать в калькулятор!");
    while (true)
    {
        Console.Write("Нажмите Enter, если хотите продолжить работу с калькулятором. (Введите exit, чобы выйти): ");
        string sost = Console.ReadLine();
        if (sost != "exit")
        {
            Console.Write("Введите первое число: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            double num2 = double.Parse(Console.ReadLine());
            Console.Write("Введите операцию (+, -, *, /, ^): ");
            string oper = Console.ReadLine();
            double result = 0;
            switch (oper)
            {
                case "+":
                    Console.WriteLine(Add(num1, num2));
                    break;
                case "-":
                    Console.WriteLine(Minus(num1, num2));
                    break;
                case "*":
                    Console.WriteLine(Mult(num1, num2));
                    break;
                case "^":
                    Console.WriteLine(Stepen(num1, num2));
                    break;
                case "/":
                    if (num2 == 0)
                        throw new DivideByZeroException("Делить на ноль нельзя!");
                    else Console.WriteLine(Delen(num1, num2));
                    break;
                default:
                    Console.WriteLine("Неизвестная операция");
                    break;
            }
        }
        else
        {
            Console.WriteLine("До скорых встреч!");
            break;
        }
    }
    
}

catch (Exception ex)
{
    Console.WriteLine($"{ex.Message}");
}
finally
{
    Console.WriteLine("Работа калькулятора завершена");
}
static double Add(double a, double b) { return a + b; }
static double Minus(double a, double b) { return a - b; }
static double Mult(double a, double b) { return a * b; }
static double Delen(double a, double b) { return a / b; }
static double Stepen(double a, double b) { return Math.Pow(a, b); }

Console.WriteLine();

//Задание 3.  Проверка деления с защитой от ошибок
Console.WriteLine("Добро пожаловать в программу для деления чисел");
Console.Write("Введите первое число: ");
double number1 = double.Parse(Console.ReadLine());
Console.Write("Введите второе число: ");
while (true)
{
    double number2 = double.Parse(Console.ReadLine());
    if (number2 == 0)
    {
        Console.WriteLine("Делить на ноль нельзя! Введите новое число: ");
        continue;
    }
    else { 
        Console.WriteLine(number1 / number2); 
        break;
    }
}

Console.WriteLine();
//Задание 4. Проверка корректности ввода
while (true)
{
    try
    {
        Console.Write("Введите целое число: ");
        int ch = int.Parse(Console.ReadLine());
        Console.WriteLine($"Ваше число - {ch}");
        break;
    }
    catch (FormatException)
    {
        Console.WriteLine("Не целое число! Введите корректное значение:");
    }
}
Console.WriteLine("Программа завершена");

//Задание 5. Отладка калькулятора с ошибками
//Console.Write("Введите первое число: ");
//double numb1 = Convert.ToInt32(Console.ReadLine()); // Выдаст ошибку на double числах и тексте

//Console.Write("Введите второе число: ");
//double numb2 = Convert.ToInt32(Console.ReadLine()); // Выдаст ошибку на double числах и тексте
//Console.Write("Введите операцию (+, -, *, /): ");
//string operat = Console.ReadLine();

//double resultat = 0;

//switch (operat)
//{
//    case "+":
//        resultat = numb1 + numb1; // Суммируются одинаковые зачения
//        break;
//    case "-":
//        resultat = numb1 - numb2;
//        break;
//    case "+": //Два раза case "+" вместо case "*"
//        resultat = numb1 + numb2; // Должно быть умножение
//        break;
//    case "/": //Нет проверки деления на ноль
//        resultat = numb1 / numb2; // Ошибка если будет numb2 = 0
//        break;
//    default:
//        Console.WriteLine("Неизвестная операция");
//        break;
//}

// Результат выводится даже при неизвестной операции
//Console.WriteLine($"Результат: {resultat}");

double numb1 = 0;
double numb2 = 0;
try
{
    Console.Write("Введите первое число: ");
    numb1 = double.Parse(Console.ReadLine());

    Console.Write("Введите второе число: ");
    numb2 = double.Parse(Console.ReadLine());
}
catch (FormatException)
{
    Console.WriteLine("Введено не число!");
    return;
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
    return;
}

Console.Write("Введите операцию (+, -, *, /): ");
string operat = Console.ReadLine();

double resultat = 0;
bool flag = true; // Флаг правильной операции

switch (operat)
{
    case "+":
        resultat = numb1 + numb2;
        break;
    case "-":
        resultat = numb1 - numb2;
        break;

    case "*": //Исправлен дублирующий case "+" на case "*"
        resultat = numb1 * numb2;
        break;
    case "/":
        if (numb2 == 0) // Добавлена проверка деления на ноль
        {
            Console.WriteLine("Делить на ноль нельзя!");
            flag = false;
        }
        else
        {
            resultat = numb1 / numb2;
        }
        break;
    default: //Выход из программы при неизвестной операции
        Console.WriteLine("Не знаю такой операции");
        flag = false;
        break;
}

// Вывод результата только при правильной операции
if (flag)
{
    Console.WriteLine($"Результат: {resultat}");
}
