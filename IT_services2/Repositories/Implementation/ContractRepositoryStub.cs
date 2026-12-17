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
    public class ContractRepository : IContractRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ContractRepository> _logger;

        public ContractRepository(DataContext context, ILogger<ContractRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Contract GetById(int id)
        {
            _logger.LogInformation("Запрос договора по Id={Id}", id);
            var contract = _context.Contracts.FirstOrDefault(c => c.Id == id);
            _logger.LogInformation(
                contract != null
                    ? "Договор найден: Id={Id}, Number={Number}"
                    : "Договор с Id={Id} не найден",
                id, contract?.Number);
            return contract;
        }

        public IEnumerable<Contract> GetAll()
        {
            _logger.LogInformation("Запрос списка всех договоров");
            var list = _context.Contracts.ToList();
            _logger.LogInformation("Получено договоров: {Count}", list.Count);
            return list;
        }

        public IEnumerable<Contract> GetByOrganizationId(int organizationId)
        {
            _logger.LogInformation(
                "Запрос договоров по OrganizationId={OrganizationId}", organizationId);
            var list = _context.Contracts
                .Where(c => c.OrganizationId == organizationId)
                .ToList();
            _logger.LogInformation("Получено договоров для организации: {Count}", list.Count);
            return list;
        }

        public IEnumerable<Contract> GetByEmployeeId(int employeeId)
        {
            _logger.LogInformation(
                "Запрос договоров по EmployeeId={EmployeeId}", employeeId);
            var list = _context.Contracts
                .Where(c => c.EmployeeId == employeeId)
                .ToList();
            _logger.LogInformation("Получено договоров для сотрудника: {Count}", list.Count);
            return list;
        }

        public Contract Create(Contract contract)
        {
            if (contract == null)
            {
                _logger.LogError("Попытка создать договор с null-объектом");
                throw new ArgumentNullException(nameof(contract));
            }

            _logger.LogInformation(
                "Создание договора: Number={Number}, Amount={Amount}, " +
                "OrganizationId={OrganizationId}, EmployeeId={EmployeeId}, " +
                "Status={Status}, Flags={Flags}",
                contract.Number, contract.Amount,
                contract.OrganizationId, contract.EmployeeId,
                contract.Status, contract.Flags);

            _context.Contracts.Add(contract);
            _context.SaveChanges();

            _logger.LogInformation("Договор успешно создан: Id={Id}", contract.Id);
            return contract;
        }
    }
}
