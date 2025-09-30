//void SayHello() => Console.WriteLine("Hello");
//SayHello();
/*
 * zad1
 */
//void SayGame() => Console.WriteLine("Моя любимая игра Call Of Duty");
//SayGame();

//Console.Write("Введите своё имя: ");
//string? name = Console.ReadLine();
//Console.Write("Введите ваш язык(русский, немецкий, английский): ");
//string language = Console.ReadLine()!.ToLower();

//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Getun Tag {name}!");
//switch (language)
//{
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден!"); break;
//}

//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Console.WriteLine("Как тебя зовут?");
//Console.Write("Введите своё имя: ");
//string? name = Console.ReadLine();
//Print(message: $"Твоё имя : {name}");

/*
 * zad2
 */
//void PrintPerson(string personName, int Age)
//{
//    Console.WriteLine(personName);
//    Console.WriteLine(Age);
//}
//Console.Write("Введите имя: ");
//string? name = Console.ReadLine();
//Console.Write("Введите ваш возраст: ");
//int age = int.Parse(Console.ReadLine());

//PrintPerson(personName: $"{name}", Age: age);

//string GetMessage()
//{
//    return "Hello";
//    Console.WriteLine("gg");
//}
//Console.WriteLine(GetMessage());
//void PrintPerson(string name, int age)
//{
//    if (age > 120|| age < 1)
//    {
//        Console.WriteLine("Недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"Имя: {name} Возраст: {age}");

//}
//PrintPerson("Алексей", age: 32);
//PrintPerson("Dunkan", age: 1234);

//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"Случайное число:{number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"Случайное число: {randomDouble}");


//void show() => Console.WriteLine("Добро пожаловать в консольный " +
//    "прогноз погоды!");
//void showW() => Console.WriteLine("Спасибо за использование " +
//    "нашего прогноза! Хорошего дня!");

//string GetWeather()
//{
//    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//show();
//string currentWeather = GetWeather();
//Console.WriteLine($"Погода на сегодня: {currentWeather}");
//showW();


//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(4);
//int factorial2 = Factorial(5);
//int factorial3 = Factorial(6);
//Console.WriteLine($"Факториал числа 4 = {factorial}");
//Console.WriteLine($"Факториал числа 5 = {factorial2}");
//Console.WriteLine($"Факториал числа 6 = {factorial3}");

//void Compare(int[] num1, int[] num2)
//{
//    int num1Sum = 0;
//    int num2Sum = 0;
//    foreach (int number in num1)
//    {
//        num1Sum += number;
//    }
//    foreach (int number in num2)
//    {
//        num2Sum += number;
//    }
//    if (num1Sum > num2Sum)
//        Console.WriteLine("сумма чисел из массива num1 больше");
//    else if (num1Sum < num2Sum)
//        Console.WriteLine("сумма чисел из массива num2 больше");
//    else
//        Console.WriteLine("суммы чисел обоих массивов равны");
//}
//int[] num1 = [1, 2, 3];
//int[] num2 = [3, 4, 5, 6, 7];
//Compare(num1, num2);


//int Sum(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;
//    foreach (int number in numbers)
//    {
//        if (IsPassed(number)) result += number;
//    }
//    return result;
//    bool IsPassed(int number)
//    {
//        return number > limit;
//    }
//}
//int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
//int[] numbers2 = [3, -4, 5, -6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sum(numbers2));
//static bool IsPassed(int number, int lim)
//{
//    return number > lim;
//}
//foreach (int number in numbers)
//{
//    if (IsPassed(number, limit)) result += number;
//}

/*
 * zad1 test
 *
 * 1 - ничего
 * 2 - void ShowWelcomeMessage()
 * 3 - Метод вызовет ошибку компиляции
 * 4 - void PrintNumber(int number)
 * 5 - PrintMessage('Hello, World!')
 * 
 */
/*
 * zad2
 */
//Console.Write("Введите своё имя: ");
//string? name = Console.ReadLine();
//void GreetUser() => Console.WriteLine($"\"Привет {name}! " +
//    $"Добро пожаловать в программу!\"");
//GreetUser();
/*
 * zad3
 */
//void AddNumbers(int a, int b)
//{
//    int sum = a + b;
//    Console.WriteLine($"{a} + {b} = {sum}");
//}
//AddNumbers(3, 3);
/*
 * zad4
 */
//bool IsVen(int a)
//{
//    return a % 2 == 0; 
//}
//int number = 1;
//if (IsVen(number))
//{
//    Console.WriteLine("Число чётное");
//}
//else
//{
//    Console.WriteLine("Число не чётное");
//}
/*
 * zad5
 */
//int[] mas = [1,2,3,4,5,6,7,8,9,135,211,534,231,342];
//int max = mas[0];
//void FindMax()
//{
//    for (int i = 0; i < mas.Length; i++)
//    {
//        if (mas[i] > max)
//            max = mas[i];

