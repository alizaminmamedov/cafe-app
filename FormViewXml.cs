using System;
using System.Windows.Forms;
using System.Xml;

namespace CafeApp2
{
    public class FormViewXml : Form
    {
        // Элементы управления на форме
        private TreeView treeView;      // Дерево слева
        private TextBox contentBox;     // Текст справа (информация об узле)
        private Button btnRefresh;      // Кнопка обновить
        private Button btnClose;        // Кнопка закрыть

        public FormViewXml()
        {
            // Настройки окна
            this.Text = "Просмотр XML данных - Заказы кафе";
            this.Size = new System.Drawing.Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            // Создаем все элементы на форме
            InitializeControls();

            // Загружаем данные из XML
            LoadXmlData();
        }

        private void InitializeControls()
        {
            // === 1. ДЕРЕВО (слева) ===
            treeView = new TreeView();
            treeView.Location = new System.Drawing.Point(10, 10);
            treeView.Size = new System.Drawing.Size(350, 550);
            treeView.Font = new System.Drawing.Font("Microsoft Sans Serif", 10);
            treeView.BackColor = System.Drawing.Color.WhiteSmoke;

            // Когда пользователь кликает по узлу - показываем информацию
            treeView.NodeMouseClick += TreeView_NodeMouseClick;

            // === 2. ТЕКСТОВОЕ ПОЛЕ (справа) ===
            contentBox = new TextBox();
            contentBox.Location = new System.Drawing.Point(370, 10);
            contentBox.Size = new System.Drawing.Size(510, 550);
            contentBox.Multiline = true;        // Многострочное
            contentBox.ScrollBars = ScrollBars.Both; // Полосы прокрутки
            contentBox.ReadOnly = true;         // Только для чтения
            contentBox.Font = new System.Drawing.Font("Consolas", 10);
            contentBox.BackColor = System.Drawing.Color.White;

            // Начальный текст
            contentBox.Text = "Выберите элемент в дереве слева,\nчтобы увидеть его содержимое.";

            // === 3. КНОПКА ОБНОВИТЬ ===
            btnRefresh = new Button();
            btnRefresh.Text = "🔄 Обновить XML";
            btnRefresh.Location = new System.Drawing.Point(10, 570);
            btnRefresh.Size = new System.Drawing.Size(150, 35);
            btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10);
            btnRefresh.BackColor = System.Drawing.Color.LightBlue;
            btnRefresh.Click += BtnRefresh_Click;

            // === 4. КНОПКА ЗАКРЫТЬ ===
            btnClose = new Button();
            btnClose.Text = "✖ Закрыть";
            btnClose.Location = new System.Drawing.Point(730, 570);
            btnClose.Size = new System.Drawing.Size(150, 35);
            btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10);
            btnClose.BackColor = System.Drawing.Color.LightCoral;
            btnClose.Click += (s, e) => this.Close();

