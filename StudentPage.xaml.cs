using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Dilanova_student
{
    /// <summary>
    /// Логика взаимодействия для StudentPage.xaml
    /// </summary>
    public partial class StudentPage : Page
    {
        public StudentPage()
        {
            InitializeComponent();
            var currentStudents = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList();
            StudentListView.ItemsSource = currentStudents;
            TBAllRecords.Text = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList().Count().ToString();
          
            UpdateStudents();
        }

        private void UpdateStudents()
        {
            var currentStudents = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList();

            // Исправьте фильтрацию на правильные значения из БД
            if (FiltrBox.SelectedIndex == 1)
            {
                currentStudents = currentStudents.Where(p => p.GENDER == "Жен").ToList();
            }
            else if (FiltrBox.SelectedIndex == 2)
            {
                currentStudents = currentStudents.Where(p => p.GENDER == "Муж").ToList();
            }

            currentStudents = currentStudents.Where(p => p.SURNAME_STUDENT.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();

            if (RButtonDown.IsChecked.Value)
            {
                currentStudents = currentStudents.OrderByDescending(p => p.GROUP_ID).ToList();
            }

            if (RButtonUp.IsChecked.Value)
            {
                currentStudents = currentStudents.OrderBy(p => p.GROUP_ID).ToList();
            }

            StudentListView.ItemsSource = currentStudents;
            TBAllRecords.Text = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList().Count().ToString();
            TBCount.Text = currentStudents.Count().ToString();
        }






        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as STUDENT));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var currentStudent = (sender as Button).DataContext as STUDENT;
            if (MessageBox.Show("Вы точно хотите выполнить удаление?", "Внимание!",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    STUDENT_PERFORMANCEEntities.GetContext().STUDENT.Remove(currentStudent);
                    STUDENT_PERFORMANCEEntities.GetContext().SaveChanges();

                    StudentListView.ItemsSource = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList();

                    UpdateStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void SignUpButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateStudents();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStudents();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateStudents();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateStudents();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void FiltrBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStudents();
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                try
                {
                    // Простое обновление данных без ChangeTracker
                    var currentStudents = STUDENT_PERFORMANCEEntities.GetContext().STUDENT.ToList();
                    StudentListView.ItemsSource = currentStudents;
                    UpdateStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}");
                }
            }
        }
    }
}
