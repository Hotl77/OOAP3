
using System.Data;
using System.Runtime.InteropServices;

namespace OOAP3
{

    public partial class MainForm : Form
    {
        DataTable tableg;

        public MainForm()
        {

            InitializeComponent();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;


        private void AddButton_Click(object sender, EventArgs e)
        {
            CreateCreditCard createCreditCard = new CreateCreditCard();
            createCreditCard.ShowDialog();

        }

        private void EnterButton_Click(object sender, EventArgs e)
        {
            try
            {
                PaymentForm paymentForm = new PaymentForm();

                //DataTable table = SelectCardComboBox.DataSource as DataTable;
                CreditCard.tonumber = CardNumberTextBox.Text;
                CreditCard.id = SelectCardComboBox.SelectedIndex + 1;

                CreditCard.number = SelectCardComboBox.GetItemText(SelectCardComboBox.SelectedItem);
                //CreditCard.cardType = table.Rows[CreditCard.id]["type"].ToString();
                //CreditCard.cvv = table.Rows[CreditCard.id]["cvv_code"].ToString();
                //CreditCard.balance = (decimal)table.Rows[CreditCard.id]["balance"];
                //CreditCard.date = table.Rows[CreditCard.id]["date"].ToString();
                //CreditCard.pin = (int)table.Rows[CreditCard.id]["pin"];
                CreditCard.typeSystem = PaymentSystemComboBox.SelectedItem?.ToString() ?? "PayPal";

                SelectCardComboBox.Text = "";
                paymentForm.ShowDialog();
            }
            catch
            {
                MessageBox.Show("Ошибка при переводе");

            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {


            string syst = PaymentSystemComboBox.SelectedItem?.ToString() ?? "PayPal";
            try
            {

                switch (syst)
                {
                    case ("PayPal"):
                        tableg = PaypalDataBase.GetDataTable();
                        SelectCardComboBox.DataSource = tableg;

                        break;
                    case ("Sberbank"):
                        tableg = SberDataBase.GetDataTable();
                        SelectCardComboBox.DataSource = tableg;
                        break;
                    case ("AliPay"):
                        tableg = AliPayDataBase.GetDataTable();
                        SelectCardComboBox.DataSource = tableg;
                        break;
                }


                SelectCardComboBox.ValueMember = "id";
                SelectCardComboBox.DisplayMember = "number";

            }
            catch
            {

                MessageBox.Show("Ошибка при обновлении");
            }


        }
        private void SelectBankCard()
        {

        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void ExitLabel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }

        }
    }
}