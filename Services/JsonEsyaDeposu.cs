using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using HayalOdam.Models;

namespace HayalOdam.Services;

// IEsyaDeposu arayüzünün JSON dosyası ile çalışan gerçekleştirmesi.
public class JsonEsyaDeposu : IEsyaDeposu
{
    private static readonly JsonSerializerOptions Ayar = new() { WriteIndented = true };

    // Kullanıcının uygulama verileri klasörü: projenin nereden çalıştırıldığından bağımsız.
    private readonly string _klasor = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HayalOdam");

    public string DosyaYolu { get; }

    public JsonEsyaDeposu(string dosyaAdi = "esyalar.json")
    {
        DosyaYolu = Path.Combine(_klasor, dosyaAdi);
    }

    // Dosya hiç yoksa (ilk açılış) boş listeyle başlar.
    // Dosya VARSA ama okunamıyorsa hata fırlatır: sessizce boş liste döndürüp
    // sağlam kayıtların üstüne yazılmasına izin vermeyiz.
    public List<Esya> Yukle()
    {
        if (!File.Exists(DosyaYolu))
            return new List<Esya>();

        string json = File.ReadAllText(DosyaYolu);

        List<Esya>? esyalar;
        try
        {
            esyalar = JsonSerializer.Deserialize<List<Esya>>(json, Ayar);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonException("Bilinmeyen eşya türü.", ex);
        }

        if (esyalar is null)
            throw new JsonException("Liste bekleniyordu.");

        // JSON geçerli olsa da eşya bilgisi geçersiz olabilir (dosya elle değiştirilmiş olabilir).
        foreach (var esya in esyalar)
        {
            if (esya is null || (esya.OzelDegerAta(esya.OzelDeger) ?? esya.Dogrula()) != null)
                throw new JsonException("Eşya bilgisi geçersiz.");
        }

        return esyalar;
    }

    // Önce .tmp dosyası tamamen yazılır, sonra asıl dosyanın yerine geçer.
    // Böylece yazma yarıda kesilse bile eski dosya bozulmaz.
    public void Kaydet(IEnumerable<Esya> esyalar)
    {
        Directory.CreateDirectory(_klasor);
        string json = JsonSerializer.Serialize(new List<Esya>(esyalar), Ayar);
        File.WriteAllText(DosyaYolu + ".tmp", json);
        File.Move(DosyaYolu + ".tmp", DosyaYolu, true);
    }
}
