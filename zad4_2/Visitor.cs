using System;
using System.Collections.Generic;
using System.Text;

namespace zad4_2
{
    public class Visitor
    {
        public string name;

        public static int totalVisitors = 0;

        public Visitor(string visitorName)
        {
            name = visitorName;
            totalVisitors++;
        }

        public string PrintInfo()
        {
            return $"Посетитель: {name}";
        }

        public static string ShowTotalVisitors()
        {
            return $"Всего посетителей: {totalVisitors}";
        }
    }
}
