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
    public class SystemRepository : ISystemRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<SystemRepository> _logger;

        public SystemRepository(DataContext context, ILogger<SystemRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public ITSystem GetById(int id)
        {
            _logger.LogInformation("Запрос системы по Id={Id}", id);
            var system = _context.Systems.FirstOrDefault(s => s.Id == id);
            _logger.LogInformation(
                system != null
                    ? "Система найдена: Id={Id}, Name={Name}"
                    : "Система с Id={Id} не найдена",
                id, system?.Name);
            return system;
        }

        public IEnumerable<ITSystem> GetAll()
        {
            _logger.LogInformation("Запрос списка всех систем");
            var list = _context.Systems.ToList();
            _logger.LogInformation("Получено систем: {Count}", list.Count);
            return list;
        }

        public IEnumerable<ITSystem> GetByOrganizationId(int organizationId)
        {
            _logger.LogInformation(
                "Запрос систем по OrganizationId={OrganizationId}", organizationId);
            var list = _context.Systems
                .Where(s => s.OrganizationId == organizationId)
                .ToList();
            _logger.LogInformation("Получено систем для организации: {Count}", list.Count);
            return list;
        }

        public ITSystem Create(ITSystem system)
        {
            if (system == null)
            {
                _logger.LogError("Попытка создать систему с null-объектом");
                throw new ArgumentNullException(nameof(system));
            }

            _logger.LogInformation(
                "Создание системы: Name={Name}, OrganizationId={OrganizationId}",
                system.Name, system.OrganizationId);

            _context.Systems.Add(system);
            _context.SaveChanges();

            _logger.LogInformation("Система успешно создана: Id={Id}", system.Id);
            return system;
        }

        public void Update(ITSystem system)
        {
            if (system == null)
            {
                _logger.LogError("Попытка обновить систему с null-объектом");
                throw new ArgumentNullException(nameof(system));
            }

            _logger.LogInformation("Обновление системы: Id={Id}", system.Id);

            _context.Systems.Update(system);
            _context.SaveChanges();

            _logger.LogInformation("Система Id={Id} успешно обновлена", system.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление системы с Id={Id}", id);

            var system = GetById(id);
            if (system == null)
            {
                _logger.LogWarning("Система с Id={Id} не найдена, удаление пропущено", id);
                return;
            }

            _context.Systems.Remove(system);
            _context.SaveChanges();

            _logger.LogInformation("Система Id={Id} успешно удалена", id);
        }
    }
}
