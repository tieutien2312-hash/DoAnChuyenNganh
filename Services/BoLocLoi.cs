using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
namespace DAChuyenNganh.Services;
public record LoiXuLy(int Ma,string NoiDung);
public class BoLocLoi(ILogger<BoLocLoi> logger) : IExceptionFilter,IResultFilter
{
    public void OnException(ExceptionContext c) {
        logger.LogError(c.Exception,"Thao tác chưa hoàn tất. Trace {Trace}",c.HttpContext.TraceIdentifier);
        var business=c.Exception is LoiNghiepVu;
        var message = business ? c.Exception.Message : LoiKetNoiDuLieuMiddleware.LaLoiDuLieu(c.Exception)
            ? "Kết nối dữ liệu tạm gián đoạn. Hãy kiểm tra dịch vụ SQL Server và mở lại chứng từ trước khi thử lại."
            : "Chưa thể hoàn tất thao tác. Hãy mở lại chứng từ để kiểm tra trạng thái hiện tại trước khi thử lại.";
        c.Result=Trang(c,business?409:503,message);c.ExceptionHandled=true;
    }
    private static ViewResult Trang(ActionContext c,int status,string text) {
        var view=new ViewResult {ViewName="~/Views/Shared/HuongDanLoi.cshtml",StatusCode=status,ViewData=new ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),c.ModelState){Model=new LoiXuLy(status,text)}};return view;
    }
    public void OnResultExecuting(ResultExecutingContext c) {
        if(c.Result is ObjectResult {StatusCode:>=400,Value:string message} o && !c.HttpContext.Request.Path.StartsWithSegments("/XacThucPheDuyet"))c.Result=Trang(c,o.StatusCode.Value,message);
    }
    public void OnResultExecuted(ResultExecutedContext c) { }
}
