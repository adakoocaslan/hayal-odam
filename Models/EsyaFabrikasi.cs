using System;

namespace HayalOdam.Models;

// FABRİKA: Kategori adına göre doğru alt sınıftan nesne üretir.
public static class EsyaFabrikasi
{
    public static readonly string[] Kategoriler = { "Mobilya", "Aydınlatma", "Elektronik", "Dekor" };

    public static Esya Olustur(string kategori) => kategori switch
    {
        "Mobilya" => new Mobilya(),
        "Aydınlatma" => new Aydinlatma(),
        "Elektronik" => new Elektronik(),
        "Dekor" => new Dekor(),
        _ => throw new ArgumentException($"Bilinmeyen kategori: {kategori}")
    };
}
