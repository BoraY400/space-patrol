using System.Collections.Generic;

namespace SpacePatrol
{
    public class GameTexts
    {
        public string OtherLanguage, Shift, Visitor, Errors, Pitch, Intro, Start, Code, CodeHint, NewSpecies, NewChecks, NewArea, NewStories, NewExcuse, Begin, Report, Claim, ExcuseLabel, TapHint, Pool, PoolHint, Done, Admit, Deny, Handbook, Marked, NoMarks, Now, Must, May, Tell, Hand, OnReport, Nothing, Right, Wrong, AllFits, PayWon, PayFull, PayWrong, PayNone, Next, EndShift, Win, Lose, WinText, LoseText, Log, LogHint, Copy, Copied, Again, Evidence, ChecksStart, ChecksAdded, ButInnocent, WasAlien, WasHuman, ExtraTrace, MissingTrace, ExcuseTrue, ExcuseFalse, Score, CountAdmitted, CountRefused, CountProof;
        public string[] Sites, Columns, Tabs, Rules, SaysFine, SaysSame;
        public string[][] Steps;
        public Dictionary<string, string> Check, CheckShort, Story, Excuse, Condition, Normal, ExamTitle;
        public Dictionary<string, string[]> StoryLines, ExcuseLines, Species;

        public static GameTexts Get(bool turkish) => turkish ? Turkish : English;

