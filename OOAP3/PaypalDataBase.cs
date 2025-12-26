using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOAP3
{
    public static class PaypalDataBase
    {
        static MySqlConnection connection = new MySqlConnection("server=localhost;port=3306;username=root;password=root;database=paypaldatabase");
        public static void openConnection()
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }

        }
        public static void closeConnection()
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }

        }
        public static void UpdateBalance(int id, decimal balance)
        {
            openConnection();
            MySqlCommand command = new MySqlCommand("UPDATE credit_card SET balance = @balance WHERE id=@id", connection);
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            command.Parameters.Add("@balance", MySqlDbType.Decimal).Value = balance;
            int cmd = command.ExecuteNonQuery();
            closeConnection();
        }

        public static void AddToDatabase(string number, string type, string cvv_code, decimal balance, string date, int pin)
        {
            openConnection();
            try
            {
                MySqlCommand command = new MySqlCommand("INSERT INTO credit_card (number, type, cvv_code, balance, date, pin) VALUES(@number,@type,@cvv_code,@balance,@date,@pin)", connection);

                command.Parameters.Add("@number", MySqlDbType.VarChar).Value = number;
                command.Parameters.Add("@type", MySqlDbType.VarChar).Value = type;
                command.Parameters.Add("@cvv_code", MySqlDbType.VarChar).Value = cvv_code;
                command.Parameters.Add("@balance", MySqlDbType.Decimal).Value = balance;
                command.Parameters.Add("@date", MySqlDbType.VarChar).Value = date;
                command.Parameters.Add("@pin", MySqlDbType.VarChar).Value = pin;
                int cmd = command.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении записи");

            }
            closeConnection();
        }




        public static DataTable GetDataTable(int id = -1)
        {
            openConnection();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            if (id == -1)
            {
                MySqlCommand command = new MySqlCommand("SELECT * FROM credit_card", connection);
                adapter.SelectCommand = command;
                adapter.Fill(table);

            }
            else
            {
                MySqlCommand command = new MySqlCommand("SELECT * FROM credit_card WHERE id=@id", connection);
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                adapter.SelectCommand = command;
                adapter.Fill(table);

            }
            

            closeConnection();

            return table;
        }

    }
}
