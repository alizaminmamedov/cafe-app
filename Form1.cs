using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;  // ← ДОБАВЛЕНО для работы со списками

namespace CafeApp2
{
    public partial class Form1 : Form
    {
        DataGridView orders;
        TextBox client;
        ComboBox dish;
        ComboBox status;
        NumericUpDown quantity;
        NumericUpDown tableNumber;

        public Form1()
        {

            Text = "Cafe Manager - Управление кафе";
            Size = new Size(1000, 650);

            // ===== ПОЛЯ =====

            Label c = new Label();
            c.Text = "Клиент:";
            c.Location = new Point(20, 30);

            client = new TextBox();
            client.Location = new Point(80, 30);


            Label d = new Label();
            d.Text = "Блюдо:";
            d.Location = new Point(240, 30);

            dish = new ComboBox();
            dish.Location = new Point(300, 30);
            dish.Width = 150;

            dish.Items.Add("Кофе");
            dish.Items.Add("Капучино");
            dish.Items.Add("Пицца");
            dish.Items.Add("Салат");
            dish.Items.Add("Десерт");


            Label q = new Label();
            q.Text = "Кол-во:";
            q.Location = new Point(480, 30);

            quantity = new NumericUpDown();
            quantity.Location = new Point(540, 30);


            Label t = new Label();
            t.Text = "Стол:";
            t.Location = new Point(650, 30);

            tableNumber = new NumericUpDown();
            tableNumber.Location = new Point(700, 30);


            Label s = new Label();
            s.Text = "Статус:";
            s.Location = new Point(20, 70);

            status = new ComboBox();
            status.Location = new Point(80, 70);

            status.Items.Add("Новый");
            status.Items.Add("Готовится");
            status.Items.Add("Готов");
            status.Items.Add("Выдан");


            // ===== ТАБЛИЦА =====

            orders = new DataGridView();

            orders.Location = new Point(20, 150);
            orders.Size = new Size(900, 330);

            orders.ColumnCount = 7;

            orders.Columns[0].Name = "№";
            orders.Columns[1].Name = "Клиент";
            orders.Columns[2].Name = "Блюдо";
            orders.Columns[3].Name = "Количество";
            orders.Columns[4].Name = "Стол";
            orders.Columns[5].Name = "Сумма";
            orders.Columns[6].Name = "Статус";


            // ===== КНОПКИ =====

            Button add = new Button();
            add.Text = "Добавить заказ";
            add.Location = new Point(20, 110);
            add.Click += Add;


            Button delete = new Button();
            delete.Text = "Удалить";
            delete.Location = new Point(160, 110);
            delete.Click += Delete;


            Button change = new Button();
            change.Text = "Изменить статус";
            change.Location = new Point(270, 110);
            change.Click += Change;


            Button search = new Button();
            search.Text = "Поиск клиента";
            search.Location = new Point(420, 110);
            search.Click += Search;


            Button stat = new Button();
            stat.Text = "Выручка";
            stat.Location = new Point(560, 110);
            stat.Click += Statistic;


            Button clear = new Button();
            clear.Text = "Очистить";
            clear.Location = new Point(680, 110);
            clear.Click += Clear;

            // ===== НОВАЯ КНОПКА ДЛЯ XML (ДОБАВЛЕНО) =====
            Button viewXml = new Button();
            viewXml.Text = "📂 Просмотр XML";
            viewXml.Location = new Point(800, 110);
            viewXml.Size = new Size(120, 30);
            viewXml.BackColor = Color.LightGreen;
            viewXml.Click += ViewXml_Click;  // ← ЭТО НОВЫЙ МЕТОД, ОН НАПИСАН ВНИЗУ
            Controls.Add(viewXml);            // ← ДОБАВЛЯЕМ КНОПКУ НА ФОРМУ


            Controls.Add(c);
            Controls.Add(client);

            Controls.Add(d);
            Controls.Add(dish);

            Controls.Add(q);
            Controls.Add(quantity);

            Controls.Add(t);
            Controls.Add(tableNumber);

            Controls.Add(s);
            Controls.Add(status);

            Controls.Add(add);
            Controls.Add(delete);
            Controls.Add(change);
            Controls.Add(search);
            Controls.Add(stat);
            Controls.Add(clear);

            Controls.Add(orders);

            // ===== ЗАМЕНЯЕМ ПРИМЕР ЗАКАЗА НА ЗАГРУЗКУ ИЗ XML (ДОБАВЛЕНО) =====
            // Вместо примера заказа теперь загружаем из XML
            LoadOrdersFromXml();  // ← ЭТОТ МЕТОД НАПИСАН ВНИЗУ
        }



        // ===== ДОБАВЛЕНИЕ =====

