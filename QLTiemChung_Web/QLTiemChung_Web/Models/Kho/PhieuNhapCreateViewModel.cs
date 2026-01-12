using System;
using System.Collections.Generic;

public class PhieuNhapCreateViewModel
{
    public DateTime? NgayNhap { get; set; }
    public string MaNV { get; set; }

    public int? MaNSX { get; set; }           // chọn NSX
    public List<LoMoiInput> LoMoi { get; set; } = new List<LoMoiInput>();
}

public class LoMoiInput
{
    public string MaLo { get; set; }          // tự sinh (readonly trên view)
    public string MaVaccine { get; set; }     // chọn từ list vaccine của NSX
    public DateTime? HanSuDung { get; set; }  // tự set
    public int SoLuongNhap { get; set; }      // user nhập
    public decimal? DonGia1Lieu { get; set; } // tự set (gia từng liều)
}
