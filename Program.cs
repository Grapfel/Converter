using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml;
using System.Dynamic;

namespace Converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Здравствуйте! Я конвертер рублей в доллары");

            double usdRate = GetExchangeRate("USD");

            Console.WriteLine("Введите сумму в рублях:");
            double rub = Convert.ToDouble(Console.ReadLine());

            if (usdRate > 0)
            {
                Console.WriteLine($"Текущий курс доллара: {usdRate} рублей");
                double dollars = rub / usdRate;
                Console.WriteLine($"{rub} рублей = {dollars:F2} доллара, по курсу {usdRate}");

            }

            else

            {
                Console.WriteLine("Не удалось получить курс. Используйте ручной ввод:");
                Console.WriteLine("Введите курс доллара к рублю:");
                double manRate = Convert.ToDouble(Console.ReadLine());

                double dollars = rub / manRate;
                Console.WriteLine($"{rub} рублей = {dollars:F2} доллара, по курсу {manRate}");
            }

            Console.WriteLine();
        }

        static double GetExchangeRate(string currencyCode) 

        {
          try

            {
                string url = "https://www.cbr.ru/scripts/XML_daily.asp"; // ЦБ РФ

                using (WebClient client = new WebClient())
                {

                    client.Encoding = Encoding.UTF8; // Кодировка unicode
                    string xmlContent = client.DownloadString(url); // Скачать данные

                    XmlDocument xmlDoc = new XmlDocument(); // xml курсы
                    xmlDoc.LoadXml(xmlContent);

                    XmlNode node = xmlDoc.SelectSingleNode($"//Valute[CharCode='{currencyCode}']/Value"); // Поиск валюты

                    if (node != null)
                    {
                        string rateString = node.InnerText;

                        if (double.TryParse(rateString, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.GetCultureInfo("ru-RU"), out double rate))
                        {
                            return rate;
                        }
                    }

                }
            }

            catch(Exception ex) 
            {
                Console.WriteLine($"Ошибка при получении курса: {ex.Message}");
            }

            return 0;
        }


    }
}
