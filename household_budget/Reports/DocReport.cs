using household_budget.Builders;
using household_budget.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace household_budget.Reports;

public class DocReport
{
    private readonly ILogger<DocReport> _logger;

    private readonly IFamilyRepository _familyRepository;

    private readonly IFamilyMemberRepository _familyMemberRepository;

    private readonly IOperationCategoryRepository _operationCategoryRepository;

    public DocReport(ILogger<DocReport> logger, IFamilyRepository familyRepository, IFamilyMemberRepository familyMemberRepository, IOperationCategoryRepository operationCategoryRepository)
    {
        _logger = logger;
        _familyRepository = familyRepository ??
            throw new
                ArgumentNullException(nameof(familyRepository));
        _familyMemberRepository = familyMemberRepository ??
            throw new
                ArgumentNullException(nameof(familyMemberRepository));

        _operationCategoryRepository = operationCategoryRepository ??
            throw new
                ArgumentNullException(nameof(operationCategoryRepository));
    }

    public bool CreateDoc(string filePath, bool includeAnimals, bool
        includeEmployees, bool includeFeeds)
    {
        try
        {
            var builder = new WordBuilder(filePath)
            .AddHeader("Документ со справочниками");
            if (includeAnimals)
            {
                builder.AddParagraph("Семьи")
                .AddTable([9200],
                GetFamilies());
            }
            if (includeEmployees)
            {
                builder.AddParagraph("Участники семьи")
                .AddTable([2400, 2400, 2400], GetFamilyMembers());
            }
            if (includeFeeds)
            {
                builder.AddParagraph("Категории операций")
                .AddTable([2400, 2400, 2400],
                GetOperationCategories());
            }
            builder.Build();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа");
            return false;
        }
    }
    private List<string[]> GetFamilies()
    {
        return [
        ["Фамилия"],
            .. _familyRepository
            .ReadFamilies()
            .Select(x => new string[] { x.Surname}),
        ];
    }
    private List<string[]> GetFamilyMembers()
    {
        return [
        ["Имя", "Дата рождения", "Роль"],
            .. _familyMemberRepository
            .ReadFamilyMembers()
            .Select(x => new string[] { x.FirstName, x.BirthDate.ToString(),
            x.Role.ToString() }),
        ];
    }
    private List<string[]> GetOperationCategories()
    {
        return [
        ["Название", "Тип", "Описание"],
        .. _operationCategoryRepository
        .ReadOperationCategories()
        .Select(x => new string[] { x.Name,
        x.Type, x.Description  ?? string.Empty}),
        ];
    }

}
