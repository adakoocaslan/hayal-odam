using System.Collections.Generic;
using HayalOdam.Models;

namespace HayalOdam.Services;

// ARAYÜZ: "Veri nereden okunur / nereye yazılır?" sözleşmesi.
// Bugün JSON kullanıyoruz; yarın veritabanı olsa OdaYoneticisi değişmez.
public interface IEsyaDeposu
{
    string DosyaYolu { get; }
    List<Esya> Yukle();
    void Kaydet(IEnumerable<Esya> esyalar);
}
