using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using dosCRM.Core.Models;

namespace dosCRM.Core.Repositories
{
    // Gemmer timerrapporten som en CSV-fil, der kan åbnes i Excel (UC-C1).
    // Semikolon som skilletegn og komma i tal, fordi det er det, dansk Excel forventer.
    public class TimeReportCsvWriter
    {
        private readonly string _folderPath;

        public TimeReportCsvWriter(string folderPath) => _folderPath = folderPath;

        // Skriver rapporten til en fil og returnerer filens placering.
        // Kan filen ikke skrives (fx fordi den er åben i Excel), kaster den en IOException,
        // som ViewModel'en fanger og viser som "Rapporten kunne ikke gemmes".
        public string Save(List<TimeReportLine> lines, string customerName, string assignmentTitle,
                           DateOnly fromDate, DateOnly toDate)
        {
            Directory.CreateDirectory(_folderPath);

            var fileName = BuildFileName(customerName, assignmentTitle, fromDate, toDate);
            var filePath = Path.Combine(_folderPath, fileName);

            // UTF-8 med BOM, så Excel viser æ, ø og å rigtigt
            using var writer = new StreamWriter(filePath, false, new UTF8Encoding(true));

            writer.WriteLine($"Timerrapport;{CsvText($"{customerName} - {assignmentTitle}")}");
            writer.WriteLine($"Periode;{fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}");
            writer.WriteLine();
            writer.WriteLine("Dato;Beskrivelse;Type;Timer");

            decimal consultingHours = 0;
            decimal transportHours = 0;

            foreach (var line in lines)
            {
                writer.WriteLine(FormatLine(line));

                if (line.ServiceType == "Consulting")
                    consultingHours += line.DurationHours;
                else
                    transportHours += line.DurationHours;
            }

            writer.WriteLine();
            writer.WriteLine($"Konsulenttid i alt;;;{consultingHours.ToString("0.00", Danish)}");
            writer.WriteLine($"Transporttid i alt;;;{transportHours.ToString("0.00", Danish)}");

            return filePath;
        }

        // Filnavn som på wireframen: Fjord-Partners_2026-11-17_2026-12-16.csv
        public static string BuildFileName(string customerName, string assignmentTitle,
                                           DateOnly fromDate, DateOnly toDate)
        {
            var name = customerName.Replace(" ", "-");

            // Fjerner tegn, der ikke må stå i et filnavn, fx / og :
            foreach (var invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '-');

            return $"{name}_{fromDate:yyyy-MM-dd}_{toDate:yyyy-MM-dd}.csv";
        }

        // Én linje i filen: dato;beskrivelse;type;timer
        private static string FormatLine(TimeReportLine line)
        {
            var type = line.ServiceType == "Consulting" ? "Konsulenttid" : "Transporttid";

            return $"{line.RegistrationDate:dd.MM.yyyy};{CsvText(line.Description)};{type};{line.DurationHours.ToString("0.00", Danish)}";
        }

        // Gør en tekst sikker at skrive i en CSV-celle:
        // - sættes i anførselstegn, så et semikolon i teksten ikke deler linjen
        // - starter teksten med =, +, - eller @, får den et ' foran, så Excel ikke læser den som en formel
        private static string CsvText(string? text)
        {
            var value = text ?? string.Empty;

            if (value.Length > 0 && (value[0] is '=' or '+' or '-' or '@'))
                value = "'" + value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Dansk talformat: komma som decimaltegn (1,25)
        private static readonly CultureInfo Danish = new CultureInfo("da-DK");
    }
}