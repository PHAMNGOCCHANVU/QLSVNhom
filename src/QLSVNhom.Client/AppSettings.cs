namespace QLSVNhom.Client;

public static class AppSettings
{
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("QLSVNHOM_CONNECTION_STRING")
        ?? @"Server=.\SQLEXPRESS;Database=QLSVNhom;Trusted_Connection=True;TrustServerCertificate=True";
}
