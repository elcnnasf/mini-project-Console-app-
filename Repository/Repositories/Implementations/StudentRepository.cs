using Domain.Models;
using Repository.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Implementations
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public List<Student> GetStudentsByAge(int age)
        {
            throw new NotImplementedException();
        }

        public List<Student> GetStudentsByGroupId(int groupId)
        {
            throw new NotImplementedException();
        }

        public List<Student> SearchStudentsByNameOrSurname(string keyword)
        {
            throw new NotImplementedException();
        }
    }
}
