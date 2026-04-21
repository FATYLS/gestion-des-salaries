using System.Collections.Generic;
using ClosedXML.Excel;
using GestionSalaries.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GestionSalaries.Services;

public class ExportService
{
    public void ExportEmployesToExcel(IEnumerable<Employe> employes, string path)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Salariés");

        string[] headers = { "Matricule", "Nom", "Prénom", "Email", "Téléphone",
            "Département", "Poste", "Salaire", "Date Embauche", "Statut" };

        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
            ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(33, 150, 243);
            ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int row = 2;
        foreach (var e in employes)
        {
            ws.Cell(row, 1).Value = e.Matricule;
            ws.Cell(row, 2).Value = e.Nom;
            ws.Cell(row, 3).Value = e.Prenom;
            ws.Cell(row, 4).Value = e.Email ?? "";
            ws.Cell(row, 5).Value = e.Telephone ?? "";
            ws.Cell(row, 6).Value = e.Departement?.Nom ?? "";
            ws.Cell(row, 7).Value = e.Poste?.Titre ?? "";
            ws.Cell(row, 8).Value = e.Salaire;
            ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 9).Value = e.DateEmbauche;
            ws.Cell(row, 9).Style.DateFormat.Format = "dd/MM/yyyy";
            ws.Cell(row, 10).Value = e.Statut.ToString();
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);
        wb.SaveAs(path);
    }

    public void ExportEmployesToPdf(IEnumerable<Employe> employes, string path)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(t => t.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("Liste des Salariés")
                        .FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text($"Généré le {System.DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(1);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(1.8f);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(0.8f);
                        c.RelativeColumn(0.8f);
                    });

                    table.Header(header =>
                    {
                        string[] titles = { "Matricule", "Nom", "Prénom", "Email", "Département", "Poste", "Salaire", "Statut" };
                        foreach (var t in titles)
                            header.Cell().Background(Colors.Blue.Darken2)
                                .Padding(6).Text(t).FontColor(Colors.White).Bold();
                    });

                    int i = 0;
                    foreach (var e in employes)
                    {
                        var bg = i++ % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                        table.Cell().Background(bg).Padding(5).Text(e.Matricule);
                        table.Cell().Background(bg).Padding(5).Text(e.Nom);
                        table.Cell().Background(bg).Padding(5).Text(e.Prenom);
                        table.Cell().Background(bg).Padding(5).Text(e.Email ?? "-");
                        table.Cell().Background(bg).Padding(5).Text(e.Departement?.Nom ?? "-");
                        table.Cell().Background(bg).Padding(5).Text(e.Poste?.Titre ?? "-");
                        table.Cell().Background(bg).Padding(5).Text($"{e.Salaire:N2}");
                        table.Cell().Background(bg).Padding(5).Text(e.Statut.ToString());
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf(path);
    }
}
