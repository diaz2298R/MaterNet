using System;
using System.Globalization;
using CsvHelper;
using MasterNet.Application.Interfaces;
using MasterNet.Domain;

namespace MasterNet.Infrastructur.Reports;

public class ReportService<T> : IReportService<T> where T : BaseEntity
{

    public Task<MemoryStream> Getcsv(List<T> records)
    {
        using var memoryStream = new MemoryStream();
        using var textWriter = new StreamWriter(memoryStream);
        using var csvWritter = new CsvWriter(textWriter,CultureInfo.InvariantCulture);

        csvWritter.WriteRecords(records);
        textWriter.Flush();
        memoryStream.Seek(0,SeekOrigin.Begin);

        return Task.FromResult(memoryStream);
    }
}
