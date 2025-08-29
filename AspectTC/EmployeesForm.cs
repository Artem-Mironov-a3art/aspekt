using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AspectTC
{
    public partial class EmployeesForm : Form
    {
        // Строка подключения к БД - замените на свою
        private string connectionString;

        public EmployeesForm(string connstr)
        {
            InitializeComponent();
            connectionString = connstr;
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            LoadFilters();
            LoadEmployees();
            SetupSortComboBoxes();
        }

        private void LoadFilters()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Загрузка статусов
                    using (var command = new SqlCommand("GetStatuses", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        var adapter = new SqlDataAdapter(command);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        cmbStatusFilter.Items.Add(new FilterItem(0, "Все статусы"));
                        foreach (DataRow row in dt.Rows)
                        {
                            cmbStatusFilter.Items.Add(new FilterItem(
                                Convert.ToInt32(row["id"]),
                                row["name"].ToString()
                            ));
                        }
                        cmbStatusFilter.SelectedIndex = 0;
                    }

                    // Загрузка отделов
                    using (var command = new SqlCommand("GetDepartments", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        var adapter = new SqlDataAdapter(command);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        cmbDepartmentFilter.Items.Add(new FilterItem(0, "Все отделы"));
                        foreach (DataRow row in dt.Rows)
                        {
                            cmbDepartmentFilter.Items.Add(new FilterItem(
                                Convert.ToInt32(row["id"]),
                                row["name"].ToString()
                            ));
                        }
                        cmbDepartmentFilter.SelectedIndex = 0;
                    }

                    // Загрузка должностей
                    using (var command = new SqlCommand("GetPosts", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        var adapter = new SqlDataAdapter(command);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        cmbPostFilter.Items.Add(new FilterItem(0, "Все должности"));
                        foreach (DataRow row in dt.Rows)
                        {
                            cmbPostFilter.Items.Add(new FilterItem(
                                Convert.ToInt32(row["id"]),
                                row["name"].ToString()
                            ));
                        }
                        cmbPostFilter.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}");
            }
        }

        private void SetupSortComboBoxes()
        {
            cmbSortField.Items.AddRange(new string[] {
                "FullName", "StatusName", "DepartmentName", "PostName", "date_employ", "date_uneploy"
            });
            cmbSortField.SelectedIndex = 0;

            cmbSortDirection.Items.AddRange(new string[] { "ASC", "DESC" });
            cmbSortDirection.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("GetEmployees", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Параметры фильтрации
                        var statusFilter = (cmbStatusFilter.SelectedItem as FilterItem)?.Id;
                        if (statusFilter > 0)
                            command.Parameters.AddWithValue("@StatusFilter", statusFilter);

                        var departmentFilter = (cmbDepartmentFilter.SelectedItem as FilterItem)?.Id;
                        if (departmentFilter > 0)
                            command.Parameters.AddWithValue("@DepartmentFilter", departmentFilter);

                        var postFilter = (cmbPostFilter.SelectedItem as FilterItem)?.Id;
                        if (postFilter > 0)
                            command.Parameters.AddWithValue("@PostFilter", postFilter);

                        if (!string.IsNullOrWhiteSpace(txtLastNameFilter.Text))
                            command.Parameters.AddWithValue("@LastNameFilter", txtLastNameFilter.Text);

                        // Исправление: проверка на null для сортировки
                        string sortField = cmbSortField.SelectedItem?.ToString() ?? "last_name";
                        string sortDirection = cmbSortDirection.SelectedItem?.ToString() ?? "ASC";

                        command.Parameters.AddWithValue("@SortField", sortField);
                        command.Parameters.AddWithValue("@SortDirection", sortDirection);

                        var adapter = new SqlDataAdapter(command);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        dgvEmployees.DataSource = dt;
                        FormatDataGridView();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void FormatDataGridView()
        {
            if (dgvEmployees.Columns.Count > 0)
            {
                dgvEmployees.Columns["id"].Visible = false;
                dgvEmployees.Columns["FullName"].HeaderText = "ФИО";
                dgvEmployees.Columns["StatusName"].HeaderText = "Статус";
                dgvEmployees.Columns["DepartmentName"].HeaderText = "Отдел";
                dgvEmployees.Columns["PostName"].HeaderText = "Должность";
                dgvEmployees.Columns["date_employ"].HeaderText = "Дата приема";
                dgvEmployees.Columns["date_uneploy"].HeaderText = "Дата увольнения";

                dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0;
            cmbDepartmentFilter.SelectedIndex = 0;
            cmbPostFilter.SelectedIndex = 0;
            txtLastNameFilter.Text = "";
            cmbSortField.SelectedIndex = 0;
            cmbSortDirection.SelectedIndex = 0;
            LoadEmployees();
        }

        private void cmbSortField_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void cmbSortDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        // Вспомогательный класс для элементов фильтрации
        private class FilterItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public FilterItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}