            // Добавляем все элементы на форму
            this.Controls.Add(treeView);
            this.Controls.Add(contentBox);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnClose);
        }

        // Метод загрузки данных из XML в дерево
        private void LoadXmlData()
        {
            // Очищаем дерево
            treeView.Nodes.Clear();

            try
            {
                // Создаем объект для работы с XML
                XmlDocument doc = new XmlDocument();

                // Проверяем, существует ли файл
                if (!System.IO.File.Exists("orders.xml"))
                {
                    treeView.Nodes.Add("Файл orders.xml не найден");
                    contentBox.Text = "XML файл не найден. Сначала добавьте заказы и сохраните их.";
                    return;
                }

                // Загружаем XML файл
                doc.Load("orders.xml");

                // Создаем корневой узел в дереве
                TreeNode rootNode = new TreeNode("📁 Заказы (корень)");
                rootNode.Tag = doc.DocumentElement;
                treeView.Nodes.Add(rootNode);

                // Добавляем все элементы XML в дерево
                AddXmlNodesToTree(doc.DocumentElement, rootNode);

                // Разворачиваем корневой узел
                rootNode.Expand();

                contentBox.Text = "✅ XML загружен успешно!\n\n" +
                                 "Кликайте на узлы в дереве слева,\n" +
                                 "чтобы увидеть их содержимое.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки XML: " + ex.Message, "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                treeView.Nodes.Add("❌ Ошибка загрузки");
            }
        }

        // Рекурсивный метод для добавления всех узлов XML в дерево
        private void AddXmlNodesToTree(XmlNode xmlNode, TreeNode treeNode)
        {
            foreach (XmlNode childNode in xmlNode.ChildNodes)
            {
                // Создаем новый узел в дереве
                TreeNode childTreeNode = new TreeNode();
                childTreeNode.Tag = childNode;

                // Определяем тип узла
                if (childNode.NodeType == XmlNodeType.Element)
                {
                    // Если это элемент - показываем его имя
                    childTreeNode.Text = "📄 " + childNode.Name;

                    // Если у элемента есть атрибуты - показываем их
                    if (childNode.Attributes != null && childNode.Attributes.Count > 0)
                    {
                        string attrs = "";
                        foreach (XmlAttribute attr in childNode.Attributes)
                        {
                            attrs += attr.Name + ": " + attr.Value + " ";
                        }
                        childTreeNode.Text += " [" + attrs.Trim() + "]";
                    }

                    // Если у элемента есть текст внутри
                    if (!string.IsNullOrEmpty(childNode.InnerText.Trim()) && !childNode.HasChildNodes)
                    {
                        childTreeNode.Text += " = " + childNode.InnerText.Trim();
                    }
                }
                else if (childNode.NodeType == XmlNodeType.Text)
                {
                    // Текстовый узел - показываем его значение
                    childTreeNode.Text = "📝 Текст: " + childNode.InnerText.Trim();
                }
                else
                {
                    // Другие типы узлов
                    childTreeNode.Text = childNode.Name + ": " + childNode.InnerText.Trim();
                }

                // Добавляем узел в дерево
                treeNode.Nodes.Add(childTreeNode);

                // Рекурсивно обрабатываем дочерние узлы
                if (childNode.HasChildNodes)
                {
                    AddXmlNodesToTree(childNode, childTreeNode);
                }
            }
        }

        // Обработчик клика по узлу дерева
        private void TreeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            // Очищаем текстовое поле
            contentBox.Clear();

            // Получаем XML узел из тега
            if (e.Node.Tag is XmlNode xmlNode)
            {
                // Показываем информацию об узле
                contentBox.AppendText("=== ИНФОРМАЦИЯ О УЗЛЕ ===\n");
                contentBox.AppendText("Имя: " + xmlNode.Name + "\n");
                contentBox.AppendText("Тип: " + xmlNode.NodeType + "\n");

                // Показываем атрибуты, если есть
                if (xmlNode.Attributes != null && xmlNode.Attributes.Count > 0)
                {
                    contentBox.AppendText("\n--- АТРИБУТЫ ---\n");
                    foreach (XmlAttribute attr in xmlNode.Attributes)
                    {
                        contentBox.AppendText(attr.Name + ": " + attr.Value + "\n");
                    }
                }

                // Показываем текст внутри узла
                string innerText = xmlNode.InnerText.Trim();
                if (!string.IsNullOrEmpty(innerText))
                {
                    contentBox.AppendText("\n--- ЗНАЧЕНИЕ ---\n");
                    contentBox.AppendText(innerText + "\n");
                }

                // Показываем количество дочерних узлов
                if (xmlNode.HasChildNodes)
                {
                    contentBox.AppendText("\n--- ДОЧЕРНИЕ УЗЛЫ ---\n");
                    contentBox.AppendText("Количество: " + xmlNode.ChildNodes.Count + "\n");
                }

                // Показываем полный XML этого узла
                contentBox.AppendText("\n--- ПОЛНЫЙ XML ---\n");
                contentBox.AppendText(xmlNode.OuterXml);
            }
            else
            {
                contentBox.Text = "Нет данных для отображения";
            }
        }

        // Обработчик кнопки "Обновить"
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadXmlData();
            contentBox.Text = "XML обновлен!";
        }
    }
}