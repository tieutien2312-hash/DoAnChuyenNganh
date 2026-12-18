namespace DAChuyenNganh.Models.ViewModels;
public record DonTheoDoi(int Id,string So,string NhaCungCap,DateTime? HanGiao,string TienDo,decimal TyLe,string TrangThai);
public record ViecCanLam(string Nhan,int So,string Url,bool Do=false);
public class DieuHanhViewModel
{
    public BaoCaoViewModel BaoCao {get;set;}=new();
    public List<DonTheoDoi> Don {get;set;}=[];
    public List<ViecCanLam> Viec {get;set;}=[];
    public int DonTre {get;set;}
}
