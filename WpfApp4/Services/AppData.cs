using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using WpfApp4.Models;
using System.Threading.Tasks;

namespace WpfApp4.Services
{
    public class AppData
    {
        public ObservableCollection<TaskModel> Tasks { get; set; } = new ObservableCollection<TaskModel>();
        public ObservableCollection<NoteModel> Notes { get; set; } = new ObservableCollection<NoteModel>();
    }
}