//    }
//    Console.WriteLine($"Max element: {max}");
//}
//FindMax();
/*
 * zad6
 */
//Console.Write("Введите темпиратуру за окном: ");
//int num = int.Parse(Console.ReadLine());
//void ConvertCelsiusToFahrenheit()
//{
//    double num2 = (num * 9 / 5) + 32;
//    Console.WriteLine($"Ваша темпиратура за окном в фаренгейтах: {num2}");
//}
//ConvertCelsiusToFahrenheit();
/*
 * zad7
 */
//using System.ComponentModel;

//string text = "Hello World!";

//void CountVowels()
//{
//    List<string> bukvi = ["a", "e", "i", "o", "u"];
//    text = text.ToLower();
//    int res = 0;
//    for (int i = 0; i < text.Length; i++)
//    {
//        if (bukvi.Contains(text[i].ToString()))
//        {
//            res++;
//        }
//    }
//    Console.WriteLine($"Кол-во гласных букв: {res}");
//}
//CountVowels();
/*
 * zad8
 */
//Console.Write("Введите длину пароля: ");
//int num = int.Parse(Console.ReadLine());
//string GeneratePassword(int length)
//{
//    string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
//    Random random = new Random();
//    char[] password = new char[length];

//    for (int i = 0; i < length; i++)
//    {
//        int pos = random.Next(letters.Length);
//        password[i] = letters[pos];
//    }
//    return new string(password);
//}

//string pass = GeneratePassword(num);
//Console.WriteLine("Ваш пароль: " + pass);
/*
 * zad9
 */
//Console.Write($"Введите палиндром(слово, которое читается одинаково" +
//    $" слева направо, и справа налево): ");
//string? text = Console.ReadLine();
//bool IsPalindrome(string text)
//{
//    text = text.ToLower();
//    int left = 0;
//    int right = text.Length - 1;

//    while (left < right)
//    {
//        if (text[left] != text[right])
//            return false;

//        left++;
//        right--;
//    }
//    return true;
//}
//bool result = IsPalindrome(text);
//if (result)
//    Console.WriteLine("Строка является палиндромом");
//else
//    Console.WriteLine("Строка не является палиндромом");
/*
 * zad10
 */
//int[] number = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//int[] ReverseArray(int[] mas)
//{
//    int[] reversed = new int[mas.Length];
//    for (int i = 0; i < mas.Length; i++)
//    {
//        reversed[i] = mas[mas.Length - 1 - i];
//    }
//    return reversed;
//}
//void PrintArray(int[] mas)
//{
//    foreach (int num in mas)
//    {
//        Console.Write(num + " ");
//    }
//    Console.WriteLine();
//}
//int[] res = ReverseArray(number);
//PrintArray(number);
//Console.WriteLine("-------------------");
//PrintArray(res);
/*
 * zad11
 */
//Console.WriteLine("Калькулятор:");
//Console.WriteLine("1. Сложение");
//Console.WriteLine("2. Вычитание");
//Console.WriteLine("3. Умножение");
//Console.WriteLine("4. Деление");
//Console.Write("Выберите операцию: ");
//int choice = int.Parse(Console.ReadLine());

//Console.Write("Введите первое число: ");
//int x = int.Parse(Console.ReadLine());
//Console.Write("Введите второе число: ");
//int y = int.Parse(Console.ReadLine());
//int Plus(int a, int b)
//{
//    return a + b;
//}
//int Minus(int a, int b)
//{
//    return a - b;
//}
//int Umnozhenie(int a, int b)
//{
//    return a * b;
//}
//double Del(int a, int b)
//{
//    if (b == 0)
//    {
//        Console.WriteLine("Ошибка!");
//    }
//    return (double)a / b;
//}
//switch (choice)
//{
//    case 1:
//        Console.WriteLine("Результат: " + Plus(x, y));
//        break;
//    case 2:
//        Console.WriteLine("Результат: " + Minus(x, y));
//        break;
//    case 3:
//        Console.WriteLine("Результат: " + Umnozhenie(x, y));
//        break;
//    case 4:
//        Console.WriteLine("Результат: " + Del(x, y));
//        break;
//    default:
//        Console.WriteLine("Нет такой операции.");
//        break;
//}
/*
 * zad12
 */
//Console.Write("Введите простое число: ");
//int num = int.Parse(Console.ReadLine());
//bool IsPrime(int a)
//{
//    for (int i = 2; i * i <= a; i++)
//    {
//        if (a % i == 0)
//        {
//            return false;
//        }
//    }
//    return true;
//}
//void PrintPrimesUpTo(int n)
//{
//    for (int i = 2; i <= n; i++)
//    {
//        if (IsPrime(i))
//            Console.Write(i + " ");
//    }
//    Console.WriteLine();
//}
//bool result = IsPrime(num);
//if (result)
//    Console.WriteLine("Простое число");
//else
//    PrintPrimesUpTo(num);



