using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Reports.Builders
{
    public interface IReportBuilder
    {
        void AddHeader(string text);
        void AddText(string text);
        void AddTable(string[] headers, List<string[]> rows);
        void Save(string filePath);
    }
}
