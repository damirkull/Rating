using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rating
{
    public class ScheduleQueries
    {
        public static List<Lesson> ByDay(Schedule schedule, WeekDay day)
        {
            return schedule.listLesson
                .Where(l => l.WeekDay == day)
                .OrderBy(l => l.Number)
                .ToList();
        }

        public static List<IGrouping<string, Lesson>> ByGroupsSortedByDay(Schedule schedule)
        {
            return schedule.listLesson
                .OrderBy(l => (int)l.WeekDay)
                .ThenBy(l => l.Number)
                .GroupBy(l => l.GroupNumber)
                .OrderBy(g => g.Key)
                .ToList();
        }

        public static List<IGrouping<string, Lesson>> BySubject(Schedule schedule)
        {
            return schedule.listLesson
                .GroupBy(l => l.Label)
                .OrderBy(g => g.Key)
                .ToList();
        }
    }
}
