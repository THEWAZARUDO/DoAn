using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;

namespace DoAn.Models
{
    public class MonHoc
    {
        public int Id { get; set; }
        public string MaMon { get; set; } = "";
        public string TenMon { get; set; } = "";
        public int SoTinChi { get; set; }
        public string GiangVien { get; set; } = "";
        public string MauDaiDien { get; set; } = "#FF4169E1";

        public List<BaiTap> BaiTaps { get; set; } = new();

        [NotMapped]
        public Brush ColorBrush
        {
            get
            {
                try
                {
                    return (Brush?)new BrushConverter().ConvertFromString(MauDaiDien) ?? Brushes.RoyalBlue;
                }
                catch
                {
                    return Brushes.RoyalBlue;
                }
            }
        }
    }
}