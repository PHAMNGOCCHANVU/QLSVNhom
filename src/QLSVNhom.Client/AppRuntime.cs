using QLSVNhom.Core.Data.Academic;
using QLSVNhom.Core.Data.Auth;
using QLSVNhom.Core.Data.Staff;
using QLSVNhom.Core.Security;

namespace QLSVNhom.Client;

public sealed class AppRuntime
{
    public AppRuntime(IAuthRepository authRepository, IAcademicRepository academicRepository, IStaffRepository staffRepository, RsaCryptoService rsa)
    {
        AuthRepository = authRepository;
        AcademicRepository = academicRepository;
        StaffRepository = staffRepository;
        Rsa = rsa;
    }

    public IAuthRepository AuthRepository { get; }
    public IAcademicRepository AcademicRepository { get; }
    public IStaffRepository StaffRepository { get; }
    public RsaCryptoService Rsa { get; }
}
