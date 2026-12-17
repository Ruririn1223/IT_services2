using IT_services2.Entities;
using IT_services2.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Repositories.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(DataContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Employee GetById(int id)
        {
            _logger.LogInformation("Запрос сотрудника по Id={Id}", id);
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
            _logger.LogInformation(
                employee != null
                    ? "Сотрудник найден: Id={Id}, FullName={FullName}"
                    : "Сотрудник с Id={Id} не найден",
                id, employee != null ? $"{employee.LastName} {employee.FirstName}" : null);
            return employee;
        }

        public IEnumerable<Employee> GetAll()
        {
            _logger.LogInformation("Запрос списка всех сотрудников");
            var list = _context.Employees.ToList();
            _logger.LogInformation("Получено сотрудников: {Count}", list.Count);
            return list;
        }

        public Employee Create(Employee employee)
        {
            if (employee == null)
            {
                _logger.LogError("Попытка создать сотрудника с null-объектом");
                throw new ArgumentNullException(nameof(employee));
            }

            _logger.LogInformation(
                "Создание сотрудника: {FullName}, Position={Position}",
                $"{employee.LastName} {employee.FirstName}", employee.Position);

            _context.Employees.Add(employee);
            _context.SaveChanges();

            _logger.LogInformation("Сотрудник успешно создан: Id={Id}", employee.Id);
            return employee;
        }

        public void Update(Employee employee)
        {
            if (employee == null)
            {
                _logger.LogError("Попытка обновить сотрудника с null-объектом");
                throw new ArgumentNullException(nameof(employee));
            }

            _logger.LogInformation(
                "Обновление сотрудника: Id={Id}", employee.Id);

            _context.Employees.Update(employee);
            _context.SaveChanges();

            _logger.LogInformation("Сотрудник Id={Id} успешно обновлён", employee.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление сотрудника с Id={Id}", id);

            var employee = GetById(id);
            if (employee == null)
            {
                _logger.LogWarning("Сотрудник с Id={Id} не найден, удаление пропущено", id);
                return;
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            _logger.LogInformation("Сотрудник Id={Id} успешно удалён", id);
        }
    }
}
