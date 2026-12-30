using System.Collections.Generic;

namespace SpacePatrol
{
    public class CheckpointTexts
    {
        public string Play, HowTo, Settings, Quit, Back, Volume, FullScreen, Language, On, Off, Restart, MainMenu, GameOver, Victory, Approve, Alarm, Lives, TabletHint, Lower, Identity, Origin, Kind, Human, Job, Risk, InspectTab, InspectHint, Click, LostLife, Summary, Inspected, Caught, Escaped, Accused, Gained, Left, NextShift, Results, LostText, WonText;
        public string[] Risks, Pleas, Rules;
        public string[][] Steps;
        public Dictionary<string, string> Exams;

        public static CheckpointTexts Get(bool turkish) => turkish ? Turkish : English;

        static readonly CheckpointTexts Turkish = new CheckpointTexts
        {
            Play = "Başlat",
            HowTo = "Nasıl oynanır",
            Settings = "Ayarlar",
            Quit = "Çıkış",
            Back = "Geri",
            Volume = "Ses düzeyi",
            FullScreen = "Tam ekran",
            Language = "Dil",
            On = "Açık",
            Off = "Kapalı",
            Restart = "Tekrar dene",
            MainMenu = "Ana menüye dön",
            GameOver = "OYUN BİTTİ",
            Victory = "GÖREV TAMAM",
            Approve = "İÇERİ AL",
            Alarm = "ALARM",
            Lives = "Can",
            TabletHint = "Tablete tıkla",
            Lower = "Masaya koy",
            Identity = "Kimlik dosyası",
            Origin = "Geldiği yer",
            Kind = "Tür (beyan)",
            Human = "İnsan",
            Job = "İşi",
            Risk = "Risk",
            InspectTab = "Muayene",
            InspectHint = "Seçtiğin bölgeyi sana gösterir. Bulduğun fotoğrafa tıklarsan kanıt olur.",
            Click = "Atlamak için tıkla",
            LostLife = "1 can kaybettin.",
            Summary = "Vardiya {0} özeti",
            Inspected = "İncelenen kişi",
            Caught = "Yakalanan uzaylı",
            Escaped = "Kaçan uzaylı",
            Accused = "Yanlış suçlanan masum",
            Gained = "Kazanılan can",
            Left = "Kalan can",
            NextShift = "Sonraki vardiya",
            Results = "Sonucu gör",
            LostText = "Canın bitti. Kapıyı başka biri devraldı.",
            WonText = "Beş vardiya bitti, istasyon güvende.",
            Risks = new[]
            {
                "Düşük",
                "Orta",
                "Yüksek"
            },
            Pleas = new[]
            {
                "Durun, ben insanım! Yanlış yapıyorsunuz!",
                "Bırakın kolumu! Ben hiçbir şey yapmadım!",
                "Hayır, lütfen... Ailem içeride beni bekliyor!"
            },
            Rules = new[]
            {
                "Hikâyenin bütün izleri raporda ve muayenede görünmeli. Biri bile eksikse karşındaki sahtecidir.",
                "Raporda hikâyeye ait olmayan bir iz varsa Bahaneler sayfasına bak. O iz bir bahaneye aitse o bölgeyi muayene et. Muayenede iz çıkmazsa sahtecidir. İz hiçbir bahaneye ait değilse yine sahtecidir.",
                "Muayenede garip bir iz çıkarsa şüpheli bir bahane söyler. Bahanenin raporda da izi olmalı. Yoksa sahtecidir.",
                "Sahteci raporda hikâyesini taklit edebilir. Rapor uysa bile şüpheleniyorsan muayene et.",
                "Muayene hakları ortaktır. Her yeni vardiyada 1 hak eklenir, kullanmadığın hak kalır. En fazla 3 hak birikir.",
                "Alarmdan önce en az bir satır işaretlersen ve hepsi gerçek çelişkiyse 1 muayene hakkı kazanırsın.",
                "Her şüpheliye 1 soru sorabilirsin. Dürüst biri her zaman hikâyesine uyan cevabı verir. Uymayan cevap bir çelişkidir. Uyan cevap masum olduğunu göstermez.",
                "Risk, raporda normalden sapan satırların sayısıdır: 0 düşük, 1–2 orta, 3 ve üstü yüksek. Tek başına suç kanıtı değildir.",
                "Kaçırdığın her uzaylı sonraki vardiyada sabotaj yapar ve raporun bir satırı arızalanır. Arızalı satır kanıt sayılmaz.",
                "Hata yaparsan 1 can kaybedersin. Vardiyayı bitirince 1 can kazanırsın.",
                "Sözlerin tonu ipucu değildir. Dürüst de sahteci de aynı cümleleri kurar."
            },
            Steps = new[]
            {
                new[] { "Tableti al", "Masadaki tablete tıkla ya da Tab tuşuna bas. Kimlik dosyası, sağlık raporu ve el kitabı orada." },
                new[] { "Hikâyeyi raporla karşılaştır", "El kitabı her hikâyenin bırakması gereken izleri yazar. Eksik iz yalandır, fazla izin bir bahanesi olabilir." },
                new[] { "Dişini, tırnağını göster de", "Muayene sayfasından bölgeyi seç, kamera yaklaşır. Bir de soru sorabilirsin. Çelişen satırlara tıklayıp kanıt topla." },
                new[] { "Tuşa bas", "Yeşil tuş içeri alır. Kırmızı tuş alarm verir, sarı tulumlu görevliler şüpheliyi götürür. Her hatada 1 can gider, her vardiya 1 can getirir." }
            },
            Exams = new Dictionary<string, string>
            {
                { "teeth", "Diş kontrolü" },
                { "nails", "Tırnak kontrolü" },
                { "hair", "Saç kontrolü" },
                { "tongue", "Dil kontrolü" },
                { "prints", "Parmak izi" }
            }
        };

