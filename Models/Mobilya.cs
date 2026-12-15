namespace HayalOdam.Models;

public class Mobilya : Esya
{
    public string Malzeme { get; set; } = "";

    public override string Kategori => "Mobilya";
    public override string OzelAlanEtiketi => "Malzeme";
    public override string OzelDeger => Malzeme;

    public override string? OzelDegerAta(string girdi)
    {
        if (string.IsNullOrWhiteSpace(girdi)) return "Malzeme boş olamaz.";
        Malzeme = girdi.Trim();
        return null;
    }
}
