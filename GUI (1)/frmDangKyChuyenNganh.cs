using Lab05.BUS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class frmDangKyChuyenNganh : Form
    {
        private readonly RegisterMajorBUS bus = new RegisterMajorBUS();

        public frmDangKyChuyenNganh()
        {
            InitializeComponent();
        }

        private void frmDangKyChuyenNganh_Load(object sender, EventArgs e)
        {
            LoadFaculties();

            // Chuẩn bị DataGridView
            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.Columns.Clear();

            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.Name = "Chon";
            chk.HeaderText = "Chọn";
            dgvStudents.Columns.Add(chk);

            dgvStudents.Columns.Add("StudentID", "MSSV");
            dgvStudents.Columns.Add("FullName", "Họ Tên");
            dgvStudents.Columns.Add("FacultyName", "Khoa");
            dgvStudents.Columns.Add("AverageScore", "ĐTB");
        }

        private void LoadFaculties()
        {
            cboFaculty.DataSource = bus.GetFaculties();
            cboFaculty.DisplayMember = "FacultyName";
            cboFaculty.ValueMember = "FacultyID";
            cboFaculty.SelectedIndex = -1;
        }

        private void LoadMajors(string facultyId)
        {
            cboMajor.DataSource = bus.GetMajorsByFaculty(facultyId);
            cboMajor.DisplayMember = "Name";
            cboMajor.ValueMember = "MajorID";
            cboMajor.SelectedIndex = -1;
        }

        private void cboFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFaculty.SelectedValue != null)
            {
                string facultyId = cboFaculty.SelectedValue.ToString();
                LoadMajors(facultyId);
                LoadStudents(facultyId);
            }
        }

        private void LoadStudents(string facultyId)
        {
            dgvStudents.Rows.Clear();
            var list = bus.GetStudentsByFaculty(facultyId);
            foreach (var s in list)
            {
                dgvStudents.Rows.Add(false, s.StudentID, s.FullName, s.FacultyName, s.AverageScore);
            }

        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (cboMajor.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string majorId = cboMajor.SelectedValue.ToString();
            List<string> selectedIds = new List<string>();

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Chon"].Value) == true)
                {
                    selectedIds.Add(row.Cells["StudentID"].Value.ToString());
                }
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bus.RegisterMajor(selectedIds, majorId);
            MessageBox.Show("Đăng ký chuyên ngành thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStudents(cboFaculty.SelectedValue.ToString());
        }
    }
}
