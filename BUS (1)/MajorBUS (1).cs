using DAL.Models;

using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class MajorBUS
    {
        private readonly StudentContextDB db = new StudentContextDB();

        public List<Major> GetByFaculty(int facultyId)
        {
            return db.Majors.Where(m => m.FacultyID == facultyId).ToList();
        }
    }
}
