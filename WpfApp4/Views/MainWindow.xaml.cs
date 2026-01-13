using System.Windows;
using System.Windows.Input;
using WpfApp4.ViewModels;
using WpfApp4.Views;

namespace WpfApp4.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e) => Close();

        private void MenuAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Простой органайзер студента. Модули: Задачи и Заметки.", "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void TasksListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.TasksVM.SelectedTask != null)
            {
                var win = new EditTaskWindow(vm.TasksVM.SelectedTask);
                win.Owner = this;
                if (win.ShowDialog() == true)
                {
                    // Изменения уже в ViewModel через биндинги
                }
            }
        }
    }
}
