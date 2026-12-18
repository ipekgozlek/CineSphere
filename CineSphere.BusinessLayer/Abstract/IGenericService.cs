using System;
using System.Collections.Generic;
using System.Text;

namespace CineSphere.DataAccessLayer.Abstract
{
    public interface IGenericService<T> where T : class
    {
        void TCreate(T entity);
        void TUpdate(T entity);
        void TDelete(int id);
        T TGetById(int id);
        List<T> TGetAll();
    }
}
