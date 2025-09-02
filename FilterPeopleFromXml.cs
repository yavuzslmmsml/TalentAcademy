using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

public static string FilterPeopleFromXml(string xmlData)
{
    // Eğer xmlData boş veya sadece boşluklardan oluşuyorsa,
    // boş bir sonuç JSON'u döndür.
    if (string.IsNullOrWhiteSpace(xmlData))
        return JsonSerializer.Serialize(new
        {
            Names = new List<string>(),
            TotalSalary = 0,
            AverageSalary = 0,
            MaxSalary = 0,
            Count = 0
        });

    // XML verisini parse et ve Person elementlerini seç
    var people = XDocument.Parse(xmlData)
        .Descendants("Person")
        .Select(p => new
        {
            Name = (string)p.Element("Name"),  
            Age = (int)p.Element("Age"),    
            Department = (string)p.Element("Department"),
            Salary = decimal.Parse(((string)p.Element("Salary")).Trim()),
            HireDate = DateTime.Parse(((string)p.Element("HireDate")).Trim())
        })
        .ToList();

    // Filtreleme kriterleri:
    var filtered = people
        .Where(p => p.Age > 30
                    && p.Department == "IT"
                    && p.Salary > 5000
                    && p.HireDate.Year < 2019)
        .ToList();

    // alfabetik sıraya göre al
    var names = filtered
        .Select(p => p.Name)
        .OrderBy(n => n)
        .ToList();

    // maaş istatistiklerini hesapla
    decimal totalSalary = filtered.Sum(p => p.Salary);
    decimal averageSalary = filtered.Any() ? filtered.Average(p => p.Salary) : 0;
    decimal maxSalary = filtered.Any() ? filtered.Max(p => p.Salary) : 0;
    int count = filtered.Count; 

    // Sonuçları hazırla
    var result = new
    {
        Names = names,
        TotalSalary = totalSalary,
        AverageSalary = averageSalary,
        MaxSalary = maxSalary,
        Count = count
    };

    // JSON formatında döndür
    return JsonSerializer.Serialize(result);
}