using System.Data;
using System.Data.SqlClient;

namespace School
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void load_data(object sender, EventArgs e)
        {
            var con = new SqlConnection(
                "TrustServerCertificate=True;" +
                "Integrated Security=True;" +
                "Persist Security Info=False;" +
                "User ID=25300439;" +
                "Initial Catalog=Nikita_school;" +
                "Data Source=KLABSQLW19S1,49172");
            var adapter = new SqlDataAdapter("Select * from students", con);
            var dt = new DataTable();
            con.Open();
            adapter.Fill(dt);
            Student.DataSource = dt;
        }
    }
}