        public static readonly GameTexts Turkish = new GameTexts
        {
            OtherLanguage = "English",
            Shift = "Vardiya",
            Visitor = "Ziyaretçi",
            Errors = "Hata",
            Pitch = "İstasyona insan kılığında uzaylılar sızıyor. Kapıda son söz sende.",
            Intro = "Her ziyaretçi dedektörden geçer ve bir sağlık raporu çıkar. Sonra sana hikâyesini anlatır. Doğru söylüyorsa içeri al, sahteciyse geri çevir.",
            Start = "Göreve başla",
            Code = "Oyun kodu",
            CodeHint = "Aynı kod aynı ziyaretçileri getirir.",
            NewSpecies = "Yeni tür",
            NewChecks = "Rapora eklenenler",
            NewArea = "Yeni muayene bölgesi",
            NewStories = "Yeni hikâyeler",
            NewExcuse = "Duyabileceğin yeni bahane",
            Begin = "Kapıyı aç",
            Report = "Sağlık raporu",
            Claim = "Hikâyesi",
            ExcuseLabel = "Bahanesi",
            TapHint = "Hikâyesiyle çelişen satıra tıkla. Doğru kanıt +1 muayene hakkı kazandırır.",
            Pool = "Toplam muayene hakkı",
            PoolHint = "Hangi bölgeye bakarsan bak toplamdan 1 hak gider.",
            Done = "bakıldı",
            Admit = "İçeri al",
            Deny = "Geri çevir",
            Handbook = "El kitabı",
            Marked = "Kanıt olarak işaretlediklerin",
            NoMarks = "Henüz kanıt işaretlemedin.",
            Now = "Bu ziyaretçi",
            Must = "Şu izlerin hepsi olmalı:",
            May = "Raporda görülebilir:",
            Tell = "Elle muayenede görülür:",
            Hand = "Elle muayenede:",
            OnReport = "Raporda da olmalı:",
            Nothing = "Hikâye hiçbir iz bırakmaz, her değer normal olmalı.",
            Right = "Doğru karar",
            Wrong = "Hatalı karar",
            AllFits = "Her iz hikâyesiyle uyuşuyordu.",
            PayWon = "Kanıtın doğru: +1 muayene hakkı.",
            PayFull = "Kanıtın doğru. Hakkın zaten 3, daha fazla birikmez.",
            PayWrong = "İşaretlediğin satırlardan en az biri çelişki değildi. Ek hak yok.",
            PayNone = "Kanıt işaretlemedin. Ek hak yok.",
            Next = "Sıradaki",
            EndShift = "Vardiyayı bitir",
            Win = "Beş vardiyayı tamamladın",
            Lose = "Görevden alındın",
            WinText = "İstasyon güvende.",
            LoseText = "3 hata yaptın, kapıyı başkası devralıyor.",
            Log = "Test kaydı",
            LogHint = "Bu metni kopyalayıp oyun testi notlarına ekleyebilirsin.",
            Copy = "Kaydı kopyala",
            Copied = "Kopyalandı",
            Again = "Yeni oyun",
            Evidence = "kanıt",
            ChecksStart = "Toplam {0} muayene hakkıyla başlıyorsun.",
            ChecksAdded = "Yeni vardiya için 1 muayene hakkı eklendi. Toplam hakkın: {0}.",
            ButInnocent = "Ama aynı izin masum bir nedeni de olabilir: {0}.",
            WasAlien = "Bu bir sahteciydi. Tür: {0}.",
            WasHuman = "Bu bir insandı.",
            ExtraTrace = "Hikâyenin açıklamadığı iz: {0}.",
            MissingTrace = "Hikâyeye göre olması gereken ama olmayan iz: {0}.",
            ExcuseTrue = "Fazla izin nedeni gerçekti: {0} ({1}).",
            ExcuseFalse = "Muayene izi: {0}. Bahanesi ({1}) tutmuyor. Raporda şu iz yok: {2}.",
            Score = "{1} ziyaretçide {0} doğru karar.",
            CountAdmitted = "İçeri aldığın sahteci: {0}",
            CountRefused = "Geri çevirdiğin insan: {0}",
            CountProof = "Doğru kanıtla yakaladığın sahteci: {0}",
            Sites = new[]
            {
                "Nivara yörüngesi, buz gezegeni",
                "Karsa yörüngesi, maden gezegeni",
                "Ilion geçidi, derin uzay",
                "Morasi yörüngesi, bataklık gezegeni",
                "Volta yörüngesi, fırtına gezegeni"
            },
            Columns = new[]
            {
                "Ölçüm",
                "Ziyaretçi",
                "Olması gereken (normal)"
            },
            Tabs = new[]
            {
                "Hikâyeler",
                "Bahaneler",
                "Türler",
                "Kurallar"
            },
            Rules = new[]
            {
                "Hikâyenin bütün izleri raporda ve elle muayenede görünmeli. Biri bile eksikse ziyaretçi sahtecidir.",
                "Raporda hikâyeye ait olmayan bir iz varsa Bahaneler sayfasına bak. O iz bir bahaneye aitse o bölgeyi muayene et. Muayenede iz çıkmazsa ziyaretçi sahtecidir. İz hiçbir bahaneye ait değilse yine sahtecidir.",
                "Muayenede garip bir iz çıkarsa ziyaretçi bir bahane söyler. Bahanenin raporda da izi olmalı. Yoksa ziyaretçi sahtecidir.",
                "Sahteci raporda hikâyesini taklit edebilir. Bu yüzden rapor hikâyeye uysa bile şüpheleniyorsan muayene et.",
                "Muayene hakları ortaktır. Her yeni vardiyada 1 hak eklenir, kullanmadığın hak kalır. En fazla 3 hak birikir.",
                "Geri çevirmeden önce en az bir satır işaretlersen ve işaretlediklerinin hepsi gerçek çelişkiyse 1 muayene hakkı kazanırsın. Kaç satır işaretlersen işaretle ödül 1 haktır. Çelişki şunlardır: eksik iz, nedeni olmayan fazla iz, yalan bahanenin muayenedeki izi ya da raporda olmayan izi.",
                "Sözlerin tonu ipucu değildir. Dürüst de sahteci de aynı cümleleri kurar."
            },
            SaysFine = new[]
            {
                "Gördünüz mü? Gayet normal.",
                "Baktınız işte, bir şey yok.",
                "Tamam mı? Geçebilir miyim artık?"
            },
            SaysSame = new[]
            {
                "Anlattım ya, bu da onun izi.",
                "Evet, o da aynı yüzden.",
                "Size söyledim, başıma gelenler belli."
            },
            Steps = new[]
            {
                new[] { "Raporu oku", "Her satırda ziyaretçinin değeri ile olması gereken normal değer yan yana yazar. Normalden sapma suç değildir, hikâyesi bunu açıklayabilir." },
                new[] { "Hikâyeyle karşılaştır", "El kitabı her hikâyenin bırakması gereken izleri listeler. Eksik iz yalan demektir. Fazla izin ise bir bahanesi olabilir." },
                new[] { "Elle muayene et", "Garip bir iz bulursan ziyaretçi bir bahane söyler. Bahane doğruysa raporda da izi vardır. Ayrıca her ziyaretçiye bir soru sorabilirsin, cevabı hikâyesine uymalı." },
                new[] { "Kanıtı işaretle ve karar ver", "En az bir çelişki işaretleyip sahteciyi geri çevirirsen 1 muayene hakkı kazanırsın. İşaretlerin hepsi doğru olmalı. 3 hatada görevden alınırsın." }
            },
            Check = new Dictionary<string, string>
            {
                { "temp", "Vücut ısısı" },
                { "pulse", "Nabız" },
                { "skin", "Cilt izleri" },
                { "pupils", "Göz bebeği" },
                { "rad", "Radyasyon" },
                { "blood", "Kan rengi" },
                { "magnet", "Manyetizma" },
                { "bone", "Kemik yoğ." },
                { "organs", "Organlar" },
                { "breath", "Solunum" },
                { "nerve", "Tepki süresi" },
                { "teeth", "Diş" },
                { "nails", "Tırnak" },
                { "hair", "Saç" },
                { "tongue", "Dil" },
                { "prints", "Parmak izi" }
            },
            CheckShort = new Dictionary<string, string>
            {
                { "prints", "Parmak" }
            },
            Story = new Dictionary<string, string>
            {
                { "none", "Özel durum yok" },
                { "frost", "Buz gezegeni araştırması" },
                { "fever", "Ateşli hastalık" },
                { "dark", "Karanlık gezegen görevi" },
                { "reactor", "Reaktör sızıntısı" },
                { "mine", "Toz madeni işçiliği" },
                { "zerog", "Uzun yerçekimsiz uçuş" },
                { "implant", "Organ nakli ameliyatı" },
                { "spore", "Spor zehirlenmesi" },
                { "diver", "Bataklık dalgıçlığı" },
                { "cryo", "Dondurucu uyku" },
                { "shock", "Yıldırım çarpması" }
            },
            Excuse = new Dictionary<string, string>
            {
                { "enamel", "Diş minesi hastalığı" },
                { "metal", "Metal tozu hastalığı" },
                { "wig", "İlaç tedavisi ve peruk" },
                { "tongue", "Dil yaralanması" },
                { "finger", "Protez parmak uçları" }
            },
            Condition = new Dictionary<string, string>
            {
                { "ok", "normal" },
                { "low", "düşük" },
                { "high", "yüksek" },
                { "slow", "yavaş" },
                { "fast", "hızlı" },
                { "double", "çift atım" },
                { "frost", "donma izi" },
                { "burn", "kızıl yanık" },
                { "scar", "dikiş izi" },
                { "spots", "yeşil benek" },
                { "faded", "solgun leke" },
                { "slit", "dikey yarık" },
                { "wide", "çok büyük" },
                { "dark", "koyu" },
                { "pale", "soluk" },
                { "extra", "fazladan 1" },
                { "stain", "lekeli" },
                { "glass", "cam gibi" },
                { "blue", "mavimsi" },
                { "metal", "metalik" },
                { "patchy", "seyrek" },
                { "rootless", "köksüz teller" },
                { "violet", "mor" },
                { "forked", "çatallı" },
                { "worn", "silik" },
                { "lines", "düz çizgiler" }
            },
            Normal = new Dictionary<string, string>
            {
                { "skin", "yok" },
                { "pupils", "yuvarlak" },
                { "blood", "kırmızı" },
                { "organs", "standart" }
            },
            ExamTitle = new Dictionary<string, string>
            {
                { "teeth", "Dişler" },
                { "nails", "Tırnaklar" },
                { "hair", "Saç telleri" },
                { "tongue", "Dil" },
                { "prints", "Parmak izi" }
            },
            StoryLines = new Dictionary<string, string[]>
            {
                { "none", new[] { "Anlatacak bir şeyim yok. Tek isteğim sıcak bir duş.", "İki saattir bu kuyruktayım, lütfen acele edin.", "Tarayın beni, saklayacak bir şeyim yok.", "Kızımın doğum günü bu akşam, geç kalıyorum.", "Düz yolcuyum. Bende macera arama." } },
                { "frost", new[] { "Çok soğuk bir gezegeni incelemekten geliyorum. Tarayıcı donuyor diyecek, doğru.", "Buzulda kıyafetimin ısıtıcısı bozuldu. Yanaklarımdaki izler oradan.", "Isıma takılmayın. O gezegenden kimse sıcak dönmez.", "Dokuz gün buz örneği topladım. Parmaklarımı hâlâ hissetmiyorum.", "Aracımız kara saplandı, geceyi dışarıda geçirdik. Kalbim bile yavaşladı." } },
                { "fever", new[] { "Son mekikte bir şey kaptım. Sadece ateş, doktor geçmeme izin verdi.", "Yanıyorum, biliyorum. Bulaşıcı değil, kâğıdım var.", "Kalbim hızlı atıyor çünkü ateşim var. Hastayım diye geri çevirmeyin.", "Aşı oldum, üç gündür ateşim düşmüyor.", "Üç gündür yatakta terliyorum. Revire gitmem lazım, o yüzden geldim." } },
                { "dark", new[] { "Altı ay güneş görmeyen bir gezegendeydim. Cildim bile soldu.", "Karanlıkta çalışmaktan yüzümde solgun lekeler çıktı. Güneş görünce geçermiş.", "Orada gündüz yoktu. Vücudum hep gece sanıyor, nabzım da öyle.", "Lambayı biraz kısar mısınız? Yarım yıldır ışığa bakmadım.", "Gece tarafındaki istasyonda nöbetteydim. Kalbim uyku temposunda atıyor." } },
                { "reactor", new[] { "Gemide bir arıza oldu, çok radyasyona maruz kaldım. Test sonucum yanlış çıkabilir.", "Reaktör sızıntısını ben kapattım. Cihazınız ötecek, şimdiden söyleyeyim.", "Arkadaşlarımı kurtarırken doz aldım. Şimdi beni kapıda mı bırakacaksınız?", "Motor dairesinde patlama oldu. Yüzümdeki yanıklar taze, dikkat edin.", "Soğutma borusu elimde patladı. Dozimetrem o günden beri susmuyor." } },
                { "mine", new[] { "On bir ay toz madeninde çalıştım. O toz kana da dişe de işliyor.", "Kanım koyu çıkacak. Bütün madencilerinki öyledir.", "Karsa madeninden geliyorum. Kan testine bakıp karar vermeyin.", "Maskemiz yoktu, tozu yuttuk. Dişlerimden belli zaten.", "Sendika sonunda izin verdi, eve dönüyorum. Madenci kanı işte, koyu olur." } },
                { "zerog", new[] { "Yedi ay yerçekimsiz yol geldim. Kemiklerim kâğıt gibi, kalbim tembel.", "Kargo gemisinde ağırlık yoktu. Değerlerim düşükse sebebi bu.", "Ayakta zor duruyorum, kemiklerim eridi. Uzun yolun bedeli.", "Spor aletimiz ilk hafta bozuldu. Yarım yıl havada süzüldüm.", "Merdiven mi var? Aylardır bacaklarımı kullanmadım ben." } },
                { "implant", new[] { "Göğsümde yapay bir pompa var. Cihazınız bir organ fazla sayacak.", "Yeni ameliyat oldum. Fazladan görünen şey nakil parçası.", "Bir böbrek daha taktılar, eskisini de almadılar. Sayı tutmayacak.", "Dikişlerim daha alınmadı. İçimde yedek bir karaciğer var.", "Doktorum her kapıda sorun çıkar demişti. Organ sayım fazla, evet." } },
                { "spore", new[] { "Maskem yırtıldı, o bataklığın sporlarını soludum. Nefesim yetmiyor.", "Bu yeşil benekler spordan. Doktor iki haftada geçer dedi.", "Morasi bataklığında kamp kurduk. Sabah dilim mosmordu.", "Hızlı nefes alıyorum, farkındayım. Ciğerlerim spor dolu.", "Yanlış mantara bastım, yüzüme patladı. Hepsi bu." } },
                { "diver", new[] { "Bataklığın dibinde kablo döşüyorum. Nefesimi tutmayı öğrendim.", "Dalgıcım ben. Dakikada beş nefes bana yeter.", "Dört yıldır suyun altında çalışıyorum. Kalbim de ciğerim de yavaş çalışır.", "Nefes almıyorum sanmayın, alışkanlık. Dipte hava pahalı.", "Son dalışım uzun sürdü. Vücudum hâlâ suyun altında sanıyor." } },
                { "cryo", new[] { "Beni bir saat önce kapsülden çıkardılar. Daha tam uyanamadım.", "On iki yıl uyudum. Soruları biraz yavaş sorar mısınız?", "Kapsül sıcaklığı hâlâ üzerimde. Ellerim de geç cevap veriyor.", "Uyandırma erken başladı, vücudum yetişemedi. Üşüyorum.", "Hangi yıldayız? Dondurucu uykudan yeni kalktım." } },
                { "shock", new[] { "Volta’da anteni onarırken yıldırım düştü. Parmak uçlarım yandı.", "Fırtına beni direkten aşağı attı. O günden beri geç tepki veriyorum.", "Saatim bile ters dönüyor. Yıldırımdan sonra mıknatıs gibi oldum.", "Kaskım olmasa ölmüştüm. Cihazınız bende tuhaf bir alan bulacak.", "Beni çarpan şimşek gemiyi de çarptı. Ellerim hâlâ uyuşuk." } }
            },
            ExcuseLines = new Dictionary<string, string[]>
            {
                { "enamel", new[] { "Diş minem eridi, o yüzden böyle görünüyor. Ağır ağrı kesici kullanıyorum.", "Dişlerime şaşırmayın, minesi kalmadı. Her gün ilaç alıyorum.", "Doğuştan diş hastalığım var. İlaçsız duramıyorum.", "Dişlerim cam gibi ama benim dişlerim. Hastalık işte, hapla geçiniyorum.", "Minesi gitti, sinirler açıkta. Ağrı kesici olmadan konuşamam bile." } },
                { "metal", new[] { "Madende tırnaklarımın arasına metal tozu kaçtı, çıkmıyor. Biraz hasta da etti.", "Metal tozu o. Atölyede herkesin tırnağı böyle parlar, sonra da yatağa düşer.", "Kir değil, metal tozu. Vücudum hâlâ onunla savaşıyor.", "Eldivenim delikti, metal tozu tırnaklarıma işledi. Doktor zehirlendin dedi.", "Törpüledim, yine parlıyor. Metal tozu insanı böyle yapıyor." } },
                { "wig", new[] { "O peruk. İlaç tedavisinde saçlarım döküldü.", "Kökü yok çünkü peruk. Tedavim daha yeni bitti.", "Çekmeyin lütfen, elinizde kalır. Tedavi görüyorum, peruk takıyorum.", "Kendi saçım değil. Tedavi bitince yenisi çıkacakmış.", "Peruk olduğunu kimse anlamamıştı. Aylardır serum alıyorum." } },
                { "tongue", new[] { "Dilim bir kazada yarıldı. Kanamayı ilaçla durdurdular.", "Geçen ay düştüm, dilimi ikiye ayırdım. Hâlâ kan ilacı alıyorum.", "Yaralı dilim, konuşmam da o yüzden tuhaf. İlacımı bırakamıyorum.", "Kask kayışı koptu, dilimi ısırdım. Kanım zor pıhtılaşıyor, ilaç verdiler.", "Dilim ikiye ayrık, evet. Ameliyattan beri haplarım var." } },
                { "finger", new[] { "Parmak uçlarım protez, çizgiler o yüzden düz.", "Parmak uçlarımı kaybettim, bunlar yapay.", "Protez onlar. Doktor kimse fark etmez demişti.", "Makineye kaptırdım, yenilerini taktılar. İz tutmuyor bunlar.", "Yapay parmak ucu. Dokunuyorum ama iz bırakmıyorum." } }
            },
            Species = new Dictionary<string, string[]>
            {
                { "vesk", new[] { "Vesk", "Buz gezegenlerinden gelen soğukkanlı bir taklitçi." } },
                { "oruun", new[] { "Oruun", "Radyasyonla beslenir. Reaktör ve maden kazalarının arkasına saklanır." } },
                { "thal", new[] { "Thal", "İçi boş kemikli, iki kalpli. Derin uzayda yaşar." } },
                { "moru", new[] { "Moru", "Bataklık dibinde yaşar, çok az nefes alır." } },
                { "zhel", new[] { "Zhel", "Fırtınalardan beslenir. Sıcak, hızlı ve elektrik yüklüdür." } }
            },
        };

