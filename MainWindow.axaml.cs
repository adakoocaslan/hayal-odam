using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using HayalOdam.Models;
using HayalOdam.Services;

namespace HayalOdam;

// Pencere sadece ARAYÜZ işini yapar: formu okur, OdaYoneticisi'ne iş yaptırır, sonucu gösterir.
public partial class MainWindow : Window
{
    private readonly IEsyaDeposu _depo;
    private readonly OdaYoneticisi _yonetici;
    private readonly ObservableCollection<Esya> _gorunen = new();   // ekrandaki liste

    public MainWindow()
    {
        InitializeComponent();

        // Arayüz tipi (IEsyaDeposu) ile somut sınıf (JsonEsyaDeposu) burada birleşir.
        _depo = new JsonEsyaDeposu();
        _yonetici = new OdaYoneticisi(_depo);
        LblYol.Text = "Kayıt dosyası: " + _depo.DosyaYolu;

        CmbKategori.ItemsSource = EsyaFabrikasi.Kategoriler;
        CmbFiltre.ItemsSource = new[] { "Tümü" }.Concat(EsyaFabrikasi.Kategoriler).ToList();
        LstEsyalar.ItemsSource = _gorunen;

        TxtArama.KeyDown += (_, e) => { if (e.Key == Key.Enter) Listele(); };

        CmbFiltre.SelectedIndex = 0;
        Listele();

        if (_yonetici.KaydetmeAcik)
        {
            Mesaj($"{_yonetici.Esyalar.Count} kayıt yüklendi.", hata: false);
        }
        else
        {
            // Dosya okunamadı: giriş alanını kapat, dosyaya dokunma.
            Editor.IsEnabled = false;
            Mesaj("Dosya okunamadı. Kaydetme kapalı; dosya olduğu gibi duruyor.", hata: true);
        }
    }

    // ---------- Listeleme / arama / filtre ----------

    private void Listele(Guid? seciliId = null)
    {
        string? kategori = CmbFiltre.SelectedItem as string;
        if (kategori == "Tümü") kategori = null;

        var sonuc = _yonetici.Ara(TxtArama.Text ?? "", kategori);

        _gorunen.Clear();
        foreach (var e in sonuc)
            _gorunen.Add(e);

        if (seciliId != null)
            LstEsyalar.SelectedItem = _gorunen.FirstOrDefault(e => e.Id == seciliId);
    }

    private void BtnAra_Click(object? sender, RoutedEventArgs e) => Listele();

    private void CmbFiltre_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Listele();

    private void BtnFiltreTemizle_Click(object? sender, RoutedEventArgs e)
    {
        TxtArama.Text = "";
        CmbFiltre.SelectedIndex = 0;
        Listele();
        Mesaj("Filtre temizlendi, tüm kayıtlar gösteriliyor.", hata: false);
    }

    // ---------- Seçim (ayrıntı görme) ----------

    private void LstEsyalar_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var secili = LstEsyalar.SelectedItem as Esya;

        BtnGuncelle.IsEnabled = secili != null;
        BtnSil.IsEnabled = secili != null;

        if (secili == null)
        {
            LblDetay.Text = "Bir eşya seç.";
            return;
        }

        // Ayrıntı kartı: seçili nesnenin bütün bilgisi
        LblDetay.Text =
            $"{secili.Ad}  ({secili.Kategori})\n" +
            $"{secili.OzelAlanEtiketi}: {secili.OzelDeger}\n" +
            $"Fiyat: {secili.Fiyat:N2} ₺ × {secili.Adet} = {secili.ToplamFiyat():N2} ₺\n" +
            $"Durum: {(secili.SatinAlindi ? "Satın alındı" : "Henüz alınmadı")}\n" +
            $"Açıklama: {(string.IsNullOrWhiteSpace(secili.Aciklama) ? "-" : secili.Aciklama)}";

