using DAL.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab05.BUS
{
    public class StudentBUS
    {
        private readonly StudentContextDB db = new StudentContextDB();
        private readonly string imagesFolder = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Images");

        public StudentBUS()
        {
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);
        }

        // ✅ Lấy toàn bộ sinh viên (có hoặc chưa có chuyên ngành)
        public List<dynamic> GetAll()
        {
            var query = from s in db.Students
                        join f in db.Faculties on s.FacultyID equals f.FacultyID
                        join m in db.Majors
                            on new { s.FacultyID, MajorID = s.MajorID ?? 0 }
                            equals new { m.FacultyID, MajorID = m.MajorID } into mj
                        from m in mj.DefaultIfEmpty()
                        select new
                        {
                            s.StudentID,
                            s.FullName,
                            FacultyName = f.FacultyName,
                            s.AverageScore,
                            MajorName = m != null ? m.Name : "Chưa có chuyên ngành",
                            s.Avatar
                        };

            return query.ToList<dynamic>();
        }

        // ✅ Lấy sinh viên theo ID
        public Student GetById(string id)
        {
            return db.Students.FirstOrDefault(s => s.StudentID == id);
        }

        // ✅ Thêm hoặc cập nhật sinh viên
        public void AddOrUpdate(Student s, string sourceImagePath)
        {
            var existing = db.Students.FirstOrDefault(x => x.StudentID == s.StudentID);
            string avatarFileName = null;

            // Xử lý ảnh
            if (!string.IsNullOrEmpty(sourceImagePath) && File.Exists(sourceImagePath))
            {
                string ext = Path.GetExtension(sourceImagePath);
                avatarFileName = s.StudentID + ext;
                string dest = Path.Combine(imagesFolder, avatarFileName);
                File.Copy(sourceImagePath, dest, true);
                s.Avatar = avatarFileName;
            }

            // Thêm hoặc cập nhật
            if (existing == null)
            {
                db.Students.Add(s);
            }
            else
            {
                existing.FullName = s.FullName;
                existing.AverageScore = s.AverageScore;
                existing.FacultyID = s.FacultyID;
                existing.MajorID = s.MajorID;
                if (avatarFileName != null)
                    existing.Avatar = avatarFileName;
            }

            db.SaveChanges();
        }

        // ✅ Xóa sinh viên
        public void Delete(string id)
        {
            var s = db.Students.FirstOrDefault(x => x.StudentID == id);
            if (s != null)
            {
                if (!string.IsNullOrEmpty(s.Avatar))
                {
                    string path = Path.Combine(imagesFolder, s.Avatar);
                    if (File.Exists(path))
                        File.Delete(path);
                }
                db.Students.Remove(s);
                db.SaveChanges();
            }
        }

        // ✅ Lấy danh sách sinh viên chưa có chuyên ngành
        public List<object> GetWithoutMajor()
        {
            var query = from s in db.Students
                        join f in db.Faculties on s.FacultyID equals f.FacultyID
                        where s.MajorID == null
                        select new
                        {
                            s.StudentID,
                            s.FullName,
                            FacultyName = f.FacultyName,
                            s.AverageScore,
                            s.Avatar,
                            MajorName = "Chưa có chuyên ngành"
                        };

            return query.ToList<object>();
        }
    }
}
