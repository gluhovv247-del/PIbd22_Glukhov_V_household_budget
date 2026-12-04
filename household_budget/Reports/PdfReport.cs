using household_budget.Builders;
using household_budget.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace household_budget.Reports;

public class PdfReport
{
    private readonly ILogger<PdfReport> _logger;

    private readonly IOperationRepository _operationRepository;

    public PdfReport(ILogger<PdfReport> logger, IOperationRepository operationRepository)
    {
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
        _operationRepository = operationRepository ??
            throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        try
        {
            new PdfBuilder(filePath)
            .AddHeader("Операции пользователей")
            .AddPieChart("Совершенные операции", GetData(dateTime))
            .Build();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа");
            return false;
        }
    }
    private List<(string Caption, double Value)> GetData(DateTime dateTime)
    {
        var date = dateTime.Date;
        var nextDate = date.AddDays(1);
        return _operationRepository
        .ReadOperations()
        .Where(x => x.CreateTime >= date && x.CreateTime < nextDate)
        .GroupBy(x => x.FamilyMemberId, (key, group) => new {
            Id = key,
            TotalAmount = group.Sum(x => x.Amount)
        })
        .Select(x => (x.Id.ToString(), (double)x.TotalAmount))
        .ToList();
    }

}