        static readonly CheckpointTexts English = new CheckpointTexts
        {
            Play = "Play",
            HowTo = "How to play",
            Settings = "Settings",
            Quit = "Quit",
            Back = "Back",
            Volume = "Volume",
            FullScreen = "Full screen",
            Language = "Language",
            On = "On",
            Off = "Off",
            Restart = "Try again",
            MainMenu = "Main menu",
            GameOver = "GAME OVER",
            Victory = "MISSION COMPLETE",
            Approve = "LET IN",
            Alarm = "ALARM",
            Lives = "Lives",
            TabletHint = "Click the tablet",
            Lower = "Put down",
            Identity = "Identity file",
            Origin = "Came from",
            Kind = "Species (claimed)",
            Human = "Human",
            Job = "Job",
            Risk = "Risk",
            InspectTab = "Checks",
            InspectHint = "The suspect shows you the area you pick. Click a photo to mark it as proof.",
            Click = "Click to skip",
            LostLife = "You lost 1 life.",
            Summary = "Shift {0} summary",
            Inspected = "People inspected",
            Caught = "Aliens caught",
            Escaped = "Aliens that got in",
            Accused = "Innocents accused",
            Gained = "Lives gained",
            Left = "Lives left",
            NextShift = "Next shift",
            Results = "See the result",
            LostText = "You ran out of lives. Someone else has the gate now.",
            WonText = "Five shifts are done and the station is safe.",
            Risks = new[]
            {
                "Low",
                "Medium",
                "High"
            },
            Pleas = new[]
            {
                "Wait, I am human! You are making a mistake!",
                "Let go of my arm! I did nothing!",
                "No, please... My family is waiting inside!"
            },
            Rules = new[]
            {
                "Every trace of the story must show on the report and in the checks. If even one is missing, this is an impostor.",
                "If the report shows a trace that is not part of the story, open Excuses. If the trace belongs to an excuse, check that area. If the sign is not there, this is an impostor. If the trace belongs to no excuse, this is an impostor too.",
                "If a check shows a strange sign, the suspect gives an excuse. The report must also show the trace of that excuse. If it does not, this is an impostor.",
                "An impostor can imitate a story on the report. Check by hand when you are suspicious, even if the report fits.",
                "Checks are one shared total. Each new shift adds 1, and unused checks stay with you. You can hold 3 at most.",
                "If you mark at least one line before the alarm, and every marked line is a real contradiction, you earn 1 check.",
                "You can ask each suspect 1 question. An honest person always gives the answer that fits the story. An answer that does not fit is a contradiction. An answer that fits does not clear the suspect.",
                "Risk is the number of report lines away from normal: 0 is low, 1–2 medium, 3 or more high. It is not proof on its own.",
                "Every alien that gets in sabotages the next shift, and one line of the report jams. A jammed line is not proof.",
                "An error costs 1 life. A finished shift gives 1 life.",
                "Tone is not a clue. Honest people and impostors use the same sentences."
            },
            Steps = new[]
            {
                new[] { "Pick up the tablet", "Click the tablet on the desk or press Tab. The identity file, the health report and the handbook are on it." },
                new[] { "Compare the story with the report", "The handbook lists the traces that each story must leave. A missing trace is a lie. An extra trace may have an excuse." },
                new[] { "Ask to see teeth and nails", "Pick an area on the Checks page and the camera moves in. You can also ask one question. Click the lines that contradict the story to collect proof." },
                new[] { "Press a button", "Green lets the suspect in. Red raises the alarm and guards in yellow suits take the suspect away. Each error costs 1 life, each finished shift gives 1 life." }
            },
            Exams = new Dictionary<string, string>
            {
                { "teeth", "Check teeth" },
                { "nails", "Check nails" },
                { "hair", "Check hair" },
                { "tongue", "Check tongue" },
                { "prints", "Fingerprints" }
            }
        };
    }
}
