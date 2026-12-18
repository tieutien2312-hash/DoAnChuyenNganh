using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
namespace DAChuyenNganh.Services;
public record LoiXuLy(int Ma,string NoiDung);
public class BoLocLoi(ILogger<BoLocLoi> logger) : IExceptionFilter,IResultFilter
{
    public void OnException(ExceptionContext c) {
        logger.LogError(c.Exception,"Thao tác chưa hoàn tất; transaction được rollback. Trace {Trace}",c.HttpContext.TraceIdentifier);
        var business=c.Exception is LoiNghiepVu;
        c.Result=Trang(c,business?409:503,business?c.Exception.Message:"Chưa thể hoàn tất thao tác. Dữ liệu chưa được ghi nhận đầy đủ đã được hoàn tác. Hãy mở lại chứng từ, kiểm tra kết nối và thử lại.");c.ExceptionHandled=true;
    }
    private static ViewResult Trang(ActionContext c,int status,string text) {
        var view=new ViewResult {ViewName="~/Views/Shared/HuongDanLoi.cshtml",StatusCode=status,ViewData=new ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),c.ModelState){Model=new LoiXuLy(status,text)}};return view;
    }
    public void OnResultExecuting(ResultExecutingContext c) {
        if(c.Result is ObjectResult {StatusCode:>=400,Value:string message} o && !c.HttpContext.Request.Path.StartsWithSegments("/XacThucPheDuyet"))c.Result=Trang(c,o.StatusCode.Value,message);
    }
    public void OnResultExecuted(ResultExecutedContext c) { }
}
