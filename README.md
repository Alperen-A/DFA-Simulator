# Akıllı Fabrika — DFA Simülatörü

Bir fabrika üretim hattını (hammadde → üretim → kalite → paketleme → sevkiyat) **deterministik sonlu otomat (DFA)** olarak modelleyen Windows Forms uygulaması.

## Çalıştırma

Gereken: .NET 8 SDK (Windows).

```bash
dotnet run --project FabrikaDFA/FabrikaDFA.csproj
```

## Otomat

- **Durumlar:** q0 … q20 ve qERR (tanımsız geçiş)
- **Başlangıç:** q0 (Sistem Bekleme)
- **Kabul:** q20 (Yola Çıktı) · **Red:** q11 (Hurda)
- **Alfabe:** a … x (her harf bir olay: `a` = üretim_talebi, `b` = stok_var, …; harf butonlarının üzerine gelince adı görünür)

| Modül | Durumlar |
|---|---|
| Hammadde | q0 – q3 |
| Üretim | q4 – q7 (q6 bakım döngüsü) |
| Kalite | q8 – q11 (q10 yeniden işleme, q11 hurda) |
| Paketleme | q12 – q16 (q15 hatalı ambalaj) |
| Sevkiyat | q17 – q20 (q19 evrak bekleme) |

## Kullanım

- **Girdi dizisi:** harfleri boşlukla yazıp Enter → ör. `a b e f i j k p q s t u x`
- **Tek adım:** harf butonları; mavi olanlar o durumdan geçerli geçişler
- **Test senaryoları:** 11 kabul, 1 red, 5 hata senaryosu. "Tümünü Çalıştır" her senaryonun beklenen sonuçla eşleşip eşleşmediğini de raporlar.
- Diyagramda aktif durum turuncu, geçilen yollar parlak gösterilir.
