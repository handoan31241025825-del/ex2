using System;
class Program
//ex_01.1
    {
        static void Main()
        {
            Console.Write("Nhập số độ Celsius: ");
            int celsius = int.Parse(Console.ReadLine());

            int kelvin = celsius + 273;
            int fahrenheit = celsius * 18 / 10 + 32;

            Console.WriteLine("kelvin= " + kelvin);
            Console.WriteLine("fahrenheit= " + fahrenheit);
        }
    }
//ex_01.2
    {
        static void Main()
        {
            Console.Write("Nhập bán kính hình cầu: ");
            double radius = double.Parse(Console.ReadLine());

            double surface = 4 * Math.PI * Math.Pow(radius, 2);
            double volume = 4.0 / 3.0 * Math.PI * Math.Pow(radius, 3);

            // Xuất ra với 2 chữ số thập phân, dùng dấu phẩy
            Console.WriteLine("Surface: " + surface.ToString("0.00"));
            Console.WriteLine("Volume: " + volume.ToString("0.0"));
        }
    }
//ex_01.3
    {
        static void Main()
        {
            Console.Write("Nhập số thứ nhất: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Nhập số thứ hai: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine(a + " + " + b + " = " + (a + b));
            Console.WriteLine(a + " - " + b + " = " + (a - b));
            Console.WriteLine(a + " x " + b + " = " + (a * b));
            Console.WriteLine(a + " / " + b + " = " + (a / b));
            Console.WriteLine(a + " mod " + b + " = " + (a % b));
        }
    }
 //ex_02.1
    {
        static void Main()
        {
            Console.Write("Nhập số thứ nhất: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhập số thứ hai: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Chọn phép toán (+,-,*,/,%) : ");
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (op)
            {
                case '+': Console.WriteLine($"{a} + {b} = {a + b}"); break;
                case '-': Console.WriteLine($"{a} - {b} = {a - b}"); break;
                case '*': Console.WriteLine($"{a} * {b} = {a * b}"); break;
                case '/':
                    if (b != 0) Console.WriteLine($"{a} / {b} = {a / b}");
                    else Console.WriteLine("Lỗi: chia cho 0!");
                    break;
                case '%':
                    if (b != 0) Console.WriteLine($"{a} % {b} = {a % b}");
                    else Console.WriteLine("Lỗi: chia cho 0!");
                    break;
                default: Console.WriteLine("Phép toán không hợp lệ!"); break;
            }
        }
    }
 //ex_02.2
    {
        static void Main()
        {
            for (int y = -5; y <= 5; y++)
            {
                int x = y * y + 2 * y + 1;
                Console.WriteLine($"y={y} => x={x}");
            }
        }
    }
//ex_02.3
    {
        static void Main()
        {
            Console.Write("Nhập quãng đường (km): ");
            double distance = double.Parse(Console.ReadLine());

            Console.Write("Nhập giờ: ");
            int h = int.Parse(Console.ReadLine());
            Console.Write("Nhập phút: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Nhập giây: ");
            int s = int.Parse(Console.ReadLine());

            double timeHours = h + (m / 60.0) + (s / 3600.0);
            double speedKmh = distance / timeHours;
            double speedMph = speedKmh * 0.621371; // đổi km/h sang miles/h

            Console.WriteLine($"Vận tốc: {speedKmh:F2} km/h");
            Console.WriteLine($"Vận tốc: {speedMph:F2} miles/h");
        }
    }
//ex_02.4
    {
        static void Main()
        {
            Console.Write("Nhập bán kính hình cầu: ");
            double r = double.Parse(Console.ReadLine());

            double surface = 4 * Math.PI * Math.Pow(r, 2);
            double volume = 4.0 / 3.0 * Math.PI * Math.Pow(r, 3);

            Console.WriteLine($"Surface: {surface:F2}");
            Console.WriteLine($"Volume: {volume:F2}");
        }
    }
//ex_02.5
    {
        static void Main()
        {
            Console.Write("Nhập một ký tự: ");
            char c = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if ("aeiouAEIOU".Contains(c))
                Console.WriteLine("=> Đây là nguyên âm.");
            else if (char.IsDigit(c))
                Console.WriteLine("=> Đây là chữ số.");
            else
                Console.WriteLine("=> Đây là ký hiệu khác.");
        }
    }