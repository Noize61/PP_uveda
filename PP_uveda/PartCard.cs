using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using PP_uveda;

namespace PP_uveda
{
    public partial class PartCard : UserControl
    {
        public event EventHandler<AutoPart> EditClicked;
        public event EventHandler<AutoPart> DeleteClicked;
        public event EventHandler<CartItem> AddToCartClicked;

        private AutoPart _part;
        private int _quantityInCart = 0;

        public PartCard(AutoPart part)
        {
            InitializeComponent();
            _part = part;
            InitializeCard();
        }

        public AutoPart Part
        {
            get { return _part; }
            set { _part = value; }
        }

        // МЕТОД ДЛЯ ОГРАНИЧЕНИЯ ПРАВ (Добавлено)
        // Этот метод вызывается из Form2, если пользователь — Менеджер
        public void SetReadOnlyMode()
        {
            if (btnEdit != null) btnEdit.Visible = false;
            if (btnDelete != null) btnDelete.Visible = false;

            // Кнопку добавления в корзину оставляем, 
            // так как менеджер может оформлять продажи
        }

        public void UpdateQuantityDisplay()
        {
            lblQuantity.Text = $"На складе: {_part.Quantity}";
            lblStatus.Text = $"Статус: {_part.StockStatus}";

            if (_part.Quantity <= 0)
            {
                this.BackColor = Color.LightCoral;
            }
            else if (_part.Quantity < _part.MinStock)
            {
                this.BackColor = Color.LightYellow;
            }
            else
            {
                this.BackColor = Color.LightGreen;
            }
        }

        private void InitializeCard()
        {
            lblPartId.Text = _part.PartId;
            lblName.Text = _part.Name;
            lblType.Text = $"Тип: {_part.Type}";
            lblSupplier.Text = $"Поставщик: {_part.Supplier}";
            lblPrice.Text = $"Цена: {_part.Price:C}";
            lblQuantity.Text = $"На складе: {_part.Quantity}";
            lblMinStock.Text = $"Мин. запас: {_part.MinStock}";
            lblStatus.Text = $"Статус: {_part.StockStatus}";
            UpdateCartControls();

            switch (_part.StockStatus)
            {
                case "В наличии":
                    this.BackColor = Color.LightGreen;
                    break;
                case "Мало на складе":
                    this.BackColor = Color.LightYellow;
                    break;
                case "Нет в наличии":
                    this.BackColor = Color.LightCoral;
                    break;
                case "Ожидается поставка":
                    this.BackColor = Color.LightBlue;
                    break;
                default:
                    this.BackColor = SystemColors.Control;
                    break;
            }

            if (!string.IsNullOrEmpty(_part.Description))
            {
                var toolTip = new ToolTip();
                toolTip.SetToolTip(this, _part.Description);
            }
        }

        private void UpdateCartControls()
        {
            lblCartQuantity.Text = _quantityInCart.ToString();
            btnAddToCart.Enabled = _quantityInCart > 0;
            btnDecrease.Enabled = _quantityInCart > 0;
            btnIncrease.Enabled = _quantityInCart < _part.Quantity;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditClicked?.Invoke(this, _part);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteClicked?.Invoke(this, _part);
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (_quantityInCart < _part.Quantity)
            {
                _quantityInCart++;
                UpdateCartControls();
            }
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (_quantityInCart > 0)
            {
                _quantityInCart--;
                UpdateCartControls();
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (_quantityInCart > 0)
            {
                var cartItem = new CartItem
                {
                    PartId = _part.PartId,
                    Name = _part.Name,
                    Price = _part.Price,
                    Quantity = _quantityInCart,
                    MaxQuantity = _part.Quantity
                };
                AddToCartClicked?.Invoke(this, cartItem);
                _quantityInCart = 0;
                UpdateCartControls();
            }
        }
    }
}