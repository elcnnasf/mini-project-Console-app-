using Domain.NewFolder;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> 
    {
        public void Create(T data)
        {
            try 
            {
                if (data is null) { throw new NotFounfException("Data not found"); }
                AppDbContext<T>.datas.Add(data);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public T GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(T data)
        {
            throw new NotImplementedException();
        }
    }
}
