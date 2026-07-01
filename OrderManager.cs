using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.IO;
using System.Windows.Forms;

namespace CafeApp2
{
    // Это класс, который описывает один заказ
    [Serializable]
    public class Order
    {
        public int Id { get; set; }          // Номер заказа
        public string Client { get; set; }   // Имя клиента
        public string Dish { get; set; }     // Название блюда
        public int Quantity { get; set; }    // Количество
        public int TableNumber { get; set; } // Номер стола
        public int Total { get; set; }       // Сумма
        public string Status { get; set; }   // Статус
    }

    // Этот класс умеет сохранять и загружать заказы в XML
    public class OrderManager
    {
        // Имя файла, где будут храниться заказы
        private string xmlFilePath = "orders.xml";

        // Метод СОХРАНЕНИЯ заказов в XML
        public void SaveToXml(List<Order> orders)
        {
            try
            {
                // Создаем специальный объект, который умеет превращать объекты в XML
                XmlSerializer serializer = new XmlSerializer(typeof(List<Order>));

                // Открываем файл для записи
                using (FileStream fs = new FileStream(xmlFilePath, FileMode.Create))
                {
                    // Записываем все заказы в файл
                    serializer.Serialize(fs, orders);
                }

                MessageBox.Show("Заказы сохранены в XML файл!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        // Метод ЗАГРУЗКИ заказов из XML
        public List<Order> LoadFromXml()
        {
            try
            {
                // Проверяем, существует ли файл
                if (!File.Exists(xmlFilePath))
                {
                    // Если файла нет - возвращаем пустой список
                    return new List<Order>();
                }

                // Создаем объект для чтения XML
                XmlSerializer serializer = new XmlSerializer(typeof(List<Order>));

                // Открываем файл для чтения
                using (FileStream fs = new FileStream(xmlFilePath, FileMode.Open))
                {
                    // Читаем заказы из файла и возвращаем их
                    return (List<Order>)serializer.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                return new List<Order>();
            }
        }
    }
}