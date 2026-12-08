using System.Globalization;
using TontikMonopoly.Core.Models;

namespace TontikMonopoly.Core.Data
{
    public static class GameData
    {
        /// <summary>
        /// Tüm sayı/para metinlerinin ortak kültürü: 1.500 TL, 1,5 kat. Gerçek ICU verisi
        /// olsun ya da daraltılmış/sabit kültürle derlenmiş olsun ayırıcılar açıkça tr-TR'dir.
        /// </summary>
        public static CultureInfo TrCulture { get; } = CreateTrCulture();

        private static CultureInfo CreateTrCulture()
        {
            CultureInfo culture;
            try
            {
                culture = new CultureInfo("tr-TR");
            }
            catch (CultureNotFoundException)
            {
                culture = new CultureInfo("");
            }

            var number = culture.NumberFormat;
            number.NumberDecimalSeparator = ",";
            number.NumberGroupSeparator = ".";
            number.NumberGroupSizes = new[] { 3 };
            number.NumberNegativePattern = 1; // -n
            number.CurrencyDecimalSeparator = ",";
            number.CurrencyGroupSeparator = ".";
            number.CurrencyGroupSizes = new[] { 3 };
            number.PercentDecimalSeparator = ",";
            number.PercentGroupSeparator = ".";
            return CultureInfo.ReadOnly(culture);
        }

        /// <summary>Tam TL: 1500 → "1.500 TL", -40 → "-40 TL".</summary>
        public static string Tl(int amount) => amount.ToString("N0", TrCulture) + " TL";

        /// <summary>İşaretli tam TL: 1500 → "+1.500 TL", -1500 → "-1.500 TL", 0 → "0 TL".</summary>
        public static string SignedTl(int amount) =>
            (amount > 0 ? "+" : "") + Tl(amount);

        /// <summary>Yüzde olarak verilen çarpanı tr-TR ondalığıyla yazar: 150 → "1,5".</summary>
        public static string RatioText(int percent) => (percent / 100m).ToString("0.##", TrCulture);

