using IT_services2.Reports.Builders;
using IT_services2.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;

namespace IT_services2.Reports
{
    public class ChartReport
    {
        private readonly IContractRepository _contractRepo;
        private readonly PdfBuilder _builder;

        public ChartReport(IContractRepository contractRepo)
        {
            _contractRepo = contractRepo;
            _builder = new PdfBuilder();
        }

        public void Generate(string filePath, DateTime date)
        {
            try
            {
                _builder.Create();
                _builder.AddHeader($"Диаграмма продаж на {date:d}");

                // Фильтруем контракты по дате
                var contracts = _contractRepo.GetAll()
                    .Where(c => c.Date.Date == date.Date)
                    .ToList();

                // Группируем по статусу (или по организации, если нужно)
                // Поскольку прямой связи с System в Contract нет,
                // группируем по Status или Organization
                var data = contracts
                    .GroupBy(c => c.Status.ToString() ?? "Не указан")
                    .ToDictionary(
                        g => g.Key,
                        g => (double)g.Sum(c => c.Amount)
                    );

                _builder.AddPieChart(data, "Объем продаж по статусам");
                _builder.Save(filePath);

                Log.Information("Отчет с диаграммой сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования отчета с диаграммой");
                throw;
            }
        }
    }
}
