using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AspectTC
{
    public partial class Menu : Form
    {
        string constr;
        public Menu(string connstr)
        {
            InitializeComponent();
            constr = connstr;
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeesForm employees = new EmployeesForm(constr);
            employees.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StatisticsForm statistics = new StatisticsForm(constr);
            statistics.Show();
        }
    }
}