        public static readonly GameTexts English = new GameTexts
        {
            OtherLanguage = "Türkçe",
            Shift = "Shift",
            Visitor = "Visitor",
            Errors = "Errors",
            Pitch = "Aliens in human shape are slipping into the station. You have the last word at the door.",
            Intro = "Every visitor walks through the detector and a health report prints out. Then they tell you their story. Admit them if it is true. Refuse them if they are an impostor.",
            Start = "Start the shift",
            Code = "Game code",
            CodeHint = "The same code brings the same visitors.",
            NewSpecies = "New species",
            NewChecks = "Added to the report",
            NewArea = "New area to check",
            NewStories = "New stories",
            NewExcuse = "New excuse you may hear",
            Begin = "Open the door",
            Report = "Health report",
            Claim = "Story",
            ExcuseLabel = "Excuse",
            TapHint = "Click a line that contradicts the visitor. Correct proof earns +1 hand check.",
            Pool = "Total hand checks",
            PoolHint = "Any area you check uses 1 from the total.",
            Done = "checked",
            Admit = "Admit",
            Deny = "Refuse",
            Handbook = "Handbook",
            Marked = "Marked as proof",
            NoMarks = "No proof marked yet.",
            Now = "This visitor",
            Must = "Must leave all of these:",
            May = "May show on the report:",
            Tell = "Shows in a hand check:",
            Hand = "In a hand check:",
            OnReport = "The report must also show:",
            Nothing = "This story leaves no traces. Every value should be normal.",
            Right = "Correct decision",
            Wrong = "Wrong decision",
            AllFits = "Every trace matched the story.",
            PayWon = "Your proof is correct: +1 hand check.",
            PayFull = "Your proof is correct. You already hold 3 checks, the maximum.",
            PayWrong = "At least one line you marked was not a contradiction. No extra check.",
            PayNone = "You marked no proof. No extra check.",
            Next = "Next visitor",
            EndShift = "End the shift",
            Win = "You finished all five shifts",
            Lose = "You lost the job",
            WinText = "The station is safe.",
            LoseText = "You made 3 errors. Someone else takes the door.",
            Log = "Playtest log",
            LogHint = "Copy this text into your playtest notes.",
            Copy = "Copy the log",
            Copied = "Copied",
            Again = "New game",
            Evidence = "proof",
            ChecksStart = "You start with a total of {0} hand checks.",
            ChecksAdded = "You get 1 hand check for the new shift. Your total is now {0}.",
            ButInnocent = "But the same sign can have a harmless cause: {0}.",
            WasAlien = "This was an impostor. Species: {0}.",
            WasHuman = "This was a human.",
            ExtraTrace = "Trace the story does not explain: {0}.",
            MissingTrace = "Trace the story needs but is missing: {0}.",
            ExcuseTrue = "The extra trace had a real cause: {0} ({1}).",
            ExcuseFalse = "Hand sign: {0}. The excuse ({1}) fails. The report does not show this trace: {2}.",
            Score = "{0} correct decisions out of {1} visitors.",
            CountAdmitted = "Impostors you admitted: {0}",
            CountRefused = "Humans you refused: {0}",
            CountProof = "Impostors caught with correct proof: {0}",
            Sites = new[]
            {
                "Nivara orbit, ice planet",
                "Karsa orbit, mining planet",
                "Ilion gate, deep space",
                "Morasi orbit, swamp planet",
                "Volta orbit, storm planet"
            },
            Columns = new[]
            {
                "Reading",
                "Visitor",
                "Should be (normal)"
            },
            Tabs = new[]
            {
                "Stories",
                "Excuses",
                "Species",
                "Rules"
            },
            Rules = new[]
            {
                "Every trace of the story must show on the report and in a hand check. If even one is missing, the visitor is an impostor.",
                "If the report shows a trace that is not part of the story, open Excuses. If the trace belongs to an excuse, check that area by hand. If the sign is not there, the visitor is an impostor. If the trace belongs to no excuse, the visitor is an impostor too.",
                "If a hand check shows a strange sign, the visitor gives an excuse. The report must also show the trace of that excuse. If it does not, the visitor is an impostor.",
                "An impostor can imitate a story on the report. So check by hand when you are suspicious, even if the report fits the story.",
                "Hand checks are one shared total. Each new shift adds 1, and unused checks stay with you. You can hold 3 at most.",
                "If you mark at least one line before you refuse an impostor, and every marked line is a real contradiction, you earn 1 hand check. The reward is 1, however many lines you mark. Contradictions are: a missing trace, an extra trace with no cause, and for a false excuse, the hand sign or the trace that the report lacks.",
                "Tone is not a clue. Honest visitors and impostors use the same sentences."
            },
            SaysFine = new[]
            {
                "You see? Perfectly normal.",
                "You looked, and there is nothing.",
                "Happy now? Can I go through?"
            },
            SaysSame = new[]
            {
                "I told you, this is from the same thing.",
                "Yes, that has the same cause.",
                "I already explained what happened to me."
            },
            Steps = new[]
            {
                new[] { "Read the report", "Each line shows the visitor’s value next to the normal value it should be. A strange value is not a crime if the story explains it." },
                new[] { "Compare it with the story", "The handbook lists the traces that each story must leave. A missing trace means a lie. An extra trace may have an excuse." },
                new[] { "Check by hand", "If you find a strange sign, the visitor gives an excuse. A true excuse also leaves a trace on the report. You can also ask each visitor one question. The answer must fit the story." },
                new[] { "Mark the proof and decide", "Mark at least one line that contradicts the visitor. If you refuse an impostor and all your marks are correct, you earn 1 hand check. With 3 errors you lose the job." }
            },
            Check = new Dictionary<string, string>
            {
                { "temp", "Body temp." },
                { "pulse", "Pulse" },
                { "skin", "Skin marks" },
                { "pupils", "Pupils" },
                { "rad", "Radiation" },
                { "blood", "Blood colour" },
                { "magnet", "Magnetism" },
                { "bone", "Bone density" },
                { "organs", "Organs" },
                { "breath", "Breathing" },
                { "nerve", "Reaction time" },
                { "teeth", "Teeth" },
                { "nails", "Nails" },
                { "hair", "Hair" },
                { "tongue", "Tongue" },
                { "prints", "Fingerprints" }
            },
            CheckShort = new Dictionary<string, string>
            {
                { "prints", "Prints" }
            },
            Story = new Dictionary<string, string>
            {
                { "none", "Nothing to declare" },
                { "frost", "Ice planet survey" },
                { "fever", "Fever" },
                { "dark", "Dark planet post" },
                { "reactor", "Reactor leak" },
                { "mine", "Dust mine work" },
                { "zerog", "Long zero-gravity flight" },
                { "implant", "Organ implant surgery" },
                { "spore", "Spore poisoning" },
                { "diver", "Swamp diving" },
                { "cryo", "Cryosleep" },
                { "shock", "Lightning strike" }
            },
            Excuse = new Dictionary<string, string>
            {
                { "enamel", "Tooth enamel disease" },
                { "metal", "Metal dust illness" },
                { "wig", "Drug treatment and a wig" },
                { "tongue", "Tongue injury" },
                { "finger", "Artificial fingertips" }
            },
            Condition = new Dictionary<string, string>
            {
                { "ok", "normal" },
                { "low", "low" },
                { "high", "high" },
                { "slow", "slow" },
                { "fast", "fast" },
                { "double", "double beat" },
                { "frost", "frost marks" },
                { "burn", "red burns" },
                { "scar", "stitch scar" },
                { "spots", "green spots" },
                { "faded", "pale patches" },
                { "slit", "vertical slit" },
                { "wide", "very wide" },
                { "dark", "dark" },
                { "pale", "pale" },
                { "extra", "1 extra" },
                { "stain", "stained" },
                { "glass", "glassy" },
                { "blue", "bluish" },
                { "metal", "metallic" },
                { "patchy", "patchy" },
                { "rootless", "no roots" },
                { "violet", "purple" },
                { "forked", "forked" },
                { "worn", "worn away" },
                { "lines", "straight lines" }
            },
            Normal = new Dictionary<string, string>
            {
                { "skin", "none" },
                { "pupils", "round" },
                { "blood", "red" },
                { "organs", "standard" }
            },
            ExamTitle = new Dictionary<string, string>
            {
                { "teeth", "Teeth" },
                { "nails", "Nails" },
                { "hair", "Hair strands" },
                { "tongue", "Tongue" },
                { "prints", "Fingerprint" }
            },
            StoryLines = new Dictionary<string, string[]>
            {
                { "none", new[] { "I have no story to tell. All I want is a hot shower.", "I have been in this line for two hours. Please hurry.", "Go on, scan me. I have nothing to hide.", "It is my daughter’s birthday tonight and I am late.", "I am just a passenger. Do not look for adventure here." } },
                { "frost", new[] { "I just came back from studying a very cold planet. Your scanner will say I am freezing. I am.", "My suit heater died on the glacier. The marks on my cheeks are from there.", "Do not worry about my temperature. Nobody comes back warm from down there.", "I collected ice samples for nine days. I still cannot feel my fingers.", "Our rover got stuck and we spent the night outside. Even my heart slowed down." } },
                { "fever", new[] { "I caught something on the last shuttle. It is only a fever. The doctor cleared me.", "I am burning up, I know. It is not contagious. I have a paper.", "My heart is fast because I have a fever. Do not turn me away for being ill.", "I had a vaccine, and the fever has not gone down for three days.", "I have been sweating in bed for three days. I came here to see the medic." } },
                { "dark", new[] { "I spent six months on a planet with no sun. Even my skin lost its colour.", "Working in the dark gave me these pale patches. They say the sun will fix it.", "There was no daytime there. My body thinks it is always night, and so does my pulse.", "Could you dim that lamp? I have not looked at a light for half a year.", "I was on watch at the night-side station. My heart still beats as if I were asleep." } },
                { "reactor", new[] { "We had a fault on the ship and I took a lot of radiation. My test result may come out wrong.", "I was the one who sealed the reactor leak. Your machine will beep, I am telling you now.", "I took that dose saving my crew. Will you leave me at the door for it?", "There was an explosion in the engine room. The burns on my face are fresh, careful.", "A coolant pipe burst in my hands. My dose meter has not been quiet since." } },
                { "mine", new[] { "Eleven months in the dust mine. It gets into your blood and your teeth.", "My blood will look dark. Every miner has that.", "I come from the Karsa mine. Please do not judge me by the blood test.", "We had no masks, so we swallowed the dust. You can see it on my teeth.", "The union finally gave me leave, so I am going home. Miner’s blood is dark, that is all." } },
                { "zerog", new[] { "Seven months without gravity. My bones are paper and my heart is lazy.", "There was no gravity on the freighter. If my numbers are low, that is why.", "I can barely stand, my bones are so thin. That is the price of the long road.", "Our exercise machine broke in the first week. I floated for half a year.", "Are there stairs? I have not used my legs for months." } },
                { "implant", new[] { "I have an artificial pump in my chest. Your machine will count one organ too many.", "I just had surgery. The extra thing you see is the implant.", "They gave me another kidney and left the old one in. The count will not add up.", "My stitches are still in. There is a spare liver inside me.", "My doctor said every gate would be trouble. Yes, I have one organ too many." } },
                { "spore", new[] { "My mask tore and I breathed in the spores of that swamp. I cannot get enough air.", "These green spots are from the spores. The doctor says two weeks.", "We camped in the Morasi swamp. My tongue was purple in the morning.", "I am breathing fast, I know. My lungs are full of spores.", "I stepped on the wrong mushroom and it burst in my face. That is all." } },
                { "diver", new[] { "I lay cables at the bottom of the swamp. I have learned to hold my breath.", "I am a diver. Five breaths a minute are enough for me.", "Four years of work under water. My heart and lungs run slowly.", "I am breathing, do not worry. Air is expensive down there, so it is a habit.", "My last dive was a long one. My body thinks it is still under water." } },
                { "cryo", new[] { "They took me out of the pod an hour ago. I am not fully awake yet.", "I slept for twelve years. Could you ask the questions a bit slower?", "The cold of the pod is still on me. My hands answer late too.", "They woke me too early and my body could not keep up. I am cold.", "What year is it? I just got up from cryosleep." } },
                { "shock", new[] { "Lightning hit me while I was fixing an antenna on Volta. It burned my fingertips.", "The storm threw me off the mast. I have reacted slowly since that day.", "Even my watch runs backwards. The lightning turned me into a magnet.", "I would be dead without my helmet. Your machine will find a strange field on me.", "The bolt that hit me hit the ship too. My hands are still numb." } }
            },
            ExcuseLines = new Dictionary<string, string[]>
            {
                { "enamel", new[] { "My tooth enamel wore away, that is why they look like this. I am on strong painkillers.", "Do not be surprised by my teeth, the enamel is gone. I take medicine every day.", "I was born with a tooth disease. I cannot manage without medicine.", "They look like glass, but they are mine. It is a disease, and I live on pills.", "The enamel is gone and the nerves are open. I cannot even talk without painkillers." } },
                { "metal", new[] { "Metal dust got under my nails in the mine and it will not come out. It made me a bit ill too.", "It is metal dust. Everyone in the workshop has shiny nails, and then they end up in bed.", "Not dirt, metal dust. My body is still fighting it.", "My glove had a hole and the metal dust got in. The doctor said I was poisoned.", "I filed them and they still shine. That is what metal dust does to you." } },
                { "wig", new[] { "It is a wig. I lost my hair during drug treatment.", "No roots, because it is a wig. My treatment has only just ended.", "Please do not pull, it will come off. I am in treatment and I wear a wig.", "It is not my own hair. They say it will grow back after treatment.", "Nobody ever noticed the wig before. I have been on a drip for months." } },
                { "tongue", new[] { "My tongue was split in an accident. They stopped the bleeding with medicine.", "I fell last month and split my tongue in two. I am still on blood medicine.", "My tongue is injured, so I sound strange. I cannot stop my medicine yet.", "My helmet strap broke and I bit my tongue. My blood would not clot, so they gave me medicine.", "It is split in two, yes. I have been on pills since the operation." } },
                { "finger", new[] { "My fingertips are artificial, so the lines are straight.", "I lost my fingertips. These are artificial.", "They are artificial. The doctor said nobody would notice.", "A machine took them and they fitted new ones. These do not hold a print.", "Artificial fingertips. I can touch things, but I leave no real print." } }
            },
            Species = new Dictionary<string, string[]>
            {
                { "vesk", new[] { "Vesk", "A cold-blooded mimic from the ice planets." } },
                { "oruun", new[] { "Oruun", "Feeds on radiation. Hides behind reactor and mining accidents." } },
                { "thal", new[] { "Thal", "Hollow bones and two hearts. Lives in deep space." } },
                { "moru", new[] { "Moru", "Lives at the bottom of swamps and hardly breathes." } },
                { "zhel", new[] { "Zhel", "Feeds on storms. Hot, fast and full of electricity." } }
            },
        };
    }
}
