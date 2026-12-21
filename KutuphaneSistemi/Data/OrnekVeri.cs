using System.Globalization;
using Dapper;

namespace KutuphaneSistemi.Data;

public static class OrnekVeri
{
    private record KitapTohum(string Baslik, string Yazar, string Tur, string Yayinevi, int Yil, int Adet, string Ozet);

    private record UyeTohum(string Tip, string Ad, string Soyad, string No, string BolumBirim, string[] SevdigiTurler);

    private static readonly KitapTohum[] Kitaplar =
    {
        new("Kürk Mantolu Madonna", "Sabahattin Ali", "Roman", "Yapı Kredi Yayınları", 1943, 4,
            "Ankara'da sıradan bir memur olan Raif Efendi'nin Berlin'de bir ressama duyduğu derin ve hüzünlü aşkı anlatan, yalnızlık ve iletişimsizlik üzerine klasik bir roman."),
        new("Tutunamayanlar", "Oğuz Atay", "Roman", "İletişim Yayınları", 1972, 2,
            "İntihar eden arkadaşı Selim'in hayatını araştıran Turgut'un gözünden, topluma uyum sağlayamayan aydın insanın yalnızlığını ironiyle işleyen modern Türk romanı."),
        new("İnce Memed", "Yaşar Kemal", "Roman", "Yapı Kredi Yayınları", 1955, 3,
            "Çukurova'da ağanın zulmüne başkaldırıp dağa çıkan genç Memed'in eşkıyalık ve adalet mücadelesini anlatan destansı köy romanı."),
        new("Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi Tanpınar", "Roman", "Dergâh Yayınları", 1961, 2,
            "Hayri İrdal'ın kurulan absürt bir enstitü etrafında geçen hayatı üzerinden doğu ile batı, gelenek ile modernleşme arasındaki çatışmayı hicveden roman."),
        new("Suç ve Ceza", "Fyodor Dostoyevski", "Roman", "İş Bankası Kültür Yayınları", 1866, 3,
            "Yoksul öğrenci Raskolnikov'un işlediği cinayetin ardından yaşadığı vicdan azabını, suçluluk ve ahlak sorgulamasını derin bir psikolojiyle anlatan klasik."),
        new("Savaş ve Barış", "Lev Tolstoy", "Roman", "İş Bankası Kültür Yayınları", 1869, 2,
            "Napolyon savaşları döneminde Rus aristokrat ailelerinin aşk, savaş, kayıp ve barış arayışını büyük bir tarih panoraması içinde anlatan dev klasik roman."),
        new("Sefiller", "Victor Hugo", "Roman", "İş Bankası Kültür Yayınları", 1862, 3,
            "Bir somun ekmek yüzünden yıllarca hapis yatan Jean Valjean'ın yeni bir hayat kurma çabasını, adalet, merhamet ve yoksulluk temalarıyla işleyen klasik."),
        new("Simyacı", "Paulo Coelho", "Roman", "Can Yayınları", 1988, 4,
            "Endülüslü çoban Santiago'nun rüyasında gördüğü hazineyi bulmak için çöle uzanan yolculuğunu anlatan, kişisel efsane ve kader üzerine felsefi bir roman."),
        new("Yüzyıllık Yalnızlık", "Gabriel García Márquez", "Roman", "Can Yayınları", 1967, 2,
            "Macondo kasabasını kuran Buendía ailesinin yedi kuşağını büyülü gerçekçilikle anlatan, yalnızlık ve tekrar eden tarih üzerine bir roman."),
        new("Beyaz Gemi", "Cengiz Aytmatov", "Roman", "Ötüken Neşriyat", 1970, 2,
            "Kırgız dağlarında dedesiyle yaşayan yalnız bir çocuğun masallar ve hayaller ile sert gerçeklik arasında kalışını anlatan dokunaklı roman."),
        new("Aylak Adam", "Yusuf Atılgan", "Roman", "Yapı Kredi Yayınları", 1959, 2,
            "İstanbul sokaklarında amaçsızca dolaşarak gerçek aşkı arayan C.'nin yabancılaşmasını ve yalnızlığını anlatan modern Türk romanı."),
        new("Kuyucaklı Yusuf", "Sabahattin Ali", "Roman", "Yapı Kredi Yayınları", 1937, 2,
            "Ailesini kaybedip bir kaymakamın yanında büyüyen Yusuf'un Muazzez'e olan aşkını ve taşra kasabasındaki haksızlıklara karşı mücadelesini anlatan roman."),
        new("Bülbülü Öldürmek", "Harper Lee", "Roman", "Sel Yayıncılık", 1960, 3,
            "Amerika'nın güneyinde bir çocuğun gözünden ırkçılık, adalet ve vicdan üzerine, haksız yere suçlanan bir adamı savunan avukat babayı anlatan roman."),
        new("Fareler ve İnsanlar", "John Steinbeck", "Roman", "Sel Yayıncılık", 1937, 3,
            "Büyük Buhran yıllarında kendi topraklarına sahip olmayı hayal eden iki gezici tarım işçisinin dostluğunu ve trajik sonunu anlatan kısa roman."),
        new("Dönüşüm", "Franz Kafka", "Roman", "İş Bankası Kültür Yayınları", 1915, 4,
            "Bir sabah dev bir böceğe dönüşmüş olarak uyanan Gregor Samsa'nın ailesi tarafından dışlanmasını anlatan, yabancılaşma üzerine kısa ve etkileyici bir roman."),
        new("Küçük Prens", "Antoine de Saint-Exupéry", "Çocuk", "Can Çocuk Yayınları", 1943, 4,
            "Çölde kalan bir pilotun başka bir gezegenden gelen küçük prensle dostluğunu anlatan, sevgi, dostluk ve büyüklerin dünyası üzerine felsefi bir masal."),
        new("1984", "George Orwell", "Bilim Kurgu", "Can Yayınları", 1949, 4,
            "Her şeyi gören Büyük Birader'in yönettiği totaliter bir devlette gözetim, propaganda ve düşünce kontrolüne başkaldıran Winston'ın distopik hikâyesi."),
        new("Cesur Yeni Dünya", "Aldous Huxley", "Bilim Kurgu", "İthaki Yayınları", 1932, 3,
            "İnsanların laboratuvarda üretilip mutluluk hapıyla kontrol edildiği gelecekte bireysellik ve özgürlüğü sorgulayan distopik bilim kurgu romanı."),
        new("Dune", "Frank Herbert", "Bilim Kurgu", "İthaki Yayınları", 1965, 3,
            "Çöl gezegeni Arrakis'te değerli baharat için süren güç savaşını, Paul Atreides'in kaderini, ekoloji ve siyaseti anlatan epik uzay bilim kurgusu."),
        new("Vakıf", "Isaac Asimov", "Bilim Kurgu", "İthaki Yayınları", 1951, 3,
            "Galaktik İmparatorluğun çöküşünü matematikle öngören Hari Seldon'ın insanlığın geleceğini kurtarmak için kurduğu vakfı anlatan uzay bilim kurgusu."),
        new("Fahrenheit 451", "Ray Bradbury", "Bilim Kurgu", "İthaki Yayınları", 1953, 3,
            "Kitapların yasak olduğu ve itfaiyecilerin kitap yaktığı gelecekte, okumanın ve düşünmenin değerini keşfeden bir itfaiyecinin distopik hikâyesi."),
        new("Marslı", "Andy Weir", "Bilim Kurgu", "İthaki Yayınları", 2011, 2,
            "Mars'ta yanlışlıkla tek başına bırakılan bir astronotun bilim, mühendislik ve mizahla hayatta kalma mücadelesini anlatan uzay romanı."),
        new("Hobbit", "J. R. R. Tolkien", "Fantastik", "İthaki Yayınları", 1937, 3,
            "Bilbo Baggins'in büyücü Gandalf ve cücelerle birlikte ejderhanın koruduğu hazineye doğru çıktığı macera dolu fantastik yolculuk."),
        new("Yüzüklerin Efendisi: Yüzük Kardeşliği", "J. R. R. Tolkien", "Fantastik", "Metis Yayınları", 1954, 2,
            "Frodo ve yol arkadaşlarının Orta Dünya'yı karanlıktan kurtarmak için tek yüzüğü yok etme görevine çıktığı epik fantastik serinin ilk kitabı."),
        new("Rüzgârın Adı", "Patrick Rothfuss", "Fantastik", "İthaki Yayınları", 2007, 2,
            "Efsanevi büyücü Kvothe'nin yetim çocukluğundan büyü okuluna uzanan hayatını kendi ağzından anlattığı fantastik roman."),
        new("Harry Potter ve Felsefe Taşı", "J. K. Rowling", "Fantastik", "Yapı Kredi Yayınları", 1997, 4,
            "Büyücü olduğunu on bir yaşında öğrenen Harry'nin Hogwarts büyü okulundaki ilk yılını, dostluk ve cesaret dolu maceralarını anlatan fantastik roman."),
        new("Doğu Ekspresinde Cinayet", "Agatha Christie", "Polisiye", "Altın Kitaplar", 1934, 3,
            "Karda mahsur kalan Doğu Ekspresi'nde işlenen bir cinayeti dedektif Hercule Poirot'nun yolcular arasında çözmeye çalıştığı klasik polisiye."),
        new("Ve Sonra Hiç Kimse Kalmadı", "Agatha Christie", "Polisiye", "Altın Kitaplar", 1939, 2,
            "Issız bir adaya davet edilen on kişinin bir tekerlemeye göre birer birer öldürüldüğü, gerilim dolu gizem ve cinayet romanı."),
        new("Baskervillerin Köpeği", "Arthur Conan Doyle", "Polisiye", "İş Bankası Kültür Yayınları", 1902, 2,
            "Sherlock Holmes ve Dr. Watson'ın bir aileyi lanetlediği söylenen esrarengiz köpeğin ardındaki gizemi bataklıklarda çözdüğü dedektif romanı."),
        new("Gülün Adı", "Umberto Eco", "Polisiye", "Can Yayınları", 1980, 2,
            "Orta çağda bir manastırda işlenen gizemli cinayetleri keşiş William'ın araştırdığı, tarih, felsefe ve kütüphane sırlarıyla örülü polisiye roman."),
        new("Nutuk", "Mustafa Kemal Atatürk", "Tarih", "İş Bankası Kültür Yayınları", 1927, 4,
            "Kurtuluş Savaşı'nın başlangıcından Cumhuriyet'in kuruluşuna kadar yaşanan olayları Atatürk'ün kendi anlatımıyla aktaran tarihi belge ve söylev."),
        new("Sapiens", "Yuval Noah Harari", "Tarih", "Kolektif Kitap", 2011, 3,
            "İnsan türünün avcı toplayıcılıktan tarım devrimine, imparatorluklardan bilim devrimine uzanan tarihini sorgulayan popüler tarih kitabı."),
        new("Tüfek, Mikrop ve Çelik", "Jared Diamond", "Tarih", "Pegasus Yayınları", 1997, 2,
            "Bazı toplumların neden diğerlerini fethettiğini coğrafya, tarım, hastalık ve teknoloji üzerinden açıklayan insanlık tarihi incelemesi."),
        new("Osmanlı İmparatorluğu Klasik Çağ", "Halil İnalcık", "Tarih", "Yapı Kredi Yayınları", 1973, 2,
            "Osmanlı Devleti'nin kuruluşundan yükselişine kadar siyasi, askeri, ekonomik ve toplumsal yapısını anlatan temel tarih eseri."),
        new("Şu Çılgın Türkler", "Turgut Özakman", "Tarih", "Bilgi Yayınevi", 2005, 3,
            "Kurtuluş Savaşı'nı Sakarya ve Büyük Taarruz gibi cephelerdeki kahramanlık hikâyeleriyle belgesel bir dille anlatan tarihi anlatı."),
        new("Kozmos", "Carl Sagan", "Bilim", "Altın Kitaplar", 1980, 2,
            "Evrenin, yıldızların, gezegenlerin ve yaşamın kökenini bilim tarihiyle birlikte merak uyandıran bir dille anlatan popüler astronomi kitabı."),
        new("Zamanın Kısa Tarihi", "Stephen Hawking", "Bilim", "Alfa Yayınları", 1988, 3,
            "Büyük patlama, kara delikler, uzay ve zaman kavramlarını fizik bilmeyen okur için anlaşılır biçimde açıklayan kozmoloji kitabı."),
        new("Gen Bencildir", "Richard Dawkins", "Bilim", "Kuraldışı Yayınları", 1976, 2,
            "Evrimi genlerin bakış açısından ele alan, doğal seçilim, biyoloji ve canlı davranışlarını açıklayan bilim kitabı."),
        new("Temiz Kod", "Robert C. Martin", "Bilim", "Kodlab Yayınları", 2008, 3,
            "Okunabilir, sürdürülebilir ve test edilebilir yazılım yazmanın ilkelerini örneklerle anlatan, yazılım mühendisliği ve programlama kitabı."),
        new("Hemen Her Şeyin Kısa Tarihi", "Bill Bryson", "Bilim", "Boğaziçi Yayınları", 2003, 2,
            "Evrenin oluşumundan atomlara, dünyanın yaşından insanın ortaya çıkışına kadar bilimin büyük sorularını esprili bir dille anlatan kitap."),
        new("Sofie'nin Dünyası", "Jostein Gaarder", "Felsefe", "Pan Yayıncılık", 1991, 3,
            "On dört yaşındaki Sofie'nin gizemli mektuplar aracılığıyla antik çağdan günümüze felsefe tarihini öğrendiği roman biçiminde felsefi yolculuk."),
        new("Devlet", "Platon", "Felsefe", "İş Bankası Kültür Yayınları", 2006, 2,
            "Sokrates'in diyalogları üzerinden adalet, ideal devlet, eğitim ve mağara alegorisini tartışan antik çağ felsefesinin temel eseri."),
        new("Böyle Buyurdu Zerdüşt", "Friedrich Nietzsche", "Felsefe", "İş Bankası Kültür Yayınları", 1883, 2,
            "Zerdüşt'ün öğretileri aracılığıyla üstinsan, değerlerin yeniden değerlendirilmesi ve bengi dönüş düşüncelerini işleyen felsefi eser."),
        new("Sisifos Söyleni", "Albert Camus", "Felsefe", "Can Yayınları", 1942, 2,
            "Hayatın anlamsızlığı karşısında insanın tavrını absürt felsefesiyle sorgulayan ve Sisifos mitini yorumlayan deneme."),
        new("İnsanın Anlam Arayışı", "Viktor E. Frankl", "Psikoloji", "Okuyan Us Yayınları", 1946, 3,
            "Toplama kampında hayatta kalan bir psikiyatristin acı içinde bile hayatın anlamını bulmanın yollarını anlattığı psikoloji ve yaşam kitabı."),
        new("Hızlı ve Yavaş Düşünme", "Daniel Kahneman", "Psikoloji", "Varlık Yayınları", 2011, 2,
            "İnsan zihninin hızlı ve sezgisel düşünme ile yavaş ve mantıklı düşünme sistemlerini, karar verme ve önyargıları açıklayan psikoloji kitabı."),
        new("Atomik Alışkanlıklar", "James Clear", "Psikoloji", "Pegasus Yayınları", 2018, 4,
            "Küçük alışkanlık değişiklikleriyle büyük sonuçlar elde etmenin yollarını anlatan kişisel gelişim ve davranış psikolojisi kitabı."),
        new("Steve Jobs", "Walter Isaacson", "Biyografi", "Domingo Yayınevi", 2011, 2,
            "Apple'ın kurucusu Steve Jobs'ın hayatını, teknoloji ve tasarım tutkusunu, girişimcilik başarılarını anlatan kapsamlı biyografi."),
        new("Bir Bilim Adamının Romanı", "Oğuz Atay", "Biyografi", "İletişim Yayınları", 1975, 2,
            "Bilim insanı Mustafa İnan'ın hayatını, çalışkanlığını ve mühendislik eğitimine katkılarını roman tadında anlatan biyografi."),
        new("Memleketimden İnsan Manzaraları", "Nazım Hikmet", "Şiir", "Yapı Kredi Yayınları", 1966, 2,
            "Kurtuluş Savaşı'ndan İkinci Dünya Savaşı'na uzanan dönemde Anadolu insanının hayatını destansı bir dille anlatan uzun şiir."),
    };

