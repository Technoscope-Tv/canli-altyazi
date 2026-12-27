# Technoscope Canlı Altyazı · Kullanım kılavuzu {#baslangic}

Windows 10 / 11 (64 bit) · by Kamil Özgen · Technoscope

![Ana ekran](../ekran/altyazi-tr-koyu.png)

## Ne işe yarar? {#ne}

Bilgisayardan çıkan sesi dinler, konuşmayı tanır ve ekrandaki şeritte **seçtiğiniz dilde altyazı** olarak gösterir. En çok İngilizce ve Almancadan Türkçeye çeviri için hazırlanmıştır; başka diller de seçilebilir. Kaynağın ne olduğu fark etmez: Teams, Zoom, YouTube, video dosyası.

**Ses tanıma ve çeviri bu bilgisayarda yapılır.** Ses ve metin hiçbir yere gönderilmez. İnternet yalnızca model dosyalarını bir kez indirmek için gerekir. Program ve modeller ücretsizdir. İsterseniz çeviriyi internetteki bir hizmete yaptırabilirsiniz: [İnternetli çeviri](#internet).

> Otomatik çeviri hata yapabilir. Sayı, tarih ve sözleşme gibi önemli konularda orijinaline bakın; "Orijinal metni de göster" bunun içindir.

## Hızlı başlangıç {#hizli}

1. Exe'yi en az 10 GB boş yeri olan bir klasöre koyun ve çalıştırın.
2. **Genel** sekmesinde **Çeviri kalitesi**'ni seçin, **İndir**'e basın. Bu yalnızca bir kez yapılır; yarıda kesilirse kaldığı yerden sürer.
3. **Altyazı** sekmesinde ses kaynağını ve dilleri seçin, **Altyazıyı başlat**'a basın. Modellerin yüklenmesi biraz sürer, sonra altyazı şeridi açılır.
4. Toplantıyı ya da videoyu açın.

> Windows "bilinmeyen yayıncı" uyarısı verirse: **Ek bilgi → Yine de çalıştır**.

## Başka bilgisayara taşıma {#tasima}

Bütün dosyalar exe'nin yanındaki **Dosyalar** klasöründedir. Exe'yi ve bu klasörü birlikte USB diske kopyalayın; diğer bilgisayarda indirme gerekmez. Diskin exFAT ya da NTFS olması gerekir (FAT32 4 GB'tan büyük dosya almaz).

Şirket bilgisayarında kullanmadan önce IT biriminin iznini alın.

## Altyazı sekmesi {#ayarlar}

| Ayar | Anlamı |
|---|---|
| Ses çıkışı | Dinlenecek hoparlör / kulaklık. Varsayılanda kalırsa kulaklık takıldığında kendiliğinden geçer. Teams başka bir çıkış kullanıyorsa onu seçin. Tek bir programı dinlemek için listeden örneğin **Yalnız Firefox**u seçin; program listede yoksa önce o programda ses çalın (Windows 10 2004 ve sonrası). |
| Ses girişi | Mikrofon ya da line-in. Neyin çevrileceğini soldaki yuvarlakla seçersiniz: ya **Ses çıkışı** ya **Ses girişi**. İkisi birden dinlenmez. |
| Konuşulan dil | Konuşmanın dili. Yanlış dil seçiliyse çeviri bozuk çıkar. Program dili kendisi değiştirmez; başka bir dil duyarsa şeritte birkaç saniye ve ana pencerede uyarır. |
| Altyazı dili | Altyazının yazılacağı dil. Konuşulan dille aynıysa çeviri yapılmaz, konuşma olduğu gibi yazılır. |
| Şeritteki yazı | **Yalnız şu anki cümle:** konuşma sürerken yazılır, cümle bitince aynı yerde düzelir; en hızlısı budur. Yeni cümle başlayınca önceki, okunabilsin diye birkaç saniye üstünde kalır (süresi **Görünüm** sekmesinde: **Önceki cümle kalsın**). **Yalnız biten cümleler:** çeviri cümle bitince bir kez yazılır, daha geç gelir. **Biten cümleler + ara çeviri:** biten cümlelerin altında süren cümle de yazılır. |
| Orijinal metni de göster | Konuşulan dildeki metni çevirinin yanına ekler. |

Kaynak ve diller altyazı çalışırken de değiştirilebilir.

### Diğer diller

Listelerde İngilizce, Almanca ve Türkçe hep durur. Başka bir dil için **Diğer diller…**i seçip yazmaya başlayın; her harfte liste daralır. En son seçtiğiniz diğer dil listede kalır.

Yanında **denenmedi** yazan diller modellerin tanıdığı ama bu programla denenmemiş dillerdir. Çalışır, fakat sonucun ne kadar iyi olduğuna bakmak gerekir.

## Görünüm sekmesi {#gorunum}

- **Çeviri**, **Ara çeviri** ve **Orijinal metin** ayrı ayrı ayarlanır: yazı tipi, boy, kalın, renk, kenar çizgisi, hizalama. Orijinal metin çevirinin üstünde ya da altında durabilir.
- Şerit saydamdır, ekranda yalnız yazı görünür. Arka plan isterseniz **Opaklık**ı artırın; yalnız yazının arkasını kaplar.
- Şeridi taşımak için yazıdan tutup sürükleyin. Boyutunu değiştirmek için bu sekmeyi açın, şeridin kenarından çekin.
- Arka plan, opaklık, en çok cümle ve sessizlikte silme süresi şeridin tamamı içindir.
- **Hazır görünüm** düğmeleri renkleri ve arka planı tek basışta değiştirir.
- Altyazı çalışırken her değişiklik yazıda hemen görünür.

## Ayarları saklama {#kayit}

Program her zaman en son ayarlarla açılır. Farklı işler için ayrı ayarlar saklamak isterseniz:

1. Ayarları yapın, sağ üstteki **Sakla…**ya basıp bir ad verin (ör. Teams toplantısı).
2. Sonra listeden o adı seçince bütün ayarlar geri gelir.
3. Bir şeyi değiştirirseniz adın yanında **değişti** yazar. **Güncelle** değişikliği o kayda yazar.
4. **⋯** düğmesiyle kaydı yeniden adlandırabilir ya da silebilirsiniz.

Güncelle'ye basmadan programı kapatır ya da başka bir kayda geçerseniz program sorar. Şeridi taşımak değişiklik sayılmaz.

## Genel sekmesi {#genel}

| Ayar | Anlamı |
|---|---|
| Çeviri kalitesi | Dengeli: 8 GB ekran kartı, vMix gibi programlar açıkken de çalışır. Orta: yine 8 GB, ama ekran kartını kullanan başka program (ör. vMix) kapalıyken; daha iyi çevirir, daha yavaştır. Yüksek: 12 GB ve üstü. Ekran kartı yok: yalnız işlemci, belirgin gecikme olur. |
| Model dosyaları | **Dosyaları denetle** inmiş dosyaların sağlam olup olmadığına bakar; internet gerekmez. Bozuk ya da eksik dosya varsa **İndir** yalnız onu indirir. |
| Teknik terimler | Virgülle ayrılmış liste; hem doğru duyulmasını hem doğru yazılmasını sağlar. `Kreuzschiene=router` yazarsanız çeviride router kullanılır. |
| Masaüstü | Masaüstüne kısayol koyar; güncellemeden sonra kısayol yeni sürümü açar. |

## İnternetli çeviri {#internet}

Çeviri normalde bu bilgisayarda yapılır. Daha iyi bir çeviri için **Genel** sekmesindeki **Çeviri nerede** listesinden **DeepL** ya da **Google Gemini** seçilebilir.

1. Listeden hizmeti seçin, **Anahtar al**'a basıp kendi hesabınızla bir API anahtarı oluşturun.
2. Anahtarı kutuya yapıştırın ve **Dene**'ye basın. Çevrilen örnek cümle görünürse çalışıyor demektir.

- **Ne gönderilir:** konuşmanın bu bilgisayarda tanınan metni ve önceki birkaç cümle. Gemini'de teknik terimler de gider. Ses gönderilmez.
- **Gizli toplantılarda kullanmayın.** Teams için **Bu bilgisayarda**, YouTube için internetli olan ayrı birer ayar kaydı yapın. İnternetli çeviri açıkken ana sekmede hizmetin adı yazar.
- **Ücret ve sınır:** hizmetlerin ücretsiz hakkı sınırlıdır ve değişebilir; kendi sayfalarından bakın. Google, ücretsiz kullanımda gönderilen metni ürünlerini geliştirmek için kullanabilir.
- **Kalan hak:** aynı bölümde yazar. DeepL kalan karakteri bildirir. Google kalan hakkı programlara bildirmez; bu yüzden Gemini için yalnız bugün bu programdan gönderilen istek sayısı ve Google'ın kendi sayfasına giden bir bağlantı görünür.
- **Bağlantı koparsa, sınır aşılırsa ya da hak biterse** çeviri bu bilgisayardaki modelle sürer. Bu yüzden model dosyaları yine gerekir.
- **Ara çeviri** her zaman bu bilgisayarda yapılır; yalnız biten cümleler gönderilir.
- Anahtar Windows hesabınıza bağlı şifreyle saklanır. Ayar kayıtlarına yazılmaz, başka bilgisayara taşınmaz.

## Altyazı şeridi {#serit}

- Fareyle tutup taşıyın, kenarından boyutlandırın; yeri hatırlanır. **Alta yerleştir** ve **Üste yerleştir** ekranın kenarına koyar.
- **Ekranda göster** kapalıysa şerit çıkmaz; çeviri yalnız ana penceredeki metin kutusuna yazılır.
- **Yalnız video görünürken göster** açıkken, tarayıcıda başka sekmeye geçince ya da videonun önüne pencere gelince altyazı gizlenir, dönünce geri gelir. Altyazıyı başlattığınızda açık olan sekme her zaman izlenen sayılır.
- Opaklık 0 ise yalnız yazı görünür. O zaman **Kenar çizgisi** açık kalsın, her zeminde okunur.
- **Kilitle** açıkken fare şeridi görmez, tıklamalar alttaki pencereye geçer. Taşımak için Görünüm sekmesinden kilidi kaldırın.
- **Ara çeviri** cümle bitmeden gösterilir (ilk ayarda sarı), cümle bitince kesin çeviriye döner. Kapalıysa her cümle bittikten sonra bir kez yazılır. Ara çeviri NVIDIA ekran kartıyla çalışır.
- Sağ tık: görünüm ayarları, yazı boyu, orijinal metin, gizleme, durdurma.
- Ekranınızı paylaşırsanız şerit de görünür; yalnız pencere paylaşırsanız görünmez.

## Videoyu takip et {#takip}

Görünüm sekmesindeki **Videoyu takip et** açıkken şerit, tarayıcıdaki videonun altına yerleşir, pencereyle birlikte taşınır; yazı da videonun genişliğine göre büyür ve küçülür. Ayarladığınız yazı boyu 1280 piksel genişliğindeki video içindir.

- **Videonun hemen altında** ya da **Videonun içinde, altta** seçilebilir. Tam ekranda altta yer olmadığı için şerit videonun içine geçer.
- Videonun içindeyken şerit, ileri sarma çubuğu açıkta kalsın diye alttan biraz yukarıda durur. Daha yukarı ya da aşağı almak için yazıdan tutup sürükleyin; yeri hatırlanır. **Kilitle** açıkken sürüklenemez.
- YouTube ve tarayıcının kendi oynatma düğmelerini kullanan videolar bulunur. Bazı sitelerin videosunun yeri öğrenilemez; o zaman şerit pencerenin altına yerleşir.
- En öndeki tarayıcı ya da video programı izlenir. Ses kaynağı **Yalnız Firefox** gibi tek bir programsa yalnız onun penceresi izlenir.
- Ekran görüntüsü alınmaz; yer Windows'un erişilebilirlik arayüzünden öğrenilir.
- Kapatınca şerit elle koyduğunuz yere döner.

## Tarayıcı {#video}

Altyazı sekmesindeki **Tarayıcı…** düğmesi programın kendi tarayıcısını açar. YouTube'a girip videoyu orada izlersiniz; bilgisayarınızdaki bir videoyu da açabilirsiniz. Program videonun ikinci bir kopyasını önden ve sessizce dinler, altyazıyı önceden hazırlar. Yazı **tam sözün söylendiği anda** çıkar ve sonradan değişmez.

1. Konuşulan dili ve altyazı dilini seçin, **Tarayıcı…** düğmesine basın.
2. YouTube'da videoyu açın, adres kutusuna adresini yapıştırın ya da aranacak sözü yazıp Enter'a basın. Bilgisayardaki video için **Dosya…** düğmesini kullanın.
3. Video birkaç saniye bekler, altyazı hazır olunca kendiliğinden başlar. Başka yere atlayınca da kısa bir süre bekler.

- **Ses çıkışı seçmeniz gerekmez.** Ses doğrudan bu tarayıcıdan alınır; Firefox ya da başka bir tarayıcı kullanılmaz.
- Altyazı kendiliğinden videoya oturur. **Görünüm** sekmesinden **Videonun hemen altında** ya da **Videonun içinde, altta** seçin.
- **Canlı yayında, Teams ve Zoom'da olmaz**, çünkü ilerisi dinlenemez. Bunlar için altyazıyı ana pencereden başlatın.
- Netflix gibi korumalı sitelerin sesi alınamayabilir.
- Pencere açıkken internete girilir ve video iki kez indirilir. Tanıma ve çeviri yine bilgisayarınızda yapılır.
- Pencereyi kapatınca altyazı da durur.

## Kelime anlamı {#kelime}

Dil öğrenenler için: **Orijinal metni de göster** açıkken fareyi orijinal metindeki bir kelimenin üstünde durdurun. Küçük bir kutuda kelimenin **o cümledeki** anlamı ve sözlükteki hâli çıkar (isimde artikel ve çoğul, fiilde mastar).

- Kutu cümlenin üstünde açılır, çeviriyi kapatmaz.
- Almanca metinde sayılar okunduğu gibi yazılır: "11 Quadratmeter" yerine "elf Quadratmeter". Rakamla görmek için **Görünüm** sekmesindeki **Almanca sayılar yazıyla** kutusunun işaretini kaldırın. "ST 2110" gibi teknik adlar olduğu gibi kalır.
- Fare yazının üstündeyken altyazı değişmez. Programın tarayıcısında video da durur, fareyi çekince sürer.
- Anlamı bilgisayarınızdaki çeviri modeli verir, internet gerekmez. Ara sıra yanılabilir.

## Klavye kısayolları {#kisayol}

**Kısayollar** sekmesinde bir kutuya tıklayıp tuşlara basın (ör. Ctrl + Alt + S). Kısayollar başka bir programdayken de çalışır. **Sil** tuşu kutuyu boşaltır. "Başka bir program kullanıyor" yazarsa başka bir tuş seçin.

## Stream Deck {#streamdeck}

Elgato'nun Stream Deck programı (6.4 ya da yenisi) gerekir.

1. **Kısayollar** sekmesinde **Stream Deck eklentisini kur**a basın.
2. Açılan Stream Deck penceresinde kurulumu onaylayın.
3. Stream Deck'te **Technoscope Live Subtitles** başlığındaki tuşları istediğiniz yere sürükleyin.

> Stream Deck programında Türkçe olmadığı için tuşların listedeki adları İngilizce ya da Almancadır. Tuşların üzerindeki yazılar programın dilindedir.

Yukarıdaki işlerin hepsi için birer tuş vardır. **Spoken Language** (konuşulan dil), **Subtitle Language** (altyazı dili) ve **Saved Settings** (kayıtlı ayar) tuşlarında hangisinin seçileceği tuşun ayarından belirlenir. Tuşlar o anki durumu gösterir. Program kapalıyken **Start / Stop** tuşu programı açar ve altyazıyı başlatır.

**Stream Deck +** encoder'ları için dört işlev vardır: **Text Size** (çevirince yazı büyür ya da küçülür, basınca şerit gizlenir), **Spoken Language** ve **Subtitle Language** (çevirince dil değişir, basınca altyazı başlar ya da durur) ve **Where to Translate** (çevirince internetsiz, DeepL ya da Google Gemini seçilir; ekranda bağlı olup olmadığı yazar, basınca yeniden bağlanır, anahtar girilmemişse pencere açılır). DeepL'de kalan karakter, Gemini'de bugün gönderilen istek sayısı görünür.

Eklenti programla yalnız bu bilgisayarın içinde konuşur.

## Bilinmesi gerekenler {#sinirlar}

- Mikrofon yalnız **Ses girişi** seçiliyken dinlenir.
- Aynı anda birkaç kişi konuşursa tanıma bozulur. Kimin konuştuğu gösterilmez.
- Dil kendiliğinden algılanmaz; konuşulan dili siz seçersiniz.
- Metin siz **Metni kaydet**'e basmadıkça diske yazılmaz. Toplantı kaydı tutmak için katılımcıların izni gerekebilir.

## Sorun giderme {#sorun}

| Belirti | Çözüm |
|---|---|
| Seviye çubuğu oynamıyor | Yanlış ses çıkışı seçili. Teams'in ses ayarındaki hoparlörle aynısını seçin. |
| "Bilgisayar yetişemiyor" | Daha hafif bir kalite seçin, ekran kartını kullanan başka programları kapatın. |
| "Visual C++ paketi eksik" | Microsoft'un vc_redist.x64.exe paketini kurun. |
| Altyazı geç geliyor | Altyazı sekmesinde **Yalnız şu anki cümle**yi seçin; çeviri cümle bitmeden görünür. **Yalnız biten cümleler** seçiliyken cümlenin bitmesi beklenir; uzun cümleler virgül gibi yerlerden bölünür. |
| Teknik kelimeler yanlış | O kelimeleri **Genel** sekmesindeki Teknik terimler kutusuna ekleyin. |
| Çeviri anlamsız çıkıyor | **Konuşulan dil** yanlış seçili olabilir. Dil doğruysa [internetli çeviri](#internet)yi deneyin. |
| Program başlamıyor, model hatası veriyor | **Genel** sekmesinde **Dosyaları denetle**ye basın. |
| Şerit videonun altına gelmiyor | Tarayıcı penceresini öne getirip birkaç saniye bekleyin. Video bulunamazsa şerit pencerenin altında kalır; **Videoyu takip et**i kapatıp elle yerleştirebilirsiniz. |
| Stream Deck tuşu gri | Program kapalı. **Start / Stop** tuşuna basın ya da programı açın. |
| Yeni sürüm var mı? | Başlıktaki **Güncellemeleri denetle**ye basın. Program yeni sürüme yalnız o zaman bakar. |

## Kullanılan açık kaynak bileşenler {#lisans}

whisper.cpp ve llama.cpp (MIT) · OpenAI Whisper modelleri (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0) · Microsoft WebView2 (BSD)

Microsoft WebView2: Copyright (C) Microsoft Corporation. All rights reserved. Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met: · Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer. · Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution. · The name of Microsoft Corporation, or the names of its contributors may not be used to endorse or promote products derived from this software without specific prior written permission. THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
