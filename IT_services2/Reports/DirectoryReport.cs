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
    public class DirectoryReport
    {
        private readonly IOrganizationRepository _orgRepo;
        private readonly IEmployeeRepository _empRepo;
        private readonly ISystemRepository _sysRepo;
        private readonly WordBuilder _builder;

        public DirectoryReport(IOrganizationRepository orgRepo,
            IEmployeeRepository empRepo,
            ISystemRepository sysRepo)
        {
            _orgRepo = orgRepo;
            _empRepo = empRepo;
            _sysRepo = sysRepo;
            _builder = new WordBuilder();
        }

        public void Generate(string filePath, bool includeOrg, bool includeEmp, bool includeSys)
        {
            try
            {
                _builder.Create(filePath);
                _builder.AddHeader("Отчет по справочникам");

                if (includeOrg)
                {
                    var orgs = _orgRepo.GetAll().ToList();
                    _builder.AddHeader("Организации");
                    var headers = new[] { "ID", "Название", "ИНН", "Адрес", "Телефон" };
                    var rows = orgs.Select(o => new[]
                    {
                        o.Id.ToString(),
                        o.Name,
                        o.INN ?? "",
                        o.Address ?? "",
                        o.ContactPhone ?? ""
                    }).ToList();
                    _builder.AddTable(headers, rows);
                }

                if (includeEmp)
                {
                    var emps = _empRepo.GetAll().ToList();
                    _builder.AddHeader("Сотрудники");
                    var headers = new[] { "ID", "Имя", "Фамилия", "Должность", "Email" };
                    var rows = emps.Select(e => new[]
                    {
                        e.Id.ToString(),
                        e.FirstName,
                        e.LastName,
                        e.Position.ToString() ?? "",
                        e.Email ?? ""
                    }).ToList();
                    _builder.AddTable(headers, rows);
                }

                if (includeSys)
                {
                    var systems = _sysRepo.GetAll().ToList();
                    _builder.AddHeader("ИТ-системы");
                    var headers = new[] { "ID", "Название", "Описание" };
                    var rows = systems.Select(s => new[]
                    {
                        s.Id.ToString(),
                        s.Name,
                        s.Description ?? ""
                    }).ToList();
                    _builder.AddTable(headers, rows);
                }

                _builder.Save(filePath);
                Log.Information("Отчет по справочникам сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования отчета по справочникам");
                throw;
            }
        }
    }
}