        // Tahta dizilimi - 40 kare (0-39 index)
        public static readonly Property[] BoardProperties = new Property[]
        {
            // 0 - Başlangıç (1. kare)
            new Property
            {
                Id = 0,
                Name = "Başlangıç",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#FFD700",
                Price = 0,
                BaseRent = 200 // Geçiş bonusu
            },

            // 1 - Nurs Köyü (2. kare) - Kahverengi
            new Property
            {
                Id = 1,
                Name = "Nurs Köyü",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#8B4513",
                Price = 60,
                BaseRent = 2,
                FullSetRent = 4,
                Rent1House = 10,
                Rent2Houses = 30,
                Rent3Houses = 90,
                Rent4Houses = 160,
                RentHotel = 250,
                HouseCost = 50
            },

            // 2 - Kamu Fonu (3. kare)
            new Property
            {
                Id = 2,
                Name = "Kamu Fonu",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#06B6D4",
                Price = 0
            },

            // 3 - Sav (4. kare) - Kahverengi
            new Property
            {
                Id = 3,
                Name = "Sav",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#8B4513",
                Price = 60,
                BaseRent = 4,
                FullSetRent = 8,
                Rent1House = 20,
                Rent2Houses = 60,
                Rent3Houses = 180,
                Rent4Houses = 320,
                RentHotel = 450,
                HouseCost = 50
            },

            // 4 - Tellidede Mezarlığı (5. kare) - Bağış
            new Property
            {
                Id = 4,
                Name = "Tellidede Mezarlığı",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#6B7280",
                Price = 0,
                BaseRent = 200 // Hayır/Bağış bedeli
            },

            // 5 - Cep İstasyonu (6. kare) - Uğrak Noktası
            new Property
            {
                Id = 5,
                Name = "Cep İstasyonu",
                Type = PropertyType.UgrakNoktasi,
                Color = PropertyColor.UgrakNoktasi,
                ColorHex = "#64748B",
                Price = 200,
                BaseRent = 25,
                RailroadRent1 = 25,
                RailroadRent2 = 50,
                RailroadRent3 = 100,
                RailroadRent4 = 200
            },

            // 6 - Barla (7. kare) - Açık Mavi
            new Property
            {
                Id = 6,
                Name = "Barla",
                Type = PropertyType.Arsa,
                Color = PropertyColor.AcikMavi,
                ColorHex = "#38BDF8",
                Price = 100,
                BaseRent = 6,
                FullSetRent = 12,
                Rent1House = 30,
                Rent2Houses = 90,
                Rent3Houses = 270,
                Rent4Houses = 400,
                RentHotel = 550,
                HouseCost = 50
            },

            // 7 - Nasip (8. kare)
            new Property
            {
                Id = 7,
                Name = "Nasip",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.AcikMavi,
                ColorHex = "#F59E0B",
                Price = 0
            },

            // 8 - Seyda Kayhan Anaokulu (9. kare) - Açık Mavi
            new Property
            {
                Id = 8,
                Name = "Seyda Kayhan Anaokulu",
                Type = PropertyType.Arsa,
                Color = PropertyColor.AcikMavi,
                ColorHex = "#38BDF8",
                Price = 100,
                BaseRent = 6,
                FullSetRent = 12,
                Rent1House = 30,
                Rent2Houses = 90,
                Rent3Houses = 270,
                Rent4Houses = 400,
                RentHotel = 550,
                HouseCost = 50
            },

            // 9 - Yahya Kemal Beyatlı İlkokulu (10. kare) - Açık Mavi
            new Property
            {
                Id = 9,
                Name = "Yahya Kemal Beyatlı İlkokulu",
                Type = PropertyType.Arsa,
                Color = PropertyColor.AcikMavi,
                ColorHex = "#38BDF8",
                Price = 120,
                BaseRent = 8,
                FullSetRent = 16,
                Rent1House = 40,
                Rent2Houses = 100,
                Rent3Houses = 300,
                Rent4Houses = 450,
                RentHotel = 600,
                HouseCost = 50
            },

            // 10 - Kodes / Sadece Ziyaretçi (11. kare)
            new Property
            {
                Id = 10,
                Name = "Kodes / Sadece Ziyaretçi",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#DC2626",
                Price = 0,
                BaseRent = 50 // Kodes'ten çıkma bedeli
            },

            // 11 - Şehit Savcı Mehmet Selim Kiraz İmam Hatip Ortaokulu (12. kare) - Pembe
            new Property
            {
                Id = 11,
                Name = "Şehit Savcı Mehmet Selim Kiraz İmam Hatip Ortaokulu",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Pembe,
                ColorHex = "#EC4899",
                Price = 140,
                BaseRent = 10,
                FullSetRent = 20,
                Rent1House = 50,
                Rent2Houses = 150,
                Rent3Houses = 450,
                Rent4Houses = 625,
                RentHotel = 750,
                HouseCost = 100
            },

            // 12 - Sular İdaresi (13. kare) - Kamu Hizmeti
            new Property
            {
                Id = 12,
                Name = "Sular İdaresi",
                Type = PropertyType.KamuHizmetti,
                Color = PropertyColor.KamuHizmetti,
                ColorHex = "#06B6D4",
                Price = 150,
                BaseRent = 0,
                UtilityMultiplier1 = 4,
                UtilityMultiplier2 = 10
            },

            // 13 - Erkek İmam Hatip Lisesi (14. kare) - Pembe
            new Property
            {
                Id = 13,
                Name = "Erkek İmam Hatip Lisesi",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Pembe,
                ColorHex = "#EC4899",
                Price = 140,
                BaseRent = 10,
                FullSetRent = 20,
                Rent1House = 50,
                Rent2Houses = 150,
                Rent3Houses = 450,
                Rent4Houses = 625,
                RentHotel = 750,
                HouseCost = 100
            },

            // 14 - İstiklal Mahallesi (15. kare) - Pembe
            new Property
            {
                Id = 14,
                Name = "İstiklal Mahallesi",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Pembe,
                ColorHex = "#EC4899",
                Price = 160,
                BaseRent = 12,
                FullSetRent = 24,
                Rent1House = 60,
                Rent2Houses = 180,
                Rent3Houses = 500,
                Rent4Houses = 700,
                RentHotel = 900,
                HouseCost = 100
            },

            // 15 - Helvacı Hakkı (16. kare) - Uğrak Noktası
            new Property
            {
                Id = 15,
                Name = "Helvacı Hakkı",
                Type = PropertyType.UgrakNoktasi,
                Color = PropertyColor.UgrakNoktasi,
                ColorHex = "#64748B",
                Price = 200,
                BaseRent = 25,
                RailroadRent1 = 25,
                RailroadRent2 = 50,
                RailroadRent3 = 100,
                RailroadRent4 = 200
            },

            // 16 - Adnan Menderes Üniversitesi (17. kare) - Turuncu
            new Property
            {
                Id = 16,
                Name = "Adnan Menderes Üniversitesi",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Turuncu,
                ColorHex = "#F97316",
                Price = 180,
                BaseRent = 14,
                FullSetRent = 28,
                Rent1House = 70,
                Rent2Houses = 200,
                Rent3Houses = 550,
                Rent4Houses = 750,
                RentHotel = 950,
                HouseCost = 100
            },

            // 17 - Kamu Fonu (18. kare)
            new Property
            {
                Id = 17,
                Name = "Kamu Fonu",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#06B6D4",
                Price = 0
            },

            // 18 - Ufuk Üniversitesi (19. kare) - Turuncu
            new Property
            {
                Id = 18,
                Name = "Ufuk Üniversitesi",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Turuncu,
                ColorHex = "#F97316",
                Price = 180,
                BaseRent = 14,
                FullSetRent = 28,
                Rent1House = 70,
                Rent2Houses = 200,
                Rent3Houses = 550,
                Rent4Houses = 750,
                RentHotel = 950,
                HouseCost = 100
            },

            // 19 - Akarca Camii (20. kare) - Turuncu
            new Property
            {
                Id = 19,
                Name = "Akarca Camii",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Turuncu,
                ColorHex = "#F97316",
                Price = 200,
                BaseRent = 16,
                FullSetRent = 32,
                Rent1House = 80,
                Rent2Houses = 220,
                Rent3Houses = 600,
                Rent4Houses = 800,
                RentHotel = 1000,
                HouseCost = 100
            },

            // 20 - Ücretsiz Otopark (21. kare)
            new Property
            {
                Id = 20,
                Name = "Ücretsiz Otopark",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#22C55E",
                Price = 0
            },

            // 21 - Forum (22. kare) - Kırmızı
            new Property
            {
                Id = 21,
                Name = "Forum",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Kirmizi,
                ColorHex = "#EF4444",
                Price = 220,
                BaseRent = 18,
                FullSetRent = 36,
                Rent1House = 90,
                Rent2Houses = 250,
                Rent3Houses = 700,
                Rent4Houses = 875,
                RentHotel = 1050,
                HouseCost = 150
            },

            // 22 - Nasip (23. kare)
            new Property
            {
                Id = 22,
                Name = "Nasip",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kirmizi,
                ColorHex = "#F59E0B",
                Price = 0
            },

            // 23 - Opsmall (24. kare) - Kırmızı
            new Property
            {
                Id = 23,
                Name = "Opsmall",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Kirmizi,
                ColorHex = "#EF4444",
                Price = 220,
                BaseRent = 18,
                FullSetRent = 36,
                Rent1House = 90,
                Rent2Houses = 250,
                Rent3Houses = 700,
                Rent4Houses = 875,
                RentHotel = 1050,
                HouseCost = 150
            },

            // 24 - Sera Kütahya AVM (25. kare) - Kırmızı
            new Property
            {
                Id = 24,
                Name = "Sera Kütahya AVM",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Kirmizi,
                ColorHex = "#EF4444",
                Price = 240,
                BaseRent = 20,
                FullSetRent = 40,
                Rent1House = 100,
                Rent2Houses = 300,
                Rent3Houses = 750,
                Rent4Houses = 925,
                RentHotel = 1100,
                HouseCost = 150
            },

            // 25 - Can Pide Salonu (26. kare) - Uğrak Noktası
            new Property
            {
                Id = 25,
                Name = "Can Pide Salonu",
                Type = PropertyType.UgrakNoktasi,
                Color = PropertyColor.UgrakNoktasi,
                ColorHex = "#64748B",
                Price = 200,
                BaseRent = 25,
                RailroadRent1 = 25,
                RailroadRent2 = 50,
                RailroadRent3 = 100,
                RailroadRent4 = 200
            },

            // 26 - Bey Camii (27. kare) - Sarı
            new Property
            {
                Id = 26,
                Name = "Bey Camii",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Sari,
                ColorHex = "#EAB308",
                Price = 260,
                BaseRent = 22,
                FullSetRent = 44,
                Rent1House = 110,
                Rent2Houses = 330,
                Rent3Houses = 800,
                Rent4Houses = 975,
                RentHotel = 1150,
                HouseCost = 150
            },

            // 27 - Dönenler Camii (28. kare) - Sarı
            new Property
            {
                Id = 27,
                Name = "Dönenler Camii",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Sari,
                ColorHex = "#EAB308",
                Price = 260,
                BaseRent = 22,
                FullSetRent = 44,
                Rent1House = 110,
                Rent2Houses = 330,
                Rent3Houses = 800,
                Rent4Houses = 975,
                RentHotel = 1150,
                HouseCost = 150
            },

            // 28 - Doğalgaz İdaresi (29. kare) - Kamu Hizmeti
            new Property
            {
                Id = 28,
                Name = "Doğalgaz İdaresi",
                Type = PropertyType.KamuHizmetti,
                Color = PropertyColor.KamuHizmetti,
                ColorHex = "#06B6D4",
                Price = 150,
                BaseRent = 0,
                UtilityMultiplier1 = 4,
                UtilityMultiplier2 = 10
            },

            // 29 - Kütahya Ulu Camii (30. kare) - Sarı
            new Property
            {
                Id = 29,
                Name = "Kütahya Ulu Camii",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Sari,
                ColorHex = "#EAB308",
                Price = 280,
                BaseRent = 24,
                FullSetRent = 48,
                Rent1House = 120,
                Rent2Houses = 360,
                Rent3Houses = 850,
                Rent4Houses = 1025,
                RentHotel = 1200,
                HouseCost = 150
            },

            // 30 - Kodese Gir (31. kare) - Kodes
            new Property
            {
                Id = 30,
                Name = "Kodese Gir",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#DC2626",
                Price = 0
            },

            // 31 - Bornova (32. kare) - Yeşil
            new Property
            {
                Id = 31,
                Name = "Bornova",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Yesil,
                ColorHex = "#22C55E",
                Price = 300,
                BaseRent = 26,
                FullSetRent = 52,
                Rent1House = 130,
                Rent2Houses = 390,
                Rent3Houses = 900,
                Rent4Houses = 1100,
                RentHotel = 1275,
                HouseCost = 200
            },

            // 32 - İncek (33. kare) - Yeşil
            new Property
            {
                Id = 32,
                Name = "İncek",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Yesil,
                ColorHex = "#22C55E",
                Price = 300,
                BaseRent = 26,
                FullSetRent = 52,
                Rent1House = 130,
                Rent2Houses = 390,
                Rent3Houses = 900,
                Rent4Houses = 1100,
                RentHotel = 1275,
                HouseCost = 200
            },

            // 33 - Kamu Fonu (34. kare)
            new Property
            {
                Id = 33,
                Name = "Kamu Fonu",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#06B6D4",
                Price = 0
            },

            // 34 - Efeler (35. kare) - Yeşil
            new Property
            {
                Id = 34,
                Name = "Efeler",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Yesil,
                ColorHex = "#22C55E",
                Price = 320,
                BaseRent = 28,
                FullSetRent = 56,
                Rent1House = 150,
                Rent2Houses = 450,
                Rent3Houses = 1000,
                Rent4Houses = 1200,
                RentHotel = 1400,
                HouseCost = 200
            },

            // 35 - AS Global Market (36. kare) - Uğrak Noktası
            new Property
            {
                Id = 35,
                Name = "AS Global Market",
                Type = PropertyType.UgrakNoktasi,
                Color = PropertyColor.UgrakNoktasi,
                ColorHex = "#64748B",
                Price = 200,
                BaseRent = 25,
                RailroadRent1 = 25,
                RailroadRent2 = 50,
                RailroadRent3 = 100,
                RailroadRent4 = 200
            },

            // 36 - Nasip (37. kare)
            new Property
            {
                Id = 36,
                Name = "Nasip",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Yesil,
                ColorHex = "#F59E0B",
                Price = 0
            },

            // 37 - Cihanoğlu Külliyesi (38. kare) - Lacivert
            new Property
            {
                Id = 37,
                Name = "Cihanoğlu Külliyesi",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Lacivert,
                ColorHex = "#1E3A8A",
                Price = 350,
                BaseRent = 35,
                FullSetRent = 70,
                Rent1House = 175,
                Rent2Houses = 500,
                Rent3Houses = 1100,
                Rent4Houses = 1300,
                RentHotel = 1500,
                HouseCost = 200
            },

            // 38 - Lüks Vergisi (39. kare)
            new Property
            {
                Id = 38,
                Name = "Lüks Vergisi",
                Type = PropertyType.OzelKare,
                Color = PropertyColor.Kahverengi,
                ColorHex = "#DC2626",
                Price = 0,
                BaseRent = 100 // Vergi bedeli
            },

            // 39 - Nuru Bedii (40. kare) - Lacivert
            new Property
            {
                Id = 39,
                Name = "Nuru Bedii",
                Type = PropertyType.Arsa,
                Color = PropertyColor.Lacivert,
                ColorHex = "#1E3A8A",
                Price = 400,
                BaseRent = 50,
                FullSetRent = 100,
                Rent1House = 200,
                Rent2Houses = 600,
                Rent3Houses = 1400,
                Rent4Houses = 1700,
                RentHotel = 2000,
                HouseCost = 200
            }
        };

