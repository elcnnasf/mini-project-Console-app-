using Domain.NewFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interface
{
    public interface IRepository<T> 
    {
        void Create(T data);
        void Update(T data);
        void Delete(int id);
        T GetById(int id);
        List<T> GetAll();
    }
}
