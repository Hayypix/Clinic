using System.IO;
using System.IO.Compression;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Clinic
{
    static class ExcelService
    {
        // Blank.xlsx — пустая книга с четырьмя заголовками, встроенная в программу.
        public static void Save(DataGridView grid, string path)
        {
            using (var file = new MemoryStream())
            {
                using (var template = typeof(ExcelService).Assembly.GetManifestResourceStream("Clinic.Blank.xlsx"))
                    template.CopyTo(file);

                using (var book = new ZipArchive(file, ZipArchiveMode.Update, true))
                {
                    var sheet = book.GetEntry("xl/worksheets/sheet1.xml");
                    XDocument xml;
                    using (var input = sheet.Open()) xml = XDocument.Load(input);
                    XNamespace ns = xml.Root.Name.Namespace;
                    var data = xml.Root.Element(ns + "sheetData");
                    xml.Root.Element(ns + "dimension").SetAttributeValue("ref", "A1:D" + (grid.Rows.Count + 1));

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        var line = new XElement(ns + "row", new XAttribute("r", row.Index + 2));
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (!cell.OwningColumn.Visible) continue;
                            line.Add(new XElement(ns + "c", new XAttribute("t", "inlineStr"),
                                new XElement(ns + "is", new XElement(ns + "t", cell.Value.ToString()))));
                        }
                        data.Add(line);
                    }
                    using (var output = sheet.Open())
                    {
                        output.SetLength(0);
                        xml.Save(output);
                    }
                }
                File.WriteAllBytes(path, file.ToArray());
            }
        }
    }
}
