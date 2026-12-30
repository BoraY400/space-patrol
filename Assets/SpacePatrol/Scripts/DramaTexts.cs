using System.Collections.Generic;

namespace SpacePatrol
{
    public class DramaTexts
    {
        public string AskTitle, AskHint, Answer, Jammed, SabotageTag, NewsTitle, JamNote, NewsCalm, NewsUnmasked, WrongAnswer;
        public string[] Questions, FactNames, Rules;
        public Dictionary<string, string[]> Facts, Lines;
        public Dictionary<string, string> Unmasked, Admitted, Refused;

        public static DramaTexts Get(bool turkish) => turkish ? Turkish : English;

        static readonly DramaTexts Turkish = new DramaTexts
        {
            AskTitle = "Soru sor",
            AskHint = "Her ziyaretçiye 1 soru. Cevabı el kitabındaki hikâyeyle karşılaştır.",
            Answer = "Cevabı",
            Jammed = "ARIZALI",
            SabotageTag = "SABOTAJ",
            NewsTitle = "İstasyon haberleri",
            JamNote = "Sabotaj: bu vardiyada her raporun {0} satırı arızalı. Arızalı satır ne suçlar ne aklar.",
            NewsCalm = "Sakin bir vardiyaydı. Koridorlarda herkes işinde gücünde.",
            NewsUnmasked = "Kapıda {0} sahtecinin maskesi düştü. Nöbetçiden övgüyle söz ediliyor.",
            WrongAnswer = "Sorduğun soruya verdiği cevap hikâyesine uymuyor: {0}.",
            Questions = new[]
            {
                "Nereden geliyorsun?",
                "Ne kadar zaman oldu?",
                "Ne iş yapıyorsun?"
            },
            FactNames = new[]
            {
                "Yer",
                "Süre",
                "İşi"
            },
            Rules = new[]
            {
                "Her ziyaretçiye 1 soru sorabilirsin. Dürüst biri her zaman hikâyesine uyan cevabı verir. Doğru cevaplar el kitabında, hikâyenin altındaki yer, süre ve iş satırında yazar.",
                "Hikâyeye uymayan cevap bir çelişkidir, kanıt olarak işaretleyebilirsin. Uyan cevap masum olduğunu göstermez: sahteci bazı soruların cevabını bilir.",
                "İçeri aldığın her sahteci sonraki vardiyada sabotaj yapar ve tarayıcının bir satırı arızalanır. Arızalı satır kanıt sayılmaz.",
                "Sahteciyi doğru kanıtla geri çevirirsen maskesi düşer."
            },
            Facts = new Dictionary<string, string[]>
            {
                { "none", new[] { "yolcu mekiği", "birkaç saat", "yolcu" } },
                { "frost", new[] { "Nivara buz gezegeni", "günler", "araştırmacı" } },
                { "fever", new[] { "yolcu mekiği", "günler", "yolcu" } },
                { "dark", new[] { "gece tarafı istasyonu", "aylar", "nöbetçi" } },
                { "reactor", new[] { "makine dairesi", "günler", "reaktör teknisyeni" } },
                { "mine", new[] { "Karsa madeni", "aylar", "madenci" } },
                { "zerog", new[] { "kargo gemisi", "aylar", "kargo mürettebatı" } },
                { "implant", new[] { "hastane", "haftalar", "hasta" } },
                { "spore", new[] { "Morasi bataklığı", "günler", "keşif ekibi" } },
                { "diver", new[] { "Morasi bataklığı", "yıllar", "dalgıç" } },
                { "cryo", new[] { "uyku kapsülü", "yıllar", "kolonici" } },
                { "shock", new[] { "Volta", "haftalar", "anten tamircisi" } }
            },
            Lines = new Dictionary<string, string[]>
            {
                { "none", new[] { "Yolcu mekiğiyle geldim, özel bir yer değil.", "Birkaç saat sürdü, hepsi bu.", "İş falan yok, sadece yolcuyum." } },
                { "frost", new[] { "Nivara’dan, o buz topundan.", "Dokuz gün. Her biri bir yıl gibiydi.", "Araştırmacıyım, buz örneği topluyorum." } },
                { "fever", new[] { "Yolcu mekiğinden indim, orada kaptım.", "Üç gündür böyleyim.", "Yolcuyum. Mekikte oturuyordum, o kadar." } },
                { "dark", new[] { "Güneş görmeyen o gece tarafı istasyonundan.", "Altı ay. Takvime bakmayı bırakmıştım.", "Nöbetçiydim. Karanlığa bakıp beklemek işte." } },
                { "reactor", new[] { "Geminin makine dairesinden, doğruca buraya.", "Kaza olalı dört gün oldu.", "Reaktör teknisyeniyim." } },
                { "mine", new[] { "Karsa madeninden.", "On bir ay. Günleri duvara çizdim.", "Madenciyim, kazma sallıyorum." } },
                { "zerog", new[] { "Kargo gemisinden iniyorum.", "Yedi ay yoldaydık.", "Kargo mürettebatıyım, sandık taşırım." } },
                { "implant", new[] { "Hastaneden yeni çıktım.", "Ameliyat olalı iki hafta oldu.", "Hastayım ben, iş mi soruyorsunuz?" } },
                { "spore", new[] { "Morasi’den, o bataklıktan.", "Sporları beş gün önce soludum.", "Keşif ekibindeyim, kamp kurarız." } },
                { "diver", new[] { "Morasi bataklığının dibinden.", "Dört yıldır oradayım.", "Dalgıcım, kablo döşerim." } },
                { "cryo", new[] { "Uyku kapsülünden çıktım az önce.", "On iki yıl uyumuşum.", "Koloniciyim. Yeni bir dünyaya yerleşecektim." } },
                { "shock", new[] { "Volta’dan, fırtınanın ortasından.", "Yıldırım çarpalı üç hafta oldu.", "Anten tamircisiyim." } }
            },
            Unmasked = new Dictionary<string, string>
            {
                { "vesk", "Kanın ne kadar sıcak... Bunu unutmayacağım." },
                { "oruun", "Reaktörünüzün kokusunu alıyorum. Çok aç kaldım." },
                { "thal", "İki kalbim var. İkisi de seni hatırlayacak." },
                { "moru", "Bataklık sabırlıdır. Ben de öyle." },
                { "zhel", "Fırtına geliyor, bekçi. Kapın onu tutamaz." }
            },
            Admitted = new Dictionary<string, string>
            {
                { "vesk", "{0} sahte çıktı. Gece ısıtma hattı donduruldu." },
                { "oruun", "{0} sahte çıktı. Reaktörden güç çalınıyor." },
                { "thal", "{0} sahte çıktı. Tıp bölümünün kayıtları silindi." },
                { "moru", "{0} sahte çıktı. Havalandırmada bataklık sporu bulundu." },
                { "zhel", "{0} sahte çıktı. Elektrik şebekesi üst üste çöktü." }
            },
            Refused = new Dictionary<string, string>
            {
                { "none", "{0} masumdu. Geri dönüş mekiğini beş saat bekledi, dilekçesi yolda." },
                { "frost", "{0} masumdu. Topladığı buz örnekleri kapıda eridi." },
                { "fever", "{0} masumdu. Ateşi ancak başka bir istasyonda düştü." },
                { "dark", "{0} masumdu. Güneşi görmek için bir sonraki seferi bekliyor." },
                { "reactor", "{0} masumdu. Gemisini kurtaran teknisyen için mürettebatı protestoda." },
                { "mine", "{0} masumdu. Karsa madenci sendikası istasyona nota verdi." },
                { "zerog", "{0} masumdu. Yorgun bacaklarla gemisine geri yürüdü." },
                { "implant", "{0} masumdu. Kontrol randevusunu kaçırdı, hastane açıklama istiyor." },
                { "spore", "{0} masumdu. Revirdeki yatağı bütün gece boş kaldı." },
                { "diver", "{0} masumdu. Döşeyeceği kablo yüzünden iki bölüm karanlıkta." },
                { "cryo", "{0} masumdu. On iki yıl uyudu, uyandı ve kapıda kaldı." },
                { "shock", "{0} masumdu. Anteni tamir edecek kimse yok, yayın cızırtılı." }
            },
        };