        void Add(object sender, EventArgs e)
        {
            int price = 0;

            if (dish.Text == "Кофе")
                price = 150;

            if (dish.Text == "Капучино")
                price = 250;

            if (dish.Text == "Пицца")
                price = 700;

            if (dish.Text == "Салат")
                price = 350;

            if (dish.Text == "Десерт")
                price = 300;


            orders.Rows.Add(
                orders.Rows.Count,
                client.Text,
                dish.Text,
                quantity.Value,
                tableNumber.Value,
                price * quantity.Value,
                status.Text
            );
        }



        // ===== УДАЛЕНИЕ =====

        void Delete(object sender, EventArgs e)
        {
            if (orders.SelectedRows.Count > 0)
            {
                orders.Rows.Remove(
                    orders.SelectedRows[0]
                );
            }
        }



        // ===== ИЗМЕНЕНИЕ СТАТУСА =====

        void Change(object sender, EventArgs e)
        {
            if (orders.SelectedRows.Count > 0)
            {
                orders.SelectedRows[0]
                .Cells[6]
                .Value = "Готов";
            }
        }



        // ===== ПОИСК =====

        void Search(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in orders.Rows)
            {
                if (r.Cells[1].Value != null)
                {
                    if (r.Cells[1].Value.ToString()
                    .Contains(client.Text))
                    {
                        r.Selected = true;
                    }
                }
            }
        }



        // ===== ВЫРУЧКА =====

        void Statistic(object sender, EventArgs e)
        {
            int sum = 0;

            foreach (DataGridViewRow r in orders.Rows)
            {
                if (r.Cells[5].Value != null)
                {
                    sum += Convert.ToInt32(
                        r.Cells[5].Value
                    );
                }
            }


            MessageBox.Show(
                "Общая выручка кафе: "
                + sum
                + " руб."
            );
        }



        // ===== ОЧИСТКА =====

        void Clear(object sender, EventArgs e)
        {
            client.Text = "";
            dish.Text = "";
            quantity.Value = 0;
            tableNumber.Value = 0;
        }



        // ================================================================
        // ===== НОВЫЕ МЕТОДЫ ДЛЯ РАБОТЫ С XML (ВСЁ ДОБАВЛЕНО НИЖЕ) =====
        // ================================================================

        // === 1. МЕТОД ДЛЯ КНОПКИ "ПРОСМОТР XML" ===
        private void ViewXml_Click(object sender, EventArgs e)
        {
            // Сначала сохраняем текущие заказы в XML
            SaveOrdersToXml();

            // Открываем окно просмотра XML
            FormViewXml xmlView = new FormViewXml();
            xmlView.ShowDialog();
        }


        // === 2. МЕТОД СОХРАНЕНИЯ ЗАКАЗОВ В XML ===
        private void SaveOrdersToXml()
        {
            // Создаем список заказов
            List<Order> orderList = new List<Order>();

            // Проходим по всем строкам в таблице
            foreach (DataGridViewRow row in orders.Rows)
            {
                // Проверяем, что строка не пустая
                if (row.Cells[0].Value != null)
                {
                    // Создаем объект Order и заполняем его данными из строки
                    Order order = new Order();
                    order.Id = Convert.ToInt32(row.Cells[0].Value);
                    order.Client = row.Cells[1].Value?.ToString() ?? "";
                    order.Dish = row.Cells[2].Value?.ToString() ?? "";
                    order.Quantity = Convert.ToInt32(row.Cells[3].Value);
                    order.TableNumber = Convert.ToInt32(row.Cells[4].Value);
                    order.Total = Convert.ToInt32(row.Cells[5].Value);
                    order.Status = row.Cells[6].Value?.ToString() ?? "";

                    orderList.Add(order);
                }
            }

            // Сохраняем список в XML
            OrderManager manager = new OrderManager();
            manager.SaveToXml(orderList);
        }


        // === 3. МЕТОД ЗАГРУЗКИ ЗАКАЗОВ ИЗ XML ===
        private void LoadOrdersFromXml()
        {
            // Создаем менеджер и загружаем заказы
            OrderManager manager = new OrderManager();
            List<Order> orderList = manager.LoadFromXml();

            // Если заказы есть - добавляем их в таблицу
            if (orderList.Count > 0)
            {
                orders.Rows.Clear();  // Очищаем текущую таблицу

                foreach (Order order in orderList)
                {
                    orders.Rows.Add(
                        order.Id,
                        order.Client,
                        order.Dish,
                        order.Quantity,
                        order.TableNumber,
                        order.Total,
                        order.Status
                    );
                }

                MessageBox.Show($"Загружено {orderList.Count} заказов из XML");
            }
        }
    }
}