using CRUD_Razor_MVC_Practice.Models;

namespace CRUD_Razor_MVC_Practice.Data
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();

        Employee GetById(int id);

        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);
        //void Delete(int id);
    }
}
