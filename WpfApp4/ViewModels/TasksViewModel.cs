using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using WpfApp4.Helpers;
using WpfApp4.Models;
using WpfApp4.Services;

namespace StudentOrganizer.ViewModels
{
    public class TasksViewModel : INotifyPropertyChanged
    {
        private AppData _data = DataService.Instance.Data;
        public ObservableCollection<TaskModel> Tasks { get { return _data.Tasks; } }

        private TaskModel _selectedTask;
        public TaskModel SelectedTask
        {
            get { return _selectedTask; }
            set
            {
                _selectedTask = value;
                OnPropertyChanged("SelectedTask");
            }
        }

        private string _newTitle = "";
        public string NewTitle
        {
            get { return _newTitle; }
            set
            {
                _newTitle = value;
                OnPropertyChanged("NewTitle");
            }
        }

        private string _newDescription = "";
        public string NewDescription
        {
            get { return _newDescription; }
            set
            {
                _newDescription = value;
                OnPropertyChanged("NewDescription");
            }
        }

        private PriorityLevel _newPriority = PriorityLevel.Medium;
        public PriorityLevel NewPriority
        {
            get { return _newPriority; }
            set
            {
                _newPriority = value;
                OnPropertyChanged("NewPriority");
            }
        }

        private DateTime _newDueDate;
        private bool _hasDueDate = false;
        public DateTime NewDueDate
        {
            get { return _newDueDate; }
            set
            {
                _newDueDate = value;
                _hasDueDate = true;
                OnPropertyChanged("NewDueDate");
                OnPropertyChanged("HasDueDate");
            }
        }

        public bool HasDueDate
        {
            get { return _hasDueDate; }
            set
            {
                _hasDueDate = value;
                OnPropertyChanged("HasDueDate");
            }
        }

        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand ToggleCompleteCommand { get; set; }
        public ICommand ShowAllCommand { get; set; }
        public ICommand ShowActiveCommand { get; set; }
        public ICommand ShowCompletedCommand { get; set; }
        public ICommand SortByDateCommand { get; set; }
        public ICommand SortByPriorityCommand { get; set; }

        private ObservableCollection<TaskModel> _backup;

        public TasksViewModel()
        {
            AddCommand = new RelayCommand(o => AddTask(), o => !string.IsNullOrWhiteSpace(NewTitle));
            DeleteCommand = new RelayCommand(o => DeleteSelected(), o => SelectedTask != null);
            EditCommand = new RelayCommand(o => EditSelected(), o => SelectedTask != null);
            ToggleCompleteCommand = new RelayCommand(o => ToggleComplete(), o => SelectedTask != null);

            ShowAllCommand = new RelayCommand(o => ShowAll());
            ShowActiveCommand = new RelayCommand(o => ShowActive());
            ShowCompletedCommand = new RelayCommand(o => ShowCompleted());

            SortByDateCommand = new RelayCommand(o => SortByDate());
            SortByPriorityCommand = new RelayCommand(o => SortByPriority());
        }

        private void AddTask()
        {
            var task = new TaskModel();
            task.Title = NewTitle;
            task.Description = NewDescription;
            task.Priority = NewPriority;
            task.DueDate = HasDueDate ? NewDueDate : DateTime.MinValue;
            task.IsCompleted = false;
            task.CreatedAt = DateTime.Now;

            Tasks.Add(task);

            NewTitle = "";
            NewDescription = "";
            NewPriority = PriorityLevel.Medium;
            HasDueDate = false;
        }

        private void DeleteSelected()
        {
            if (SelectedTask == null) return;
            var res = MessageBox.Show("Удалить задачу '" + SelectedTask.Title + "'?", "Подтвердите", MessageBoxButton.YesNo);
            if (res == MessageBoxResult.Yes)
            {
                Tasks.Remove(SelectedTask);
                SelectedTask = null;
            }
        }

        private void EditSelected()
        {
            MessageBox.Show("Откройте задачу двойным щелчком для редактирования.", "Инфо");
        }

        private void ToggleComplete()
        {
            if (SelectedTask == null) return;
            SelectedTask.IsCompleted = !SelectedTask.IsCompleted;
        }

        private void ShowAll()
        {
            if (_backup != null)
            {
                RestoreBackup();
            }
        }

        private void ShowActive()
        {
            BackupAndFilter(false);
        }

        private void ShowCompleted()
        {
            BackupAndFilter(true);
        }

        private void BackupAndFilter(bool completed)
        {
            if (_backup == null)
            {
                _backup = new ObservableCollection<TaskModel>(Tasks);
            }

            var filtered = new ObservableCollection<TaskModel>();
            foreach (var t in _backup)
            {
                if (t.IsCompleted == completed)
                    filtered.Add(t);
            }

            Tasks.Clear();
            foreach (var t in filtered)
                Tasks.Add(t);
        }

        private void RestoreBackup()
        {
            if (_backup == null) return;
            Tasks.Clear();
            foreach (var t in _backup)
                Tasks.Add(t);
            _backup = null;
        }

        private void SortByDate()
        {
            var list = new System.Collections.Generic.List<TaskModel>(Tasks);
            list.Sort((a, b) => a.DueDate.CompareTo(b.DueDate));

            Tasks.Clear();
            foreach (var t in list)
                Tasks.Add(t);
        }

        private void SortByPriority()
        {
            var list = new System.Collections.Generic.List<TaskModel>(Tasks);
            list.Sort((a, b) => b.Priority.CompareTo(a.Priority));

            Tasks.Clear();
            foreach (var t in list)
                Tasks.Add(t);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string prop)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
