using Fyndeer.App.Models;

namespace Fyndeer.App.Services;

public class DummyDataService : IDataService
{
    private static readonly List<Category> _categories =
    [
        new("immigration-attorney", "Immigration Attorney"),
        new("cpa-accountant", "CPA / Accountant"),
        new("realtor", "Realtor"),
        new("primary-care-doctor", "Primary Care Doctor"),
        new("home-services", "Home Services"),
    ];

    private static readonly List<Professional> _professionals =
    [
        new(
            Id: "1",
            Slug: "rajesh-acharya",
            FullName: "Rajesh Acharya",
            Title: "Immigration Attorney",
            CategoryId: "immigration-attorney",
            CategoryName: "Immigration Attorney",
            YearsOfExperience: 12,
            LicenseNumber: "VA Bar No. 78432",
            Languages: ["Nepali", "English"],
            Phone: "(703) 555-0120",
            Email: "rajesh@acharyalaw.com",
            Website: "https://acharyalaw.com",
            ServiceArea: "Fairfax, Burke, Centreville",
            Bio: "I have been helping Nepali families navigate the U.S. immigration system for over 12 years. From green cards and citizenship to employment visas and DACA renewals, I provide clear, honest guidance at every step. I understand the unique challenges our community faces and am committed to making the process as stress-free as possible.",
            PhotoUrl: null,
            IsSponsored: true,
            IsVerified: true,
            Rating: 4.9,
            ReviewCount: 34,
            Reviews:
            [
                new("r1", "1", "Anita Shrestha", 5.0, "Rajesh helped my entire family get their green cards. He was patient, thorough, and always available to answer our questions.", new DateTime(2025, 11, 10)),
                new("r2", "1", "Bikram Thapa", 5.0, "Excellent attorney. Got my citizenship application approved on the first try. Highly recommended to anyone in the community.", new DateTime(2025, 9, 4)),
                new("r3", "1", "Manisha Gurung", 4.5, "Very knowledgeable and responsive. Helped us with our H-1B extension with no issues.", new DateTime(2025, 7, 20)),
            ]
        ),
        new(
            Id: "2",
            Slug: "priya-sharma-esq",
            FullName: "Priya Sharma",
            Title: "Immigration Attorney",
            CategoryId: "immigration-attorney",
            CategoryName: "Immigration Attorney",
            YearsOfExperience: 8,
            LicenseNumber: "VA Bar No. 62105",
            Languages: ["Nepali", "English", "Hindi"],
            Phone: "(571) 555-0187",
            Email: "priya@sharmaimmigration.com",
            Website: null,
            ServiceArea: "Fairfax, Reston, Herndon",
            Bio: "As an immigration attorney who came to the U.S. on a student visa myself, I deeply understand the fears and uncertainties that come with navigating immigration law. I specialize in family-based immigration, student visas, and naturalization proceedings. My goal is to be the attorney I wish I had when I first arrived.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.7,
            ReviewCount: 19,
            Reviews:
            [
                new("r4", "2", "Suman Rai", 5.0, "Priya understood exactly what we needed and made the whole process smooth. She speaks Nepali which was a huge relief.", new DateTime(2025, 12, 1)),
                new("r5", "2", "Deepa Karki", 4.5, "Professional and compassionate. Helped my husband with his work permit renewal quickly.", new DateTime(2025, 10, 15)),
            ]
        ),
        new(
            Id: "3",
            Slug: "arun-karmacharya-cpa",
            FullName: "Arun Karmacharya",
            Title: "Certified Public Accountant",
            CategoryId: "cpa-accountant",
            CategoryName: "CPA / Accountant",
            YearsOfExperience: 15,
            LicenseNumber: "VA CPA No. C-39821",
            Languages: ["Nepali", "English"],
            Phone: "(703) 555-0245",
            Email: "arun@karmacharya-cpa.com",
            Website: "https://karmacharya-cpa.com",
            ServiceArea: "Fairfax, Springfield, Alexandria",
            Bio: "I have been serving the Nepali community's financial needs for 15 years. Whether you are filing personal taxes, setting up a small business, or planning for retirement, I bring deep expertise and a community-first approach. I work with many small business owners, healthcare professionals, and families in the DMV area.",
            PhotoUrl: null,
            IsSponsored: true,
            IsVerified: true,
            Rating: 4.8,
            ReviewCount: 47,
            Reviews:
            [
                new("r6", "3", "Geeta Lama", 5.0, "Arun has been our family CPA for 8 years. He is meticulous, honest, and always gets us the best return.", new DateTime(2025, 4, 5)),
                new("r7", "3", "Nabin Pradhan", 5.0, "Set up my LLC and handled all the accounting. Made it very easy for me as a first-time business owner.", new DateTime(2025, 3, 18)),
                new("r8", "3", "Rina Basnet", 4.5, "Very professional. Has been doing our taxes for years and we always leave satisfied.", new DateTime(2025, 2, 28)),
            ]
        ),
        new(
            Id: "4",
            Slug: "sushma-pradhan-cpa",
            FullName: "Sushma Pradhan",
            Title: "Tax Consultant & CPA",
            CategoryId: "cpa-accountant",
            CategoryName: "CPA / Accountant",
            YearsOfExperience: 6,
            LicenseNumber: "VA CPA No. C-51204",
            Languages: ["Nepali", "English", "Hindi"],
            Phone: "(571) 555-0312",
            Email: "sushma@pradhan-tax.com",
            Website: null,
            ServiceArea: "Fairfax, Chantilly, Manassas",
            Bio: "I am passionate about helping Nepali families and small businesses stay financially healthy. I specialize in individual tax returns, ITIN applications, and small business bookkeeping. With clear communication in Nepali and English, I make complex tax matters easy to understand.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.6,
            ReviewCount: 12,
            Reviews:
            [
                new("r9", "4", "Kamal Thapa", 5.0, "Sushma helped me file taxes for the first time after moving to the US. She explained everything clearly in Nepali.", new DateTime(2025, 5, 10)),
                new("r10", "4", "Nirmala KC", 4.5, "Great service, fair pricing, and always responds quickly.", new DateTime(2025, 4, 22)),
            ]
        ),
        new(
            Id: "5",
            Slug: "bikas-shrestha-realtor",
            FullName: "Bikas Shrestha",
            Title: "Licensed Realtor",
            CategoryId: "realtor",
            CategoryName: "Realtor",
            YearsOfExperience: 10,
            LicenseNumber: "VA Lic. No. 0225-230154",
            Languages: ["Nepali", "English"],
            Phone: "(703) 555-0398",
            Email: "bikas@bikasrealty.com",
            Website: "https://bikasrealty.com",
            ServiceArea: "Fairfax, Burke, Lorton, Woodbridge",
            Bio: "Buying or selling a home is one of the biggest decisions of your life. As a realtor who has helped over 100 Nepali families find their dream homes in Northern Virginia, I understand the local market inside and out. I am fluent in Nepali and will be with you every step of the way — from the first showing to closing day.",
            PhotoUrl: null,
            IsSponsored: true,
            IsVerified: true,
            Rating: 5.0,
            ReviewCount: 61,
            Reviews:
            [
                new("r11", "5", "Sita Tamang", 5.0, "Bikas found us our dream home in Burke within 3 weeks. He knew exactly what we needed and never pressured us.", new DateTime(2025, 8, 12)),
                new("r12", "5", "Raju Adhikari", 5.0, "Sold our townhouse above asking price in 2 days. Bikas is the best realtor in the Nepali community.", new DateTime(2025, 6, 30)),
                new("r13", "5", "Kamala Subedi", 5.0, "Excellent communicator, always available, and truly cares about his clients.", new DateTime(2025, 5, 14)),
            ]
        ),
        new(
            Id: "6",
            Slug: "nisha-lama-realtor",
            FullName: "Nisha Lama",
            Title: "Real Estate Agent",
            CategoryId: "realtor",
            CategoryName: "Realtor",
            YearsOfExperience: 5,
            LicenseNumber: "VA Lic. No. 0225-198762",
            Languages: ["Nepali", "English", "Maithili"],
            Phone: "(571) 555-0421",
            Email: "nisha@nishalama.homes",
            Website: null,
            ServiceArea: "Centreville, Chantilly, Sterling",
            Bio: "I became a realtor because I saw how hard it was for Nepali families to navigate the homebuying process without a trusted guide. I specialize in first-time homebuyers and rental properties in Centreville and the surrounding areas. Let me help you make Northern Virginia your home.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.7,
            ReviewCount: 14,
            Reviews:
            [
                new("r14", "6", "Hari Bhandari", 5.0, "Nisha was incredibly patient with us as first-time buyers. She explained everything and made sure we understood every step.", new DateTime(2025, 9, 25)),
                new("r15", "6", "Puja Gautam", 4.5, "Very responsive and professional. Found us a great rental within our budget.", new DateTime(2025, 7, 8)),
            ]
        ),
        new(
            Id: "7",
            Slug: "dr-arun-shrestha-md",
            FullName: "Dr. Arun Shrestha",
            Title: "Primary Care Physician",
            CategoryId: "primary-care-doctor",
            CategoryName: "Primary Care Doctor",
            YearsOfExperience: 20,
            LicenseNumber: "VA Med Lic. No. 0101-062144",
            Languages: ["Nepali", "English"],
            Phone: "(703) 555-0510",
            Email: "dr.shrestha@fairfaxcare.com",
            Website: "https://fairfaxcare.com",
            ServiceArea: "Fairfax, Falls Church, Annandale",
            Bio: "I am a board-certified primary care physician serving patients in Northern Virginia for 20 years. My practice welcomes all patients, but I take particular pride in serving the Nepali community with culturally informed, compassionate care. I offer annual physicals, chronic disease management, preventive care, and same-day sick visits.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.9,
            ReviewCount: 88,
            Reviews:
            [
                new("r16", "7", "Maya Gurung", 5.0, "Dr. Shrestha is the most thorough doctor I have seen. He takes his time and never makes you feel rushed.", new DateTime(2025, 11, 2)),
                new("r17", "7", "Bishal Poudel", 5.0, "Has been my family doctor for years. Wonderful bedside manner and very knowledgeable.", new DateTime(2025, 9, 11)),
                new("r18", "7", "Sarita Magar", 4.5, "Great doctor. It means a lot to speak to someone in Nepali about my health.", new DateTime(2025, 7, 3)),
            ]
        ),
        new(
            Id: "8",
            Slug: "dr-sunita-rai-md",
            FullName: "Dr. Sunita Rai",
            Title: "Family Medicine Physician",
            CategoryId: "primary-care-doctor",
            CategoryName: "Primary Care Doctor",
            YearsOfExperience: 14,
            LicenseNumber: "VA Med Lic. No. 0101-054891",
            Languages: ["Nepali", "English", "Hindi"],
            Phone: "(571) 555-0578",
            Email: "dr.rai@suncareclinic.com",
            Website: "https://suncareclinic.com",
            ServiceArea: "Reston, Herndon, Sterling",
            Bio: "As a family medicine physician, I care for patients of all ages — from newborns to seniors. I believe that good health care starts with trust and clear communication. Speaking Nepali, English, and Hindi allows me to connect meaningfully with a wide range of patients. I am currently accepting new patients at my Reston clinic.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.8,
            ReviewCount: 42,
            Reviews:
            [
                new("r19", "8", "Indira Tamang", 5.0, "Dr. Rai is amazing with kids. My children actually look forward to their checkups.", new DateTime(2025, 10, 20)),
                new("r20", "8", "Ganesh Koirala", 4.5, "Very thorough and caring. She took the time to understand my full history before making any recommendations.", new DateTime(2025, 8, 6)),
            ]
        ),
        new(
            Id: "9",
            Slug: "deepak-gurung-electric",
            FullName: "Deepak Gurung",
            Title: "Licensed Electrician",
            CategoryId: "home-services",
            CategoryName: "Home Services",
            YearsOfExperience: 9,
            LicenseNumber: "VA Lic. No. E-43219",
            Languages: ["Nepali", "English"],
            Phone: "(703) 555-0634",
            Email: "deepak@gurungelectric.com",
            Website: null,
            ServiceArea: "Fairfax County, Prince William County",
            Bio: "I am a licensed electrician with 9 years of experience in residential and light commercial electrical work. From panel upgrades and EV charger installations to troubleshooting and repairs, I do it right the first time. I am fully insured, licensed in Virginia, and proud to serve my Nepali community with honest, reliable service.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.8,
            ReviewCount: 27,
            Reviews:
            [
                new("r21", "9", "Laxmi Shrestha", 5.0, "Deepak installed our EV charger and upgraded our panel in one day. Clean work, fair price, very professional.", new DateTime(2025, 12, 5)),
                new("r22", "9", "Prakash Ale", 4.5, "Diagnosed and fixed our electrical issue quickly. Very honest about what needed to be done.", new DateTime(2025, 10, 28)),
            ]
        ),
        new(
            Id: "10",
            Slug: "binod-tamang-plumbing",
            FullName: "Binod Tamang",
            Title: "Plumber & HVAC Technician",
            CategoryId: "home-services",
            CategoryName: "Home Services",
            YearsOfExperience: 11,
            LicenseNumber: "VA Lic. No. P-28417",
            Languages: ["Nepali", "English"],
            Phone: "(571) 555-0689",
            Email: "binod@tamangplumbing.com",
            Website: "https://tamangplumbing.com",
            ServiceArea: "Fairfax, Burke, Springfield, Lorton",
            Bio: "With 11 years in plumbing and HVAC, I have seen and fixed it all — from a leaky faucet to a full HVAC replacement. I am licensed, bonded, and insured in Virginia. I offer free estimates and emergency service. I take pride in transparent pricing and clean, lasting work. Many of my customers have been with me for years.",
            PhotoUrl: null,
            IsSponsored: false,
            IsVerified: true,
            Rating: 4.7,
            ReviewCount: 33,
            Reviews:
            [
                new("r23", "10", "Tulsi Rai", 5.0, "Binod replaced our water heater the same day we called. Very fair price and great work.", new DateTime(2025, 11, 18)),
                new("r24", "10", "Dawa Sherpa", 4.5, "Fixed our HVAC before a big snowstorm. Very grateful for the quick response and quality work.", new DateTime(2025, 1, 14)),
            ]
        ),
    ];

