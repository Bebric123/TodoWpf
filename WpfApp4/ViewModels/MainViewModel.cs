using StudentOrganizer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4.ViewModels
{
    public class MainViewModel
    {
        public TasksViewModel TasksVM { get; } = new TasksViewModel();
        public NotesViewModel NotesVM { get; } = new NotesViewModel();
    }
}
