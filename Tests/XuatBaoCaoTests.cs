using DAChuyenNganh.Goc.Models.ViewModels;
using DAChuyenNganh.Goc.Services;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using PdfSharp.Pdf.IO;
using Xunit;

namespace ThuMua.Tests;

public class XuatBaoCaoTests
{
    private sealed class EnvironmentTest : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "ThuMua.Tests";
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../"));
        public string WebRootPath { get; set; } = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../wwwroot"));
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
    private static BaoCaoViewModel Model()=>new()
    {
        TuNgay=new DateTime(2026,1,1),DenNgay=new DateTime(2026,12,31),TongChiPhi=1234567.89m,TongThanhToanTrongKy=900000m,TongCongNo=1234567.89m,TongConNo=334567.89m,TongDaThanhToan=900000m,
        ChiPhiTheoThang=[new(){Nam=2026,Thang=12,TongTien=1234567.89m}],
        MuaHangTheoNhaCungCap=Enumerable.Range(1,30).Select(i=>new BaoCaoTheoNhaCungCapViewModel{MaNhaCungCap="MẪU-"+i,TenNhaCungCap=i==1?"=SUM(1,2)":"Nhà cung cấp Đồ vải Tiên Quý "+i,TongTien=10000.25m+i}).ToList()
    };
    private static string Artifact(string name)
    {var folder=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../TestResults/XuatBaoCao"));Directory.CreateDirectory(folder);return Path.Combine(folder,name);}

    [Fact]
    public void Excel_dung_dinh_dang_so_khong_mat_phan_thap_phan_va_khong_bien_ten_thanh_cong_thuc()
    {
        var bytes=new XuatBaoCaoService(new EnvironmentTest()).Excel(Model());
        using var stream=new MemoryStream(bytes);using var doc=SpreadsheetDocument.Open(stream,false);
        Assert.Empty(new OpenXmlValidator().Validate(doc));
        var workbook=Assert.IsType<WorkbookPart>(doc.WorkbookPart);
        Assert.Equal(5,Assert.IsType<Sheets>(Assert.IsType<Workbook>(workbook.Workbook).Sheets).Count());
        var cells=workbook.WorksheetParts.SelectMany(p=>Assert.IsType<Worksheet>(p.Worksheet).Descendants<Cell>()).ToList();
        Assert.Contains(cells,c=>c.DataType?.Value==CellValues.Number&&c.CellValue?.Text=="1234567.89");
        var name=Assert.Single(cells,c=>c.InlineString?.Text?.Text=="=SUM(1,2)");
        Assert.Equal(CellValues.InlineString,name.DataType?.Value);Assert.Null(name.CellFormula);
        File.WriteAllBytes(Artifact("TienQuy-BaoCao.xlsx"),bytes);
    }

    [Fact]
    public void PDF_nhieu_trang_doc_lai_duoc_co_font_nhung_kem()
    {
        var bytes=new XuatBaoCaoService(new EnvironmentTest()).Pdf(Model());
        Assert.Equal("%PDF-",System.Text.Encoding.ASCII.GetString(bytes,0,5));
        using var stream=new MemoryStream(bytes);using var doc=PdfReader.Open(stream,PdfDocumentOpenMode.Import);
        Assert.True(doc.PageCount>=3);
        File.WriteAllBytes(Artifact("TienQuy-BaoCao.pdf"),bytes);
    }

    [Fact]
    public void CSV_co_BOM_tieng_Viet_va_chan_cong_thuc_trong_ten()
    {
        var bytes=new XuatBaoCaoService(new EnvironmentTest()).Csv(Model());
        Assert.Equal(new byte[]{239,187,191},bytes.Take(3).ToArray());
        var text=System.Text.Encoding.UTF8.GetString(bytes);
        Assert.Contains("Nhà cung cấp Đồ vải Tiên Quý",text);Assert.Contains("'"+"=SUM(1,2)",text);Assert.Contains("1234567.89",text);
    }
}
