using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr1_1
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, ObservableCollection<Student>> subjects;

        public ICommand AddGradeCommand { get; set; }
        public ICommand EditGradeCommand { get; set; }
        public ICommand DeleteGradeCommand { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            subjects = new Dictionary<string, ObservableCollection<Student>>();

            subjects["Математика"] = new ObservableCollection<Student>()
            {
                new Student()
                {
                    FullName = "Иванов Иван",
                    Grade = 9,
                    Comment = "Отлично",
                    IsPresent = true
                }
            };

            subjects["Информатика"] = new ObservableCollection<Student>()
            {
                new Student()
                {
                    FullName = "Петров Петр",
                    Grade = 10,
                    Comment = "Лучшая работа",
                    IsPresent = true
                }
            };

            subjects["Физика"] = new ObservableCollection<Student>()
            {
                new Student()
                {
                    FullName = "Сидоров Алексей",
                    Grade = 7,
                    Comment = "Нужно исправить",
                    IsPresent = false
                }
            };

            subjects["История"] = new ObservableCollection<Student>();

            AddGradeCommand = new RelayCommand(AddGrade);
            EditGradeCommand = new RelayCommand(EditGrade);
            DeleteGradeCommand = new RelayCommand(DeleteGrade);

            DataContext = this;
            InputBindings.Add(
                new KeyBinding(
                    AddGradeCommand,
                    new KeyGesture(Key.N, ModifierKeys.Control)));

            InputBindings.Add(
                new KeyBinding(
                    EditGradeCommand,
                    new KeyGesture(Key.E, ModifierKeys.Control)));

            InputBindings.Add(
                new KeyBinding(
                    DeleteGradeCommand,
                    new KeyGesture(Key.Delete)));

            SubjectComboBox.SelectedIndex = 0;

            UpdateGrid();
        }
        private void UpdateGrid()
        {
            ComboBoxItem item =
                (ComboBoxItem)SubjectComboBox.SelectedItem;

            string subject = item.Content.ToString();

            JournalGrid.ItemsSource = subjects[subject];
        }
        private void AddGrade(object obj)
        {
            ComboBoxItem item =
                (ComboBoxItem)SubjectComboBox.SelectedItem;

            string subject = item.Content.ToString();

            subjects[subject].Add(new Student()
            {
                FullName = NameBox.Text,
                Grade = int.Parse(GradeBox.Text),
                Comment = CommentBox.Text,
                IsPresent = PresentBox.IsChecked == true
            });

            MessageBox.Show("Оценка добавлена.");
        }

        private void EditGrade(object obj)
        {
            if (JournalGrid.SelectedItem is Student student)
            {
                student.FullName = NameBox.Text;
                student.Grade = int.Parse(GradeBox.Text);
                student.Comment = CommentBox.Text;
                student.IsPresent = PresentBox.IsChecked == true;

                JournalGrid.Items.Refresh();

                MessageBox.Show("Оценка изменена.");
            }
            else
            {
                MessageBox.Show("Выберите запись.");
            }
        }

        private void DeleteGrade(object obj)
        {
            if (JournalGrid.SelectedItem is Student student)
            {
                MessageBoxResult result =
                    MessageBox.Show(
                        "Удалить оценку?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    ComboBoxItem item =
                        (ComboBoxItem)SubjectComboBox.SelectedItem;

                    string subject = item.Content.ToString();

                    subjects[subject].Remove(student);

                    MessageBox.Show("Оценка удалена.");
                }
            }
            else
            {
                MessageBox.Show("Выберите запись.");
            }
        }

        private void SubjectComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            UpdateGrid();
        }
        private void Students_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Раздел студентов открыт.",
                "Студенты");
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Настройки приложения.",
                "Настройки");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class Student
    {
        public string FullName { get; set; }

        public int Grade { get; set; }

        public string Comment { get; set; }

        public bool IsPresent { get; set; }
    }
    public class RelayCommand : ICommand
    {
        private readonly System.Action<object> execute;

        public RelayCommand(System.Action<object> execute)
        {
            this.execute = execute;
        }

        public event System.EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            execute(parameter);
        }
    }
}