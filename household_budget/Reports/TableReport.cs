using household_budget.Builders;
using household_budget.Repositories;
using Microsoft.Extensions.Logging;
using MigraDoc.DocumentObjectModel.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace household_budget.Reports;

public class TableReport
{
    private readonly ILogger<TableReport> _logger;

    private readonly IOperationRepository _operationRepository;

    private readonly IBudgetItemRepository _budgetItemRepository;

    internal static readonly string[] item = ["Семья", "Дата", "Запланированная сумма", "Ушедшая сумма"];

    public TableReport(ILogger<TableReport> logger, IOperationRepository operationRepository, IBudgetItemRepository budgetItemRepository)
    {
        _logger = logger;
        _operationRepository = operationRepository;
        _budgetItemRepository = budgetItemRepository;
    }

    public bool CreateTable(string filePath, int familyMemberId, DateTime startDate,
DateTime endDate)
    {
        try
        {
            _logger.LogInformation(
                    "Начало формирования excel отчёта. FilePath={FilePath}, FamilyMemberId={FamilyMemberId}, " +
                    "StartDate={StartDate:yyyy-MM-dd}, EndDate={EndDate:yyyy-MM-dd}",
                    filePath, familyMemberId, startDate, endDate);

            new ExcelBuilder(filePath)
            .AddHeader("Сводка по расходам", 0, 4)
            .AddParagraph("за период", 0)
            .AddTable([10, 10, 15, 15], GetData(familyMemberId, startDate,
            endDate))
            .Build();

            _logger.LogInformation(
                "Отчёт успешно сформирован и сохранён. FilePath={FilePath}",
                filePath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка при формировании отчёта. FilePath={FilePath}",
                filePath);

            return false;
        }
    }
    private List<string[]> GetData(int familyMemberId, DateTime startDate, DateTime
    endDate)
    {
        var data = _budgetItemRepository
        .ReadBudgetItems()
        .Where(x =>
            x.FamilyMemberId == familyMemberId &&
            x.Budget.StartDate >= startDate
        && x.Budget.EndDate <=
        endDate)
        .Select(x => new
        {
            x.FamilyMemberId,
            Date = x.Budget.StartDate,
            PlannedAmount = (decimal?)x.PlannedAmount,
            ActualAmount = (decimal?)null
        })
        .Concat(
            _operationRepository
                .ReadOperations()
                .Where(x =>
                    x.FamilyMemberId == familyMemberId &&
                    x.CreateTime >= startDate &&
                    x.CreateTime <= endDate)
                .Select(x => new
                {
                    x.FamilyMemberId,
                    Date = x.CreateTime,
                    PlannedAmount = (decimal?)null,
                    ActualAmount = (decimal?)x.Amount
                })
        )
        .OrderBy(x => x.Date);
        return new List<string[]>() { item }
        .Union(
           data.Select(x => new string[]
           {
                x.FamilyMemberId.ToString(),
                x.Date.ToString("dd.MM.yyyy"),
                x.PlannedAmount?.ToString("F2") ?? string.Empty,
                x.ActualAmount?.ToString("F2") ?? string.Empty
           })
       )
       .Union(new[]
       {
            new string[]
            {
                "Всего",
                "",
                data.Sum(x => x.PlannedAmount ?? 0).ToString("F2"),
                data.Sum(x => x.ActualAmount ?? 0).ToString("F2")
            }
       })
       .ToList();
    }
}
