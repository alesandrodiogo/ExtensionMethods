using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ExtensionMethods.Extensions;

static class DateTimeExtensions
{
    public static string ElapsedTime(this DateTime thisObjt)
    {
        TimeSpan duration = DateTime.Now.Subtract(thisObjt);

        if(duration.TotalHours < 24.0)
        {
            return duration.TotalHours.ToString("F1", CultureInfo.InvariantCulture) + " hours";
        }
        else
        {
            return duration.TotalDays.ToString("F1", CultureInfo.InvariantCulture) + " days";
        }
    }
}
