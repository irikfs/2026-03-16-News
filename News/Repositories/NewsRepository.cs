using System;
using News.Enums;
using News.Models;

namespace News.Repositories {
    public static class NewsRepository {
        public static List<NewsArticle> newsCollection;

        static NewsRepository() {
            newsCollection = new() {
                // BREAKING
                new NewsArticle(
                    "Global Peace Summit Reaches Historic Agreement",
                    "World leaders have signed a landmark treaty today to reduce carbon emissions and de-escalate regional conflicts. The agreement follows weeks of intense negotiations.",
                    Category.Breaking,
                    new List<Comment>() {
                        new Comment("Marcus", "Vance", "Finally, some good news for the future.", new DateTime(2025, 10, 12, 9, 15, 0)),
                        new Comment("Sara", "Lee", "I'll believe it when I see the actual implementation.", new DateTime(2025, 10, 12, 10, 30, 0))
                    },
                    new DateTime(2025, 10, 12, 8, 0, 0)
                ),
                new NewsArticle(
                    "Major Earthquake Hits Pacific Rim",
                    "A 7.5 magnitude earthquake struck offshore this morning, triggering local tsunami warnings and emergency evacuations along the coastline.",
                    Category.Breaking,
                    new List<Comment>() {
                        new Comment("Hiro", "Sato", "Hoping everyone stayed safe in the coastal areas.", new DateTime(2025, 11, 05, 14, 20, 0))
                    },
                    new DateTime(2025, 11, 05, 13, 45, 0)
                ),

                // SPORTS
                new NewsArticle(
                    "Underdog Team Wins Championship",
                    "In a stunning upset, the city's newest franchise defeated the defending champions in a double-overtime thriller last night.",
                    Category.Sports,
                    new List<Comment>() {
                        new Comment("Tom", "Brady", "What a comeback! Greatest game of the decade.", new DateTime(2026, 02, 14, 23, 50, 0)),
                        new Comment("Jill", "Valentine", "The refereeing was questionable at the end.", new DateTime(2026, 02, 15, 08, 10, 0))
                    },
                    new DateTime(2026, 02, 14, 22, 0, 0)
                ),
                new NewsArticle(
                    "Olympic Games Prep Enters Final Stage",
                    "Athletes from around the globe are arriving at the Olympic Village as facilities receive their final inspections and finishing touches.",
                    Category.Sports,
                    new List<Comment>() {
                        new Comment("Alex", "Morgan", "Can't wait to see the opening ceremony!", new DateTime(2025, 07, 10, 12, 0, 0))
                    },
                    new DateTime(2025, 07, 09, 09, 0, 0)
                ),

                // POLITICS
                new NewsArticle(
                    "Senate Passes New Infrastructure Bill",
                    "The bipartisan bill allocates billions toward bridge repairs, high-speed rail, and rural broadband expansion over the next decade.",
                    Category.Politics,
                    new List<Comment>() {
                        new Comment("Kevin", "Spacey", "Long overdue for our transport system.", new DateTime(2025, 09, 14, 15, 0, 0))
                    },
                    new DateTime(2025, 09, 14, 12, 30, 0)
                ),
                new NewsArticle(
                    "Election Turnout Hits Record High",
                    "Preliminary data suggests that voter participation has reached levels not seen in over fifty years as citizens head to the polls.",
                    Category.Politics,
                    new List<Comment>() {
                        new Comment("Gwen", "Stacy", "Great to see people being active in democracy.", new DateTime(2024, 11, 06, 09, 0, 0))
                    },
                    new DateTime(2024, 11, 05, 20, 0, 0)
                ),

                // EDUCATION
                new NewsArticle(
                    "Digital Literacy Mandatory in Schools",
                    "Starting next semester, elementary schools will integrate coding and digital ethics into their core curriculum to prepare kids for the future.",
                    Category.Education,
                    new List<Comment>() {
                        new Comment("Edu", "Gator", "The way it should be. Kids need these skills.", new DateTime(2025, 08, 20, 11, 0, 0))
                    },
                    new DateTime(2025, 08, 19, 14, 0, 0)
                ),
                new NewsArticle(
                    "University Tuition Costs Stabilize",
                    "A new report indicates that for the first time in years, higher education costs are not outpacing inflation, offering relief to students.",
                    Category.Education,
                    new List<Comment>() {
                        new Comment("Student", "Loan", "Finally some breathing room for my bank account.", new DateTime(2025, 05, 12, 10, 0, 0))
                    },
                    new DateTime(2025, 05, 11, 08, 0, 0)
                ),

                // WORLD
                new NewsArticle(
                    "Trade Route Opens in Arctic",
                    "Due to receding ice, a new northern passage has officially opened for commercial shipping, potentially cutting travel times significantly.",
                    Category.World,
                    new List<Comment>() {
                        new Comment("Cap", "Morgan", "Faster shipping is good, but the cause is worrying.", new DateTime(2026, 01, 15, 17, 30, 0))
                    },
                    new DateTime(2026, 01, 14, 10, 0, 0)
                ),
                new NewsArticle(
                    "Cultural Festival Unites Neighbors",
                    "A cross-border arts festival has drawn thousands of attendees, celebrating shared history and promoting regional stability.",
                    Category.World,
                    new List<Comment>() {
                        new Comment("Elena", "Fisher", "The music was incredible, truly a bonding experience.", new DateTime(2025, 06, 21, 20, 0, 0))
                    },
                    new DateTime(2025, 06, 20, 12, 0, 0)
                ),

                // ECONOMY
                new NewsArticle(
                    "Interest Rates Hold Steady",
                    "The Central Bank has decided to keep interest rates unchanged, citing a balance between inflation control and economic growth.",
                    Category.Economy,
                    new List<Comment>() {
                        new Comment("Rich", "Penny", "Predictable move, but safe for the markets.", new DateTime(2025, 12, 02, 16, 0, 0))
                    },
                    new DateTime(2025, 12, 01, 10, 0, 0)
                ),
                new NewsArticle(
                    "Gig Economy Grows by 20 Percent",
                    "Freelance platforms report a surge in users as more workers opt for flexible schedules over traditional corporate roles.",
                    Category.Economy,
                    new List<Comment>() {
                        new Comment("Ben", "Parker", "With great flexibility comes great responsibility.", new DateTime(2025, 04, 10, 09, 45, 0))
                    },
                    new DateTime(2025, 04, 09, 13, 0, 0)
                ),

                // ENVIRONMENT
                new NewsArticle(
                    "Reforestation Project Successful",
                    "Satellite imagery shows that the million-tree initiative has successfully restored over 5,000 acres of former wasteland.",
                    Category.Environment,
                    new List<Comment>() {
                        new Comment("Ivy", "Green", "Earth is healing, one tree at a time.", new DateTime(2025, 03, 22, 12, 0, 0))
                    },
                    new DateTime(2025, 03, 21, 09, 0, 0)
                ),
                new NewsArticle(
                    "Ocean Cleanup Technology Deployed",
                    "A massive automated netting system has begun collecting plastic waste from the Great Pacific Garbage Patch with high efficiency.",
                    Category.Environment,
                    new List<Comment>() {
                        new Comment("Marine", "Biologist", "Vital for our coral reefs.", new DateTime(2026, 01, 05, 11, 0, 0))
                    },
                    new DateTime(2026, 01, 04, 08, 0, 0)
                ),

                // CULTURE
                new NewsArticle(
                    "Museum Hosts Ancient Artifacts Exhibit",
                    "A rare collection of pottery and tools from the Bronze Age is on public display for the first time in over a century.",
                    Category.Culture,
                    new List<Comment>() {
                        new Comment("Lara", "Croft", "Remarkable preservation of these pieces.", new DateTime(2025, 02, 11, 14, 0, 0))
                    },
                    new DateTime(2025, 02, 10, 10, 0, 0)
                ),
                new NewsArticle(
                    "Street Art Festival Revitalizes District",
                    "Local artists have transformed the industrial sector into a vibrant gallery, drawing tourists and boosting local businesses.",
                    Category.Culture,
                    new List<Comment>() {
                        new Comment("Art", "Vandelay", "The mural on 5th street is a masterpiece.", new DateTime(2025, 09, 30, 18, 0, 0))
                    },
                    new DateTime(2025, 09, 28, 11, 0, 0)
                ),

                // FOOD
                new NewsArticle(
                    "Lab-Grown Meat Hits Supermarkets",
                    "Consumer-ready cultured meat products have officially debuted on shelves, offering a sustainable alternative to traditional livestock.",
                    Category.Food,
                    new List<Comment>() {
                        new Comment("Gordon", "R.", "The texture is surprisingly close to the real thing.", new DateTime(2025, 11, 16, 19, 0, 0))
                    },
                    new DateTime(2025, 11, 15, 12, 0, 0)
                ),
                new NewsArticle(
                    "Spicy Street Food Trend Takes Over",
                    "Food trucks nationwide are reporting record sales for fusion dishes that combine traditional recipes with extreme spice levels.",
                    Category.Food,
                    new List<Comment>() {
                        new Comment("Guy", "Fieri", "That's out of bounds! Love the heat.", new DateTime(2025, 08, 05, 13, 0, 0))
                    },
                    new DateTime(2025, 08, 04, 15, 0, 0)
                ),

                // TRAVEL
                new NewsArticle(
                    "Space Tourism Flights Sell Out",
                    "The first commercial orbital flights for private citizens have been fully booked for the next three years despite the high price tag.",
                    Category.Travel,
                    new List<Comment>() {
                        new Comment("Buzz", "Lightyear", "To infinity and beyond!", new DateTime(2026, 03, 01, 09, 0, 0))
                    },
                    new DateTime(2026, 02, 28, 14, 0, 0)
                ),
                new NewsArticle(
                    "Hidden Eco-Resort Discovered",
                    "Travelers are flocking to a newly uncovered sustainable resort in the heart of the rainforest that offers zero-carbon stays.",
                    Category.Travel,
                    new List<Comment>() {
                        new Comment("Indiana", "Jones", "I hope they keep it relatively secret.", new DateTime(2025, 05, 20, 10, 0, 0))
                    },
                    new DateTime(2025, 05, 18, 09, 0, 0)
                ),

                // FASHION
                new NewsArticle(
                    "Sustainable Fabrics Dominate Runway",
                    "This year's Fashion Week featured garments made entirely from recycled ocean plastics and organic mushroom leather.",
                    Category.Fashion,
                    new List<Comment>() {
                        new Comment("Miranda", "Priestly", "Groundbreaking.", new DateTime(2025, 09, 12, 21, 0, 0))
                    },
                    new DateTime(2025, 09, 11, 18, 0, 0)
                ),
                new NewsArticle(
                    "Retro 90s Style Returns",
                    "Fashion experts note a massive resurgence in bucket hats and neon windbreakers among Gen Z consumers this season.",
                    Category.Fashion,
                    new List<Comment>() {
                        new Comment("Zoe", "Kravitz", "Style always comes back in circles.", new DateTime(2025, 04, 15, 11, 0, 0))
                    },
                    new DateTime(2025, 04, 14, 10, 0, 0)
                ),

                // TECHNOLOGY
                new NewsArticle(
                    "Quantum Computer Breaks Encryption Record",
                    "Scientists have successfully performed a calculation on a quantum processor that would take traditional computers thousands of years.",
                    Category.Technology,
                    new List<Comment>() {
                        new Comment("Alan", "Turing", "Computation enters a new era.", new DateTime(2026, 01, 22, 10, 0, 0))
                    },
                    new DateTime(2026, 01, 21, 14, 0, 0)
                ),
                new NewsArticle(
                    "Smart Glasses Replace Smartphones?",
                    "Tech giants are unveiling lightweight glasses that project interfaces directly onto the user's field of vision, aiming to phase out handheld screens.",
                    Category.Technology,
                    new List<Comment>() {
                        new Comment("Tony", "Stark", "I've been using something like this for years.", new DateTime(2025, 12, 15, 09, 0, 0))
                    },
                    new DateTime(2025, 12, 14, 08, 0, 0)
                ),

                // SCIENCE
                new NewsArticle(
                    "Water Found on Distant Exoplanet",
                    "Astronomers using the latest space telescope have detected significant water vapor in the atmosphere of a planet in the habitable zone.",
                    Category.Science,
                    new List<Comment>() {
                        new Comment("Neil", "Tyson", "The search for life just got much more interesting.", new DateTime(2025, 11, 20, 16, 0, 0))
                    },
                    new DateTime(2025, 11, 19, 11, 0, 0)
                ),
                new NewsArticle(
                    "New Particle Discovered in Collider",
                    "Physics researchers have identified a subatomic particle that does not fit into the Standard Model, potentially rewriting textbooks.",
                    Category.Science,
                    new List<Comment>() {
                        new Comment("Sheldon", "Cooper", "Bazinga! This changes everything about string theory.", new DateTime(2026, 02, 10, 09, 30, 0))
                    },
                    new DateTime(2026, 02, 09, 22, 0, 0)
                ),

                // HEALTH
                new NewsArticle(
                    "Breakthrough in Alzheimer's Treatment",
                    "A new drug trial has shown a 40% reduction in cognitive decline for patients in the early stages of the disease.",
                    Category.Health,
                    new List<Comment>() {
                        new Comment("Dr.", "House", "It's never lupus, but it is finally a cure for this.", new DateTime(2025, 07, 05, 14, 0, 0))
                    },
                    new DateTime(2025, 07, 04, 10, 0, 0)
                ),
                new NewsArticle(
                    "Sleep Study Links Rest to Longevity",
                    "Research suggests that consistent 7-hour sleep patterns can extend life expectancy by an average of five years.",
                    Category.Health,
                    new List<Comment>() {
                        new Comment("Nap", "Master", "Logging off to sleep right now.", new DateTime(2025, 08, 12, 23, 0, 0))
                    },
                    new DateTime(2025, 08, 12, 12, 0, 0)
                ),

                // BUSINESS
                new NewsArticle(
                    "Global Merger Creates Tech Giant",
                    "Two of the world's largest software firms have announced a merger valued at $150 billion, pending regulatory approval.",
                    Category.Business,
                    new List<Comment>() {
                        new Comment("Elon", "M.", "Interesting move for the market consolidation.", new DateTime(2025, 10, 31, 10, 0, 0))
                    },
                    new DateTime(2025, 10, 30, 09, 0, 0)
                ),
                new NewsArticle(
                    "Start-up Funding Sees Q1 Surge",
                    "Venture capitalists are pouring record amounts of capital into renewable energy startups as the world pivots away from oil.",
                    Category.Business,
                    new List<Comment>(),
                    new DateTime(2026, 03, 09, 08, 0, 0)
                )
            };

        }

        public static void AddNewsArticle(NewsArticle newsArticle)
            => newsCollection.Insert(0, newsArticle);

        public static List<NewsArticle> GetAllNews() => newsCollection;

        public static NewsArticle? GetNewsArticle(int id)
            => newsCollection.FirstOrDefault(a => a.ID.Equals(id));

        public static void DeleteNews(int id) {
            newsCollection.Remove(newsCollection.FirstOrDefault(a => a.ID.Equals(id)));
        }
    }
}