        TxtAd.Text = secili.Ad;
        CmbKategori.SelectedItem = secili.Kategori;   // etiketi de günceller
        TxtOzel.Text = secili.OzelDeger;
        TxtFiyat.Text = secili.Fiyat.ToString(CultureInfo.CurrentCulture);
        TxtAdet.Text = secili.Adet.ToString();
        ChkAlindi.IsChecked = secili.SatinAlindi;
        TxtAciklama.Text = secili.Aciklama;
    }

    // Kategori değişince "Özel alan" etiketi o kategorinin sınıfından gelir (çok biçimlilik).
    private void CmbKategori_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CmbKategori.SelectedItem is string kategori)
            LblOzel.Text = EsyaFabrikasi.Olustur(kategori).OzelAlanEtiketi + " *";
        else
            LblOzel.Text = "Özel alan *";
    }

    // ---------- CRUD ----------

    private void BtnEkle_Click(object? sender, RoutedEventArgs e)
    {
        Esya? yeni = FormdanEsyaOlustur(null);
        if (yeni == null) return;

        bool kaydedildi = Dene(() => _yonetici.Ekle(yeni));
        Listele();                       // bellekteki değişiklik ekranda görünsün
        if (!kaydedildi) return;

        FormuTemizle();
        Mesaj($"'{yeni.Ad}' eklendi. Kaydedildi.", hata: false);
    }

    private void BtnGuncelle_Click(object? sender, RoutedEventArgs e)
    {
        if (LstEsyalar.SelectedItem is not Esya secili)
        {
            Mesaj("Güncellemek için önce listeden bir kayıt seçin.", hata: true);
            return;
        }

        // Aynı Id ile yeni nesne üretilir; kategori değiştiyse tür de değişir.
        Esya? guncel = FormdanEsyaOlustur(secili.Id);
        if (guncel == null) return;

        bool kaydedildi = Dene(() => _yonetici.Guncelle(guncel));
        Listele(guncel.Id);
        if (!kaydedildi) return;

        Mesaj($"'{guncel.Ad}' güncellendi. Kaydedildi.", hata: false);
    }

    private async void BtnSil_Click(object? sender, RoutedEventArgs e)
    {
        if (LstEsyalar.SelectedItem is not Esya secili)
        {
            Mesaj("Silmek için önce listeden bir kayıt seçin.", hata: true);
            return;
        }

        if (!await OnayIste($"'{secili.Ad}' silinsin mi?"))
            return;

        // Silme Id ile yapılır: filtre açık ve adlar benzer olsa da doğru kayıt gider.
        bool kaydedildi = Dene(() => _yonetici.Sil(secili.Id));
        Listele();
        FormuTemizle();
        if (!kaydedildi) return;

        Mesaj($"'{secili.Ad}' silindi. Kaydedildi.", hata: false);
    }

    private void BtnFormTemizle_Click(object? sender, RoutedEventArgs e) => FormuTemizle();

    // ---------- Yardımcılar ----------

    // Formdaki bilgilerden doğru alt sınıftan bir Esya üretir.
    // Hata varsa mesaj gösterir ve null döndürür.
    private Esya? FormdanEsyaOlustur(Guid? id)
    {
        // 1) Arayüz seviyesi: seçim ve tür kontrolleri
        if (CmbKategori.SelectedItem is not string kategori)
        {
            Mesaj("Lütfen bir kategori seçin.", hata: true);
            return null;
        }
        if (!decimal.TryParse(TxtFiyat.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal fiyat))
        {
            Mesaj("Fiyat sayı olmalı (örn. 1250,50).", hata: true);
            return null;
        }
        if (!int.TryParse(TxtAdet.Text, out int adet))
        {
            Mesaj("Adet tam sayı olmalı (örn. 2).", hata: true);
            return null;
        }

        // 2) Nesneyi üret ve doldur
        Esya esya = EsyaFabrikasi.Olustur(kategori);
        if (id != null) esya.Id = id.Value;
        esya.Ad = TxtAd.Text ?? "";
        esya.Fiyat = fiyat;
        esya.Adet = adet;
        esya.SatinAlindi = ChkAlindi.IsChecked == true;
        esya.Aciklama = TxtAciklama.Text ?? "";

        // 3) Alt sınıfa özgü alan ve model doğrulaması
        string? hata = esya.OzelDegerAta(TxtOzel.Text ?? "") ?? esya.Dogrula();
        if (hata != null)
        {
            Mesaj(hata, hata: true);
            return null;
        }

        return esya;
    }

    // Dosya hatalarını yakalayıp kullanıcıya mesaj gösterir.
    private bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // Hata mesajında kapanınca kaybolma riski de belirtilir.
            Mesaj("Kaydedilemedi. Değişiklik yalnızca bellekte; uygulama kapanınca kaybolabilir. (" + ex.Message + ")", hata: true);
            return false;
        }
    }

    private void FormuTemizle()
    {
        TxtAd.Text = "";
        CmbKategori.SelectedItem = null;
        TxtOzel.Text = "";
        TxtFiyat.Text = "";
        TxtAdet.Text = "1";
        ChkAlindi.IsChecked = false;
        TxtAciklama.Text = "";
        LstEsyalar.SelectedItem = null;
    }

    private void Mesaj(string metin, bool hata)
    {
        LblMesaj.Text = metin;
        LblMesaj.Foreground = hata ? Brushes.Firebrick : Brushes.SeaGreen;
    }

    private async Task<bool> OnayIste(string soru)
    {
        var pencere = new Window
        {
            Title = "Onay",
            Width = 340,
            Height = 150,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var evet = new Button { Content = "Evet" };
        var hayir = new Button { Content = "Hayır" };
        evet.Click += (_, _) => pencere.Close(true);
        hayir.Click += (_, _) => pencere.Close(false);

        pencere.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(16),
            Spacing = 16,
            Children =
            {
                new TextBlock { Text = soru, TextWrapping = TextWrapping.Wrap },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    Children = { evet, hayir }
                }
            }
        };

        return await pencere.ShowDialog<bool>(this);
    }
}
