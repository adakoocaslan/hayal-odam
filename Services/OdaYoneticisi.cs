using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using HayalOdam.Models;

namespace HayalOdam.Services;

// İŞ MANTIĞI SINIFI: Ekleme, güncelleme, silme, arama ve kaydetme burada.
// Pencere (UI) bu sınıfı kullanır ama listeyi doğrudan değiştirmez.
public class OdaYoneticisi
{
    private readonly IEsyaDeposu _depo;                 // bağımlılık arayüz olarak alınır
    private List<Esya> _esyalar = new();                // KAPSÜLLEME: dışarıdan erişilemez

    // Dosya okunamadıysa false olur; mevcut dosyanın üstüne yazılmaz.
    public bool KaydetmeAcik { get; private set; } = true;

    public OdaYoneticisi(IEsyaDeposu depo)
    {
        _depo = depo;
        try
        {
            _esyalar = _depo.Yukle();                   // açılışta son hâli yükle
        }
        catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
        {
            _esyalar = new List<Esya>();
            KaydetmeAcik = false;                       // dosyayı korumak için kaydetmeyi kapat
        }
    }

    // Dışarıya sadece okunabilir görünüm verilir.
    public IReadOnlyList<Esya> Esyalar => _esyalar;

    public void Ekle(Esya esya)
    {
        _esyalar.Add(esya);
        Kaydet();
    }

    // Aynı Id'li kaydın yerine yenisini koyar (kategori değişirse tür de değişebilir).
    public bool Guncelle(Esya yeni)
    {
        int sira = _esyalar.FindIndex(x => x.Id == yeni.Id);
        if (sira < 0) return false;
        _esyalar[sira] = yeni;
        Kaydet();
        return true;
    }

    // Sıra numarasıyla değil benzersiz Id ile siler.
    public bool Sil(Guid id)
    {
        int silinen = _esyalar.RemoveAll(x => x.Id == id);
        if (silinen == 0) return false;
        Kaydet();
        return true;
    }

    // Ada göre arama + kategori filtresi. Kategori null ise filtre yok.
    // Dosyaya YAZILAN liste değil, sadece ekranda gösterilecek sonuç döner.
    public List<Esya> Ara(string ad, string? kategori)
    {
        ad = (ad ?? "").Trim();
        return _esyalar
            .Where(e => e.Ad.Contains(ad, StringComparison.CurrentCultureIgnoreCase))
            .Where(e => kategori == null || e.Kategori == kategori)
            .ToList();
    }

    // Her zaman ANA listenin tamamı yazılır (filtre sonucu değil).
    private void Kaydet()
    {
        if (!KaydetmeAcik) return;
        _depo.Kaydet(_esyalar);
    }
}