    public Task<List<Category>> GetCategoriesAsync() =>
        Task.FromResult(_categories.ToList());

    public Task<List<Professional>> GetProfessionalsAsync(SearchQuery? query = null)
    {
        var result = _professionals.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(query?.CategoryId))
            result = result.Where(p => p.CategoryId == query.CategoryId);

        if (!string.IsNullOrWhiteSpace(query?.Text))
        {
            var q = query.Text.Trim();
            result = result.Where(p =>
                p.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.CategoryName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.ServiceArea.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Bio.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult(result.ToList());
    }

    public Task<Professional?> GetProfessionalBySlugAsync(string slug) =>
        Task.FromResult(_professionals.FirstOrDefault(p => p.Slug == slug));

    public Task<List<Professional>> GetSponsoredProfessionalsAsync(string? categoryId = null)
    {
        var result = _professionals.Where(p => p.IsSponsored);
        if (!string.IsNullOrWhiteSpace(categoryId))
            result = result.Where(p => p.CategoryId == categoryId);
        return Task.FromResult(result.ToList());
    }

    public Task LogConnectionEventAsync(ConnectionEvent connectionEvent)
    {
        Console.WriteLine($"[ConnectionEvent] {connectionEvent.EventType} for professional {connectionEvent.ProfessionalId} at {connectionEvent.OccurredAt:u}");
        return Task.CompletedTask;
    }

    public Task<bool> SubmitSignupFormAsync(SignupFormModel form)
    {
        Console.WriteLine($"[SignupForm] Submitted by {form.FullName} ({form.Email})");
        return Task.FromResult(true);
    }
}
