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
    public class NotesViewModel : INotifyPropertyChanged
    {
        private AppData _data = DataService.Instance.Data;
        public ObservableCollection<NoteModel> Notes { get { return _data.Notes; } }

        private NoteModel _selectedNote;
        public NoteModel SelectedNote
        {
            get { return _selectedNote; }
            set
            {
                _selectedNote = value;
                OnPropertyChanged("SelectedNote");
            }
        }

        private string _searchText = "";
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value;
                OnPropertyChanged("SearchText");
            }
        }

        public ICommand NewCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SearchCommand { get; set; }

        private ObservableCollection<NoteModel> _backup;

        public NotesViewModel()
        {
            NewCommand = new RelayCommand(o => NewNote());
            SaveCommand = new RelayCommand(o => Save(), o => SelectedNote != null);
            DeleteCommand = new RelayCommand(o => Delete(), o => SelectedNote != null);
            SearchCommand = new RelayCommand(o => Search());
        }

        private void NewNote()
        {
            var n = new NoteModel();
            n.Title = "Новая заметка";
            n.Content = "";
            Notes.Add(n);
            SelectedNote = n;
        }

        private void Save()
        {
            if (SelectedNote == null) return;

            if (string.IsNullOrWhiteSpace(SelectedNote.Title))
            {
                MessageBox.Show("Заголовок не может быть пустым", "Ошибка");
                return;
            }

            SelectedNote.UpdatedAt = DateTime.Now;
            MessageBox.Show("Заметка сохранена.", "Инфо");
        }

        private void Delete()
        {
            if (SelectedNote == null) return;

            var res = MessageBox.Show(
                "Удалить заметку '" + SelectedNote.Title + "'?",
                "Подтвердите",
                MessageBoxButton.YesNo);

            if (res == MessageBoxResult.Yes)
            {
                Notes.Remove(SelectedNote);
                SelectedNote = null;
            }
        }

        private void Search()
        {
            if (_backup == null)
                _backup = new ObservableCollection<NoteModel>(Notes);

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Notes.Clear();
                foreach (var n in _backup)
                    Notes.Add(n);
                _backup = null;
                return;
            }

            var found = new ObservableCollection<NoteModel>();
            foreach (var n in _backup)
            {
                if ((n.Title != null && n.Title.ToLower().Contains(SearchText.ToLower())) ||
                    (n.Content != null && n.Content.ToLower().Contains(SearchText.ToLower())))
                {
                    found.Add(n);
                }
            }

            Notes.Clear();
            foreach (var n in found)
                Notes.Add(n);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string prop)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}