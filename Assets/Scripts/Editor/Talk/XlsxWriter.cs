using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;

namespace FrameBlast.EditorTools
{
    /// <summary>.xlsx を書く。見出しは固定し、文は枠の中で折り返す</summary>
    static class XlsxWriter
    {
        const string Declaration = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\n";
        const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        const string Relation = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        const string Package = "http://schemas.openxmlformats.org/package/2006";
        const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml";
        /// <summary>選択肢を出しておく、いちばん下の行</summary>
        const int LastChoiceRow = 1000;
        const int LineHeight = 20;
        // Styles() の cellXfs の番号
        const int HeaderStyle = 1;
        const int PlainStyle = 2;
        const int ShadedStyle = 3;

        public static byte[] Write(IReadOnlyList<XlsxPage> pages)
        {
            using MemoryStream stream = new MemoryStream();
            using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                Add(zip, "[Content_Types].xml", ContentTypes(pages.Count));
                Add(zip, "_rels/.rels", $"<Relationships xmlns=\"{Package}/relationships\"><Relationship Id=\"rId1\" Type=\"{Relation}/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                Add(zip, "xl/workbook.xml", Workbook(pages));
                Add(zip, "xl/_rels/workbook.xml.rels", WorkbookRelations(pages.Count));
                Add(zip, "xl/styles.xml", Styles());
                for (int i = 0; i < pages.Count; i++) Add(zip, $"xl/worksheets/sheet{i + 1}.xml", Sheet(pages[i], i == 0));
            }
            return stream.ToArray();
        }

        static void Add(ZipArchive zip, string path, string xml)
        {
            using StreamWriter writer = new StreamWriter(zip.CreateEntry(path).Open(), new UTF8Encoding(false));
            writer.Write(Declaration + xml);
        }

        static string ContentTypes(int count)
        {
            StringBuilder xml = new StringBuilder($"<Types xmlns=\"{Package}/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/>");
            xml.Append($"<Override PartName=\"/xl/workbook.xml\" ContentType=\"{ContentType}.sheet.main+xml\"/>");
            xml.Append($"<Override PartName=\"/xl/styles.xml\" ContentType=\"{ContentType}.styles+xml\"/>");
            for (int i = 1; i <= count; i++) xml.Append($"<Override PartName=\"/xl/worksheets/sheet{i}.xml\" ContentType=\"{ContentType}.worksheet+xml\"/>");
            return xml.Append("</Types>").ToString();
        }

        static string Workbook(IReadOnlyList<XlsxPage> pages)
        {
            StringBuilder xml = new StringBuilder($"<workbook xmlns=\"{Main}\" xmlns:r=\"{Relation}\"><sheets>");
            for (int i = 0; i < pages.Count; i++) xml.Append($"<sheet name=\"{Escape(pages[i].Name)}\" sheetId=\"{i + 1}\" r:id=\"rId{i + 1}\"/>");
            return xml.Append("</sheets></workbook>").ToString();
        }

        static string WorkbookRelations(int count)
        {
            StringBuilder xml = new StringBuilder($"<Relationships xmlns=\"{Package}/relationships\">");
            for (int i = 1; i <= count; i++) xml.Append($"<Relationship Id=\"rId{i}\" Type=\"{Relation}/worksheet\" Target=\"worksheets/sheet{i}.xml\"/>");
            return xml.Append($"<Relationship Id=\"rId{count + 1}\" Type=\"{Relation}/styles\" Target=\"styles.xml\"/></Relationships>").ToString();
        }

        static string Styles()
        {
            const string font = "<name val=\"Yu Gothic\"/><family val=\"3\"/><charset val=\"128\"/>";
            const string side = " style=\"thin\"><color rgb=\"FFD0D5DD\"/>";
            const string body = "borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment vertical=\"center\" wrapText=\"1\"/></xf>";
            return $"<styleSheet xmlns=\"{Main}\">"
                + $"<fonts count=\"2\"><font><sz val=\"11\"/>{font}</font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/>{font}</font></fonts>"
                + "<fills count=\"4\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF3B4255\"/></patternFill></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFF1F4F8\"/></patternFill></fill></fills>"
                + $"<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border><left{side}</left><right{side}</right><top{side}</top><bottom{side}</bottom><diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"4\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
                + $"<xf numFmtId=\"49\" fontId=\"1\" fillId=\"2\" {body}<xf numFmtId=\"49\" fontId=\"0\" fillId=\"0\" {body}<xf numFmtId=\"49\" fontId=\"0\" fillId=\"3\" {body}"
                + "</cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>";
        }

        static string Sheet(XlsxPage page, bool isFirst)
        {
            // 要素の順番は決まっている（違うと、Excel が壊れたファイルとして扱う）
            StringBuilder xml = new StringBuilder($"<worksheet xmlns=\"{Main}\"><sheetViews><sheetView {(isFirst ? "tabSelected=\"1\" " : "")}workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><cols>");
            for (int i = 0; i < page.Widths.Length; i++) xml.Append($"<col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{page.Widths[i]}\" customWidth=\"1\"/>");
            xml.Append("</cols><sheetData>");
            AppendRow(xml, 1, page.Headers, HeaderStyle);
            for (int i = 0; i < page.Rows.Count; i++) AppendRow(xml, i + 2, page.Rows[i].Cells, page.Rows[i].IsShaded ? ShadedStyle : PlainStyle);
            xml.Append("</sheetData>");
            if (page.Choices.Count > 0)
            {
                xml.Append($"<dataValidations count=\"{page.Choices.Count}\">");
                foreach (KeyValuePair<string, string> choice in page.Choices)
                    xml.Append($"<dataValidation type=\"list\" allowBlank=\"1\" showErrorMessage=\"1\" errorTitle=\"会話の表\" error=\"リストの中から選んでください\" sqref=\"{choice.Key}2:{choice.Key}{LastChoiceRow}\"><formula1>{Escape(choice.Value)}</formula1></dataValidation>");
                xml.Append("</dataValidations>");
            }
            return xml.Append("</worksheet>").ToString();
        }

        static void AppendRow(StringBuilder xml, int number, string[] cells, int style)
        {
            int lines = cells.Max(cell => cell.Count(letter => letter == '\n') + 1);
            xml.Append($"<row r=\"{number}\" ht=\"{lines * LineHeight + 4}\">");
            for (int i = 0; i < cells.Length; i++)
                xml.Append($"<c r=\"{(char)('A' + i)}{number}\" s=\"{style}\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{Escape(cells[i])}</t></is></c>");
            xml.Append("</row>");
        }

        static string Escape(string text) => SecurityElement.Escape(text);
    }
}
