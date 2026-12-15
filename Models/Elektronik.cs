namespace HayalOdam.Models;

public class Elektronik : Esya
{
    public int GarantiAy { get; set; }

    public override string Kategori => "Elektronik";
    public override string OzelAlanEtiketi => "Garanti (ay)";
    public override string OzelDeger => GarantiAy.ToString();

    public override string? OzelDegerAta(string girdi)
    {
        if (!int.TryParse(girdi, out int ay)) return "Garanti süresi tam sayı olmalı (örn. 24).";
        if (ay < 0) return "Garanti süresi negatif olamaz.";
        GarantiAy = ay;
        return null;
    }

    // Alt sınıf kendi kuralını temel doğrulamanın üstüne ekler (override).
    public override string? Dogrula()
    {
        string? temel = base.Dogrula();
        if (temel != null) return temel;
        if (GarantiAy > 120) return "Garanti süresi 120 aydan fazla olamaz.";
        return null;
    }
}
