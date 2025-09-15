using System.Text;

namespace incacloaihinh
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            int choice;

            do
            {
                Console.WriteLine("Menu:");
                Console.WriteLine("1. In hình chữ nhật");
                Console.WriteLine("2. In hình tam giác vuông");
                Console.WriteLine("3. In hình tam giác cân");
                Console.WriteLine("4. Thoát");
                Console.Write("Chọn một tùy chọn (1-4): ");
                string? input = Console.ReadLine();
                if (!int.TryParse(input, out choice) || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        
                        Console.Write("In hình chữ nhật" + "\nNhập chiều rộng (width):");
                        string? str = Console.ReadLine();
                        if (!int.TryParse(str, out int width))
                        {
                            Console.WriteLine("Giá trị không hợp lệ. Vui lòng nhập một số nguyên.");
                            return;
                        }

                        Console.Write("Nhập chiều cao (height): ");
                        string? str1 = Console.ReadLine();
                        if (!int.TryParse(str1, out int height))
                        {
                            Console.WriteLine("Giá trị không hợp lệ. Vui lòng nhập một số nguyên.");
                            return;
                        }

                        Console.WriteLine("\nHình chữ nhật:");

                        for (int i = 0; i < height; i++)
                        {
                            for (int j = 0; j < width; j++)
                            {
                                Console.Write("* ");
                            }
                            Console.WriteLine();
                        }
                        break;
                    case 2:
                        Console.Write("In hình tam giác vuông:");
                        Console.Write("\nbottom-left:\n");
                        for (int i = 1; i <= 5; i++)
                        {
                            for (int j = 1; j <= i; j++)
                                Console.Write("* ");
                            Console.WriteLine();
                        }
                        Console.Write("\ntop-left:\n");
                        for  (int i = 5; i >= 1; i--)
                        {
                            for (int j = 1; j <= i; j++)
                                Console.Write("* ");
                            Console.WriteLine();
                        }
                        Console.Write("\nbottom-right:\n");
                        for (int i = 1; i <= 5; i++)
                        {
                            for (int j = 1; j <= 5 - i; j++)
                                Console.Write("  ");
                            for (int j = 1; j <= i; j++)
                                Console.Write("* ");
                            Console.WriteLine();
                        }
                        Console.Write("\ntop-right:\n");
                        for (int i = 5; i >= 1; i--)
                        {
                            for (int j = 1; j <= 5 - i; j++) 
                                Console.Write("  ");
                            for (int j = 1; j <= i; j++) 
                                Console.Write("* ");
                            Console.WriteLine();
                        }
                        break;
                    case 3:
                        Console.Write("In hình tam giác cân:\n");
                        for (int i = 1; i <= 5; i++)
                        {
                            for (int j = i; j < 5; j++)
                                Console.Write(" ");
                            for (int k = 1; k <= (2 * i - 1); k++)
                                Console.Write("*");
                            Console.WriteLine();
                        }
                        break;
                }

            } while (choice != 4);
        }
    }
}
