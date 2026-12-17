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
    public class ContractSystemRepository : IContractSystemRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ContractSystemRepository> _logger;

        public ContractSystemRepository(DataContext context, ILogger<ContractSystemRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Contract_System> GetByContractId(int contractId)
        {
            _logger.LogInformation(
                "Запрос связок ContractSystem по ContractId={ContractId}", contractId);
            var list = _context.ContractSystems
                .Where(cs => cs.ContractId == contractId)
                .ToList();
            _logger.LogInformation("Получено связок: {Count}", list.Count);
            return list;
        }

        public IEnumerable<Contract_System> GetBySystemId(int systemId)
        {
            _logger.LogInformation(
                "Запрос связок ContractSystem по SystemId={SystemId}", systemId);
            var list = _context.ContractSystems
                .Where(cs => cs.SystemId == systemId)
                .ToList();
            _logger.LogInformation("Получено связок: {Count}", list.Count);
            return list;
        }

        public void Add(Contract_System contractSystem)
        {
            if (contractSystem == null)
            {
                _logger.LogError("Попытка добавить связку с null-объектом");
                throw new ArgumentNullException(nameof(contractSystem));
            }

            _logger.LogInformation(
                "Добавление связки: ContractId={ContractId}, SystemId={SystemId}",
                contractSystem.ContractId, contractSystem.SystemId);

            var exists = _context.ContractSystems.Any(cs =>
                cs.ContractId == contractSystem.ContractId &&
                cs.SystemId == contractSystem.SystemId);

            if (!exists)
            {
                _context.ContractSystems.Add(contractSystem);
                _context.SaveChanges();
                _logger.LogInformation("Связка успешно добавлена");
            }
            else
            {
                _logger.LogWarning(
                    "Связка ContractId={ContractId}, SystemId={SystemId} уже существует, пропуск",
                    contractSystem.ContractId, contractSystem.SystemId);
            }
        }

        public void AddRange(IEnumerable<Contract_System> contractSystems)
        {
            if (contractSystems == null)
            {
                _logger.LogError("Попытка добавить null-коллекцию связок");
                throw new ArgumentNullException(nameof(contractSystems));
            }

            var list = contractSystems.ToList();
            _logger.LogInformation(
                "Массовое добавление связок в транзакции: количество={Count}", list.Count);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                int addedCount = 0;
                foreach (var cs in list)
                {
                    var exists = _context.ContractSystems.Any(x =>
                        x.ContractId == cs.ContractId && x.SystemId == cs.SystemId);

                    if (!exists)
                    {
                        _context.ContractSystems.Add(cs);
                        addedCount++;
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Связка ContractId={ContractId}, SystemId={SystemId} уже существует",
                            cs.ContractId, cs.SystemId);
                    }
                }

                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation(
                    "Транзакция завершена успешно. Добавлено связок: {Count}", addedCount);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при массовом добавлении связок, транзакция откачена");
                throw;
            }
        }

        public void Remove(int contractId, int systemId)
        {
            _logger.LogInformation(
                "Удаление связки: ContractId={ContractId}, SystemId={SystemId}",
                contractId, systemId);

            var link = _context.ContractSystems.FirstOrDefault(cs =>
                cs.ContractId == contractId && cs.SystemId == systemId);

            if (link != null)
            {
                _context.ContractSystems.Remove(link);
                _context.SaveChanges();
                _logger.LogInformation("Связка успешно удалена");
            }
            else
            {
                _logger.LogWarning(
                    "Связка ContractId={ContractId}, SystemId={SystemId} не найдена",
                    contractId, systemId);
            }
        }

        public void RemoveAllByContractId(int contractId)
        {
            _logger.LogInformation(
                "Удаление всех связок для ContractId={ContractId}", contractId);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var links = _context.ContractSystems
                    .Where(cs => cs.ContractId == contractId)
                    .ToList();

                _logger.LogInformation("Найдено связок для удаления: {Count}", links.Count);

                _context.ContractSystems.RemoveRange(links);
                _context.SaveChanges();
                transaction.Commit();

                _logger.LogInformation(
                    "Все связки для ContractId={ContractId} успешно удалены", contractId);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex,
                    "Ошибка при удалении связок для ContractId={ContractId}, транзакция откачена",
                    contractId);
                throw;
            }
        }
    }
}
