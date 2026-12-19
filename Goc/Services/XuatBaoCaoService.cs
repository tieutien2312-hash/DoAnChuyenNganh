using System.Globalization;
using System.Text;
using DAChuyenNganh.Goc.Models.ViewModels;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace DAChuyenNganh.Goc.Services;

public sealed class XuatBaoCaoService(IWebHostEnvironment environment)
{
    private record Bang(string Ten, string[] Cot, List<object[]> Dong);
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly object FontLock = new();

    private static List<Bang> CacBang(BaoCaoViewModel m)
    {
        var months = m.ChiPhiTheoThang.Select(x => (x.Nam, x.Thang)).Union(m.ThanhToanTheoThang.Select(x => (x.Nam, x.Thang))).OrderBy(x => x.Nam).ThenBy(x => x.Thang);
        return [
            new("TongQuan", ["Chỉ số", "Giá trị", "Phạm vi"], [
                ["Từ ngày", m.TuNgay.ToString("dd/MM/yyyy"), "Ngày chứng từ"], ["Đến ngày", m.DenNgay.ToString("dd/MM/yyyy"), "Bao gồm ngày kết thúc"],
                ["Chi phí hợp lệ", m.TongChiPhi, "Trong kỳ"], ["Thanh toán", m.TongThanhToanTrongKy, "Trong kỳ"],
                ["Yêu cầu mua", m.SoYeuCau, "Trong kỳ"], ["Đơn đặt hàng", m.SoDonDatHang, "Trong kỳ"], ["Phiếu nhập", m.SoPhieuNhap, "Trong kỳ"],
                ["Tổng công nợ", m.TongCongNo, "Hiện tại, tất cả kỳ"], ["Đã trả lũy kế", m.TongDaThanhToan, "Hiện tại, tất cả kỳ"],
                ["Còn nợ", m.TongConNo, "Hiện tại, tất cả kỳ"], ["Nợ quá hạn", m.CongNoQuaHan, "Hiện tại, tất cả kỳ"],
                ["Nhóm vật tư", m.NhomId?.ToString() ?? "Tất cả", "Chỉ áp dụng phần phân tích chi phí theo dòng hóa đơn"]]),
            new("ChiPhiThang", ["Tháng", "Chi phí hợp lệ (VND)", "Thanh toán (VND)"], months.Select(x => new object[] { $"{x.Thang:00}/{x.Nam}", m.ChiPhiTheoThang.FirstOrDefault(t => t.Nam == x.Nam && t.Thang == x.Thang)?.TongTien ?? 0m, m.ThanhToanTheoThang.FirstOrDefault(t => t.Nam == x.Nam && t.Thang == x.Thang)?.TongTien ?? 0m }).ToList()),
            new("NhaCungCap", ["Mã nhà cung cấp", "Tên nhà cung cấp", "Chi phí hợp lệ (VND)"], m.MuaHangTheoNhaCungCap.Select(x => new object[] { x.MaNhaCungCap, x.TenNhaCungCap, x.TongTien }).ToList()),
            new("BoPhan", ["Mã bộ phận", "Tên bộ phận", "Chi phí theo dòng (VND)"], m.TheoBoPhan.Select(x => new object[] { x.Ma, x.Ten, x.SoTien }).ToList()),
            new("NhomVatTu", ["Mã nhóm", "Tên nhóm", "Chi phí theo dòng (VND)"], m.TheoNhom.Select(x => new object[] { x.Ma, x.Ten, x.SoTien }).ToList())
        ];
    }

