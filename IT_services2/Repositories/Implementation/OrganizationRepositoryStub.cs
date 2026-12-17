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
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<OrganizationRepository> _logger;

        public OrganizationRepository(DataContext context, ILogger<OrganizationRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Organization GetById(int id)
        {
            _logger.LogInformation("Запрос организации по Id={Id}", id);
            var organization = _context.Organizations.FirstOrDefault(o => o.Id == id);
            _logger.LogInformation(
                organization != null
                    ? "Организация найдена: Id={Id}, Name={Name}"
                    : "Организация с Id={Id} не найдена",
                id, organization?.Name);
            return organization;
        }

        public IEnumerable<Organization> GetAll()
        {
            _logger.LogInformation("Запрос списка всех организаций");
            var list = _context.Organizations.ToList();
            _logger.LogInformation("Получено организаций: {Count}", list.Count);
            return list;
        }

        public Organization Create(Organization organization)
        {
            if (organization == null)
            {
                _logger.LogError("Попытка создать организацию с null-объектом");
                throw new ArgumentNullException(nameof(organization));
            }

            _logger.LogInformation(
                "Создание организации: Name={Name}, INN={INN}",
                organization.Name, organization.INN);

            _context.Organizations.Add(organization);
            _context.SaveChanges();

            _logger.LogInformation(
                "Организация успешно создана: Id={Id}", organization.Id);
            return organization;
        }

        public void Update(Organization organization)
        {
            if (organization == null)
            {
                _logger.LogError("Попытка обновить организацию с null-объектом");
                throw new ArgumentNullException(nameof(organization));
            }

            _logger.LogInformation(
                "Обновление организации: Id={Id}, Name={Name}",
                organization.Id, organization.Name);

            _context.Organizations.Update(organization);
            _context.SaveChanges();

            _logger.LogInformation("Организация Id={Id} успешно обновлена", organization.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление организации с Id={Id}", id);

            var organization = GetById(id);
            if (organization == null)
            {
                _logger.LogWarning("Организация с Id={Id} не найдена, удаление пропущено", id);
                return;
            }

            _context.Organizations.Remove(organization);
            _context.SaveChanges();

            _logger.LogInformation("Организация Id={Id} успешно удалена", id);
        }
    }
}
