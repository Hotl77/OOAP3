using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP3
{
    public partial class PaymentForm : Form
    {
        PaymentProcessor processor;
        public PaymentForm()
        {
            InitializeComponent();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            CardNumberSenderTextBox.Text = CreditCard.number;
            CardNumberReceiverTextBox.Text = CreditCard.tonumber;
            //DateTextBox.Text = CreditCard.date;
            //CVVTextBox.Text = CreditCard.cvv;
            switch (CreditCard.typeSystem)
            {
                case ("PayPal"):
                    processor = new PayPalPaymentProcessor();
                    break;
                case ("Sberbank"):
                    processor = new SberPaymentProcessor();
                    break;
                case ("AliPay"):
                    processor = new AliPayPaymentProcessor();
                    break;
            }


        }

        private void SendButton_Click(object sender, EventArgs e)
        {
            decimal sum = Convert.ToDecimal(SumTextBox.Text);
            CreditCard.date = DateTextBox.Text;
            CreditCard.cvv = CVVTextBox.Text;

            CreditCard.transaction = sum;

            processor.ProcessPayment(sum);

            Close();

        }

        private void PaymentForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }
}
