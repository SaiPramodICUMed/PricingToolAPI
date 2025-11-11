using System;
using System.Collections.Generic;
using System.Linq;

namespace PricingTool.API.Models.Util.Auth
{
    public class DaysToString
    {
        // Helper method to simulate resource lookup (replace with your actual localization logic)
        private static string GetLocalResourceString(string key)
        {
            switch (key)
            {
                case "day": return " day";
                case "days": return " days";
                case "month": return " month";
                case "months": return " months";
                case "year": return " year";
                case "years": return " years";
                default: return "";
            }
        }

        public static string Convert(int days)
        {
            string periodName = "";

            if (days < 0)
            {
                periodName += "- ";
                days = -days;
            }

            if (days == 1)
            {
                periodName = "1" + GetLocalResourceString("day");
            }
            else if (days < 28)
            {
                periodName = days + GetLocalResourceString("days");
            }
            else if ((int)(days / 30) == 1)
            {
                periodName = "1" + GetLocalResourceString("month");
            }
            else if (days < 90)
            {
                periodName = (days / 30).ToString("0.#") + GetLocalResourceString("months");
            }
            else if (days < 365)
            {
                periodName = (days / 30.33).ToString("0.#") + GetLocalResourceString("months");
            }
            else if ((int)(days / 365.25) == 1)
            {
                periodName = "1" + GetLocalResourceString("year");
            }
            else if (days > 366)
            {
                periodName = (days / 365.25).ToString("0.#") + GetLocalResourceString("years");
            }

            return periodName;
        }
    }
}
