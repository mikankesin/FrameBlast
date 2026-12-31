using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// .xlsx から文字を読む。Excel と Google スプレッドシートの、どちらで保存したものでも読める。
    /// .xlsx の中身は、zip にまとめた XML。
    /// </summary>
    static class XlsxReader
    {
        static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static readonly XNamespace Relation = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        static readonly XNamespace Package = "http://schemas.openxmlformats.org/package/2006/relationships";

        public static List<XlsxSheet> Read(byte[] bytes)
        {
            using MemoryStream stream = new MemoryStream(bytes);
            using ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Read);
            List<string> shared = ReadSharedStrings(zip);
            Dictionary<string, string> targets = Load(zip, "xl/_rels/workbook.xml.rels").Root.Elements(Package + "Relationship")
                .ToDictionary(relation => (string)relation.Attribute("Id"), relation => (string)relation.Attribute("Target"));

            List<XlsxSheet> sheets = new List<XlsxSheet>();
            foreach (XElement element in Load(zip, "xl/workbook.xml").Root.Element(Main + "sheets").Elements(Main + "sheet"))
            {
                string target = targets[(string)element.Attribute(Relation + "id")];
                // グラフだけのシートなどには、表がない
                XElement data = Load(zip, target.StartsWith("/") ? target.Substring(1) : "xl/" + target).Root.Element(Main + "sheetData");
                if (data != null) sheets.Add(ReadSheet((string)element.Attribute("name"), data, shared));
            }
            return sheets;
        }

        static XlsxSheet ReadSheet(string name, XElement data, List<string> shared)
        {
            XlsxSheet sheet = new XlsxSheet(name);
            int rowNumber = 0;
            foreach (XElement row in data.Elements(Main + "row"))
            {
                rowNumber = (int?)row.Attribute("r") ?? rowNumber + 1;
                List<string> cells = new List<string>();
                foreach (XElement cell in row.Elements(Main + "c"))
                {
                    int column = ColumnOf((string)cell.Attribute("r"), cells.Count);
                    while (cells.Count <= column) cells.Add("");
                    cells[column] = ReadCell(cell, shared);
                }
                sheet.Rows[rowNumber] = cells;
            }
            return sheet;
        }

        static string ReadCell(XElement cell, List<string> shared)
        {
            string type = (string)cell.Attribute("t");
            if (type == "inlineStr") return ReadText(cell.Element(Main + "is"));
            string value = (string)cell.Element(Main + "v") ?? "";
            return type == "s" && int.TryParse(value, out int index) ? shared[index] : value;
        }

        /// <summary>文字の一部だけ色や太さを変えると、いくつかに分かれて入っている。ふりがな（rPh）は読まない</summary>
        static string ReadText(XElement element)
        {
            if (element == null) return "";
            StringBuilder text = new StringBuilder();
            foreach (XElement child in element.Elements())
            {
                if (child.Name == Main + "t") text.Append(child.Value);
                else if (child.Name == Main + "r") text.Append((string)child.Element(Main + "t"));
            }
            return text.ToString().Replace("_x000D_", "").Replace("\r\n", "\n").Replace('\r', '\n');
        }

        static List<string> ReadSharedStrings(ZipArchive zip)
        {
            return zip.GetEntry("xl/sharedStrings.xml") == null
                ? new List<string>()
                : Load(zip, "xl/sharedStrings.xml").Root.Elements(Main + "si").Select(ReadText).ToList();
        }

        /// <summary>「B12」の B を、0 から始まる番号にする</summary>
        static int ColumnOf(string reference, int next)
        {
            if (string.IsNullOrEmpty(reference)) return next;
            int column = 0;
            foreach (char letter in reference.TakeWhile(char.IsLetter)) column = column * 26 + (letter - 'A' + 1);
            return column - 1;
        }

        static XDocument Load(ZipArchive zip, string path)
        {
            ZipArchiveEntry entry = zip.GetEntry(path) ?? throw new InvalidDataException($"{path} がありません");
            using Stream stream = entry.Open();
            return XDocument.Load(stream);
        }
    }
}
