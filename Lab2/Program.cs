using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    
      public class Program
      {

            public static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=================================================");
                Console.WriteLine("|    МАГАЗИН ЕЛЕКТРОТЕХНІКИ | ГОЛОВНЕ МЕНЮ      |");
                Console.WriteLine("=================================================");
                Console.WriteLine("");

                Console.WriteLine("================ ОСНОВНІ БІЗНЕС-ПРОЦЕСИ ===================");
                Console.WriteLine("1. Покупка ");
                Console.WriteLine("2. Продажі (Оформлення чеків, транзакції)");
                Console.WriteLine("3. Постачання (Оформлення приходу товару на склад)");
                Console.WriteLine("4. Гарантія та Сервіс (Облік випадків, терміни гарантії)");
                Console.WriteLine("");
                Console.WriteLine("======================== АНАЛІТИКА ========================");
                Console.WriteLine("5. Аналітика (Статистика продажів, звіти)");
                Console.WriteLine("");
                Console.WriteLine("-----------------------------------------------------------");
                Console.WriteLine("0. Вихід з програми");
                Console.WriteLine("");
                Console.WriteLine("-----------------------------------------------------------");
                Console.WriteLine("Вибуріть номер опції (0-5): ");
                Console.ResetColor();

                double choice = Check();


                switch (choice)
                {
                    case 1:
                        CatalogAndInventory();
                        break;
                    case 2:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        Main(args);
                        break;
                    case 3:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        Main(args);
                        break;
                    case 4:
                        ServiceAndWarrantyMenu();
                        break;
                    case 5:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        Main(args);
                        break;
                    case 0:
                        Console.WriteLine("Вихід з програми. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                        Console.WriteLine("Натисніть будь-яку клавішу, щоб повернутися до головного меню...");
                        Console.ReadKey();
                        Main(args);
                        break;
                }






            }

               public static void CatalogAndInventory()
               {
                Console.Clear();
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("================ Покупка ==================");
                Console.ResetColor();
                Console.WriteLine();

                //Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Товари які є в наявності: ");
                Console.WriteLine("Телевізор - 10000 грн/шт");
                Console.WriteLine("Телефон - 20000 грн/шт");
                Console.WriteLine("Ноутбук - 30000 грн/шт");
                Console.WriteLine("PS 5 - 25000 грн/шт");
                Console.WriteLine("Планшет - 15000 грн/шт");
                Console.WriteLine("Геймпад - 3000 грн/шт");
                //Console.ResetColor();
                Console.ReadLine();
                Console.WriteLine();

                //Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("==== Введіть кількість товарів яких вам потрібно ====");
                Console.WriteLine();

                double TVPrice = 10000;
                double PhonePrice = 20000;
                double LaptopPrice = 30000;
                double PS5Price = 25000;
                double TabletPrice = 15000;
                double GamepadPrice = 3000;

                Console.Write("Введіть кількість телевізорів (шт): ");

                double amountTV = Check();

                Console.Write("Введіть кількість телефонів (шт): ");
                double amountPhone = Check();

                Console.Write("Введіть кількість ноутбуків (шт): ");
                double amountLaptop = Check();

                Console.Write("Введіть кількість PS 5 (шт): ");
                double amountPS5 = Check();

                Console.Write("Введіть кількість планшетів (шт): ");
                double amountTablet = Check();

                Console.Write("Введіть кількість геймпадів (шт): ");
                double amountGamepad = Check();
                //Console.ResetColor();
                Console.WriteLine("\n");

                //Console.ForegroundColor = ConsoleColor.Yellow;
                double totalTV = amountTV * TVPrice;
                double totalPhone = amountPhone * PhonePrice;
                double totalLaptop = amountLaptop * LaptopPrice;
                double totalPS5 = amountPS5 * PS5Price;
                double totalTablet = amountTablet * TabletPrice;
                double totalGamepad = amountGamepad * GamepadPrice;
                double totalPrice = totalTV + totalPhone + totalLaptop + totalPS5 + totalTablet + totalGamepad;

                Console.WriteLine("Загальна сума: " + totalPrice + " грн");

                double randomDiscount;
                if (totalPrice >= 500000)
                {
                    randomDiscount = 50;
                }
                else if (totalPrice >= 250000)
                {
                    randomDiscount = 30;
                }
                else if (totalPrice >= 100000)
                {
                    randomDiscount = 10;
                }
                else
                {
                    randomDiscount = 0;
                }
                randomDiscount = Math.Round(randomDiscount, 0);
                Console.WriteLine("Знижка: " + randomDiscount + "%");

                double discountAmount = totalPrice * (randomDiscount / 100);
                discountAmount = Math.Round(discountAmount, 2);
                Console.WriteLine("Сума зі знижкою: " + discountAmount + " грн");

                double SqrtrValue = Math.Sqrt(totalPrice);
                SqrtrValue = Math.Round(SqrtrValue, 2);
                Console.WriteLine("Квадратний корінь від загальної суми: " + SqrtrValue);
                //Console.ResetColor();
                Console.ReadLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("       Дякуємо за покупку!");
                Console.WriteLine();
                Console.WriteLine("Ви придбали: ");
                Console.WriteLine("Телевізор - " + amountTV + " шт");
                Console.WriteLine("Телефон - " + amountPhone + " шт");
                Console.WriteLine("Ноутбук - " + amountLaptop + " шт");
                Console.WriteLine("PS 5 - " + amountPS5 + " шт");
                Console.WriteLine("Планшет - " + amountTablet + " шт");
                Console.WriteLine("Геймпад - " + amountGamepad + " шт");
                Console.WriteLine("Гарного дня, до зустрічі!");                          
                Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                Console.ReadKey();
                Console.ResetColor();
                Main(new string[] { });
               }
            public static double Check()
            {
                double isNumber = 0;
                try
                {
                    isNumber = double.Parse(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Непередбачена помилка: {ex.Message}");
                    Console.WriteLine("Введіть число ще раз ");
                    return Check();
                }
                return isNumber;
            }
            public static void ServiceAndWarrantyMenu()
            {

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==========================================================");
                Console.WriteLine("|   УПРАВЛІННЯ ГАРАНТІЄЮ та СЕРВІСНИМ ОБСЛУГОВУВАННЯМ   |");
                Console.WriteLine("==========================================================");

                Console.WriteLine("1.ЗАРЕЄСТРУВАТИ НОВИЙ ГАРАНТІЙНИЙ ВИПАДОК");
                Console.WriteLine("2.ПЕРЕВІРИТИ ТЕРМІН ГАРАНТІЇ ТОВАРУ");
                Console.WriteLine("3.ПЕРЕГЛЯНУТИ СЕРВІСНІ ЗАМОВЛЕННЯ");
                Console.WriteLine("4.ВИДАЧА ТОВАРУ з Ремонту");
                Console.WriteLine("");
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine("0.ВЕРНУТИСЯ ДО ГОЛОВНОГО МЕНЮ");
                Console.WriteLine();
                Console.WriteLine("----------------------------------------------------------");
                Console.Write("Введіть номер опції (0-4): ");
                double choice1 = Check();

                switch (choice1)
                {
                    case 1:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        ServiceAndWarrantyMenu();
                        break;
                    case 2:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        ServiceAndWarrantyMenu();
                        break;
                    case 3:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        ServiceAndWarrantyMenu();
                        break;
                    case 4:
                        Console.WriteLine("Ця функція тимчасово не доступна!");
                        Console.WriteLine("Натисніть будь-яку клавішу щоб продовжити...");
                        Console.ReadKey();
                        ServiceAndWarrantyMenu();
                        break;
                    case 0:
                        Main(new string[] { });
                        break;
                    default:
                        Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                        Console.ReadKey();
                        ServiceAndWarrantyMenu();
                        break;
                }
                Console.ResetColor();
            }
      }
}
