using System.Collections.Generic;
using WpfApp4.Models;

namespace WpfApp4.Helpers
{
    public static class PriorityValues
    {
        public static List<PriorityLevel> All { get; private set; }

        static PriorityValues()
        {
            All = new List<PriorityLevel>
            {
                PriorityLevel.Low,
                PriorityLevel.Medium,
                PriorityLevel.High
            };
        }
    }
}
