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
    public class OperationsReport
    {
        private readonly IContractRepository _contractRepo;
        private readonly ExcelBuilder _builder;

        public OperationsReport(IContractRepository contractRepo)
        {
            _contractRepo = contractRepo;
            _builder = new ExcelBuilder();
        }

        public void Generate(string filePath, DateTime from, DateTime to)
        {
            try
            {
                _builder.Create(filePath);
                _builder.AddHeader($"Отчет по операциям с {from:d} по {to:d}");

                var contracts = _contractRepo.GetAll()
                    .Where(c => c.Date >= from && c.Date <= to)
                    .ToList();

                var headers = new[] { "Номер", "Дата", "Сумма", "Организация", "Статус" };
                var rows = contracts.Select(c => new[]
                {
                    c.Number.ToString(),             
                    c.Date.ToString("d"),
                    c.Amount.ToString("N2"),          
                    c.Organization?.Name ?? "",
                    c.Status.ToString() ?? ""
                }).ToList();

                _builder.AddTable(headers, rows);

                // Строка «Итого» через LINQ
                var totalAmount = contracts.Sum(c => c.Amount);
                _builder.AddTotalRow(new[]
                {
                    "", "", "Итого:", totalAmount.ToString("N2"), ""
                });

                _builder.Save(filePath);
                Log.Information("Отчет по операциям сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования отчета по операциям");
                throw;
            }
        }
    }
}
