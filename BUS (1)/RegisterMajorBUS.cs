using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class RegisterMajorBUS
    {
        private readonly StudentContextDB db = new StudentContextDB();

        public List<Faculty> GetFaculties()
        {
            return db.Faculties.ToList();
        }

        // ⚙️ Fix lỗi ép kiểu FacultyID (int)
        public List<Major> GetMajorsByFaculty(string facultyId)
        {
            if (int.TryParse(facultyId, out int fId))
            {
                return db.Majors.Where(m => m.FacultyID == fId).ToList();
            }
            else
            {
                return new List<Major>();
            }
        }

        public List<StudentDisplayDTO> GetStudentsByFaculty(string facultyId)
        {
            if (!int.TryParse(facultyId, out int fId))
                return new List<StudentDisplayDTO>();

            var query = from s in db.Students
                        join f in db.Faculties on s.FacultyID equals f.FacultyID
                        where s.FacultyID == fId
                        select new StudentDisplayDTO
                        {
                            StudentID = s.StudentID,
                            FullName = s.FullName,
                            FacultyName = f.FacultyName,
                            AverageScore = s.AverageScore
                        };

            return query.ToList();
        }



        public void RegisterMajor(List<string> studentIds, string majorId)
        {
            if (!int.TryParse(majorId, out int mId))
                return;

            var students = db.Students.Where(s => studentIds.Contains(s.StudentID)).ToList();
            foreach (var s in students)
            {
                s.MajorID = mId; // ⚙️ MajorID là int nên cần gán kiểu int
            }
            db.SaveChanges();
        }
    }
}
    