    private static readonly UyeTohum[] Uyeler =
    {
        new("Ogrenci", "Elif", "Kaya", "240541012", "Yazılım Mühendisliği", new[] { "Bilim Kurgu", "Bilim" }),
        new("Ogrenci", "Burak", "Demir", "240541027", "Bilgisayar Mühendisliği", new[] { "Fantastik", "Bilim Kurgu" }),
        new("Ogrenci", "Zeynep", "Arslan", "230121044", "Türk Dili ve Edebiyatı", new[] { "Roman", "Şiir" }),
        new("Ogrenci", "Mert", "Yıldız", "250541008", "Yazılım Mühendisliği", new[] { "Polisiye", "Roman" }),
        new("Ogrenci", "Selin", "Çelik", "230311019", "Psikoloji", new[] { "Psikoloji", "Felsefe" }),
        new("Ogrenci", "Emre", "Şahin", "240211033", "Tarih", new[] { "Tarih", "Biyografi" }),
        new("Ogrenci", "Ayşe", "Koç", "250121015", "Felsefe", new[] { "Felsefe", "Roman" }),
        new("Personel", "Hakan", "Aydın", "P-1042", "Bilgisayar Mühendisliği Bölümü", new[] { "Bilim", "Biyografi" }),
        new("Personel", "Fatma", "Öztürk", "P-1178", "Kütüphane ve Dokümantasyon", new[] { "Roman", "Tarih" }),
        new("Personel", "Murat", "Kılıç", "P-1205", "Öğrenci İşleri", new[] { "Polisiye", "Psikoloji" }),
    };

