/*Банковская задача.
 Вход: сумма срок входа.
Вход: сумма на счету в конце срока.
Особенность: Банковский процент начисляется с помощью ДСЧ.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBAG
{
    internal class Program
    {
        /// <summary>
        /// Точка входа/выхода из приложения
        /// </summary>
        /// <param name="args">Параметры командной строки</param>
        static void Main(string[] args)
        {
            //Обьявление величин
            double summa,percent,summaTotal, summaInDay;
            string temp;
            int countDays;

            //Ввод данных с клавиатуры
            //******************Ввод суммы
            Console.Write("Введите сумму вклада:");
            temp = Console.ReadLine();  // клавиатура
            try
            {
                //Опасные команды
                summa = Convert.ToDouble(temp); //Преобразование из строк в дробное число
            }
            catch (Exception)
            {

                //Обработка возможного сбоя
                Console.WriteLine("Вы ошиблись при вводе суммы счета. Приложение будет завершено");
                Console.ReadKey();
                return;
            }

            //Ввод данных с клавиатуры
            Console.Write("Введите срок вклада:");
            temp = Console.ReadLine();  // клавиатура
            try
            {
                //Опасные команды
                countDays = Convert.ToInt32(temp); //Преобразование из строк в дробное число
            }
            catch (Exception)
            {

                //Обработка возможного сбоя
                Console.WriteLine("Вы ошиблись при вводе срок счета. Приложение будет завершено");
                Console.ReadKey();
                return; //Завершение приложения

            }
            Console.WriteLine("Ваши данные приняты");


            //Получение банковского % с помощью Рандом
            Random random = new Random();   //Создать обьект.
            //[a=5.25; b=15.86]
            //число =a+Датчик(b -a + 1)
            percent = 5.25 + random.NextDouble() * (15.86 - 5.25 + 1);
            Console.WriteLine("Вам назначен банковский годовой процент = {0:N2  } ", percent);

            //Оформление консоли 
            Console.Title = "Банковская задача";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;

            //Банковские расчеты
            summaInDay = percent / 100 / 365 * summa; // Доход одного дня
            summaTotal = summaInDay * countDays;
            summa += summaTotal; //Сумма на счету

            //Вывод результата
            Console.WriteLine("Сумма вашего дохода = {0:N2} руб ", summaTotal);
            Console.WriteLine("Сумма на вашем счету = {0:N2} руб ", summa);
            Console.ReadKey();
        }
    }
}
