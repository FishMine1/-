using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using UniversityWPF.Data;

namespace UniversityWPF
{
    public partial class TeacherWindow : Window
    {
        public TeacherWindow()
        {
            InitializeComponent();
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
SELECT
    [Код преподавателя] AS TeacherId,
    [Фамилия] AS LastName,
    [Имя] AS FirstName,
    [Отчество] AS MiddleName,
    [Категория] AS Category,
    [Оклад] AS Salary,
    [Адрес] AS Address
FROM [1$]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgTeachers.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnWorkload_Click(object sender, RoutedEventArgs e)
        {
            WorkloadWindow window = new WorkloadWindow();
            window.Show();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}