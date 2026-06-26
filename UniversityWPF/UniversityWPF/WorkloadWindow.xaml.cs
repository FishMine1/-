using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using UniversityWPF.Data;

namespace UniversityWPF
{
    public partial class WorkloadWindow : Window
    {
        public WorkloadWindow()
        {
            InitializeComponent();
            LoadWorkload();
        }

        private void LoadWorkload()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
SELECT
    T.[Фамилия],
    T.[Имя],
    T.[Отчество],
    S.[Название предмета],
    W.[Объем часов]
FROM [31$] W
INNER JOIN [1$] T
    ON W.[Код преподавателя] = T.[Код преподавателя]
INNER JOIN [2$] S
    ON W.[Код предмета] = S.[Код предмета]
ORDER BY T.[Фамилия]";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgWorkload.ItemsSource = table.DefaultView;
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}