        // Renk gruplarına göre mülk ID'leri (eşit inşa kontrolü için)
        public static readonly Dictionary<PropertyColor, List<int>> ColorGroups = new()
        {
            { PropertyColor.Kahverengi, new List<int> { 1, 3 } },
            { PropertyColor.AcikMavi, new List<int> { 6, 8, 9 } },
            { PropertyColor.Pembe, new List<int> { 11, 13, 14 } },
            { PropertyColor.Turuncu, new List<int> { 16, 18, 19 } },
            { PropertyColor.Kirmizi, new List<int> { 21, 23, 24 } },
            { PropertyColor.Sari, new List<int> { 26, 27, 29 } },
            { PropertyColor.Yesil, new List<int> { 31, 32, 34 } },
            { PropertyColor.Lacivert, new List<int> { 37, 39 } }
        };

        // Uğrak Noktası ID'leri
        public static readonly List<int> RailroadIds = new() { 5, 15, 25, 35 };

        // Kamu Hizmeti ID'leri
        public static readonly List<int> UtilityIds = new() { 12, 28 };

        // Nasip Kartları (16 adet)
        public static readonly Card[] NasipCards = new Card[]
        {
            new Card { Id = 1, Type = CardType.Nasip, Title = "Başlangıç Noktasına İlerle", Description = "Başlangıca git, +200 TL al.", ActionType = CardActionType.GoToStart, TargetPosition = 0, MoneyAmount = 200 },
            new Card { Id = 2, Type = CardType.Nasip, Title = "Nuru Bedii Ziyareti", Description = "Nuru Bedii'ye (40. kare) ilerle.", ActionType = CardActionType.GoToProperty, TargetPosition = 39 },
            new Card { Id = 3, Type = CardType.Nasip, Title = "Cep İstasyonu'na Yolculuk", Description = "Cep İstasyonu'na (6. kare) ilerle (Başlangıçtan geçerse +200 TL).", ActionType = CardActionType.GoToProperty, TargetPosition = 5 },
            new Card { Id = 4, Type = CardType.Nasip, Title = "Sera Kütahya AVM'ye Git", Description = "Sera Kütahya AVM'ye (25. kare) ilerle (Başlangıçtan geçerse +200 TL).", ActionType = CardActionType.GoToProperty, TargetPosition = 24 },
            new Card { Id = 5, Type = CardType.Nasip, Title = "İstiklal Mahallesi'ne İlerle", Description = "İstiklal Mahallesi'ne (15. kare) ilerle (Başlangıçtan geçerse +200 TL).", ActionType = CardActionType.GoToProperty, TargetPosition = 14 },
            new Card { Id = 6, Type = CardType.Nasip, Title = "En Yakın Uğrak Noktasına İlerle", Description = "En yakın Uğrak Noktası'na git. Sahibi varsa normal kiranın 1,5 katını öde; küsurat yukarı yuvarlanır.", ActionType = CardActionType.GoToNearestUgrakNoktasi },
            new Card { Id = 7, Type = CardType.Nasip, Title = "En Yakın Uğrak Noktasına İlerle", Description = "En yakın Uğrak Noktası'na git. Sahibi varsa normal kiranın 1,5 katını öde; küsurat yukarı yuvarlanır.", ActionType = CardActionType.GoToNearestUgrakNoktasi },
            new Card { Id = 8, Type = CardType.Nasip, Title = "En Yakın Kamu Hizmetine İlerle", Description = "En yakın Kamu Hizmeti'ne git. Sahibi varsa yeniden zar at ve toplamın 10 katını öde. Sahipsizse satın alma teklifi çıkar.", ActionType = CardActionType.GoToNearestKamuHizmeti },
            new Card { Id = 9, Type = CardType.Nasip, Title = "Kâr Payı Dağıtımı", Description = "Kamu Fonu'ndan +50 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 50 },
            new Card { Id = 10, Type = CardType.Nasip, Title = "Tasarruf ve Bereket Ödülü", Description = "Kamu Fonu'ndan +150 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 150 },
            new Card { Id = 11, Type = CardType.Nasip, Title = "Kodes'ten Ücretsiz Çıkış Kartı", Description = "Oyuncunun envanterine eklenir.", ActionType = CardActionType.KodesExitCard },
            new Card { Id = 12, Type = CardType.Nasip, Title = "3 Kare Geri Git", Description = "Bulduğun yerden 3 kare geri git ve o karenin kuralını uygula.", ActionType = CardActionType.GoBack3Spaces },
            new Card { Id = 13, Type = CardType.Nasip, Title = "Doğrudan Kodes'e Gir", Description = "Başlangıçtan geçmeden ve 200 TL almadan 11. kareye (Kodes) git.", ActionType = CardActionType.GoToKodes, TargetPosition = 10 },
            new Card { Id = 14, Type = CardType.Nasip, Title = "Mülk Tadilat ve Bakım Masrafı", Description = "Sahip olunan her ev için 25 TL, her konak için 100 TL Kamu Fonu'na öde.", ActionType = CardActionType.PayPerHouse, HouseCost = 25, HotelCost = 100 },
            new Card { Id = 15, Type = CardType.Nasip, Title = "Hız Cezası", Description = "Kamu Fonu'na 15 TL öde.", ActionType = CardActionType.PayMoney, MoneyAmount = 15 },
            new Card { Id = 16, Type = CardType.Nasip, Title = "Grup İkramı", Description = "Diğer her oyuncuya 50 TL öde.", ActionType = CardActionType.PayEachPlayer, MoneyAmount = 50 }
        };

        // Kamu Fonu Kartları (16 adet)
        public static readonly Card[] KamuFonuCards = new Card[]
        {
            new Card { Id = 1, Type = CardType.KamuFonu, Title = "Başlangıç Noktasına İlerle", Description = "Başlangıca git, +200 TL al.", ActionType = CardActionType.GoToStart, TargetPosition = 0, MoneyAmount = 200 },
            new Card { Id = 2, Type = CardType.KamuFonu, Title = "Kamu Fonu Hesap Hatası (Lehine)", Description = "Kamu Fonu'ndan +200 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 200 },
            new Card { Id = 3, Type = CardType.KamuFonu, Title = "Sağlık ve Muayene Masrafı", Description = "Kamu Fonu'na 50 TL öde.", ActionType = CardActionType.PayMoney, MoneyAmount = 50 },
            new Card { Id = 4, Type = CardType.KamuFonu, Title = "Ticari Satış Geliri", Description = "Kamu Fonu'ndan +50 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 50 },
            new Card { Id = 5, Type = CardType.KamuFonu, Title = "Kodes'ten Ücretsiz Çıkış Kartı", Description = "Oyuncunun envanterine eklenir.", ActionType = CardActionType.KodesExitCard },
            new Card { Id = 6, Type = CardType.KamuFonu, Title = "Doğrudan Kodes'e Gir", Description = "Başlangıçtan geçmeden ve 200 TL almadan 11. kareye (Kodes) git.", ActionType = CardActionType.GoToKodes, TargetPosition = 10 },
            new Card { Id = 7, Type = CardType.KamuFonu, Title = "Hayır ve Dayanışma Günü", Description = "Diğer her oyuncudan +10 TL al.", ActionType = CardActionType.ReceiveFromEach, MoneyAmount = 10 },
            new Card { Id = 8, Type = CardType.KamuFonu, Title = "İpotek Geliri", Description = "Kamu Fonu'ndan +100 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 100 },
            new Card { Id = 9, Type = CardType.KamuFonu, Title = "Vergi İadesi", Description = "Kamu Fonu'ndan +20 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 20 },
            new Card { Id = 10, Type = CardType.KamuFonu, Title = "Hediyeleşme", Description = "Diğer her oyuncudan +10 TL hediye al.", ActionType = CardActionType.ReceiveFromEach, MoneyAmount = 10 },
            new Card { Id = 11, Type = CardType.KamuFonu, Title = "Katılım Payı Ödemesi", Description = "Kamu Fonu'ndan +100 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 100 },
            new Card { Id = 12, Type = CardType.KamuFonu, Title = "Eğitim ve Okul Katkı Payı", Description = "Kamu Fonu'na 50 TL öde.", ActionType = CardActionType.PayMoney, MoneyAmount = 50 },
            new Card { Id = 13, Type = CardType.KamuFonu, Title = "Hizmet Bedeli", Description = "Kamu Fonu'ndan +25 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 25 },
            new Card { Id = 14, Type = CardType.KamuFonu, Title = "Altyapı ve Yol Bakım Katkısı", Description = "Sahip olunan her ev için 40 TL, her konak için 115 TL Kamu Fonu'na öde.", ActionType = CardActionType.PayPerHouse, HouseCost = 40, HotelCost = 115 },
            new Card { Id = 15, Type = CardType.KamuFonu, Title = "Kültür ve Sanat Ödülü", Description = "Kamu Fonu'ndan +10 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 10 },
            new Card { Id = 16, Type = CardType.KamuFonu, Title = "Miras Payı", Description = "Kamu Fonu'ndan +100 TL al.", ActionType = CardActionType.ReceiveMoney, MoneyAmount = 100 }
        };

        // Kamu Fonu ve Nasip kareleri (0 tabanlı)
        public static readonly int[] KamuFonuPositions = { 2, 17, 33 };
        public static readonly int[] NasipPositions = { 7, 22, 36 };

        /// <summary>
        /// Oyundaki toplam Kodes çıkış kartı sayısı (Nasip 11 + Kamu Fonu 5). Masada yalnızca
        /// bu kadar kart vardır; oyuncular bunları toplayabilir ama fazlası dağıtılamaz.
        /// </summary>
        public static readonly int KodesExitCardTotal =
            NasipCards.Count(c => c.ActionType == CardActionType.KodesExitCard) +
            KamuFonuCards.Count(c => c.ActionType == CardActionType.KodesExitCard);

        // Oyun sabitleri
        public const int StartMoney = 1500;
        public const int PassStartBonus = 200;
        public const int StartPosition = 0;
        public const int TellidedePosition = 4;
        public const int KodesPosition = 10;
        public const int FreeParkingPosition = 20;
        public const int GoToKodesPosition = 30;
        public const int LuxuryTaxPosition = 38;
        public const int TaxTellidede = 200;
        public const int TaxLuxury = 100;
        public const int KodesFine = 50;
        public const int KodesMaxTurns = 3;
        public const int MaxConsecutiveDoubles = 3;
        public const int MaxBuildingLevel = 5; // 4 ev + 1 konak
        public const int MaxPlayers = 6;
        public const int MinPlayers = 2;
        public const int BoardSize = 40;
        public const int MortgageRatePercent = 50;
        public const int UnmortgageFeePercent = 10;
        public const int HouseSaleRefundPercent = 50;
        public const int KamuFonuSalePercent = 75;
        public const int UgrakNoktasiCardRentPercent = 150;
        public const int UtilityCardRentMultiplier = 10;

        // Oyun modu sabitleri
        public const int YildirimDefaultRounds = 15;
        public const int YildirimMinRounds = 2;
        public const int YildirimMaxRounds = 99;
        public static readonly int[] YildirimRoundPresets = { 10, 15, 20 };

        public const int MirasDefaultTargetWealth = 3000;
        public const int MirasMinTargetWealth = StartMoney + 100;
        public const int MirasMaxTargetWealth = 500000;
        public static readonly int[] MirasTargetPresets = { 2500, 3000, 4000 };

        // Miras modunda servet ve Kamu Fonu satış değeri; yapı satış iadesi sonsuz
        // kur-sat kazancını önlemek için oyun içinde HouseSaleRefundPercent'te kalır.
        public const int MirasPropertyWealthPercent = 80;
        public const int MirasStructureWealthPercent = 125;

        // Özelleştirilebilir şablon: varsayılan ad, dosya türü ve alan sınırları
        public const string DefaultBoardName = "Tontikopoly";
        public const string TemplateArchiveType = "TontikopolySablon";
        public const int MaxBoardNameLength = 40;
        // Varsayılan en uzun kare adı 51 karakterdir ("Şehit Savcı Mehmet Selim Kiraz İmam Hatip Ortaokulu").
        public const int MaxSquareNameLength = 64;
        public const int MaxCardTitleLength = 80;
        public const int MaxCardTextLength = 400;

        public const int MinStartMoney = 100;
        public const int MaxStartMoney = 100000;
        public const int MinPassStartBonus = 0;
        public const int MaxPassStartBonus = 10000;
        public const int MinKodesFine = 0;
        public const int MaxKodesFine = 10000;
        public const int MaxDeedAmount = 1000000;
        public const int MaxRentAmount = 1000000;
        public const int MaxCardAmount = 1000000;
        public const int MinUtilityMultiplier = 1;
        public const int MaxUtilityMultiplier = 100;

        /// <summary>Bağış/vergi ödeten özel kareler (tutarı BaseRent alanında tutulur).</summary>
        public static bool IsFeeSquare(int id) => id == TellidedePosition || id == LuxuryTaxPosition;
    }
}