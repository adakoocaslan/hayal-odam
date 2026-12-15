using System;
using System.Text.Json.Serialization;

namespace HayalOdam.Models;

// SOYUT TEMEL SINIF: Her eşyanın ortak özelliklerini tutar.
// Doğrudan "new Esya()" yapılamaz; Mobilya, Aydinlatma gibi alt sınıflar kullanılır.
// JSON'a yazılırken "tur" alanı sayesinde hangi alt sınıf olduğu bilinir.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "tur")]
[JsonDerivedType(typeof(Mobilya), "mobilya")]
[JsonDerivedType(typeof(Aydinlatma), "aydinlatma")]
[JsonDerivedType(typeof(Elektronik), "elektronik")]
[JsonDerivedType(typeof(Dekor), "dekor")]
public abstract class Esya
{
    private string _ad = "";
    private string _aciklama = "";

    public Guid Id { get; set; } = Guid.NewGuid();

    // KAPSÜLLEME: Ad ve açıklama atanırken baştaki/sondaki boşluklar otomatik temizlenir.
    public string Ad
    {
        get => _ad;
        set => _ad = (value ?? "").Trim();
    }

    public decimal Fiyat { get; set; }
    public int Adet { get; set; } = 1;
    public bool SatinAlindi { get; set; }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = (value ?? "").Trim();
    }

    // Aşağıdaki üç üye alt sınıflarda ZORUNLU olarak doldurulur (soyut üyeler).
    [JsonIgnore] public abstract string Kategori { get; }
    [JsonIgnore] public abstract string OzelAlanEtiketi { get; }
    [JsonIgnore] public abstract string OzelDeger { get; }

    // Alt sınıfa özgü alanı (Malzeme, Watt, ...) metinden okur.
    // Hata varsa hata mesajını, yoksa null döndürür.
    public abstract string? OzelDegerAta(string girdi);

    // Ortak doğrulama. Alt sınıflar isterse override edip kural ekleyebilir.
    public virtual string? Dogrula()
    {
        if (string.IsNullOrWhiteSpace(Ad)) return "Ad boş olamaz.";
        if (Fiyat < 0) return "Fiyat negatif olamaz.";
        if (Adet < 1) return "Adet en az 1 olmalı.";
        return null;
    }

    public decimal ToplamFiyat() => Fiyat * Adet;

    // ÇOK BİÇİMLİLİK: Liste elemanı hangi alt sınıfsa, kendi OzelAlanEtiketi/OzelDeger değerini yazar.
    public override string ToString() =>
        $"{(SatinAlindi ? "✔" : "○")} {Ad} | {Kategori} | {OzelAlanEtiketi}: {OzelDeger} | {Fiyat:N2} ₺ × {Adet}";
}
