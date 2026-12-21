using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StajTakipUygulama.Data;

public static class Db
{
    private static string BaglantiDizesi =>
        ConfigurationManager.ConnectionStrings["StajTakipDB"]?.ConnectionString
        ?? throw new InvalidOperationException("App.config içinde 'StajTakipDB' bağlantı dizesi bulunamadı.");

    private static SqlConnection BaglantiOlustur() => new(BaglantiDizesi);

    public static DataTable StajListele(string? durum)
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand("sp_StajListele", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20).Value =
            string.IsNullOrWhiteSpace(durum) ? DBNull.Value : durum;

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static void StajDurumGuncelle(int stajId, string yeniDurum)
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand("sp_StajDurumGuncelle", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
        cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public static int StajBasvurusuOlustur(
        int ogrenciId, int firmaId, int danismanId, DateTime baslangic, DateTime bitis)
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand("sp_StajBasvurusuOlustur", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
        cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
        cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
        cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangic.Date;
        cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitis.Date;

        var outParam = new SqlParameter("@YeniStajID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outParam);

        conn.Open();
        cmd.ExecuteNonQuery();

        return Convert.ToInt32(outParam.Value);
    }

    public static DataTable OgrencilerLookup()
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT OgrenciID, CONCAT(Ad, N' ', Soyad, N' (', OgrenciNo, N')') AS Gosterim " +
            "FROM Ogrenciler ORDER BY Ad, Soyad",
            conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable AktifFirmalarLookup()
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT FirmaID, CONCAT(FirmaAdi, N' - ', Sehir, N' (Kalan: ', Kontenjan, N')') AS Gosterim " +
            "FROM Firmalar WHERE AktifMi = 1 ORDER BY FirmaAdi",
            conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable DanismanlarLookup()
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT d.DanismanID, CONCAT(d.Ad, N' ', d.Soyad, N' - ', b.BolumAdi) AS Gosterim " +
            "FROM Danismanlar d INNER JOIN Bolumler b ON d.BolumID = b.BolumID ORDER BY d.Ad, d.Soyad",
            conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable OgrenciGecmisi(int ogrenciId)
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT StajID, FirmaAdi, BaslangicTarihi, BitisTarihi, Durum " +
            "FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID)",
            conn);
        cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable AktifStajlar()
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand("SELECT * FROM vw_AktifStajlar ORDER BY BaslangicTarihi", conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable BolumRaporu()
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT b.BolumAdi, COUNT(s.StajID) AS ToplamStaj, " +
            "SUM(CASE WHEN s.Durum = N'Onaylandı' THEN 1 ELSE 0 END) AS OnayliStaj " +
            "FROM Bolumler b " +
            "LEFT JOIN Ogrenciler o ON o.BolumID = b.BolumID " +
            "LEFT JOIN Stajlar s ON s.OgrenciID = o.OgrenciID " +
            "GROUP BY b.BolumAdi ORDER BY b.BolumAdi",
            conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public static DataTable SonLoglar(int adet = 50)
    {
        using var conn = BaglantiOlustur();
        using var cmd = new SqlCommand(
            "SELECT TOP (@Adet) LogID, StajID, EskiDurum, YeniDurum, DegisimZamani, Kullanici " +
            "FROM StajLog ORDER BY DegisimZamani DESC, LogID DESC",
            conn);
        cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = adet;
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}