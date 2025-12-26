using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace OOAP3
{
    public partial class CreateCreditCard : Form
    {

        public CreateCreditCard()
        {

            InitializeComponent();

        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;



        private void CreateButton_Click(object sender, EventArgs e)
        {
            Random random = new Random();

            var cardType = TypeComboBox.GetItemText(TypeComboBox.SelectedItem);
            var paymentSystem = PaySystemComboBox.GetItemText(PaySystemComboBox.SelectedItem);
            var cardNumber = "";
            var cardPin = (int)PinCodeNumeric.Value;
            var cvvCode = "";
            DateTime datetime = DateTime.Now;
            var cardDate = datetime.AddYears(4).ToString();
            for (int i = 0; i < 3; i++)
            {
                cvvCode += Convert.ToString(random.Next(0, 10));
            }
            for (int i = 0; i < 16; i++)
            {
                cardNumber += Convert.ToString(random.Next(0, 10));

            }
            switch (paymentSystem)
            {
                case "Sberbank":
                    SberDataBase.AddToDatabase(cardNumber, cardType, cvvCode, random.Next(0, 10000), cardDate, cardPin);
                    break;
                case "AliPay":
                    AliPayDataBase.AddToDatabase(cardNumber, cardType, cvvCode, random.Next(0, 10000), cardDate, cardPin);
                    break;
                case "PayPal":
                    PaypalDataBase.AddToDatabase(cardNumber, cardType, cvvCode, random.Next(0, 10000), cardDate, cardPin);
                    break;
            }



            MessageBox.Show("Карта успешно создана");
            Close();
        }

        private void ExitLabel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CreateCreditCard_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }
}
