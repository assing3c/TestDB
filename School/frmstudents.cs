using System.Data;
using System.Data.SqlClient;

namespace School
{
    public partial class frmstudents : Form
    {
        public frmstudents()
        {
            InitializeComponent();
        }
        DataConstructor _clsdata = new DataConstructor();        
        BindingSource bindingSource = new BindingSource();

        private void frmstudents_Load(object sender, EventArgs e)
        {
            GetData("");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _clsdata.SaveAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            GetData("");
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            GetData("where Name like '%" + txtFind.Text + "%' or gender like '%"+txtFind.Text+"%'");
        }

        void GetData(string Condetion)
        {
            dgvStudents.DataSource = _clsdata.GetData("select * from students " + Condetion);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            dgvStudents.Rows.Remove(dgvStudents.CurrentRow);
        }
    }
}
