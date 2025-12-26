using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP3
{
    internal class SberPaymentProcessor:PaymentProcessor
    {
        protected override bool ValidatePaymentDetails()
        {
            //симуляция обращения к api
            var table = SberDataBase.GetDataTable(CreditCard.id);
            if (CreditCard.cvv != table.Rows[0]["cvv_code"].ToString()) {

                MessageBox.Show("Неверный cvv");
                return false; 
            }
            if (CreditCard.date != table.Rows[0]["date"].ToString())
            {
                MessageBox.Show("Неверная дата");
                return false;


            }
            //нужно добавить проверку номера карты получателя
            return true;
            

        }
        protected override bool AuthorizePayment(decimal amount)
        {
            //симуляция для обращения к api для проверки баланса на карте
            var table = SberDataBase.GetDataTable(CreditCard.id);
            if ((decimal)table.Rows[0]["balance"] - CreditCard.transaction < 0)
            {
                MessageBox.Show("Недостаточно средств");
                return false;
            }
            return true;

        }
        protected override bool CapturePayment(decimal amount,bool authorized,bool validated)
        {
            //симулируем трансакцию
            if(validated && authorized) {
                var table = SberDataBase.GetDataTable(CreditCard.id);
                var result = (decimal)table.Rows[0]["balance"] - CreditCard.transaction;
                SberDataBase.UpdateBalance(CreditCard.id, result);
                return true;
            }
            return false;
            
        }

       
    }
}
