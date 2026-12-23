# Technoscope Canlı Altyazı · Kullanım kılavuzu {#baslangic}

Windows 10 / 11 (64 bit) · by Kamil Özgen · Technoscope

![Ana ekran](../ekran/altyazi-tr-koyu.png)

## Ne işe yarar? {#ne}

Bilgisayardan çıkan sesi dinler, İngilizce ya da Almanca konuşmayı tanır ve ekranın altındaki şeritte **Türkçe altyazı** olarak gösterir. Kaynağın ne olduğu fark etmez: Teams, Zoom, YouTube, video dosyası.

**Ses tanıma ve çeviri bu bilgisayarda yapılır.** Ses ve metin hiçbir yere gönderilmez. İnternet yalnızca model dosyalarını bir kez indirmek için gerekir. Program ve modeller ücretsizdir.

> Otomatik çeviri hata yapabilir. Sayı, tarih ve sözleşme gibi önemli konularda orijinaline bakın; "Orijinal metni de göster" bunun içindir.

## Hızlı başlangıç {#hizli}

1. Exe'yi en az 10 GB boş yeri olan bir klasöre koyun ve çalıştırın.
2. **Çeviri kalitesi**'ni seçin, **İndir**'e basın. Bu yalnızca bir kez yapılır; yarıda kesilirse kaldığı yerden sürer.
3. **Altyazıyı başlat**'a basın. Modellerin yüklenmesi biraz sürer, sonra altyazı şeridi açılır.
4. Toplantıyı ya da videoyu açın.

> Windows "bilinmeyen yayıncı" uyarısı verirse: **Ek bilgi → Yine de çalıştır**.

## Başka bilgisayara taşıma {#tasima}

Bütün dosyalar exe'nin yanındaki **Dosyalar** klasöründedir. Exe'yi ve bu klasörü birlikte USB diske kopyalayın; diğer bilgisayarda indirme gerekmez. Diskin exFAT ya da NTFS olması gerekir (FAT32 4 GB'tan büyük dosya almaz).

Şirket bilgisayarında kullanmadan önce IT biriminin iznini alın.

## Ayarlar {#ayarlar}

| Ayar | Anlamı |
|---|---|
| Ses çıkışı | Dinlenecek hoparlör / kulaklık. Varsayılanda kalırsa kulaklık takıldığında kendiliğinden geçer. Teams başka bir çıkış kullanıyorsa onu seçin. Tek bir programı dinlemek için listeden örneğin **Yalnız Firefox**u seçin; program listede yoksa önce o programda ses çalın (Windows 10 2004 ve sonrası). |
| Ses girişi | Mikrofon ya da line-in. Neyin çevrileceğini soldaki yuvarlakla seçersiniz: ya **Ses çıkışı** ya **Ses girişi**. İkisi birden dinlenmez. |
| Konuşulan dil | Konuşma İngilizceyse İngilizce, Almancaysa Almanca seçin. Altyazı çalışırken de değiştirebilirsiniz. Yanlış dil seçiliyse çeviri bozuk çıkar. |
| Çeviri kalitesi | Dengeli: 8 GB ekran kartı. Yüksek: 12 GB ve üstü. Ekran kartı yok: yalnız işlemci, belirgin gecikme olur. |
| Teknik terimler | **Ayarlar…** penceresindedir. Virgülle ayrılmış liste; hem doğru duyulmasını hem doğru yazılmasını sağlar. `Kreuzschiene=router` yazarsanız çeviride router kullanılır. |

## Altyazı şeridi {#serit}

- Fareyle tutup taşıyın, kenarından boyutlandırın; yeri hatırlanır.
- **Ekranda göster** kapalıysa şerit çıkmaz; çeviri yalnız ana penceredeki metin kutusuna yazılır.
- **Ayarlar…** penceresinde Türkçe altyazının ve orijinal metnin yazı tipi, boyu, kalınlığı ve rengi ayrı ayrı, orijinalin üstte mi altta mı duracağı, arka plan rengi ve opaklığı, kenar çizgisi, hizalama ve cümle sayısı ayarlanır. Değişiklik şeritte anında görünür; altyazı çalışmıyorken örnek metin gösterilir.
- Arka plan opaklığı 0 ise yalnız yazı görünür. O zaman **Yazıya kenar çizgisi**ni açın, her zeminde okunur.
- **Kilitle** açıkken fare şeridi görmez, tıklamalar alttaki pencereye geçer. Taşımak için **Ayarlar…** penceresinden kilidi kaldırın.
- **Beyaz** kesin çeviri, **sarı** cümle bitmeden gösterilen ara çeviridir (renkler değiştirilebilir); cümle bitince düzelir. **Ara çeviriyi göster** kapalıysa her cümle bittikten sonra bir kez, beyaz yazılır. Ara çeviri NVIDIA ekran kartıyla çalışır.
- Sağ tık: görünüm ayarları, yazı boyu, orijinal metin, gizleme, durdurma.
- Ekranınızı paylaşırsanız şerit de görünür; yalnız pencere paylaşırsanız görünmez.

## Bilinmesi gerekenler {#sinirlar}

- **Masaüstüne kısayol oluştur** düğmesi masaüstüne kısayol koyar; güncellemeden sonra kısayol yeni sürümü açar.
- Mikrofon yalnız **Ses girişi** seçiliyken dinlenir.
- Aynı anda birkaç kişi konuşursa tanıma bozulur. Kimin konuştuğu gösterilmez.
- Türkçe konuşma tanınmaz; seçili dil İngilizce ya da Almanca olmalıdır.
- Metin siz **Metni kaydet**'e basmadıkça diske yazılmaz. Toplantı kaydı tutmak için katılımcıların izni gerekebilir.

## Sorun giderme {#sorun}

| Belirti | Çözüm |
|---|---|
| Seviye çubuğu oynamıyor | Yanlış ses çıkışı seçili. Teams'in ses ayarındaki hoparlörle aynısını seçin. |
| "Bilgisayar yetişemiyor" | Daha hafif bir kalite seçin, ekran kartını kullanan başka programları kapatın. |
| "Visual C++ paketi eksik" | Microsoft'un vc_redist.x64.exe paketini kurun. |
| Altyazı geç geliyor | **Ara çeviriyi göster**i açın; çeviri cümle bitmeden görünür. Kapalıyken cümlenin bitmesi beklenir. |
| Teknik kelimeler yanlış | O kelimeleri **Ayarlar…** penceresindeki Teknik terimler kutusuna ekleyin. |
| Çeviri anlamsız çıkıyor | **Konuşulan dil** yanlış seçili olabilir. |
| Yeni sürüm var mı? | Başlıktaki **Güncellemeleri denetle**ye basın. Program internete yalnız o zaman bakar. |

## Kullanılan açık kaynak bileşenler {#lisans}

whisper.cpp ve llama.cpp (MIT) · OpenAI Whisper modelleri (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0)
