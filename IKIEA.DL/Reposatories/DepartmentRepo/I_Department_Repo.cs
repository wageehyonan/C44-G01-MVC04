using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DL.Reposatories.DepartmentRepo
{
    public interface I_Department_Repo
    {
        public IEnumerable<Department> GetAll(bool withtracking = false);
        public Department GetByID(int id);
        public int Add (Department department);
        public int Update (Department department);
        public int Delete (int id);
        
        }
}
