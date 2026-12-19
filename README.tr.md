[English](README.md) · **Türkçe**

# pusula

[![CI](https://github.com/faraday208/pusula/actions/workflows/ci.yml/badge.svg)](https://github.com/faraday208/pusula/actions/workflows/ci.yml)

![samples/ içindeki örnekle kısa bir tur: bir Claude Code yapılandırmasının genel bakışı, satırında açılan kırık bağ, hızlı açıcı, ardından bir Obsidian kasasında geri bağlarıyla bir not](docs/screenshots/demo-tr.gif)

**AI ajan yapılandırmanı ve Markdown kasalarını tarayıcıda oku.** pusula küçük, yerel bir sunucu: `~/.claude` gibi
bir klasörü, bir Obsidian kasasını ya da herhangi bir Markdown klasörünü okunur, bağlantılı bir site olarak gösterir.
Hangi dosya hangisine bağlanıyor, ne kırık, ve Claude Code için her oturum ne yüklüyor, kaç token tutuyor.

Senin bilgisayarında çalışır ve yalnız okur. Dosyaların ve klasörlerin hakkında hiçbir şey bilgisayarından çıkmaz; attığı tek istek yeni sürüm denetimidir, istersen [kapatabilirsin](#güncelleme).

![Bir Claude Code yapılandırmasının genel bakışı: her oturum yüklenen token, katmanlar, kırık ve yetim bağlar](docs/screenshots/overview-tr.webp)

## Neler var

- **Dosya ağacı ve Markdown görünümü:** wikilink, callout, görev listesi, etiket ve gömülü notlarla.
- **Bağlar ve geri bağlar:** her dosya için, her bağın satırıyla.
- **`~/.claude` için:** her dosyanın ne zaman yüklendiği (her oturum, eşleşen dosya okununca, istenince, yalnız sen
  çağırınca) ve aşağı yukarı kaç token eklediği; her oturumun neden ağır başladığını görürsün. Memory notları
  frontmatter'daki `name` ile bağlanır.
- **Sağlık denetimi:** kırık bağlar, yetim dosyalar, henüz yazılmamış memory ya da not bağları, satırıyla
  frontmatter hataları.
- **Ne değişti:** genel bakış klasörü dünkü ve bir hafta önceki hâliyle karşılaştırır: her oturumun tokenı; eklenen,
  silinen, büyüyen ya da küçülen dosyalar; kırılan ve düzelen bağlar.
- **Obsidian kasaları için:** Obsidian'ın yaptığı gibi çözülen wikilink'ler, etiketler, giriş notu, son değişen ve
  en çok bağ alan notlar.
- **Canlı:** Claude (ya da sen) dosyaları düzenlerken sayfa kendiliğinden güncellenir.
- **Birden çok klasör:** kaynak listesi tut, aralarında geç; tarayıcıdan klasör seçiciyle ekle.
- İki dil (Türkçe, İngilizce), klavyeyle kullanılır, tablette ve telefonda çalışır.

![Bir kasa notu: etiketleri, özellikleri, geri bağları ve giden bağları](docs/screenshots/note-tr.webp)

## Hızlı başlangıç

### İndir ve çalıştır

Bilgisayarına uygun dosyayı [son sürümden](https://github.com/faraday208/pusula/releases/latest) al: Windows (x64),
Linux (x64 ya da Raspberry Pi gibi ARM64) veya Apple Silicon işlemcili Mac. Tek dosya, .NET içinde; kurulacak bir şey
yok.

```bash
mv pusula-*-linux-x64 pusula && chmod +x pusula   # Mac'te dosyanın sonu osx-arm64
./pusula ~/.claude                               # Claude Code yapılandırman
./pusula                                         # ya da kaynak listen
```

Windows'ta `pusula-…-win-x64.exe`'ye çift tıkla ya da bir terminalde aynı argümanlarla çalıştır. pusula
<http://localhost:5190> adresini tarayıcında açar; penceresini kapatınca (ya da Ctrl+C) durur. Çalışırken yeniden
başlatılırsa çalışanı açar, ama yalnız senin pusulan olduğunu kanıtlarsa (bkz. *Gizlilik ve güvenlik*); yoksa `--urls` ile "port
kullanımda" diye durur. 5190 portu doluysa pusula boş bir port kullanır ve bunu söyler; ikinci çift tık, çalışan pusula da çift tıkla (ya da komut satırında klasör verilmeden) başlatıldıysa yine onu
bulur; değilse yenisi başlar. Windows'ta bir hatadan sonra pencere, okuyabilesin diye Enter'a basana kadar açık kalır. `--urls` ile seçtiğin
port hiç değiştirilmez. `--no-browser` tarayıcıyı kapalı bırakır; SSH üzerinden ya da masaüstü olmayan bir Linux'ta
zaten açılmaz. Her sürüm dosyalarının SHA-256 özetlerini `SHA256SUMS.txt`'de verir.

Dosyalar henüz imzalı değil, bu yüzden ilk açılışta bir adım daha gerekir:

- **macOS** dosyayı denetleyemediğini söyler: Sistem Ayarları → Gizlilik ve Güvenlik'ten izin ver (**Yine de Aç**) ya
  da bir kez `xattr -d com.apple.quarantine pusula` çalıştır.
- **Windows** SmartScreen bilgisayarını koruduğunu söyler: **Ek bilgi** → **Yine de çalıştır**. Akıllı Uygulama
  Denetimi (Smart App Control) açıksa Windows imzasız hiçbir programı çalıştırmaz; orada WSL altında Linux dosyası çalışır.
- **Linux**'ta ICU (`libicu`) gerekir, çoğu sistemde kurulu. Yoksa pusula bunu söyler; kur ya da pusula'yı
  `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` ile başlat (klasör seçicide adlar o zaman kod sırasına göre dizilir).

### Kaynaktan

[.NET 10 SDK](https://dotnet.microsoft.com/download) gerekir.

```bash
git clone https://github.com/faraday208/pusula.git
cd pusula
dotnet run --project src/Pusula -- "$PWD/samples/claude" "$PWD/samples/vault"   # sentetik demoyla dene
dotnet run --project src/Pusula -- ~/.claude                                     # kendi yapılandırman
```

<http://localhost:5190> adresini aç. Klasörleri tam yolla ya da `~` ile ver: `dotnet run` sunucuyu `src/Pusula` içinde
başlatır, göreli yol orada aranır. `"$PWD/…"` bash, zsh ve PowerShell'de çalışır.

Aşağıdaki örnekler `pusula` ile yazıldı; kaynaktan çalıştırırken yerine `dotnet run --project src/Pusula --` yaz.

## Kaynaklar

Komut satırında klasör verilmezse pusula kaynak listesini kullanıcı ayar klasöründeki `sources.json`'dan okur
(Linux'ta `~/.config/pusula/`, Windows'ta `%APPDATA%\pusula\`; tam yolu **Kaynaklar** sayfası gösterir). Dosya
yoksa `~/.claude`'u gösterir; o da yoksa liste boş başlar ve klasörleri **Kaynaklar** sayfasından eklersin.

```json
{
  "sources": [
    { "name": "~/.claude", "path": "~/.claude" },
    { "name": "Notlar", "path": "~/Documents/notlar" }
  ]
}
```

Windows'ta yolu `/` ile (`C:/Users/sen/notlar`) ya da çift ters bölüyle (`C:\\Users\\sen\\notlar`) yaz: dosya JSON'dur ve tek
ters bölü bir kaçış dizisi başlatır.

- **Ekle ya da kaldır:** Kaynaklar sayfasında **Klasör seç…** diskte bulduğu Obsidian kasalarını ve içeriğinden
  tanıdığı bağlantılı not klasörlerini (`README.md` ya da `Home.md` gibi bir giriş notu, çoğunluğu Markdown olan
  dosyalar, notlar arasında wikilink'ler) listeler ve klasörlerde gezinmeni sağlar. Değişiklik `sources.json`'a
  yazılır; dosyayı elle düzenlemek de olur, yeniden başlatmak gerekmez.
- **Profil** kendiliğinden anlaşılır: `.obsidian/` içeren klasör Obsidian kasasıdır, Claude Code yapılandırma
  klasörü katmanları ve token'larıyla gösterilir, gerisi düz Markdown olarak. Claude Code klasörü `~/.claude` ise
  **global**, bir projenin `.claude` klasörüyse **proje** etiketi taşır.
- **Komut satırındaki klasörler** (`pusula <klasör> [<klasör>…]`, `--urls` gibi seçeneklerden önce) listenin yerine geçer.

## Uzaktan erişim

pusula çalıştığı bilgisayarın klasörlerini okur; başka bir cihaz yalnız ekrandır. **pusula'nın girişi (parolası)
yok:** adresine ulaşabilen herkes gösterdiği dosyaları okuyabilir. Varsayılanda yalnız `localhost`'u dinler.

| Yol | Nasıl | |
|---|---|---|
| Özel ağ ([Tailscale](https://tailscale.com) ya da benzeri) | `pusula --urls http://<tailscale-ip>:5190` | ✅ önerilen: şifreli, yalnız senin cihazların |
| SSH tüneli | `ssh -L 5190:localhost:5190 <kullanıcı>@<bilgisayar>`, sonra <http://localhost:5190> | ✅ |
| Ev ağı (LAN adresi) | `--urls http://<lan-ip>:5190` | ⚠️ yalnız güvendiğin ağda: şifresiz HTTP |
| İnternet (port yönlendirme, açık tüneller) | | ❌ yapma |

Kaynak eklemek, kaldırmak ve klasörlerde gezinmek yalnız pusula'nın çalıştığı bilgisayardan olur. Özel ağından da
açmak için `--Pusula:AllowRemoteEdit true` ile başlat. Başka siteler, ayar ne olursa olsun, kaynaklarını
değiştiremez ve klasörlerinde gezinemez; sunucu yalnız IP adreslerine, `localhost`'a, kendi makine adına ve `*.ts.net`'e cevap verir, başka adlar için
`--Pusula:AllowedHosts "ad1;ad2"`.

## Gizlilik ve güvenlik

- **Salt-okunur.** pusula gösterdiği klasörlere asla yazmaz. Yalnız kendi dosyalarını yazar: `sources.json` ve
  **Ne değişti** için her klasörün günde bir küçük özeti (dosya başına token ve kırık bağlar; 300 dosya için yaklaşık
  30 KB). Özet, klasörün genel bakışı o gün ilk açıldığında alınır. Özetler Linux ve macOS'ta `~/.local/state/pusula/`
  (`$XDG_STATE_HOME` tanımlıysa `$XDG_STATE_HOME/pusula/`), Windows'ta `%LOCALAPPDATA%\pusula\` içinde durur; bir
  haftalığı saklanır, klasörü silersen hepsi unutulur. Aynı klasörde `instance-key` durur: tarayıcıyı açan bir pusulanın yaptığı, yalnız
  senin okuyabildiğin rastgele bir anahtar; ikinci pusula, portu tutanın senin pusulan olduğunu bununla doğrular, sonra
  o sayfayı açar. Yanında `instance-address` o pusulanın açtığı adresi tutar (yalnız loopback adresi; o pusula durunca silinir, yalnız komut satırında klasör verilmeden başlatılan pusula yazar); ikinci pusula onu başka
  bir portta bile bulur, ama anahtarın kanıtı olmadan hiçbir adres açılmaz.
- **Yalnız `.md` dosyaları indekslenir ve sunulur**; `settings.json`, kimlik bilgileri ve öteki dosyalar sunucudan çıkmaz.
- **Not klasörlerini tanımak notlarının küçük bir kısmını okur.** `.obsidian/` klasörü olmayan bir not klasörünü ayırt
  etmek için **Klasör seç…** notlarından bazılarının (klasör başına en çok 20) ilk birkaç kilobaytını okur ve yalnız
  wikilink arar. Bu yalnızca bu bilgisayarda olur; okuduğundan hiçbir şey saklanmaz ya da bir yere gönderilmez.
- **Ağ konumlarına giden bağlar izlenmez.** Bir ağ yoluna (Windows'ta `\\sunucu\paylaşım` biçimi) giden sembolik bağ
  atlanır ve hiç açılmaz; böylece başkasının hazırladığı bir klasör pusula'yı bir sunucuya bağlanmaya zorlayamaz.
- **Yerel öncelikli.** Hesap yok, telemetri yok, pusula'nın çalışması için ağ gerekmez. Attığı tek istek yeni sürüm
  denetimidir; kapatabilirsin (bkz. [Güncelleme](#güncelleme)). JavaScript kütüphaneleri repoda.

## Sınırlar

- Token sayısı kaba bir tahmindir (karakter ÷ 4).
- Görseller, Mermaid diyagramları, Obsidian Bases, canvas ve dipnotlar henüz çizilmiyor; ham HTML metin olarak görünür.
- İndirilen dosyalar henüz imzalı değil: macOS ve Windows ilk açılıştan önce bir kez sorar (bkz. [Hızlı başlangıç](#hızlı-başlangıç)).

## Güncelleme

pusula [anlamsal sürümleme](https://semver.org) kullanır. Her sürüm bir etiket (`v0.1.0`), [CHANGELOG.md](CHANGELOG.md)'de
bir kayıt ve [Releases](https://github.com/faraday208/pusula/releases) altında bir sayfa alır.

- **Yeni sürümden haberdar olmak için:** GitHub'da **Watch → Custom → Releases** seç.
- **Güncellemek için:** yeni dosyayı indir (ya da kaynakta `git pull`), sonra pusula'yı yeniden başlat.
- **Hangi sürümü çalıştırıyorum?** Kaynaklar sayfasının en altında yazar; `pusula --version` da yazdırır.

**Yeni sürüm denetimi.** İndirdiğin pusula açılırken, sonra da çalıştığı sürece günde bir kez GitHub'a (`api.github.com`)
son sürümünü sorar ve daha yeni bir sürüm çıkmışsa bunu gösterir: üst çubukta bir bağ, Kaynaklar sayfasının altında bir
satır ve terminalde bir satır. pusula'nın attığı tek istek budur; hiçbir şey indirilmez ya da kurulmaz. Dosyaların ve
klasörlerin hakkında hiçbir şey gönderilmez; GitHub IP adresini ve pusula sürümünü (`User-Agent` içinde, `pusula/0.3.0`
gibi) görür. Kapatmak için pusula'yı `--Pusula:CheckForUpdates false` ile başlat. `dotnet run` ile başlatınca da kapalıdır;
açmak için `--Pusula:CheckForUpdates true` ver.

## Geliştirme

```bash
dotnet build pusula.slnx
dotnet test --solution pusula.slnx                                                  # .NET testleri
node --disable-warning=MODULE_TYPELESS_PACKAGE_JSON --test "tests/web/*.test.mjs"   # arayüz testleri
```

- `src/Pusula`: tek ASP.NET Core projesi (minimal API): sunucu klasörleri indeksler ve JSON döner; `src/Pusula/wwwroot`
  altındaki arayüz düz HTML, CSS ve JavaScript, derleme adımı yok. API tanımı: `/openapi/v1.json`.
- Testler yalnız sentetik veri kullanır. Katkıcılar ve onların yapay zekâ ajanları için kurallar `CLAUDE.md`'de.

## Katkı

pusula küçük ve seçici bir proje: her özellik gerçek bir kullanıma dayanır. Hata bildirimleri, düzeltmeler ve fikirler
memnuniyetle karşılanır. Küçük bir düzeltmeyi doğrudan gönderebilirsin; daha büyük her şey için, emek harcamadan önce
anlaşabilmek adına bir issue aç.

- [CONTRIBUTING.md](CONTRIBUTING.md): nasıl derlenir, test edilir ve değişiklik gönderilir (İngilizce)
- [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md): birbirimize nasıl davranırız (İngilizce)
- [SECURITY.md](SECURITY.md): güvenlik açığı nasıl özel olarak bildirilir; issue'ya yazma (İngilizce)

## Lisans

[Apache-2.0](LICENSE)
