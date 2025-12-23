using System;
using System.Drawing;
using System.Windows.Forms;
using PP_uveda;

namespace PP_uveda
{
    public partial class CartItemControl : UserControl
    {
        public event EventHandler<CartItem> QuantityChanged;
        public event EventHandler<CartItem> RemoveClicked;

        private CartItem _item;

        public CartItemControl(CartItem item)
        {
            InitializeComponent();
            _item = item;
            InitializeControl();
        }

        private void InitializeControl()
        {
            lblName.Text = _item.Name;
            lblPartId.Text = $"ID: {_item.PartId}";
            lblPrice.Text = $"Цена: {_item.Price:C}";
            lblQuantity.Text = $"Количество: {_item.Quantity}";
            lblTotal.Text = $"Сумма: {_item.TotalPrice:C}";
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            if (_item.Quantity < _item.MaxQuantity)
            {
                _item.Quantity++;
                InitializeControl();
                QuantityChanged?.Invoke(this, _item);
            }
            else
            {
                MessageBox.Show("Нельзя добавить больше, чем есть на складе", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (_item.Quantity > 1)
            {
                _item.Quantity--;
                InitializeControl();
                QuantityChanged?.Invoke(this, _item);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveClicked?.Invoke(this, _item);
        }
    }
}