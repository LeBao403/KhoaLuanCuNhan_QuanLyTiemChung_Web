using System;
using System.Collections.Generic;

namespace QLTiemChung_Web.Models.Kho
{
    public class LoSearchViewModel
    {
        // filter
        public string Keyword { get; set; }          // mã lô / tên vak / mô tả / loại vaccine
        public string TinhTrang { get; set; }        // filter tình trạng
        public DateTime? HanTu { get; set; }
        public DateTime? HanDen { get; set; }

        public List<LoVaccine> KetQua { get; set; } = new List<LoVaccine>();
    }
}
