using DAL.Models;
using Lab05.BUS;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab05.GUI
{
    public partial class Form1 : Form
    {
        private readonly FacultyBUS facultyBUS = new FacultyBUS();
        private readonly StudentBUS studentBUS = new StudentBUS();
        private string currentImagePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvStudents.AutoGenerateColumns = false;

            // Load danh sách Khoa
            cboFaculty.DataSource = facultyBUS.GetAll();
            cboFaculty.DisplayMember = "FacultyName";
            cboFaculty.ValueMember = "FacultyID";
            cboFaculty.SelectedIndex = -1;

            
            LoadGrid();
        }

        private void btnLoadAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picAvatar.Image = System.Drawing.Image.FromFile(ofd.FileName);
                currentImagePath = ofd.FileName;
            }
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ MSSV và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboFaculty.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double avg = 0;
            double.TryParse(txtDTB.Text, out avg);
            int facultyId = (int)cboFaculty.SelectedValue;

            var sv = new Student
            {
                StudentID = txtMSSV.Text.Trim(),
                FullName = txtHoTen.Text.Trim(),
                AverageScore = avg,
                FacultyID = facultyId,
              
            };

            studentBUS.AddOrUpdate(sv, currentImagePath);
            LoadGrid();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                studentBUS.Delete(txtMSSV.Text);
                LoadGrid();
                ClearForm();
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvStudents.Rows[e.RowIndex];

                txtMSSV.Text = row.Cells["StudentID"].Value?.ToString();
                txtHoTen.Text = row.Cells["FullName"].Value?.ToString();
                txtDTB.Text = row.Cells["AverageScore"].Value?.ToString();
                cboFaculty.Text = row.Cells["FacultyName"].Value?.ToString();

                // Kiểm tra nếu DataGridView vẫn có cột Avatar
                if (dgvStudents.Columns.Contains("Avatar"))
                {
                    string avatarFile = row.Cells["Avatar"].Value?.ToString();
                    if (!string.IsNullOrEmpty(avatarFile))
                    {
                        string fullPath = Path.Combine(Application.StartupPath, "Images", avatarFile);
                        if (File.Exists(fullPath))
                            picAvatar.ImageLocation = fullPath;
                        else
                            picAvatar.Image = null;
                    }
                    else
                    {
                        picAvatar.Image = null;
                    }
                }
                else
                {
                    // Nếu cột Avatar đã bị xóa — có thể lấy ảnh từ database thay thế
                    var student = studentBUS.GetById(txtMSSV.Text);
                    if (student != null && !string.IsNullOrEmpty(student.Avatar))
                    {
                        string fullPath = Path.Combine(Application.StartupPath, "Images", student.Avatar);
                        if (File.Exists(fullPath))
                            picAvatar.ImageLocation = fullPath;
                        else
                            picAvatar.Image = null;
                    }
                    else
                    {
                        picAvatar.Image = null;
                    }
                }
            }
        }

        private void chkNoMajor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNoMajor.Checked)
            {
                // Hiển thị sinh viên chưa có chuyên ngành
                dgvStudents.DataSource = studentBUS.GetWithoutMajor();
            }
            else
            {
                // Hiển thị toàn bộ sinh viên
                LoadGrid();
            }
        }


        private void LoadGrid()
        {
            dgvStudents.DataSource = studentBUS.GetAll();
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ClearForm()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDTB.Clear();
            cboFaculty.SelectedIndex = -1;
            picAvatar.Image = null;
            currentImagePath = null;
        }

        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDangKyChuyenNganh f = new frmDangKyChuyenNganh();
            f.ShowDialog();
        }
    }
}
