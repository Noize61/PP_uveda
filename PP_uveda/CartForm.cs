using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace PP_uveda
{
    public partial class CartForm : Form
    {
        private List<CartItem> _cartItems = new List<CartItem>();
        private NpgsqlConnection _connection;
        private int _currentEmployeeId;

        public CartForm(NpgsqlConnection connection, int employeeId)
        {
            InitializeComponent();
            _connection = connection;
            _currentEmployeeId = employeeId;
            UpdateCartDisplay();
        }

        public void AddToCart(AutoPart part)
        {
            var existing = _cartItems.FirstOrDefault(x => x.PartId == part.PartId);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                _cartItems.Add(new CartItem
                {
                    PartId = part.PartId,
                    Name = part.Name,
                    Price = part.Price,
                    Quantity = 1
                });
            }
            UpdateCartDisplay();
        }

        private void UpdateCartDisplay()
        {
            cartItemsPanel.Controls.Clear();
            decimal total = 0;

            foreach (var item in _cartItems)
            {
                var row = new CartItemControl(item);
                row.RemoveClicked += (s, e) => { _cartItems.Remove(item); UpdateCartDisplay(); };
                row.QuantityChanged += (s, e) => { UpdateCartDisplay(); };
                cartItemsPanel.Controls.Add(row);
                total += item.Price * item.Quantity;
            }

            lblTotal.Text = $"Итого: {total:N2} ₽";
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            using (PaymentMethodForm paymentForm = new PaymentMethodForm())
            {
                if (paymentForm.ShowDialog() == DialogResult.OK)
                {
                    string method = paymentForm.SelectedPaymentMethod;

                    // Генерируем уникальный номер чека (например, ЧЕК-2025-XXXX)
                    string receiptNumber = "REC-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

                    try
                    {
                        if (_connection.State != ConnectionState.Open) _connection.Open();

                        using (var transaction = _connection.BeginTransaction())
                        {
                            long saleId;
                            // ВАЖНО: Добавляем Номер_чека в запрос, чтобы не было ошибки 23502
                            string saleSql = @"INSERT INTO Продажи (ИД_сотрудника, Дата_продажи, Общая_сумма, Способ_оплаты, Номер_чека) 
                                     VALUES (@empId, @date, @total, @method, @receipt) RETURNING ИД_продажи";

                            using (var cmd = new NpgsqlCommand(saleSql, _connection))
                            {
                                cmd.Parameters.AddWithValue("empId", _currentEmployeeId);
                                cmd.Parameters.AddWithValue("date", DateTime.Now);
                                cmd.Parameters.AddWithValue("total", _cartItems.Sum(x => x.Price * x.Quantity));
                                cmd.Parameters.AddWithValue("method", method);
                                cmd.Parameters.AddWithValue("receipt", receiptNumber);

                                saleId = Convert.ToInt64(cmd.ExecuteScalar());
                            }

                            // Сохраняем позиции (код остается прежним)
                            foreach (var item in _cartItems)
                            {
                                string posSql = @"INSERT INTO Позиции_продажи (ИД_продажи, ИД_комплектующего, Количество, Цена_за_единицу) 
                                         VALUES (@sId, @pId, @qty, @prc)";
                                using (var posCmd = new NpgsqlCommand(posSql, _connection))
                                {
                                    posCmd.Parameters.AddWithValue("sId", saleId);
                                    posCmd.Parameters.AddWithValue("pId", item.PartId);
                                    posCmd.Parameters.AddWithValue("qty", item.Quantity);
                                    posCmd.Parameters.AddWithValue("prc", item.Price);
                                    posCmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            // 2. Создаем и сохраняем документ чека
                            GenerateReceiptFile(receiptNumber, method);

                            MessageBox.Show($"Заказ №{saleId} оформлен. Чек сохранен на рабочий стол.");

                            _cartItems.Clear();
                            UpdateCartDisplay();
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }
        private void GenerateReceiptFile(string receiptNumber, string method)
        {
            try
            {
                // Путь для сохранения: Рабочий стол
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string filePath = System.IO.Path.Combine(desktopPath, fileName);

                decimal total = _cartItems.Sum(x => x.Price * x.Quantity);

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath))
                {
                    writer.WriteLine("========================================");
                    writer.WriteLine("            МАГАЗИН АВТОЗАПЧАСТЕЙ       ");
                    writer.WriteLine("========================================");
                    writer.WriteLine($"Чек №: {receiptNumber}");
                    writer.WriteLine($"Дата:  {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine($"Кассир (ID): {_currentEmployeeId}");
                    writer.WriteLine($"Способ оплаты: {method}");
                    writer.WriteLine("----------------------------------------");
                    writer.WriteLine(string.Format("{0,-20} {1,5} {2,10}", "Товар", "Кол.", "Сумма"));
                    writer.WriteLine("----------------------------------------");

                    foreach (var item in _cartItems)
                    {
                        string line = string.Format("{0,-20} {1,5} {2,10:N2}",
                            item.Name.Length > 20 ? item.Name.Substring(0, 17) + "..." : item.Name,
                            item.Quantity,
                            item.Quantity * item.Price);
                        writer.WriteLine(line);
                    }

                    writer.WriteLine("----------------------------------------");
                    writer.WriteLine($"ИТОГО: {total:N2} руб.");
                    writer.WriteLine("========================================");
                    writer.WriteLine("         СПАСИБО ЗА ПОКУПКУ!            ");
                }

                // Автоматически открываем созданный чек
                System.Diagnostics.Process.Start("notepad.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать файл чека: " + ex.Message);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистить корзину?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _cartItems.Clear();
                UpdateCartDisplay();
            }
        }
    }
}