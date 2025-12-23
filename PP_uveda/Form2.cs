using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq; // Добавлено для работы с коллекциями
using System.Windows.Forms;

namespace PP_uveda
{
    public partial class Form2 : Form
    {
        private string connectionString = "Host=localhost;Username=postgres;Password=04172;Database=uveda";
        private NpgsqlConnection connection;
        private CartForm _cartForm;
        private int _currentEmployeeId = 1;

        public Form2()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
            ApplyPermissions();
            LoadFilterData();
            LoadAllParts();
        }

        private void InitializeDatabaseConnection()
        {
            try
            {
                connection = new NpgsqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}");
            }
        }

        private void ApplyPermissions()
        {
            this.Text = $"Uveda — [{UserSession.Username}] — {UserSession.CurrentRole}";
            if (UserSession.CurrentRole == "Менеджер")
            {
                btnAddPart.Visible = false;
            }
        }

        private void LoadFilterData()
        {
            try
            {
                cbPartType.Items.Clear();
                cbPartType.Items.Add("Все типы");
                using (var cmd = new NpgsqlCommand("SELECT Название_типа FROM Типы_комплектующих", connection))
                using (var r = cmd.ExecuteReader()) { while (r.Read()) cbPartType.Items.Add(r.GetString(0)); }
                cbPartType.SelectedIndex = 0;

                cbSupplier.Items.Clear();
                cbSupplier.Items.Add("Все поставщики");
                using (var cmd = new NpgsqlCommand("SELECT Название_компании FROM Поставщики", connection))
                using (var r = cmd.ExecuteReader()) { while (r.Read()) cbSupplier.Items.Add(r.GetString(0)); }
                cbSupplier.SelectedIndex = 0;

                cbStockStatus.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка фильтров: " + ex.Message); }
        }

        public void LoadAllParts()
        {
            partsFlowPanel.Controls.Clear();
            try
            {
                // Убедитесь, что ИД_комплектующего — это первая колонка (индекс 0)
                string sql = @"SELECT k.ИД_комплектующего, k.Название, t.Название_типа, p.Название_компании, 
                                k.Цена_продажи, k.Количество_на_складе, k.Минимальный_запас, 
                                k.Дата_поступления, k.Гарантия_месяцев, k.Цена_закупки, k.Описание
                                FROM Комплектующие k
                                JOIN Типы_комплектующих t ON k.ИД_типа = t.ИД_типа
                                LEFT JOIN Поставщики p ON k.ИД_поставщика = p.ИД_поставщика
                                WHERE 1=1";

                if (cbPartType.SelectedIndex > 0) sql += " AND t.Название_типа = @type";
                if (cbSupplier.SelectedIndex > 0) sql += " AND p.Название_компании = @supplier";

                if (cbStockStatus.Text == "В наличии") sql += " AND k.Количество_на_складе > 0";
                else if (cbStockStatus.Text == "Мало на складе") sql += " AND k.Количество_на_складе < k.Минимальный_запас AND k.Количество_на_складе > 0";
                else if (cbStockStatus.Text == "Нет в наличии") sql += " AND k.Количество_на_складе <= 0";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    if (cbPartType.SelectedIndex > 0) cmd.Parameters.AddWithValue("type", cbPartType.SelectedItem.ToString());
                    if (cbSupplier.SelectedIndex > 0) cmd.Parameters.AddWithValue("supplier", cbSupplier.SelectedItem.ToString());

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var part = new AutoPart
                            {
                                // КРИТИЧНО: Сохраняем чистый ID из базы (обычно это число)
                                PartId = reader.GetValue(0).ToString(),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                Supplier = reader.IsDBNull(3) ? "Не указан" : reader.GetString(3),
                                Price = reader.GetDecimal(4),
                                Quantity = reader.GetInt32(5),
                                MinStock = reader.GetInt32(6),
                                ReceiptDate = reader.GetDateTime(7),
                                WarrantyMonths = reader.GetInt32(8),
                                PricePurchase = reader.GetDecimal(9),
                                Description = reader.IsDBNull(10) ? "" : reader.GetString(10)
                            };

                            var card = new PartCard(part);
                            if (UserSession.CurrentRole == "Менеджер") card.SetReadOnlyMode();

                            card.EditClicked += (s, p) => {
                                if (new EditPartForm(p, connection).ShowDialog() == DialogResult.OK) LoadAllParts();
                            };

                            card.DeleteClicked += (s, p) => {
                                if (MessageBox.Show("Вы уверены что хотите удалить запчасть?", "Удаление запчасти", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    try
                                    {
                                        using (var dcmd = new NpgsqlCommand("DELETE FROM Комплектующие WHERE ИД_комплектующего = @id", connection))
                                        {
                                            // Пытаемся безопасно извлечь цифры, если в ID есть буквы (например FLT001 -> 001)
                                            string cleanId = new string(p.PartId.Where(char.IsDigit).ToArray());
                                            dcmd.Parameters.AddWithValue("id", int.Parse(cleanId));
                                            dcmd.ExecuteNonQuery();
                                        }
                                        LoadAllParts();
                                    }
                                    catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
                                }
                            };

                            card.AddToCartClicked += (s, item) => {
                                if (_cartForm == null || _cartForm.IsDisposed)
                                    _cartForm = new CartForm(connection, _currentEmployeeId);

                                // Вместо передачи 'item' напрямую, передаем 'part' (оригинальный объект AutoPart)
                                // который вы создали чуть выше в цикле while
                                _cartForm.AddToCart(part);
                            };

                            partsFlowPanel.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        private void btnApplyFilters_Click(object sender, EventArgs e) => LoadAllParts();

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            cbPartType.SelectedIndex = 0;
            cbSupplier.SelectedIndex = 0;
            cbStockStatus.SelectedIndex = 0;
            LoadAllParts();
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (new EditPartForm(null, connection).ShowDialog() == DialogResult.OK) LoadAllParts();
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();

                saveFileDialog.Filter = "Excel Files|*.xlsx";

                saveFileDialog.Title = "Сохранить отчет";

                saveFileDialog.FileName = "Автозапчасти_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)

                {

                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();

                    excelApp.Workbooks.Add();

                    Microsoft.Office.Interop.Excel._Worksheet worksheet = excelApp.ActiveSheet;

                    // Заголовки столбцов

                    worksheet.Cells[1, 1] = "ID запчасти";

                    worksheet.Cells[1, 2] = "Название";

                    worksheet.Cells[1, 3] = "Тип";

                    worksheet.Cells[1, 4] = "Поставщик";

                    worksheet.Cells[1, 5] = "Цена продажи";

                    worksheet.Cells[1, 6] = "Количество";

                    worksheet.Cells[1, 7] = "Мин. запас";

                    worksheet.Cells[1, 8] = "Дата поступления";

                    worksheet.Cells[1, 9] = "Гарантия (мес)";

                    worksheet.Cells[1, 10] = "Статус";

                    // Форматирование заголовков

                    Microsoft.Office.Interop.Excel.Range headerRange = worksheet.Range["A1:J1"];

                    headerRange.Font.Bold = true;

                    headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

                    // Получаем данные

                    string query = @"SELECT 

                        k.ИД_комплектующего, k.Название, 

                        t.Название_типа, COALESCE(p.Название_компании, 'Не указан'), 

                        k.Цена_продажи, k.Количество_на_складе,

                        k.Минимальный_запас, k.Дата_поступления,

                        k.Гарантия_месяцев,

                        CASE 

                            WHEN k.Количество_на_складе = 0 THEN 'Нет в наличии'

                            WHEN k.Количество_на_складе < k.Минимальный_запас THEN 'Мало на складе'

                            ELSE 'В наличии'

                        END AS Статус

                        FROM Комплектующие k

                        JOIN Типы_комплектующих t ON k.ИД_типа = t.ИД_типа

                        LEFT JOIN Поставщики p ON k.ИД_поставщика = p.ИД_поставщика

                        ORDER BY p.Название_компании, t.Название_типа, k.Название";



                    using (var cmd = new NpgsqlCommand(query, connection))

                    using (var reader = cmd.ExecuteReader())

                    {

                        int row = 2;

                        while (reader.Read())

                        {

                            worksheet.Cells[row, 1] = reader.GetString(0);

                            worksheet.Cells[row, 2] = reader.GetString(1);

                            worksheet.Cells[row, 3] = reader.GetString(2);

                            worksheet.Cells[row, 4] = reader.GetString(3);

                            worksheet.Cells[row, 5] = reader.GetDecimal(4);

                            worksheet.Cells[row, 6] = reader.GetInt32(5);

                            worksheet.Cells[row, 7] = reader.GetInt32(6);

                            worksheet.Cells[row, 8] = reader.GetDateTime(7).ToString("dd.MM.yyyy");

                            worksheet.Cells[row, 9] = reader.GetInt32(8);

                            worksheet.Cells[row, 10] = reader.GetString(9);

                            row++;

                        }

                    }



                    // Автонастройка ширины столбцов

                    worksheet.Columns.AutoFit();



                    // Сохраняем файл

                    worksheet.SaveAs(saveFileDialog.FileName);

                    excelApp.Quit();



                    MessageBox.Show("Отчет успешно экспортирован в Excel", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void btnCart_Click_1(object sender, EventArgs e)
        {
            if (_cartForm == null || _cartForm.IsDisposed)
                _cartForm = new CartForm(connection, _currentEmployeeId);
            _cartForm.Show();
            _cartForm.BringToFront();
        }

        // Добавим заглушку на случай, если в дизайнере кнопка привязана к старому имени
        private void btnCart_Click(object sender, EventArgs e) => btnCart_Click_1(sender, e);
    }
}