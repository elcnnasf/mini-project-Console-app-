using Domain.Models;
using Repository.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Implementations
{
    public class GroupRepository : Repository<Group>, IGroupRepository 
    {
        void IRepository<Group>.Create(Group data)
        {
            throw new NotImplementedException();
        }

        void IRepository<Group>.Delete(int id)
        {
            throw new NotImplementedException();
        }

        List<Group> IRepository<Group>.GetAll()
        {
            throw new NotImplementedException();
        }

        List<Group> IGroupRepository.GetAllGroupsByRoom(string room)
        {
            throw new NotImplementedException();
        }

        List<Group> IGroupRepository.GetAllGroupsByTeacher(string teacher)
        {
            throw new NotImplementedException();
        }

        Group IRepository<Group>.GetById(int id)
        {
            throw new NotImplementedException();
        }

        List<Group> IGroupRepository.SearchGroupsByName(string name)
        {
            throw new NotImplementedException();
        }

        void IRepository<Group>.Update(Group data)
        {
            throw new NotImplementedException();
        }
    }
}
