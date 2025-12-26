using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP3
{
    public abstract class DataBaseN
    {
        public abstract void openConnection();
        public abstract void closeConnection();

        public abstract void AddToDatabase(string number, string type, string cvv_code, decimal balance, string date, int pin);

        public abstract DataTable GetDataTable(int id=-1);
    }
}
