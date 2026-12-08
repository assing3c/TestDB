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
        private void frmstudents_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _clsdata.GetData("select * from students");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _clsdata.SaveAll();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _clsdata.GetData("select from * students");
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _clsdata.GetData("select * from students where name like " +
                                                      "'%"+txtFind.Text+"%'");
        }

        void GetData (string Condetion)
        {
            dgvStudents.DataSource = _clsdata
        }
    }
}
