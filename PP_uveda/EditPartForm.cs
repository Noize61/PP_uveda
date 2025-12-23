using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PP_uveda
{
    public partial class EditPartForm : Form
    {
        private AutoPart _part;
        private NpgsqlConnection _connection;
        private bool _isNew = false;

        public EditPartForm(AutoPart part, NpgsqlConnection connection)
        {
            InitializeComponent();
            _part = part ?? new AutoPart();
            _connection = connection;
            _isNew = part == null;

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Загрузка типов комплектующих
            cbType.Items.Clear();
            cbType.Items.Add(new KeyValuePair<int, string>(-1, "Не выбран"));
            using (var cmd = new NpgsqlCommand("SELECT ИД_типа, Название_типа FROM Типы_комплектующих ORDER BY Название_типа", _connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbType.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbType.DisplayMember = "Value";
            cbType.ValueMember = "Key";

            // Загрузка поставщиков
            cbSupplier.Items.Clear();
            cbSupplier.Items.Add(new KeyValuePair<int, string>(-1, "Не выбран"));
            using (var cmd = new NpgsqlCommand("SELECT ИД_поставщика, Название_компании FROM Поставщики ORDER BY Название_компании", _connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbSupplier.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbSupplier.DisplayMember = "Value";
            cbSupplier.ValueMember = "Key";

            if (!_isNew)
            {
                Text = "Редактирование запчасти";
                txtPartId.Text = _part.PartId;
                txtName.Text = _part.Name;

                // Выбор типа
                foreach (KeyValuePair<int, string> item in cbType.Items)
                {
                    if (item.Value == _part.Type)
                    {
                        cbType.SelectedItem = item;
                        break;
                    }
                }

                // Выбор поставщика
                foreach (KeyValuePair<int, string> item in cbSupplier.Items)
                {
                    if (item.Value == _part.Supplier)
                    {
                        cbSupplier.SelectedItem = item;
                        break;
                    }
                }

                numPurchasePrice.Value = _part.PricePurchase;
                numSellingPrice.Value = _part.Price;
                numQuantity.Value = _part.Quantity;
                numMinStock.Value = _part.MinStock;
                dtpReceiptDate.Value = _part.ReceiptDate;
                numWarranty.Value = _part.WarrantyMonths;
                txtDescription.Text = _part.Description;
            }
            else
            {
                Text = "Добавление новой запчасти";
                dtpReceiptDate.Value = DateTime.Now;
                numMinStock.Value = 3; // Значение по умолчанию
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                cbType.SelectedItem == null || ((KeyValuePair<int, string>)cbType.SelectedItem).Key == -1 ||
                numPurchasePrice.Value <= 0 || numSellingPrice.Value <= 0)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var selectedType = (KeyValuePair<int, string>)cbType.SelectedItem;
                var selectedSupplier = cbSupplier.SelectedItem != null ?
                    (KeyValuePair<int, string>)cbSupplier.SelectedItem :
                    new KeyValuePair<int, string>(-1, "Не указан");

                if (_isNew)
                {
                    // Добавление новой запчасти
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO Комплектующие (ИД_типа, Название, Описание, " +
                        "Цена_закупки, Цена_продажи, Количество_на_складе, " +
                        "Минимальный_запас, ИД_поставщика, Дата_поступления, Гарантия_месяцев) " +
                        "VALUES (@typeId, @name, @desc, @pricePurchase, @priceSelling, " +
                        "@quantity, @minStock, @supplierId, @receiptDate, @warranty) " +
                        "RETURNING ИД_комплектующего", _connection))
                    {
                        cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(txtDescription.Text) ?
                            (object)DBNull.Value : txtDescription.Text);
                        cmd.Parameters.AddWithValue("@pricePurchase", numPurchasePrice.Value);
                        cmd.Parameters.AddWithValue("@priceSelling", numSellingPrice.Value);
                        cmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
                        cmd.Parameters.AddWithValue("@minStock", (int)numMinStock.Value);
                        cmd.Parameters.AddWithValue("@supplierId", selectedSupplier.Key == -1 ?
                            (object)DBNull.Value : selectedSupplier.Key);
                        cmd.Parameters.AddWithValue("@receiptDate", dtpReceiptDate.Value);
                        cmd.Parameters.AddWithValue("@warranty", (int)numWarranty.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _part.PartId = reader.GetString(0);
                            }
                        }
                    }
                }
                else
                {
                    // Обновление существующей запчасти
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE Комплектующие SET ИД_типа = @typeId, Название = @name, " +
                        "Описание = @desc, Цена_закупки = @pricePurchase, " +
                        "Цена_продажи = @priceSelling, Количество_на_складе = @quantity, " +
                        "Минимальный_запас = @minStock, ИД_поставщика = @supplierId, " +
                        "Дата_поступления = @receiptDate, Гарантия_месяцев = @warranty " +
                        "WHERE ИД_комплектующего = @id", _connection))
                    {
                        cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(txtDescription.Text) ?
                            (object)DBNull.Value : txtDescription.Text);
                        cmd.Parameters.AddWithValue("@pricePurchase", numPurchasePrice.Value);
                        cmd.Parameters.AddWithValue("@priceSelling", numSellingPrice.Value);
                        cmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
                        cmd.Parameters.AddWithValue("@minStock", (int)numMinStock.Value);
                        cmd.Parameters.AddWithValue("@supplierId", selectedSupplier.Key == -1 ?
                            (object)DBNull.Value : selectedSupplier.Key);
                        cmd.Parameters.AddWithValue("@receiptDate", dtpReceiptDate.Value);
                        cmd.Parameters.AddWithValue("@warranty", (int)numWarranty.Value);
                        cmd.Parameters.AddWithValue("@id", _part.PartId);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Обновляем объект part для возврата
                _part.Name = txtName.Text;
                _part.Type = selectedType.Value;
                _part.Supplier = selectedSupplier.Value;
                _part.PricePurchase = numPurchasePrice.Value;
                _part.Price = numSellingPrice.Value;
                _part.Quantity = (int)numQuantity.Value;
                _part.MinStock = (int)numMinStock.Value;
                _part.ReceiptDate = dtpReceiptDate.Value;
                _part.WarrantyMonths = (int)numWarranty.Value;
                _part.Description = txtDescription.Text;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}