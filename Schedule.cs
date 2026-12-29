using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rating
{
    public class Schedule
    {
        public string Name { get; set; }

        public List<Lesson> listLesson { get; set; }

        public Schedule(string name)
        {
            if (name == null)
                throw new ArgumentException();

            Name = name;
            listLesson = new List<Lesson>();
        }

        public void Add(Lesson lesson)
        {
            if (lesson == null)
                throw new ArgumentNullException();

            listLesson.Add(lesson);
        }

        public void Add(string label, int number, int weekNumber, WeekDay weekDay, string groupNumber)
        {
            Add(new Lesson(label, number, weekNumber, weekDay, groupNumber));
        }

    }
}