    private static readonly (int Uye, int GunOnce)[] AktifPlan =
    {
        (0, 3), (0, 9), (1, 6), (2, 26), (3, 2), (4, 11), (5, 4), (7, 13), (7, 20), (8, 41), (9, 7),
    };

    private static readonly int[] AylikOdunc = { 7, 9, 8, 11, 13, 9 };

    public static (int Kitap, int Uye, int Odunc) Yukle()
    {
        var rnd = new Random(2026);
        var bugun = DateTime.Today;
        var gecmis = Uyeler.Select(_ => new HashSet<int>()).ToArray();
        var aktifSayisi = new int[Kitaplar.Length];
        var oduncler = new List<(int Kitap, int Uye, DateTime Alis, DateTime Son, DateTime? Iade)>();

        var buAy = new DateTime(bugun.Year, bugun.Month, 1);
        for (var i = 0; i < AylikOdunc.Length; i++)
        {
            var ayBasi = buAy.AddMonths(i - AylikOdunc.Length + 1);
            var gunSayisi = ayBasi == buAy ? bugun.Day - 3 : DateTime.DaysInMonth(ayBasi.Year, ayBasi.Month);
            if (gunSayisi < 1) continue;

            for (var n = 0; n < AylikOdunc[i]; n++)
            {
                var uye = rnd.Next(Uyeler.Length);
                var kitap = KitapSec(rnd, uye, k => !gecmis[uye].Contains(k));
                if (kitap < 0) continue;

                var sure = Sure(uye);
                var alis = ayBasi.AddDays(rnd.Next(gunSayisi));
                var iade = alis.AddDays(rnd.NextDouble() < 0.15 ? sure + rnd.Next(2, 8) : rnd.Next(3, sure));
                if (iade >= bugun) iade = bugun.AddDays(-1);
                if (iade <= alis) iade = alis.AddDays(1);

                gecmis[uye].Add(kitap);
                oduncler.Add((kitap, uye, alis, alis.AddDays(sure), iade));
            }
        }

        foreach (var (uye, gunOnce) in AktifPlan)
        {
            var kitap = KitapSec(rnd, uye, k => !gecmis[uye].Contains(k) && aktifSayisi[k] < Kitaplar[k].Adet);
            if (kitap < 0) continue;

            var alis = bugun.AddDays(-gunOnce);
            gecmis[uye].Add(kitap);
            aktifSayisi[kitap]++;
            oduncler.Add((kitap, uye, alis, alis.AddDays(Sure(uye)), null));
        }

        using var baglanti = Veritabani.BaglantiAc();
        using var tx = baglanti.BeginTransaction();

        baglanti.Execute("""
            DELETE FROM Oduncler;
            DELETE FROM Kitaplar;
            DELETE FROM Uyeler;
            DELETE FROM sqlite_sequence WHERE name IN ('Oduncler', 'Kitaplar', 'Uyeler');
            """, transaction: tx);

        var kitapIdleri = new int[Kitaplar.Length];
        for (var i = 0; i < Kitaplar.Length; i++)
        {
            var k = Kitaplar[i];
            kitapIdleri[i] = baglanti.ExecuteScalar<int>("""
                INSERT INTO Kitaplar (Isbn, Baslik, Yazar, Tur, Yayinevi, BasimYili, Ozet, Adet, Mevcut)
                VALUES (@Isbn, @Baslik, @Yazar, @Tur, @Yayinevi, @Yil, @Ozet, @Adet, @Mevcut);
                SELECT last_insert_rowid();
                """, new
            {
                Isbn = Isbn(i),
                k.Baslik,
                k.Yazar,
                k.Tur,
                k.Yayinevi,
                k.Yil,
                k.Ozet,
                k.Adet,
                Mevcut = k.Adet - aktifSayisi[i]
            }, tx);
        }

        var uyeIdleri = new int[Uyeler.Length];
        for (var i = 0; i < Uyeler.Length; i++)
        {
            var u = Uyeler[i];
            var ogrenci = u.Tip == "Ogrenci";
            uyeIdleri[i] = baglanti.ExecuteScalar<int>("""
                INSERT INTO Uyeler (Tip, Ad, Soyad, Telefon, Eposta, KayitTarihi, OgrenciNo, Bolum, SicilNo, Birim)
                VALUES (@Tip, @Ad, @Soyad, @Telefon, @Eposta, @KayitTarihi, @OgrenciNo, @Bolum, @SicilNo, @Birim);
                SELECT last_insert_rowid();
                """, new
            {
                u.Tip,
                u.Ad,
                u.Soyad,
                Telefon = $"(5{30 + i % 7}) {412 + i * 37:000} {10 + i * 7 % 90:00} {20 + i * 13 % 80:00}",
                Eposta = $"{Ascii(u.Ad)}.{Ascii(u.Soyad)}@firat.edu.tr",
                KayitTarihi = Metin(bugun.AddMonths(-7).AddDays(i * 3)),
                OgrenciNo = ogrenci ? u.No : null,
                Bolum = ogrenci ? u.BolumBirim : null,
                SicilNo = ogrenci ? null : u.No,
                Birim = ogrenci ? null : u.BolumBirim
            }, tx);
        }

        foreach (var o in oduncler.OrderBy(o => o.Alis))
        {
            baglanti.Execute("""
                INSERT INTO Oduncler (KitapId, UyeId, AlisTarihi, SonTeslimTarihi, IadeTarihi)
                VALUES (@KitapId, @UyeId, @Alis, @Son, @Iade)
                """, new
            {
                KitapId = kitapIdleri[o.Kitap],
                UyeId = uyeIdleri[o.Uye],
                Alis = Metin(o.Alis),
                Son = Metin(o.Son),
                Iade = o.Iade is DateTime t ? Metin(t) : null
            }, tx);
        }

        tx.Commit();
        return (Kitaplar.Length, Uyeler.Length, oduncler.Count);
    }

    private static int KitapSec(Random rnd, int uye, Func<int, bool> uygun)
    {
        var turler = Uyeler[uye].SevdigiTurler;
        var tumu = Enumerable.Range(0, Kitaplar.Length).Where(uygun).ToList();
        var sevdikleri = tumu.Where(k => turler.Contains(Kitaplar[k].Tur)).ToList();
        var havuz = sevdikleri.Count > 0 && rnd.NextDouble() < 0.75 ? sevdikleri : tumu;
        return havuz.Count == 0 ? -1 : havuz[rnd.Next(havuz.Count)];
    }

    private static int Sure(int uye) => Uyeler[uye].Tip == "Ogrenci" ? 15 : 30;

    private static string Metin(DateTime tarih) => tarih.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Isbn(int sira)
    {
        var govde = $"978605{(104729 + sira * 7919) % 1000000:000000}";
        var toplam = govde.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
        return govde + (10 - toplam % 10) % 10;
    }

    private static string Ascii(string metin) => metin.ToLowerInvariant()
        .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i').Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
}
