using MoveLens.Domain.Entertainment.Enums;
using MoveLens.Domain.Transport.Enums;

namespace MoveLens.Infrastructure.Persistence.Data.Constants;

public static class SeedDataConstants
{
    public static class Governorates
    {
        public static readonly Guid CairoId = Guid.Parse("b1c9e3a0-3e2b-4e1a-8b1a-0e1a2b3c4d5e");
        public const string CairoName = "Cairo";
    }

    public static class Stations
    {
        public static readonly (Guid Id, string Name) Ramses = (Guid.Parse("a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1"), "Ramses Station (Main)");
        public static readonly (Guid Id, string Name) Sadat = (Guid.Parse("a2a2a2a2-a2a2-a2a2-a2a2-a2a2a2a2a2a2"), "Sadat Station (Tahrir)");
        public static readonly (Guid Id, string Name) Attaba = (Guid.Parse("a3a3a3a3-a3a3-a3a3-a3a3-a3a3a3a3a3a3"), "Attaba Station");
        public static readonly (Guid Id, string Name) Abbassia = (Guid.Parse("a4a4a4a4-a4a4-a4a4-a4a4-a4a4a4a4a4a4"), "Abbassia Station");
        public static readonly (Guid Id, string Name) Heliopolis = (Guid.Parse("a5a5a5a5-a5a5-a5a5-a5a5-a5a5a5a5a5a5"), "Heliopolis (El Korba)");
        public static readonly (Guid Id, string Name) Maadi = (Guid.Parse("a6a6a6a6-a6a6-a6a6-a6a6-a6a6a6a6a6a6"), "Maadi (Degla)");
        public static readonly (Guid Id, string Name) Helwan = (Guid.Parse("a7a7a7a7-a7a7-a7a7-a7a7-a7a7a7a7a7a7"), "Helwan Station");
        public static readonly (Guid Id, string Name) ElMarg = (Guid.Parse("a8a8a8a8-a8a8-a8a8-a8a8-a8a8a8a8a8a8"), "El Marg Station");
        public static readonly (Guid Id, string Name) Zamalek = (Guid.Parse("a9a9a9a9-a9a9-a9a9-a9a9-a9a9a9a9a9a9"), "Zamalek Station");
        public static readonly (Guid Id, string Name) Shubra = (Guid.Parse("b0b0b0b0-b0b0-b0b0-b0b0-b0b0b0b0b0b0"), "Shubra Station");

        public static readonly List<(Guid Id, string Name)> All =
        [
            Ramses, Sadat, Attaba, Abbassia, Heliopolis, Maadi, Helwan, ElMarg, Zamalek, Shubra
        ];
    }

