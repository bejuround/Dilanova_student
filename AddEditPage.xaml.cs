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
using System.Data.Entity;

namespace Dilanova_student
{
    public partial class AddEditPage : Page
    {
        private STUDENT _currentStudent = new STUDENT();
        public bool IsNewStudent => _currentStudent.STUDENT_ID == 0;

        public AddEditPage(STUDENT SelectedStudent)
        {
            InitializeComponent();

            if (SelectedStudent != null)
                _currentStudent = SelectedStudent;

            DataContext = _currentStudent;

            // Инициализация ComboBox для пола
            InitializeGenderComboBox();
        }

        private void InitializeGenderComboBox()
        {
            // Убедитесь, что значения соответствуют базе данных
            if (_currentStudent.GENDER == "Муж")
                GenderComboBox.SelectedIndex = 0;
            else if (_currentStudent.GENDER == "Жен")
                GenderComboBox.SelectedIndex = 1;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateBindingSources();

            StringBuilder errors = new StringBuilder();

           

            if (string.IsNullOrWhiteSpace(_currentStudent.SURNAME_STUDENT))
                errors.AppendLine("Укажите фамилию студента");

            if (string.IsNullOrWhiteSpace(_currentStudent.NAME_STUDENT))
                errors.AppendLine("Укажите имя студента");

            if (_currentStudent.BIRTHDATE_STUDENT == null || _currentStudent.BIRTHDATE_STUDENT == default(DateTime))
                errors.AppendLine("Укажите дату рождения");

            if (string.IsNullOrWhiteSpace(_currentStudent.GENDER))
                errors.AppendLine("Укажите пол");

            if (string.IsNullOrWhiteSpace(_currentStudent.TELEPHONE_STUDENT))
                errors.AppendLine("Укажите телефон");

            // Проверка GROUP_ID
            if (_currentStudent.GROUP_ID == 0)
                errors.AppendLine("Укажите номер группы");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (GenderComboBox.SelectedIndex == 1)
            {
                _currentStudent.GENDER = "Жен";
            }
            if (GenderComboBox.SelectedIndex == 0)
            {
                _currentStudent.GENDER = "Муж";
            }
            if (IsNewStudent)
                STUDENT_PERFORMANCEEntities.GetContext().STUDENT.Add(_currentStudent);

            try
            {
                STUDENT_PERFORMANCEEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                // Более детальная обработка ошибок БД
                string errorMessage = "Ошибка базы данных: ";

                var innerException = dbEx.InnerException;
                while (innerException != null)
                {
                    errorMessage += innerException.Message + " ";
                    innerException = innerException.InnerException;
                }

                MessageBox.Show(errorMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");

                // Детальная информация для отладки
                if (ex.InnerException != null)
                {
                    MessageBox.Show($"Внутренняя ошибка: {ex.InnerException.Message}");
                }
            }
        }

        // Метод для принудительного обновления привязок
        private void UpdateBindingSources()
        {
            foreach (var element in GetChildren(this))
            {
                if (element is TextBox textBox)
                {
                    var binding = textBox.GetBindingExpression(TextBox.TextProperty);
                    binding?.UpdateSource();
                }
                else if (element is DatePicker datePicker)
                {
                    var binding = datePicker.GetBindingExpression(DatePicker.SelectedDateProperty);
                    binding?.UpdateSource();
                }
                else if (element is ComboBox comboBox)
                {
                    var binding = comboBox.GetBindingExpression(ComboBox.SelectedValueProperty);
                    binding?.UpdateSource();
                }
            }
        }

        // Вспомогательный метод для получения всех дочерних элементов
        private IEnumerable<DependencyObject> GetChildren(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                yield return child;
                foreach (var grandChild in GetChildren(child))
                    yield return grandChild;
            }
        }
    }
}