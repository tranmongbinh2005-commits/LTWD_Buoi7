using DAL.Models;

using System.Collections.Generic;
using System.Linq;

namespace Lab05.BUS
{
    public class FacultyBUS
    {
        private readonly StudentContextDB db = new StudentContextDB();

        public List<Faculty> GetAll()
        {
            return db.Faculties.OrderBy(f => f.FacultyID).ToList();
        }
    }
}