    public static class Places
    {
        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) EgyptianMuseum = (
            Guid.Parse("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c1c1"),
            "The Egyptian Museum",
            "Historic museum housing the world's largest collection of Pharaonic antiquities.",
            PlaceCategory.Museum,
            "Tahrir Square, Downtown Cairo",
            [OutingMood.Family, OutingMood.Cultural],
            ["https://images.unsplash.com/photo-1544216717-3bbf52512659"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) CairoTower = (
            Guid.Parse("c2c2c2c2-c2c2-c2c2-c2c2-c2c2c2c2c2c2"),
            "Cairo Tower",
            "Iconic lattice tower offering 360-degree views of Cairo and the Nile.",
            PlaceCategory.Landmark,
            "Zamalek, Cairo",
            [OutingMood.Romantic, OutingMood.Youthful],
            ["https://images.unsplash.com/photo-1552944150-6dd1180e5999"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) KhanKhalili = (
            Guid.Parse("c3c3c3c3-c3c3-c3c3-c3c3-c3c3c3c3c3c3"),
            "Khan el-Khalili Bazaar",
            "Famous souq and bazaar in the historic center of Cairo.",
            PlaceCategory.Landmark,
            "El-Gamaleya, Cairo",
            [OutingMood.Youthful, OutingMood.Cultural],
            ["https://images.unsplash.com/photo-1621236304895-62586acc830b"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) AlAzharPark = (
            Guid.Parse("c4c4c4c4-c4c4-c4c4-c4c4-c4c4c4c4c4c4"),
            "Al-Azhar Park",
            "Stunning green space offering panoramic views of the Citadel and Old Cairo.",
            PlaceCategory.Park,
            "Salah Salem St, Cairo",
            [OutingMood.Family, OutingMood.Calm, OutingMood.Romantic],
            ["https://images.unsplash.com/photo-1582234372722-50d7ccc30ebd"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) Citadel = (
            Guid.Parse("c5c5c5c5-c5c5-c5c5-c5c5-c5c5c5c5c5c5"),
            "Saladin Citadel of Cairo",
            "Medieval Islamic fortification built by Salah ad-Din on Mokattam Hill.",
            PlaceCategory.Landmark,
            "Al Abageyah, Cairo",
            [OutingMood.Cultural, OutingMood.Family],
            ["https://images.unsplash.com/photo-1610433298244-672535099235"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) BaronPalace = (
            Guid.Parse("c6c6c6c6-c6c6-c6c6-c6c6-c6c6c6c6c6c6"),
            "Baron Empain Palace",
            "Unique Indian-inspired palace in the heart of Heliopolis.",
            PlaceCategory.Landmark,
            "El-Orouba St, Heliopolis, Cairo",
            [OutingMood.Cultural, OutingMood.Calm],
            ["https://images.unsplash.com/photo-1625892556535-6490333069c9"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) OperaHouse = (
            Guid.Parse("c7c7c7c7-c7c7-c7c7-c7c7-c7c7c7c7c7c7"),
            "Cairo Opera House",
            "Primary performing arts venue in the Egyptian capital.",
            PlaceCategory.Landmark,
            "Gezira Island, Zamalek, Cairo",
            [OutingMood.Calm, OutingMood.Cultural],
            ["https://images.unsplash.com/photo-1552944150-6dd1180e5999"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) ReligiousComplex = (
            Guid.Parse("c8c8c8c8-c8c8-c8c8-c8c8-c8c8c8c8c8c8"),
            "The Religious Complex",
            "Historic area containing the Hanging Church, Ben Ezra Synagogue, and Amr ibn al-As Mosque.",
            PlaceCategory.Landmark,
            "Old Cairo, Cairo",
            [OutingMood.Cultural, OutingMood.Calm],
            ["https://images.unsplash.com/photo-1586074211130-994191490924"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) CityStars = (
            Guid.Parse("c9c9c9c9-c9c9-c9c9-c9c9-c9c9c9c9c9c9"),
            "City Stars Mall",
            "One of the largest and most luxurious shopping centers in Egypt.",
            PlaceCategory.ShoppingMall,
            "Nasr City, Cairo",
            [OutingMood.Youthful, OutingMood.Family],
            ["https://images.unsplash.com/photo-1600671371601-96d0e23891ca"]
        );

        public static readonly (Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos) MoezStreet = (
            Guid.Parse("d0d0d0d0-d0d0-d0d0-d0d0-d0d0d0d0d0d0"),
            "Al Moez Street",
            "One of the oldest and most historic streets in the world, filled with Islamic architecture.",
            PlaceCategory.Landmark,
            "El-Gamaleya, Cairo",
            [OutingMood.Cultural, OutingMood.Youthful],
            ["https://images.unsplash.com/photo-1572252009286-268acec5ca0a"]
        );

        public static readonly List<(Guid Id, string Name, string Desc, PlaceCategory Cat, string Addr, List<OutingMood> Moods, List<string> Photos)> All =
        [
            EgyptianMuseum, CairoTower, KhanKhalili, AlAzharPark, Citadel, BaronPalace, OperaHouse, ReligiousComplex, CityStars, MoezStreet
        ];
    }

    public static class Restaurants
    {
        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) SobhyKaber = (
            Guid.Parse("d1d1d1d1-d1d1-d1d1-d1d1-d1d1d1d1d1d1"),
            "Sobhy Kaber",
            "Legendary Egyptian grill and meat dishes.",
            "+20122000001",
            "Rod El Farag, Cairo",
            "12:00 PM - 2:00 AM",
            true,
            "15% off on Family Platters",
            ["https://images.unsplash.com/photo-1603360946369-dc9bb6258143"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) AbouTarek = (
            Guid.Parse("d2d2d2d2-d2d2-d2d2-d2d2-d2d2d2d2d2d2"),
            "Abou Tarek",
            "World-famous koshary restaurant in downtown.",
            "+20122000002",
            "Champollion St, Downtown Cairo",
            "10:00 AM - 12:00 AM",
            false,
            "",
            ["https://images.unsplash.com/photo-1512621776951-a57141f2eefd"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Zooba = (
            Guid.Parse("d3d3d3d3-d3d3-d3d3-d3d3-d3d3d3d3d3d3"),
            "Zooba",
            "Gourmet Egyptian street food with a modern twist.",
            "+20122000003",
            "26th of July St, Zamalek, Cairo",
            "8:00 AM - 1:00 AM",
            true,
            "Complimentary Dessert",
            ["https://images.unsplash.com/photo-1544124499-173c62161d9e"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) NaguibMahfouz = (
            Guid.Parse("d4d4d4d4-d4d4-d4d4-d4d4-d4d4d4d4d4d4"),
            "Naguib Mahfouz Cafe",
            "Classic cafe in Khan el-Khalili named after the Nobel laureate.",
            "+20122000004",
            "Khan el-Khalili, Cairo",
            "10:00 AM - 12:00 AM",
            false,
            "",
            ["https://images.unsplash.com/photo-1554118811-1e0d58224f24"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Felfela = (
            Guid.Parse("d5d5d5d5-d5d5-d5d5-d5d5-d5d5d5d5d5d5"),
            "Felfela",
            "Authentic Egyptian cuisine in a unique rustic setting.",
            "+20122000005",
            "Talaat Harb St, Downtown Cairo",
            "12:00 PM - 12:00 AM",
            false,
            "",
            ["https://images.unsplash.com/photo-1559339352-11d035aa65de"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) AbouHaidar = (
            Guid.Parse("d6d6d6d6-d6d6-d6d6-d6d6-d6d6d6d6d6d6"),
            "Abou Haidar",
            "Best shawerma in Heliopolis since decades.",
            "+20122000006",
            "Ibrahim El-Lakkani St, Heliopolis, Cairo",
            "11:00 AM - 11:00 PM",
            false,
            "",
            ["https://images.unsplash.com/photo-1561651823-34feb02250e4"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Culina = (
            Guid.Parse("d7d7d7d7-d7d7-d7d7-d7d7-d7d7d7d7d7d7"),
            "Culina",
            "Elegant fine dining at the Nile Ritz-Carlton.",
            "+20122000007",
            "Corniche El Nil, Cairo",
            "1:00 PM - 11:00 PM",
            false,
            "",
            ["https://images.unsplash.com/photo-1514362545857-3bc16c4c7d1b"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Crimson = (
            Guid.Parse("d8d8d8d8-d8d8-d8d8-d8d8-d8d8d8d8d8d8"),
            "Crimson Bar & Grill",
            "Rooftop dining with spectacular Nile views.",
            "+20122000008",
            "Abou El Feda St, Zamalek, Cairo",
            "12:00 PM - 2:00 AM",
            true,
            "Buy 1 Get 1 on Cocktails (6-8 PM)",
            ["https://images.unsplash.com/photo-1414235077428-338989a2e8c0"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Andrea = (
            Guid.Parse("d9d9d9d9-d9d9-d9d9-d9d9-d9d9d9d9d9d9"),
            "Andrea Mariouteya",
            "Famous grilled chicken in a traditional garden setting.",
            "+20122000009",
            "New Giza Road (Cairo Side), Cairo",
            "1:00 PM - 12:00 AM",
            false,
            "",
            ["https://images.unsplash.com/photo-1555939594-58d7cb561ad1"]
        );

        public static readonly (Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos) Oldish = (
            Guid.Parse("d0d0d0d0-d0d0-d0d0-d0d0-d0d0d0d0d0d0"),
            "Oldish",
            "Cozy cafe with home-style Egyptian food and vintage vibes.",
            "+20122000010",
            "Mohamed Mahmoud St, Downtown Cairo",
            "9:00 AM - 1:00 AM",
            false,
            "",
            ["https://images.unsplash.com/photo-1467003909585-2f8a72700288"]
        );

        public static readonly List<(Guid Id, string Name, string Desc, string Phone, string Addr, string Hours, bool HasOffer, string OfferTitle, List<string> Photos)> All =
        [
            SobhyKaber, AbouTarek, Zooba, NaguibMahfouz, Felfela, AbouHaidar, Culina, Crimson, Andrea, Oldish
        ];
    }

    public static class Users
    {
        public static readonly (Guid Id, string FullName, string Email) Ahmed = (Guid.Parse("e1e1e1e1-e1e1-e1e1-e1e1-e1e1e1e1e1e1"), "Ahmed Hassan", "ahmed.hassan@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Fatma = (Guid.Parse("e2e2e2e2-e2e2-e2e2-e2e2-e2e2e2e2e2e2"), "Fatma Ali", "fatma.ali@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Sara = (Guid.Parse("e3e3e3e3-e3e3-e3e3-e3e3-e3e3e3e3e3e3"), "Sara Mohamed", "sara.mohamed@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Khaled = (Guid.Parse("e4e4e4e4-e4e4-e4e4-e4e4-e4e4e4e4e4e4"), "Khaled Nasser", "khaled.nasser@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Omar = (Guid.Parse("e5e5e5e5-e5e5-e5e5-e5e5-e5e5e5e5e5e5"), "Omar Ibrahim", "omar.ibrahim@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Nada = (Guid.Parse("e6e6e6e6-e6e6-e6e6-e6e6-e6e6e6e6e6e6"), "Nada Youssef", "nada.youssef@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Nour = (Guid.Parse("e7e7e7e7-e7e7-e7e7-e7e7-e7e7e7e7e7e7"), "Nour Samir", "nour.samir@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Karim = (Guid.Parse("e8e8e8e8-e8e8-e8e8-e8e8-e8e8e8e8e8e8"), "Karim Mostafa", "karim.mostafa@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Hana = (Guid.Parse("e9e9e9e9-e9e9-e9e9-e9e9-e9e9e9e9e9e9"), "Hana Tarek", "hana.tarek@gmail.com");
        public static readonly (Guid Id, string FullName, string Email) Youssef = (Guid.Parse("e0e0e0e0-e0e0-e0e0-e0e0-e0e0e0e0e0e0"), "Youssef Gamal", "youssef.gamal@gmail.com");

        public static readonly List<(Guid Id, string FullName, string Email)> All =
        [
            Ahmed, Fatma, Sara, Khaled, Omar, Nada, Nour, Karim, Hana, Youssef
        ];
    }
}
