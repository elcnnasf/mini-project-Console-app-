using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interface
{
    public interface IStudentRepository : IRepository<Student>
    {
        List<Student> GetStudentsByAge(int age);
        List<Student> GetStudentsByGroupId(int groupId);
        List<Student> SearchStudentsByNameOrSurname(string keyword);
    }

}