    public byte[] Excel(BaoCaoViewModel model)
    {
        using var stream = new MemoryStream();
        using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook, true))
        {
            var workbook = document.AddWorkbookPart(); workbook.Workbook = new Workbook();
            var styles = workbook.AddNewPart<WorkbookStylesPart>();
            styles.Stylesheet = new Stylesheet(
                new NumberingFormats(new NumberingFormat { NumberFormatId = 164, FormatCode = "#,##0.00" }),
                new Fonts(new Font(new FontSize { Val = 11 }, new FontName { Val = "Arial" }), new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" })),
                new Fills(new Fill(new PatternFill { PatternType = PatternValues.None }), new Fill(new PatternFill { PatternType = PatternValues.Gray125 })),
                new Borders(new Border()), new CellStyleFormats(new CellFormat()),
                new CellFormats(new CellFormat(), new CellFormat { FontId = 1, ApplyFont = true }, new CellFormat { NumberFormatId = 164, ApplyNumberFormat = true }),
                new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }));
            styles.Stylesheet.Save();
            var sheets = workbook.Workbook.AppendChild(new Sheets()); uint id = 1;
            foreach (var table in CacBang(model))
            {
                var part = workbook.AddNewPart<WorksheetPart>(); var data = new SheetData();
                var columns = new Columns(new Column { Min = 1, Max = 2, Width = 34, CustomWidth = true }, new Column { Min = 3, Max = 3, Width = 54, CustomWidth = true });
                part.Worksheet = new Worksheet(columns, data);
                data.Append(new Row(table.Cot.Select(x => new Cell { DataType = CellValues.InlineString, InlineString = new InlineString(new Text(x)), StyleIndex = 1 })));
                foreach (var row in table.Dong)
                    data.Append(new Row(row.Select(value => value is decimal money
                        ? new Cell { DataType = CellValues.Number, CellValue = new CellValue(money.ToString(CultureInfo.InvariantCulture)), StyleIndex = 2 }
                        : value is int number ? new Cell { DataType = CellValues.Number, CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture)) }
                        : new Cell { DataType = CellValues.InlineString, InlineString = new InlineString(new Text(Convert.ToString(value, Vi) ?? "") { Space = SpaceProcessingModeValues.Preserve }) })));
                part.Worksheet.Save(); sheets.Append(new Sheet { Id = workbook.GetIdOfPart(part), SheetId = id++, Name = table.Ten });
            }
            workbook.Workbook.Save();
        }
        return stream.ToArray();
    }

    public byte[] Csv(BaoCaoViewModel model)
    {
        static string Cell(object value)
        {
            var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            if (value is string && text.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@') text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        var rows = new List<string>();
        foreach (var table in CacBang(model)) { rows.Add(Cell(table.Ten)); rows.Add(string.Join(",", table.Cot.Select(Cell))); rows.AddRange(table.Dong.Select(r => string.Join(",", r.Select(Cell)))); rows.Add(""); }
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n", rows))).ToArray();
    }

    public byte[] Pdf(BaoCaoViewModel model)
    {
        lock (FontLock) GlobalFontSettings.FontResolver ??= new TienQuyFonts(Path.Combine(environment.WebRootPath, "fonts", "be-vietnam-pro"));
        using var document = new PdfDocument(); document.Info.Title = "Tiên Quý · Báo cáo thu mua"; document.Info.Author = "Nhóm 6";
        var body = new XFont("TienQuy", 9, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode));
        var bold = new XFont("TienQuy", 10, XFontStyleEx.Bold, new XPdfFontOptions(PdfFontEncoding.Unicode));
        var heading = new XFont("TienQuy", 19, XFontStyleEx.Bold, new XPdfFontOptions(PdfFontEncoding.Unicode));
        PdfPage? page = null; XGraphics? graphics = null; double y = 0;
        void NewPage()
        {
            graphics?.Dispose(); page = document.AddPage(); page.Size = PdfSharp.PageSize.A4;
            graphics = XGraphics.FromPdfPage(page);
            graphics.DrawString("TIÊN QUÝ · BÁO CÁO THU MUA", heading, XBrushes.DarkSlateGray, new XRect(32, 28, page.Width.Point - 64, 30), XStringFormats.TopLeft);
            graphics.DrawString($"Kỳ {model.TuNgay:dd/MM/yyyy} – {model.DenNgay:dd/MM/yyyy} · Đơn vị tiền: VND", body, XBrushes.DimGray, new XRect(32, 65, page.Width.Point - 64, 18), XStringFormats.TopLeft); y = 102;
        }
        void Row(object[] cells, bool header)
        {
            var width = (page!.Width.Point - 64) / 3;
            if (header) graphics!.DrawRectangle(new XSolidBrush(XColor.FromArgb(232, 242, 239)), 32, y, width * 3, 34);
            for (var col = 0; col < cells.Length; col++)
            {
                var text = cells[col] is decimal value ? value.ToString("#,##0.##", Vi) : Convert.ToString(cells[col], Vi) ?? "";
                new XTextFormatter(graphics!).DrawString(text, header ? bold : body, XBrushes.DarkSlateGray, new XRect(38 + width * col, y + 6, width - 12, 40));
            }
            graphics!.DrawLine(new XPen(XColor.FromArgb(224, 233, 230)), 32, y + 44, page.Width.Point - 32, y + 44); y += 46;
        }
        NewPage();
        foreach (var table in CacBang(model))
        {
            if (y + 100 > page!.Height.Point - 42) NewPage();
            var title = table.Ten switch { "TongQuan"=>"Tổng quan", "ChiPhiThang"=>"Chi phí và thanh toán theo tháng", "NhaCungCap"=>"Nhà cung cấp", "BoPhan"=>"Bộ phận", _=>"Nhóm vật tư" };
            graphics!.DrawString(title, bold, XBrushes.Teal, new XRect(32, y, page.Width.Point - 64, 20), XStringFormats.TopLeft); y += 25;
            Row(table.Cot.Cast<object>().ToArray(), true);
            foreach (var row in table.Dong)
            {
                if (y + 50 > page.Height.Point - 42) { NewPage(); Row(table.Cot.Cast<object>().ToArray(), true); }
                Row(row, false);
            }
            if (table.Dong.Count == 0) Row(["Không có phát sinh", "", ""], false);
            y += 16;
        }
        graphics?.Dispose();
        for (var index = 0; index < document.PageCount; index++)
        {
            using var footer = XGraphics.FromPdfPage(document.Pages[index], XGraphicsPdfPageOptions.Append);
            footer.DrawString($"Nhóm 6 · Trang {index + 1}/{document.PageCount}", body, XBrushes.DimGray, new XRect(32, document.Pages[index].Height.Point - 28, 300, 16), XStringFormats.TopLeft);
        }
        using var output = new MemoryStream(); document.Save(output, false); return output.ToArray();
    }

    private sealed class TienQuyFonts(string folder) : IFontResolver
    {
        public byte[] GetFont(string faceName) => File.ReadAllBytes(Path.Combine(folder, faceName == "TQ-Bold" ? "BeVietnamPro-Bold.ttf" : "BeVietnamPro-Regular.ttf"));
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic) => new(isBold ? "TQ-Bold" : "TQ-Regular");
    }
}
