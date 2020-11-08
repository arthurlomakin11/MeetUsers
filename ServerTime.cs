using System;
using System.Data;

namespace MeetUsers
{
    static class ServerTime
    {
        public static DateTime Now {
            get
            {
                DataTable dt = SQL.Execute("SELECT date = GETDATE()");
                DateTime date = dt.Rows[0].Field<DateTime>("date");
                return date;
            } 
        }
    }
}
