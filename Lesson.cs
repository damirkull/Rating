using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rating
{
    public enum WeekDay
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }

    public class Lesson
    {
        public string Label { get; set; }
        public int Number { get; set; }
        public int WeekNumber { get; set; }
        public WeekDay WeekDay { get; set; }
        public string GroupNumber { get; set; }

        public Lesson(string label, int number, int weekNumber, WeekDay weekDay, string groupNumber)
        {
            if (label == null)
                throw new ArgumentNullException();

            if (number < 1)
                throw new ArgumentNullException();

            if (weekNumber < 0 || weekNumber > 2)
                throw new ArgumentNullException();

            if (groupNumber == null)
                throw new ArgumentNullException();

            Label = label;
            Number = number;
            WeekDay = weekDay;
            GroupNumber = groupNumber;
        }

        public string ToFileString()
        {
            return $"{Label};{Number};{WeekNumber};{(int)WeekDay};{GroupNumber}";
        }

        public override string ToString()
        {
            string week;
            switch (WeekNumber)
            {
                case 0: week = "каждую неделю"; break;
                case 1: week = "первая неделя"; break;
                case 2: week = "вторая неделя"; break;
                default: week = "?"; break;
            }

            string day;
            switch (WeekDay)
            {
                case WeekDay.Monday: day = "понедельник"; break;
                case WeekDay.Tuesday: day = "вторник"; break;
                case WeekDay.Wednesday: day = "среда"; break;
                case WeekDay.Thursday: day = "четверг"; break;
                case WeekDay.Friday: day = "пятница"; break;
                case WeekDay.Saturday: day = "суббота"; break;
                case WeekDay.Sunday: day = "воскресенье"; break;
                default: day = "?"; break;
            }

            return day + ": "+ Number + " пара - " + Label + ", " + GroupNumber + " группа (" + week + ")";
        }
    }
}