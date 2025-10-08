using System;
namespace Proekt1_Telyatnikova_ISP_231
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                double result = 0;
                bool isvalid = true;
                while (isvalid)
                {
                    Console.WriteLine("Калькулятор площадей геометрических фигур");
                    Console.WriteLine("Выберите фигуру:");
                    Console.WriteLine("1. Круг");
                    Console.WriteLine("2. Прямоугольник");
                    Console.WriteLine("3. Квадрат");
                    Console.WriteLine("4. Треугольник (по основанию и высоте)");
                    Console.WriteLine("5. Треугольник (по трем сторонам)");
                    Console.WriteLine("6. Трапеция");
                    Console.WriteLine("7. Ромб (по диагоналям)");
                    Console.WriteLine("8. Параллелограмм");
                    Console.WriteLine("9. Эллипс");
                    Console.WriteLine("10. Шестиугольник");
                    Console.Write("Введите номер фигуры: ");
                    int n = int.Parse(Console.ReadLine());
                    switch (n)
                    {
                        case 1:
                            result = CalculateCircle();
                            break;
                        case 2:
                            result = CalculateRectangle();
                            break;
                        case 3:
                            result = CalculateSquare();
                            break;
                        case 4:
                            result = CalculateTriangle1();
                            break;
                        case 5:
                            result = CalculateTriangle2();
                            break;
                        case 6:
                            result = CalculateTrape();
                            break;
                        case 7:
                            result = CalculateRhombus();
                            break;
                        case 8:
                            result = CalculateParallelogram();
                            break;
                        case 9:
                            result = CalculateEllipse();
                            break;
                        case 10:
                            result = CalculateHexagon();
                            break;
                        default:
                            Console.WriteLine("Нет такого варианта ответа.");
                            return;
                    }
                    Console.WriteLine($"Площадь фигуры: {result}");
                    Console.Write("Хотите посчитать еще раз? (да/нет): ");
                    string answer = Console.ReadLine().ToLower();
                    if (answer == "нет")
                    {
                        break;
                    }
                }
            }
            catch(FormatException ex)
            {
                Console.WriteLine($"Неверный формат: {ex.Message}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { Console.WriteLine("Работа программы завершена."); }
        }
        static double CalculateCircle()
        {
            Console.Write("Введите радиус: ");
            double r = double.Parse(Console.ReadLine());
            return Math.PI * r * r;
        }
        static double CalculateRectangle()
        {
            Console.Write("Введите длину: ");
            double length = double.Parse(Console.ReadLine());
            Console.Write("Введите ширину: ");
            double width = double.Parse(Console.ReadLine());
            return length * width;
        }
        static double CalculateSquare()
        {
            Console.Write("Введите сторону: ");
            double s = double.Parse(Console.ReadLine());
            return s * s;
        }
        static double CalculateTriangle1()
        {
            Console.Write("Введите основание: ");
            double osn = double.Parse(Console.ReadLine());
            Console.Write("Введите высоту: ");
            double height = double.Parse(Console.ReadLine());
            return 0.5 * osn * height;
        }
        static double CalculateTriangle2()
        {
            Console.Write("Введите сторону a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Введите сторону b: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Введите сторону c: ");
            double c = double.Parse(Console.ReadLine());
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
        static double CalculateTrape()
        {
            Console.Write("Введите верхнее основание: ");
            double osn1 = double.Parse(Console.ReadLine());
            Console.Write("Введите нижнее основание: ");
            double osn2 = double.Parse(Console.ReadLine());
            Console.Write("Введите высоту: ");
            double height = double.Parse(Console.ReadLine());
            return 0.5 * (osn1 + osn2) * height;
        }
        static double CalculateRhombus()
        {
            Console.Write("Введите первую диагональ: ");
            double c = double.Parse(Console.ReadLine());
            Console.Write("Введите вторую диагональ: ");
            double d = double.Parse(Console.ReadLine());
            return 0.5 * c * d;
        }
        static double CalculateParallelogram()
        {
            Console.Write("Введите основание: ");
            double osn3 = double.Parse(Console.ReadLine());
            Console.Write("Введите высоту: ");
            double height = double.Parse(Console.ReadLine());
            return osn3 * height;
        }
        static double CalculateEllipse()
        {
            Console.Write("Введите большую полуось: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Введите малую полуось: ");
            double b = double.Parse(Console.ReadLine());
            return Math.PI * a * b;
        }
        static double CalculateHexagon()
        {
            Console.Write("Введите длину стороны: ");
            double s = double.Parse(Console.ReadLine());
            return (3 * Math.Sqrt(3) / 2) * Math.Pow(s, 2);
        }
    }
}