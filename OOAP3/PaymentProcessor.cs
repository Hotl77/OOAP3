using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP3
{
    abstract class PaymentProcessor
    {
        protected abstract bool ValidatePaymentDetails();
        protected abstract bool AuthorizePayment(decimal amount);

        protected abstract bool CapturePayment(decimal amount,bool authorized, bool validated);
        

        private void SendComfirmation(bool gateway) {
            if (gateway)
            {
                MessageBox.Show("Перевод успешен");
            }
            else
            {
                MessageBox.Show("Не удалось выпольнить трансакцию, попробуйте еще раз");
            }
        }

        public void ProcessPayment(decimal amount) {
            bool validated=ValidatePaymentDetails();
            bool authorized = AuthorizePayment(amount);
            bool gateway = CapturePayment(amount,authorized,validated);
            
            SendComfirmation(gateway);
        
        }
    }
}
