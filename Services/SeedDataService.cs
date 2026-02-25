using NineArchTourBuilder.Models;

namespace NineArchTourBuilder.Services;

public class SeedDataService
{
    public List<Hotel> GetHotels() => new()
    {
        new Hotel
        {
            Id = 1,
            Name = "Vivanta Airport Garden Hotel",
            StarRating = "5 Star",
            Location = "Negombo",
            Description = "A luxurious 5-star property near Bandaranaike International Airport, offering modern amenities, a stunning pool area, and easy access to Negombo Beach. Perfect for relaxation after a long flight.",
            ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 2,
            Name = "The Golden Crown Hotel",
            StarRating = "5 Star",
            Location = "Kandy",
            Description = "The Golden Crown Hotel is a marvel of a structure capturing the proud unique Kandyan history in a modern contemporary setting. Kandy is the last kingdom of the ancient kings' era and the resting place of the sacred tooth relic of Lord Buddha.",
            ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 3,
            Name = "The Golden Ridge Hotel",
            StarRating = "5 Star",
            Location = "Nuwara Eliya",
            Description = "Nestled in the misty hills of Nuwara Eliya, The Golden Ridge Hotel offers breathtaking views of tea plantations and mountains. Experience the colonial charm of 'Little England' with modern luxury amenities.",
            ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 4,
            Name = "Araliya Green City",
            StarRating = "5 Star",
            Location = "Nuwara Eliya",
            Description = "Araliya Green City is situated in Nuwara Eliya. The property has a restaurant and shared lounge. Hakgala Botanical Garden is 8 km away. The rooms are fitted with flat-screen TV with satellite channels and a private bathroom with free toiletries.",
            ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 5,
            Name = "Courtyard by Marriott",
            StarRating = "5 Star",
            Location = "Colombo",
            Description = "Located in the heart of Colombo, Courtyard by Marriott offers contemporary luxury with panoramic city views. Steps away from shopping, dining, and cultural attractions in Sri Lanka's vibrant capital.",
            ImageUrl = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?w=600&h=400&fit=crop",
            FoodType = "Multi-cuisine"
        },
        new Hotel
        {
            Id = 6,
            Name = "Taj Bentota Resort & Spa",
            StarRating = "5 Star",
            Location = "Bentota",
            Description = "Vivanta signifies a zesty, chic and vibrant take on travel and lifestyle. Set on the golden beaches of Bentota, this resort offers a world-class spa, water sports, and exquisite dining experiences.",
            ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=600&h=400&fit=crop",
            FoodType = "Asian, Mediterranean, European"
        },
        new Hotel
        {
            Id = 7,
            Name = "Heritance Kandalama",
            StarRating = "5 Star",
            Location = "Dambulla",
            Description = "A Geoffrey Bawa masterpiece built into a rock face overlooking Kandalama Lake. This eco-luxury hotel offers stunning views of Sigiriya Rock and is surrounded by lush tropical forest.",
            ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 8,
            Name = "Cinnamon Wild Yala",
            StarRating = "4 Star",
            Location = "Yala",
            Description = "An eco-lodge bordering Yala National Park, offering a unique wildlife experience. Wake up to the sounds of nature and enjoy safari excursions to spot leopards, elephants, and exotic birds.",
            ImageUrl = "https://images.unsplash.com/photo-1590073242678-70ee3fc28e8e?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 9,
            Name = "Jetwing Lighthouse",
            StarRating = "5 Star",
            Location = "Galle",
            Description = "A stunning Geoffrey Bawa-designed hotel perched on a rocky headland south of Galle Fort. Features beautiful architecture, ocean views, and proximity to the UNESCO World Heritage Galle Fort.",
            ImageUrl = "https://images.unsplash.com/photo-1559599238-308793637427?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        },
        new Hotel
        {
            Id = 10,
            Name = "98 Acres Resort & Spa",
            StarRating = "4 Star",
            Location = "Ella",
            Description = "Perched on a scenic hilltop in Ella, 98 Acres Resort offers panoramic views of Ella Rock and Little Adam's Peak. An eco-friendly boutique resort surrounded by tea plantations and misty mountains.",
            ImageUrl = "https://images.unsplash.com/photo-1596394516093-501ba68a0ba6?w=600&h=400&fit=crop",
            FoodType = "Sri Lankan / International"
        }
    };

    public List<ItineraryTemplate> GetItineraryTemplates() => new()
    {
        new ItineraryTemplate
        {
            Id = 1,
            RouteName = "Arrival / Negombo",
            Description = "- Meet & greet on arrival at Bandaranaike International Airport\n- Transfer to Negombo (approx. 15 mins)\n- Check-in and relax at the hotel\n- Evening leisure walk along Negombo Beach\n- Boat ride through Negombo Lagoon or Dutch Canal",
            Highlights = "Coastal vibes, seafood dining, relaxation",
            ImageUrl = "https://images.unsplash.com/photo-1586523969104-47e5702e5018?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 2,
            RouteName = "Negombo \u2192 Kandy",
            Description = "- After breakfast at hotel, drive to Kandy (approx. 3.5 hrs)\n- En route visit Pinnawala Elephant Orphanage\n- Stop at Spice Garden \u2013 Mawanella\n- Afternoon city tour of Kandy:\n  - Temple of the Sacred Tooth Relic\n  - Kandy Lake & Upper Lake View Point\n  - Cultural Dance Performance",
            Highlights = "Heritage, culture, scenic views",
            ImageUrl = "https://images.unsplash.com/photo-1588598198321-9735fd52059c?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 3,
            RouteName = "Kandy \u2192 Nuwara Eliya",
            Description = "- After breakfast at hotel, drive to Nuwara Eliya (approx. 2.5 hrs)\n- Visit Ramboda Falls en route\n- Stop at Tea Factory & Plantation for a tour and tasting\n- Gregory Lake, Victoria Park, Colonial Post Office",
            Highlights = "Tea estates, waterfalls, hill-country charm",
            ImageUrl = "https://images.unsplash.com/photo-1620735692151-26a7e0748f53?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 4,
            RouteName = "Nuwara Eliya \u2192 Colombo",
            Description = "- After breakfast at hotel, drive to Colombo (approx. 5.5 hrs) via scenic route\n- Stop at Devon and St. Clair's Waterfalls\n- Afternoon Colombo City Tour:\n  - Galle Face Green, Independence Square\n  - Old Parliament, Gangaramaya Temple\n  - Shopping at One Galle Face Mall, Odel, Barefoot",
            Highlights = "Shopping, dining, and modern city life",
            ImageUrl = "https://images.unsplash.com/photo-1578328819058-b69f3a3632e6?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 5,
            RouteName = "Departure",
            Description = "- Breakfast at hotel\n- Free time for last-minute shopping or leisure\n- Transfer to Bandaranaike International Airport for departure",
            Highlights = "Farewell to Sri Lanka",
            ImageUrl = "https://images.unsplash.com/photo-1569154941061-e231b4725ef1?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 6,
            RouteName = "Negombo \u2192 Sigiriya",
            Description = "- After breakfast at hotel, drive to Sigiriya (approx. 4 hrs)\n- Climb the iconic Sigiriya Rock Fortress (UNESCO World Heritage Site)\n- Explore the ancient frescoes and Mirror Wall\n- Visit Pidurangala Rock for panoramic views\n- Evening safari at Minneriya or Kaudulla National Park (elephant gathering)",
            Highlights = "Ancient ruins, rock fortress, elephant safari",
            ImageUrl = "https://images.unsplash.com/photo-1586613835380-9c5e4b0bfc09?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 7,
            RouteName = "Sigiriya \u2192 Kandy",
            Description = "- After breakfast at hotel, drive to Kandy (approx. 2.5 hrs)\n- En route visit Dambulla Cave Temple (UNESCO World Heritage Site)\n- Stop at a Spice Garden in Matale\n- Afternoon Kandy city tour:\n  - Temple of the Sacred Tooth Relic\n  - Kandy Lake walk\n  - Evening Cultural Dance Performance",
            Highlights = "Cave temples, spices, Kandyan culture",
            ImageUrl = "https://images.unsplash.com/photo-1588598198321-9735fd52059c?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 8,
            RouteName = "Kandy \u2192 Ella (by train)",
            Description = "- After breakfast at hotel, board the scenic train to Ella\n- One of the most beautiful train rides in the world\n- Pass through tea plantations, tunnels, and bridges\n- Arrive in Ella and check in at hotel\n- Evening leisure at Ella town",
            Highlights = "Iconic train ride, tea country, Nine Arch Bridge",
            ImageUrl = "https://images.unsplash.com/photo-1586613835380-9c5e4b0bfc09?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 9,
            RouteName = "Ella Day Tour",
            Description = "- After breakfast, visit Nine Arch Bridge\n- Hike to Little Adam's Peak (easy trek with stunning views)\n- Visit Ravana Falls\n- Explore Ella Rock (optional challenging hike)\n- Visit local tea estates and Demodara Loop",
            Highlights = "Nine Arch Bridge, waterfalls, hiking",
            ImageUrl = "https://images.unsplash.com/photo-1620735692151-26a7e0748f53?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 10,
            RouteName = "Ella \u2192 Yala",
            Description = "- After breakfast at hotel, drive to Yala (approx. 2.5 hrs)\n- Afternoon Yala National Park Safari (half-day)\n- Spot leopards, elephants, crocodiles, and exotic birds\n- Return to hotel for evening relaxation",
            Highlights = "Wildlife safari, leopard spotting, nature",
            ImageUrl = "https://images.unsplash.com/photo-1590073242678-70ee3fc28e8e?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 11,
            RouteName = "Yala \u2192 Bentota",
            Description = "- After breakfast at hotel, drive to Bentota (approx. 4 hrs)\n- En route visit Galle Fort (UNESCO World Heritage Site)\n- Walk through the charming streets of Galle\n- Arrive in Bentota, beach leisure\n- Optional: Water sports, river safari, or turtle hatchery",
            Highlights = "Galle Fort, golden beaches, water sports",
            ImageUrl = "https://images.unsplash.com/photo-1559599238-308793637427?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 12,
            RouteName = "Bentota \u2192 Colombo",
            Description = "- After breakfast at hotel, drive to Colombo (approx. 2 hrs)\n- Visit Madu River Boat Safari en route\n- Colombo City Tour:\n  - Galle Face Green\n  - Gangaramaya Temple\n  - National Museum\n  - Shopping at One Galle Face Mall",
            Highlights = "River safari, city tour, shopping",
            ImageUrl = "https://images.unsplash.com/photo-1578328819058-b69f3a3632e6?w=600&h=400&fit=crop"
        },
        new ItineraryTemplate
        {
            Id = 13,
            RouteName = "Colombo City Day",
            Description = "- Breakfast at hotel\n- Full-day Colombo exploration:\n  - Pettah Market & Floating Market\n  - Colombo National Museum\n  - Independence Square\n  - Galle Face Green sunset\n  - Evening dining at Ministry of Crab or Gallery Cafe",
            Highlights = "Culture, history, dining, shopping",
            ImageUrl = "https://images.unsplash.com/photo-1578328819058-b69f3a3632e6?w=600&h=400&fit=crop"
        }
    };

    public List<Vehicle> GetVehicles() => new()
    {
        new Vehicle
        {
            Id = 1,
            Model = "Toyota KDH High Roof",
            Capacity = 9,
            LuggageSpace = 10,
            AcStatus = "Air Conditioned",
            ImageUrl = "https://images.unsplash.com/photo-1559416523-140ddc3d238c?w=400&h=300&fit=crop"
        },
        new Vehicle
        {
            Id = 2,
            Model = "Toyota Prius",
            Capacity = 3,
            LuggageSpace = 3,
            AcStatus = "Air Conditioned",
            ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0637?w=400&h=300&fit=crop"
        },
        new Vehicle
        {
            Id = 3,
            Model = "Toyota HiAce (Flat Roof)",
            Capacity = 6,
            LuggageSpace = 6,
            AcStatus = "Air Conditioned",
            ImageUrl = "https://images.unsplash.com/photo-1559416523-140ddc3d238c?w=400&h=300&fit=crop"
        },
        new Vehicle
        {
            Id = 4,
            Model = "Toyota Coaster",
            Capacity = 27,
            LuggageSpace = 20,
            AcStatus = "Air Conditioned",
            ImageUrl = "https://images.unsplash.com/photo-1570125909232-eb263c188f7e?w=400&h=300&fit=crop"
        },
        new Vehicle
        {
            Id = 5,
            Model = "Mercedes Benz V-Class",
            Capacity = 6,
            LuggageSpace = 6,
            AcStatus = "Air Conditioned",
            ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0637?w=400&h=300&fit=crop"
        }
    };

    public List<string> GetDefaultInclusions() => new()
    {
        "Airport pick up",
        "Accommodation with daily breakfast at mentioned hotels",
        "Air-conditioned private vehicle",
        "English-speaking chauffeur for the entire tour",
        "All government taxes",
        "Airport drop off",
        "Complimentary tickets for the cultural dance"
    };

    public List<string> GetDefaultExclusions() => new()
    {
        "Airfare & Sri Lanka visa fees",
        "Meals not mentioned in the itinerary",
        "Entrance tickets",
        "Tips and personal expenses",
        "Early check-in and late check-out charges",
        "Travel insurance"
    };
}
