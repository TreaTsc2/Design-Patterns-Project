using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessCT.Business
{
    public class DailyCaloriesChangedEventArgs : EventArgs
    {

        public int UserId { get; }
        public DateTime Date { get; }

        public DailyCaloriesChangedEventArgs(int userId, DateTime date)
        {
            UserId = userId;
            Date = date.Date; 

        }
    }
}
