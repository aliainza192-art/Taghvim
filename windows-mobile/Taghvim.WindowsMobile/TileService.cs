using System;
using System.Globalization;
using System.Xml.Linq;
using Windows.UI.Notifications;

namespace Taghvim.WindowsMobile
{
    internal static class TileService
    {
        private static readonly PersianCalendar Calendar = new PersianCalendar();
        private static readonly string[] Weekdays =
        {
            "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنج‌شنبه", "جمعه", "شنبه"
        };
        private static readonly string[] Months =
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };

        public static void UpdateTile()
        {
            try
            {
                var now = DateTime.Now;
                var day = Calendar.GetDayOfMonth(now);
                var month = Calendar.GetMonth(now);
                var year = Calendar.GetYear(now);
                var date = ToFa(day) + " " + Months[month - 1] + " " + ToFa(year);
                var weekday = Weekdays[(int)now.DayOfWeek];
                var clock = ToFa(now.ToString("HH:mm"));
                var xml = BuildTileXml(date, weekday, clock, now);
                var notification = new TileNotification(xml)
                {
                    ExpirationTime = DateTimeOffset.Now.AddDays(1)
                };
                TileUpdateManager.CreateTileUpdaterForApplication().Update(notification);
            }
            catch { }
        }

        private static XDocument BuildTileXml(string date, string weekday, string clock, DateTime now)
        {
            return new XDocument(
                new XElement("tile",
                    new XElement("visual", new XAttribute("branding", "name"),
                        Binding("TileSmall", date, weekday, clock, now),
                        Binding("TileMedium", date, weekday, clock, now),
                        Binding("TileWide", date, weekday, clock, now),
                        Binding("TileLarge", date, weekday, clock, now))));
        }

        private static XElement Binding(string template, string date, string weekday, string clock, DateTime now)
        {
            return new XElement("binding", new XAttribute("template", template),
                new XElement("text", new XAttribute("hint-style", "subtitle"), "تقویم جلالی"),
                new XElement("text", new XAttribute("hint-style", "title"), date),
                new XElement("text", new XAttribute("hint-style", "caption"), weekday + "  •  " + clock),
                new XElement("text", new XAttribute("hint-style", "captionSubtle"), "امروز"));
        }

        private static string ToFa(int value) { return ToFa(value.ToString(CultureInfo.InvariantCulture)); }
        private static string ToFa(string value)
        {
            return value.Replace('0', '۰').Replace('1', '۱').Replace('2', '۲')
                .Replace('3', '۳').Replace('4', '۴').Replace('5', '۵')
                .Replace('6', '۶').Replace('7', '۷').Replace('8', '۸').Replace('9', '۹');
        }
    }
}