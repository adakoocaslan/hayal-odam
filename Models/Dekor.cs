namespace HayalOdam.Models;

public class Dekor : Esya
{
    public string Renk { get; set; } = "";

    public override string Kategori => "Dekor";
    public override string OzelAlanEtiketi => "Renk";
    public override string OzelDeger => Renk;

    public override string? OzelDegerAta(string girdi)
    {
        if (string.IsNullOrWhiteSpace(girdi)) return "Renk boş olamaz.";
        Renk = girdi.Trim();
        return null;
    }
}
