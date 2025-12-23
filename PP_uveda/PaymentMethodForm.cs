using System;
using System.Windows.Forms;

namespace PP_uveda
{
    public partial class PaymentMethodForm : Form
    {
        public string SelectedPaymentMethod { get; private set; }

        public PaymentMethodForm()
        {
            InitializeComponent();
            this.Text = "Выберите способ оплаты";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            SelectedPaymentMethod = "Наличные";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            SelectedPaymentMethod = "Карта";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            SelectedPaymentMethod = "Перевод";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}