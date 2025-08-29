using System.Data.SqlClient;

namespace AspectTC
{
    public partial class ConnectionSet : Form
    {
        string connstr = @"Server=LAPTOP-T83RH349;Database=Aspekt;Integrated Security=True;";
        public ConnectionSet()
        {
            InitializeComponent();
        }

        private void btnstatus_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем данные из TextBox
                string serverName = NameSer.Text.Trim();
                string databaseName = NameBD.Text.Trim();
                string userName = Login.Text.Trim();
                string password = Password.Text;

                // Проверяем обязательные поля
                if (string.IsNullOrEmpty(serverName))
                {
                    lblResult.Text = "Ошибка: Не указано имя сервера";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                if (string.IsNullOrEmpty(databaseName))
                {
                    lblResult.Text = "Ошибка: Не указано имя базы данных";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Формируем строку подключения
                string connectionString;

                if (string.IsNullOrEmpty(userName) && string.IsNullOrEmpty(password))
                {
                    // Подключение с использованием Windows Authentication
                    connectionString = $"Server={serverName};Database={databaseName};Integrated Security=True;";
                }
                else
                {
                    // Подключение с использованием SQL Server Authentication
                    connectionString = $"Server={serverName};Database={databaseName};User Id={userName};Password={password};";
                }

                // Пытаемся подключиться к базе данных
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open(); // Попытка открыть соединение

                    // Если дошли сюда - соединение успешно
                    lblResult.Text = "Соединение успешно установлено!";
                    lblResult.ForeColor = System.Drawing.Color.Green;

                    // Дополнительная информация о сервере
                    string serverVersion = connection.ServerVersion;
                    string serverInfo = $"Версия сервера: {serverVersion}";

                    // Можно вывести дополнительную информацию в tooltip или другом label
                    ToolTip toolTip = new ToolTip();
                    toolTip.SetToolTip(lblResult, serverInfo);
                }
            }
            catch (SqlException sqlEx)
            {
                // Обработка ошибок SQL Server
                lblResult.Text = $"Ошибка SQL: {sqlEx.Message}";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                // Обработка общих ошибок
                lblResult.Text = $"Ошибка: {ex.Message}";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        //требует доработки
        private void btncon_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu(connstr);
            menu.Show();
        }
    }
}
