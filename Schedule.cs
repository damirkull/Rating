using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rating
{
    public class Schedule
    {
        public string Name { get; set; }
        public List<Lesson> listLesson { get; set; }

        public Schedule()
        {
            listLesson = new List<Lesson>();
        }

        public Schedule(string name) : this()
        {
            Name = name;
        }

        public void Add(Lesson lesson)
        {
            listLesson.Add(lesson);
        }

        public void Add(string label, int number, int weekNumber, WeekDay weekDay, string groupNumber)
        {
            listLesson.Add(new Lesson(label, number, weekNumber, weekDay, groupNumber));
        }

        public void Save(string path)
        {
            var lines = new List<string>();
            lines.Add(Name);

            foreach (var lesson in listLesson)
                lines.Add(lesson.ToFileString());

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public static Schedule Load(string path)
        {
            if (!File.Exists(path))
                return CreateDefault();

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0)
                return CreateDefault();

            var schedule = new Schedule(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var parts = lines[i].Split(';');
                if (parts.Length < 5) continue;

                int number, weekNumber, weekDay;
                if (!int.TryParse(parts[1], out number)) continue;
                if (!int.TryParse(parts[2], out weekNumber)) continue;
                if (!int.TryParse(parts[3], out weekDay)) continue;

                schedule.Add(new Lesson(
                    parts[0],
                    number,
                    weekNumber,
                    (WeekDay)weekDay,
                    parts[4]
                ));
            }

            if (schedule.listLesson.Count == 0)
                return CreateDefault();

            return schedule;
        }

        public static Schedule CreateDefault()
        {
            var s = new Schedule("ПММ");

            s.Add("Матанализ", 1, 0, WeekDay.Monday, "21");
            s.Add("Алгебра", 2, 0, WeekDay.Monday, "21");
            s.Add("Физика", 3, 1, WeekDay.Monday, "21");
            s.Add("История", 4, 0, WeekDay.Monday, "21");

            s.Add("Программирование", 1, 0, WeekDay.Tuesday, "21");
            s.Add("Матанализ", 2, 0, WeekDay.Tuesday, "21");
            s.Add("Алгебра", 3, 2, WeekDay.Tuesday, "21");
            s.Add("Физика", 4, 1, WeekDay.Tuesday, "21");

            s.Add("Физика", 1, 1, WeekDay.Wednesday, "21");
            s.Add("Программирование", 2, 0, WeekDay.Wednesday, "21");
            s.Add("Матанализ", 3, 0, WeekDay.Wednesday, "21");
            s.Add("История", 4, 2, WeekDay.Wednesday, "21");

            s.Add("Алгебра", 1, 2, WeekDay.Thursday, "21");
            s.Add("Матанализ", 2, 0, WeekDay.Thursday, "21");
            s.Add("Физика", 3, 1, WeekDay.Thursday, "21");
            s.Add("Программирование", 4, 0, WeekDay.Thursday, "21");

            s.Add("История", 1, 0, WeekDay.Friday, "21");
            s.Add("Алгебра", 2, 0, WeekDay.Friday, "21");
            s.Add("Матанализ", 3, 0, WeekDay.Friday, "21");
            s.Add("Физика", 4, 2, WeekDay.Friday, "21");

            s.Add("Матанализ", 1, 0, WeekDay.Monday, "12");
            s.Add("Физика", 2, 1, WeekDay.Monday, "12");
            s.Add("Программирование", 3, 0, WeekDay.Wednesday, "12");
            s.Add("История", 4, 2, WeekDay.Friday, "12");

            s.Add("Алгебра", 1, 0, WeekDay.Tuesday, "31");
            s.Add("Матанализ", 2, 1, WeekDay.Wednesday, "31");
            s.Add("Физика", 3, 2, WeekDay.Thursday, "31");
            s.Add("История", 4, 0, WeekDay.Friday, "31");

            return s;
        }
    }
}
