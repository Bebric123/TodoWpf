using System.Windows;
using WpfApp4.Models;

namespace WpfApp4.Views
{
    public partial class EditTaskWindow : Window
    {
        public EditTaskWindow(TaskModel task)
        {
            InitializeComponent();
            DataContext = task;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
