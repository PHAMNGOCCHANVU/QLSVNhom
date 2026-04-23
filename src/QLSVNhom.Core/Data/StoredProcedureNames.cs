namespace QLSVNhom.Core.Data;

public static class StoredProcedureNames
{
    public const string LoginNhanVien = "SP_SEL_PUBLIC_ENCRYPT_NHANVIEN";

    public const string NhanVienSelectAll = "SP_SEL_NHANVIEN";
    public const string NhanVienInsert = "SP_INS_PUBLIC_ENCRYPT_NHANVIEN";
    public const string NhanVienUpdate = "SP_UPD_NHANVIEN";
    public const string NhanVienDelete = "SP_DEL_NHANVIEN";

    public const string LopInsert = "SP_INS_LOP";
    public const string LopUpdate = "SP_UPD_LOP";
    public const string LopDelete = "SP_DEL_LOP";
    public const string LopSelectByNhanVien = "SP_SEL_LOP_BY_NHANVIEN";

    public const string SinhVienInsert = "SP_INS_SINHVIEN";
    public const string SinhVienUpdate = "SP_UPD_SINHVIEN";
    public const string SinhVienDelete = "SP_DEL_SINHVIEN";
    public const string SinhVienSelectByLop = "SP_SEL_SINHVIEN_BY_LOP";

    public const string BangDiemUpsert = "SP_UPS_BANGDIEM";
    public const string BangDiemDelete = "SP_DEL_BANGDIEM";
    public const string BangDiemSelectBySinhVien = "SP_SEL_BANGDIEM_BY_SINHVIEN";
}
