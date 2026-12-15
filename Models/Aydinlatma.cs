namespace HayalOdam.Models;

public class Aydinlatma : Esya
{
    public int Watt { get; set; }

    public override string Kategori => "Aydınlatma";
    public override string OzelAlanEtiketi => "Güç (Watt)";
    public override string OzelDeger => Watt.ToString();

    public override string? OzelDegerAta(string girdi)
    {
        if (!int.TryParse(girdi, out int watt)) return "Watt tam sayı olmalı (örn. 40).";
        if (watt <= 0) return "Watt 0'dan büyük olmalı.";
        Watt = watt;
        return null;
    }
}