        static readonly DramaTexts English = new DramaTexts
        {
            AskTitle = "Ask",
            AskHint = "1 question per visitor. Compare the answer with the story in the handbook.",
            Answer = "Answer",
            Jammed = "JAMMED",
            SabotageTag = "SABOTAGE",
            NewsTitle = "Station news",
            JamNote = "Sabotage: {0} line(s) of every report are jammed this shift. A jammed line neither accuses nor clears.",
            NewsCalm = "A quiet shift. Everyone in the corridors minds their own work.",
            NewsUnmasked = "Impostors unmasked at the door: {0}. People speak well of the guard.",
            WrongAnswer = "The answer to your question does not fit the story: {0}.",
            Questions = new[]
            {
                "Where are you from?",
                "How long has it been?",
                "What is your job?"
            },
            FactNames = new[]
            {
                "Place",
                "Time",
                "Job"
            },
            Rules = new[]
            {
                "You can ask each visitor 1 question. An honest visitor always gives the answer that fits the story. The right answers are in the handbook, in the place, time and job line under the story.",
                "An answer that does not fit the story is a contradiction. You can mark it as proof. An answer that fits does not clear the visitor: impostors know some of the answers.",
                "Every impostor you admit sabotages the next shift, and one line of the scanner jams. A jammed line is not proof.",
                "If you refuse an impostor with correct proof, the mask comes off."
            },
            Facts = new Dictionary<string, string[]>
            {
                { "none", new[] { "passenger shuttle", "a few hours", "passenger" } },
                { "frost", new[] { "Nivara, the ice planet", "days", "researcher" } },
                { "fever", new[] { "passenger shuttle", "days", "passenger" } },
                { "dark", new[] { "night-side station", "months", "watch keeper" } },
                { "reactor", new[] { "engine room", "days", "reactor technician" } },
                { "mine", new[] { "Karsa mine", "months", "miner" } },
                { "zerog", new[] { "freighter", "months", "cargo crew" } },
                { "implant", new[] { "hospital", "weeks", "patient" } },
                { "spore", new[] { "Morasi swamp", "days", "scout team" } },
                { "diver", new[] { "Morasi swamp", "years", "diver" } },
                { "cryo", new[] { "cryosleep pod", "years", "settler" } },
                { "shock", new[] { "Volta", "weeks", "antenna repairer" } }
            },
            Lines = new Dictionary<string, string[]>
            {
                { "none", new[] { "I came on the passenger shuttle. Nowhere special.", "A few hours, that is all.", "No job talk, please. I am just a passenger." } },
                { "frost", new[] { "From Nivara, that ball of ice.", "Nine days. Each one felt like a year.", "I am a researcher. I collect ice samples." } },
                { "fever", new[] { "Off the passenger shuttle. I caught it there.", "I have been like this for three days.", "I am a passenger. I was only sitting on the shuttle." } },
                { "dark", new[] { "From the night-side station, where the sun never shows.", "Six months. I stopped looking at the calendar.", "I kept watch. You stare at the dark and wait." } },
                { "reactor", new[] { "Straight here from the ship’s engine room.", "The accident was four days ago.", "I am a reactor technician." } },
                { "mine", new[] { "From the Karsa mine.", "Eleven months. I scratched the days on the wall.", "I am a miner. I swing a pick." } },
                { "zerog", new[] { "I just got off the freighter.", "We were on the road for seven months.", "Cargo crew. I move crates." } },
                { "implant", new[] { "I have just left the hospital.", "The surgery was two weeks ago.", "I am a patient, and you ask about my job?" } },
                { "spore", new[] { "From Morasi, from that swamp.", "I breathed the spores in five days ago.", "I am with a scout team. We set up camps." } },
                { "diver", new[] { "From the bottom of the Morasi swamp.", "I have been there for four years.", "I am a diver. I lay cables." } },
                { "cryo", new[] { "I climbed out of a cryosleep pod just now.", "They say I slept for twelve years.", "I am a settler. A new world was waiting for me." } },
                { "shock", new[] { "From Volta, from the middle of the storm.", "The lightning hit me three weeks ago.", "I repair antennas." } }
            },
            Unmasked = new Dictionary<string, string>
            {
                { "vesk", "Your blood is so warm... I will remember that." },
                { "oruun", "I can smell your reactor. I have been hungry for so long." },
                { "thal", "I have two hearts. Both of them will remember you." },
                { "moru", "The swamp is patient. So am I." },
                { "zhel", "A storm is coming, guard. Your door will not hold it." }
            },
            Admitted = new Dictionary<string, string>
            {
                { "vesk", "{0} was an impostor. The heating line froze during the night." },
                { "oruun", "{0} was an impostor. Power is being stolen from the reactor." },
                { "thal", "{0} was an impostor. The medical records have been erased." },
                { "moru", "{0} was an impostor. Swamp spores were found in the air vents." },
                { "zhel", "{0} was an impostor. The power grid keeps failing." }
            },
            Refused = new Dictionary<string, string>
            {
                { "none", "{0} was innocent. The wait for the return shuttle was five hours, and a complaint is on its way." },
                { "frost", "{0} was innocent. The ice samples melted at the door." },
                { "fever", "{0} was innocent. The fever only went down at another station." },
                { "dark", "{0} was innocent, and now waits for the next flight to see the sun." },
                { "reactor", "{0} was innocent. The crew of the rescued ship is protesting." },
                { "mine", "{0} was innocent. The Karsa miners’ union sent a formal protest." },
                { "zerog", "{0} was innocent, and walked back to the ship on tired legs." },
                { "implant", "{0} was innocent. The hospital wants to know why the check-up was missed." },
                { "spore", "{0} was innocent. The bed in the sick bay stayed empty all night." },
                { "diver", "{0} was innocent. Two sections are dark without the new cable." },
                { "cryo", "{0} was innocent. Twelve years asleep, awake at last, and left at the door." },
                { "shock", "{0} was innocent. Nobody else can fix the antenna, and the signal crackles." }
            },
        };
    }
}
