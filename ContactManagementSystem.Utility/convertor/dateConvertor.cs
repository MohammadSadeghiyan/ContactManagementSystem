using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.Utility.Convertor
{
    public static class dateConvertor
    {
        public static string ToShamsi(this DateTime date)
        {
            PersianCalendar pc=new PersianCalendar();
            return pc.GetYear(date) + "/" + pc.GetMonth(date).ToString("00") + "/" + pc.GetDayOfMonth(date).ToString("00");

        }

        public static DateTime ToMiladi(this string shamsiDate)
        {
            PersianCalendar pc = new PersianCalendar();
            string[] parts = shamsiDate.Split('/');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);
            int day = int.Parse(parts[2]);
            return pc.ToDateTime(year, month, day, 0, 0, 0, 0);
        }
    }
}
