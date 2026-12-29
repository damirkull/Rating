using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rating
{
    public partial class Form : System.Windows.Forms.Form
    {
        private Schedule schedule;
        private const string FilePath = "schedule.txt";

        public Form()
        {
            InitializeComponent();

            foreach (WeekDay day in Enum.GetValues(typeof(WeekDay)))
                comboBoxQueryDay.Items.Add(day);
            comboBoxQueryDay.SelectedIndex = 0;

            comboBoxQueryDay.SelectedIndexChanged += cmbQueryDay_SelectedIndexChanged;

            LoadSchedule();
        }

        private void LoadSchedule()
        {
            schedule = Schedule.Load(FilePath);
            ShowAll();
        }

        private void ShowAll()
        {
            listBoxSchedule.Items.Clear();
            listBoxSchedule.Items.Add("=== " + schedule.Name + " ===");
            foreach (var lesson in schedule.listLesson)
                listBoxSchedule.Items.Add(lesson);
        }

        private void cmbQueryDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxQueryDay.SelectedItem == null) return;

            WeekDay day = (WeekDay)comboBoxQueryDay.SelectedItem;
            var lessons = ScheduleQueries.ByDay(schedule, day);

            listBoxSchedule.Items.Clear();
            if (lessons.Count == 0)
                listBoxSchedule.Items.Add("В " + DayToRussian(day) + " пар нет");
            else
                foreach (var lesson in lessons)
                    listBoxSchedule.Items.Add(lesson);
        }
        private string DayToRussian(WeekDay day)
        {
            switch (day)
            {
                case WeekDay.Monday: return "понедельник";
                case WeekDay.Tuesday: return "вторник";
                case WeekDay.Wednesday: return "среда";
                case WeekDay.Thursday: return "четверг";
                case WeekDay.Friday: return "пятница";
                case WeekDay.Saturday: return "суббота";
                case WeekDay.Sunday: return "воскресенье";
                default: return "?";
            }
        }
    }
}
