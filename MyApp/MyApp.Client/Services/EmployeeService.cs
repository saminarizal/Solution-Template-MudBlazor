using MyApp.Client.Models;

namespace MyApp.Client.Services
{
    public class EmployeeService
    {
         private readonly List<Employee> _employees = new()
    {
        new Employee { Id = 1, Nama = "Budi Santoso", Jabatan = "Manager", Email = "budi@company.com", TanggalMasuk = new DateTime(2020, 1, 10) },
        new Employee { Id = 2, Nama = "Siti Aminah", Jabatan = "HR", Email = "siti@company.com", TanggalMasuk = new DateTime(2021, 6, 15) },
        new Employee { Id = 3, Nama = "Andi Wijaya", Jabatan = "Developer", Email = "andi@company.com", TanggalMasuk = new DateTime(2022, 3, 1) }
    };

    public Task<List<Employee>> GetEmployeesAsync()
    {
        return Task.FromResult(_employees);
    }
        public Task AddEmployeeAsync(Employee emp)
        {
            emp.Id = _employees.Max(e => e.Id) + 1;
            _employees.Add(emp);
            return Task.CompletedTask;
        }

        public Task UpdateEmployeeAsync(Employee emp)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == emp.Id);
            if (existing != null)
            {
                existing.Nama = emp.Nama;
                existing.Jabatan = emp.Jabatan;
                existing.Email = emp.Email;
                existing.TanggalMasuk = emp.TanggalMasuk;
            }
            return Task.CompletedTask;
        }

        public Task DeleteEmployeeAsync(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
                _employees.Remove(emp);
            return Task.CompletedTask;
        }
    }
}
