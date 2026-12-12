using GiveAid.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. Seed Roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Admin Account
            const string adminEmail = "admin@giveaid.org";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Elena Vance (Platform Admin)",
                    PhoneNumber = "+1-555-0199",
                    Address = "450 Solidarity Avenue, Suite 300",
                    City = "Chicago",
                    Country = "United States",
                    Profession = "NGO Operations Director",
                    Gender = "Female",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90),
                    UpdatedAt = DateTime.UtcNow
                };

                var createAdmin = await userManager.CreateAsync(adminUser, "Admin@123!");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    if (!await context.Admins.AnyAsync(a => a.UserId == adminUser.Id))
                    {
                        context.Admins.Add(new AdminProfile
                        {
                            UserId = adminUser.Id,
                            Designation = "Chief Platform Administrator",
                            Department = "Trust & NGO Governance",
                            Bio = "Overseeing NGO onboarding, transparent donations, and community programmes on Give-AID."
                        });
                        await context.SaveChangesAsync();
                    }
                }
            }

            // 3. Seed Sample Registered Users
            const string demoUserEmail = "sarah.khan@example.com";
            var demoUser = await userManager.FindByEmailAsync(demoUserEmail);
            if (demoUser == null)
            {
                demoUser = new ApplicationUser
                {
                    UserName = demoUserEmail,
                    Email = demoUserEmail,
                    EmailConfirmed = true,
                    FullName = "Sarah Khan",
                    PhoneNumber = "+1-555-0142",
                    Address = "128 Maple Street",
                    City = "Austin",
                    Country = "United States",
                    Profession = "Software Architect",
                    Gender = "Female",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-45),
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(demoUser, "User@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(demoUser, "User");
                }
            }

            const string secondUserEmail = "marcus.cole@example.com";
            var secondUser = await userManager.FindByEmailAsync(secondUserEmail);
            if (secondUser == null)
            {
                secondUser = new ApplicationUser
                {
                    UserName = secondUserEmail,
                    Email = secondUserEmail,
                    EmailConfirmed = true,
                    FullName = "Marcus Cole",
                    PhoneNumber = "+1-555-0177",
                    Address = "84 Oakwood Lane",
                    City = "Seattle",
                    Country = "United States",
                    Profession = "Pediatric Nurse",
                    Gender = "Male",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-28),
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(secondUser, "User@123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(secondUser, "User");
                }
            }

            // 4. Seed Causes (All 8 required causes)
            if (!await context.Causes.AnyAsync())
            {
                var causes = new List<Cause>
                {
                    new Cause
                    {
                        Title = "Children Welfare",
                        Slug = "children-welfare",
                        ImageUrl = "/images/causes/children-welfare.svg",
                        ShortDescription = "Safe shelter, nutritious meals, and early childhood care for vulnerable children.",
                        Description = "Every child deserves safety, warm meals, and loving care. Your contribution funds community child protection centers, foster nutrition packs, and safe spaces for orphaned and at-risk children.",
                        GoalAmount = 45000m,
                        DisplayOrder = 1,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Education",
                        Slug = "education",
                        ImageUrl = "/images/causes/education.svg",
                        ShortDescription = "School kits, scholarships, and digital literacy labs for underserved students.",
                        Description = "Education breaks generational poverty. Funds provide textbooks, uniforms, solar-powered study hubs, and community teacher stipends across rural and urban underserved neighborhoods.",
                        GoalAmount = 60000m,
                        DisplayOrder = 2,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Healthcare",
                        Slug = "healthcare",
                        ImageUrl = "/images/causes/healthcare.svg",
                        ShortDescription = "Mobile clinics, maternal care, essential medicines, and preventive screenings.",
                        Description = "Accessible primary healthcare saves lives. We partner with medical NGOs to run mobile health vans, supply clean birth kits, and provide free diagnostics for families without insurance.",
                        GoalAmount = 75000m,
                        DisplayOrder = 3,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Disabled Persons",
                        Slug = "disabled-persons",
                        ImageUrl = "/images/causes/disabled-persons.svg",
                        ShortDescription = "Mobility aids, assistive technology, and inclusive vocational training.",
                        Description = "Empowering persons with disabilities through custom wheelchairs, hearing aids, accessible learning materials, and barrier-free workplace readiness programmes.",
                        GoalAmount = 35000m,
                        DisplayOrder = 4,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Women Empowerment",
                        Slug = "women-empowerment",
                        ImageUrl = "/images/causes/women-empowerment.svg",
                        ShortDescription = "Micro-grants, skills training, and legal advocacy for women-led households.",
                        Description = "Supporting women entrepreneurs with tailoring, digital commerce, and agribusiness training alongside micro-enterprise seed kits and community leadership circles.",
                        GoalAmount = 50000m,
                        DisplayOrder = 5,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Youth Development",
                        Slug = "youth-development",
                        ImageUrl = "/images/causes/youth-development.svg",
                        ShortDescription = "Mentorship, coding bootcamps, sports leagues, and career pathways for youth.",
                        Description = "Equipping young adults with practical skills, leadership workshops, apprenticeships, and safe community hubs that foster resilience and civic engagement.",
                        GoalAmount = 40000m,
                        DisplayOrder = 6,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Elderly Care",
                        Slug = "elderly-care",
                        ImageUrl = "/images/causes/elderly-care.svg",
                        ShortDescription = "Daily meal deliveries, companion visits, and chronic health support for seniors.",
                        Description = "Honoring senior citizens living alone by funding hot meal deliveries, home health checkups, prescription assistance, and intergenerational community centers.",
                        GoalAmount = 30000m,
                        DisplayOrder = 7,
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Poverty Relief",
                        Slug = "poverty-relief",
                        ImageUrl = "/images/causes/poverty-relief.svg",
                        ShortDescription = "Emergency food pantries, clean water access, and winter shelter kits.",
                        Description = "Immediate relief for families facing acute hardship through monthly grain baskets, clean water filtration units, and emergency rent and utility stabilization.",
                        GoalAmount = 65000m,
                        DisplayOrder = 8,
                        IsActive = true
                    }
                };

                context.Causes.AddRange(causes);
                await context.SaveChangesAsync();
            }

            // 5. Seed NGOs
            if (!await context.NGOs.AnyAsync())
            {
                var ngos = new List<NGO>
                {
                    new NGO
                    {
                        Name = "Horizon Care Foundation",
                        LogoUrl = "/images/ngos/horizon-care.svg",
                        Description = "Delivering community health clinics, nutrition packs, and maternal care across rural districts since 2014.",
                        Mission = "Dignified primary healthcare and nourishment for every household.",
                        Email = "contact@horizoncare.org",
                        Phone = "+1-555-231-4400",
                        Website = "https://horizoncare.example.org",
                        Address = "210 Meadowbrook Blvd",
                        City = "Denver",
                        Country = "United States",
                        RegistrationNumber = "NGO-REG-2014-882",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "BrightRoots Learning Trust",
                        LogoUrl = "/images/ngos/brightroots.svg",
                        Description = "Building neighborhood libraries, STEM labs, and scholarship pathways for first-generation learners.",
                        Mission = "Unlocking lifelong opportunity through accessible quality education.",
                        Email = "hello@brightroots.org",
                        Phone = "+1-555-392-1180",
                        Website = "https://brightroots.example.org",
                        Address = "75 Cedar Avenue",
                        City = "Boston",
                        Country = "United States",
                        RegistrationNumber = "NGO-REG-2016-419",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "Sankalp Empowerment Collective",
                        LogoUrl = "/images/ngos/sankalp.svg",
                        Description = "Partnering with women artisans, youth apprentices, and persons with disabilities to build sustainable livelihoods.",
                        Mission = "Inclusive economic independence for every community member.",
                        Email = "team@sankalpcollective.org",
                        Phone = "+1-555-640-7721",
                        Website = "https://sankalp.example.org",
                        Address = "512 Harmony Terrace",
                        City = "Atlanta",
                        Country = "United States",
                        RegistrationNumber = "NGO-REG-2018-105",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new NGO
                    {
                        Name = "SilverOak Senior Aid",
                        LogoUrl = "/images/ngos/silveroak.svg",
                        Description = "Providing compassionate home care, hot meals, and social companionship to isolated elderly citizens.",
                        Mission = "Ensuring no senior ages in isolation or hardship.",
                        Email = "care@silveroak.org",
                        Phone = "+1-555-819-3302",
                        Website = "https://silveroak.example.org",
                        Address = "19 Willow Way",
                        City = "Portland",
                        Country = "United States",
                        RegistrationNumber = "NGO-REG-2019-673",
                        IsFeatured = true,
                        IsActive = true
                    }
                };

                context.NGOs.AddRange(ngos);
                await context.SaveChangesAsync();
            }

            // 6. Seed Partners
            if (!await context.Partners.AnyAsync())
            {
                var partners = new List<Partner>
                {
                    new Partner
                    {
                        Name = "Veridian Bank Group",
                        LogoUrl = "/images/partners/veridian-bank.svg",
                        WebsiteUrl = "https://veridian.example.com",
                        PartnerType = "Corporate Patron",
                        Description = "Matches employee donations 2:1 for education and poverty relief campaigns.",
                        ContactEmail = "csr@veridian.example.com",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "Solstice Health Systems",
                        LogoUrl = "/images/partners/solstice-health.svg",
                        WebsiteUrl = "https://solsticehealth.example.com",
                        PartnerType = "Medical Partner",
                        Description = "Donates diagnostic kits and volunteer clinicians for quarterly mobile health camps.",
                        ContactEmail = "community@solsticehealth.example.com",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "NorthStar Logistics",
                        LogoUrl = "/images/partners/northstar-logistics.svg",
                        WebsiteUrl = "https://northstar.example.com",
                        PartnerType = "Logistics Partner",
                        Description = "Provides zero-cost freight and cold-chain transport for relief supplies.",
                        ContactEmail = "impact@northstar.example.com",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "Aurelia Tech Foundation",
                        LogoUrl = "/images/partners/aurelia-tech.svg",
                        WebsiteUrl = "https://aurelia.example.org",
                        PartnerType = "Technology Partner",
                        Description = "Equips youth digital classrooms and assistive learning labs.",
                        ContactEmail = "grants@aurelia.example.org",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "GreenHarvest Co-op",
                        LogoUrl = "/images/partners/greenharvest.svg",
                        WebsiteUrl = "https://greenharvest.example.com",
                        PartnerType = "Nutrition Partner",
                        Description = "Supplies fresh seasonal produce to community kitchens and elderly meal programmes.",
                        ContactEmail = "outreach@greenharvest.example.com",
                        IsActive = true
                    },
                    new Partner
                    {
                        Name = "CivicBridge Alliance",
                        LogoUrl = "/images/partners/civicbridge.svg",
                        WebsiteUrl = "https://civicbridge.example.org",
                        PartnerType = "Philanthropic Alliance",
                        Description = "Supports transparent impact auditing and grassroots NGO capacity building.",
                        ContactEmail = "alliance@civicbridge.example.org",
                        IsActive = true
                    }
                };

                context.Partners.AddRange(partners);
                await context.SaveChangesAsync();
            }

            // 7. Seed Programmes
            if (!await context.Programmes.AnyAsync())
            {
                var ngosList = await context.NGOs.OrderBy(n => n.Id).ToListAsync();
                if (ngosList.Count >= 4)
                {
                    var programmes = new List<Programme>
                    {
                        new Programme
                        {
                            Title = "Winter Warmth & Nutrition Drive",
                            ImageUrl = "/images/programmes/winter-drive.svg",
                            Description = "Distributing 1,500 thermal blanket kits, hot meals, and family nutrition packs across city shelter zones with volunteer teams.",
                            StartDate = DateTime.UtcNow.AddDays(14),
                            EndDate = DateTime.UtcNow.AddDays(16),
                            Location = "Central Civic Plaza, Chicago",
                            NGOId = ngosList[0].Id,
                            Status = ProgrammeStatus.Upcoming,
                            MaxParticipants = 150,
                            PeopleHelpedCount = 1500
                        },
                        new Programme
                        {
                            Title = "Back-to-School Backpack & Coding Camp",
                            ImageUrl = "/images/programmes/school-camp.svg",
                            Description = "A three-day weekend workshop equipping 400 students with school supplies, reading mentors, and introductory digital skills.",
                            StartDate = DateTime.UtcNow.AddDays(25),
                            EndDate = DateTime.UtcNow.AddDays(27),
                            Location = "BrightRoots Community Hub, Boston",
                            NGOId = ngosList[1].Id,
                            Status = ProgrammeStatus.Upcoming,
                            MaxParticipants = 80,
                            PeopleHelpedCount = 400
                        },
                        new Programme
                        {
                            Title = "Women Artisan Micro-Enterprise Fair",
                            ImageUrl = "/images/programmes/women-fair.svg",
                            Description = "Connecting 120 women-led micro-businesses with mentorship, packaging workshops, and direct buyer showcases.",
                            StartDate = DateTime.UtcNow.AddDays(38),
                            EndDate = DateTime.UtcNow.AddDays(39),
                            Location = "Southside Cultural Hall, Atlanta",
                            NGOId = ngosList[2].Id,
                            Status = ProgrammeStatus.Upcoming,
                            MaxParticipants = 120,
                            PeopleHelpedCount = 650
                        },
                        new Programme
                        {
                            Title = "Mobile Health & Senior Wellness Clinic",
                            ImageUrl = "/images/programmes/senior-clinic.svg",
                            Description = "Free blood pressure, vision screening, mobility aid fitting, and hot lunch gathering for senior citizens.",
                            StartDate = DateTime.UtcNow.AddDays(48),
                            EndDate = DateTime.UtcNow.AddDays(48),
                            Location = "SilverOak Community Park, Portland",
                            NGOId = ngosList[3].Id,
                            Status = ProgrammeStatus.Upcoming,
                            MaxParticipants = 60,
                            PeopleHelpedCount = 380
                        },
                        new Programme
                        {
                            Title = "Clean Water & Rural Clinic Marathon",
                            ImageUrl = "/images/programmes/water-clinic.svg",
                            Description = "Completed 10-day outreach installing biosand water filters and delivering pediatric checkups across 12 villages.",
                            StartDate = DateTime.UtcNow.AddDays(-35),
                            EndDate = DateTime.UtcNow.AddDays(-25),
                            Location = "Eastern Valley District",
                            NGOId = ngosList[0].Id,
                            Status = ProgrammeStatus.Completed,
                            MaxParticipants = 100,
                            PeopleHelpedCount = 2400
                        },
                        new Programme
                        {
                            Title = "Inclusive Mobility Aid Distribution",
                            ImageUrl = "/images/programmes/mobility-aid.svg",
                            Description = "Successfully fitted and delivered 180 custom wheelchairs and accessible study desks to local schools.",
                            StartDate = DateTime.UtcNow.AddDays(-60),
                            EndDate = DateTime.UtcNow.AddDays(-58),
                            Location = "Atlanta Civic Center",
                            NGOId = ngosList[2].Id,
                            Status = ProgrammeStatus.Completed,
                            MaxParticipants = 75,
                            PeopleHelpedCount = 920
                        }
                    };

                    context.Programmes.AddRange(programmes);
                    await context.SaveChangesAsync();
                }
            }

            // 8. Seed Gallery
            if (!await context.Galleries.AnyAsync())
            {
                var firstProg = await context.Programmes.FirstOrDefaultAsync();
                var galleryItems = new List<Gallery>
                {
                    new Gallery
                    {
                        Title = "Community Nutrition Packing Day",
                        Description = "Volunteers assembling 600 fresh produce and grain kits for local families.",
                        ImageUrl = "/images/gallery/gallery-1.svg",
                        Category = "Poverty Relief",
                        ProgrammeId = firstProg?.Id
                    },
                    new Gallery
                    {
                        Title = "Neighborhood Reading Circle",
                        Description = "Children exploring new storybooks at the BrightRoots weekend literacy hub.",
                        ImageUrl = "/images/gallery/gallery-2.svg",
                        Category = "Education"
                    },
                    new Gallery
                    {
                        Title = "Mobile Health Outreach Van",
                        Description = "Doctors and nurses providing free preventive checkups in underserved wards.",
                        ImageUrl = "/images/gallery/gallery-3.svg",
                        Category = "Healthcare"
                    },
                    new Gallery
                    {
                        Title = "Women Tailoring & Design Studio",
                        Description = "Artisans completing their business readiness certification cohort.",
                        ImageUrl = "/images/gallery/gallery-4.svg",
                        Category = "Women Empowerment"
                    },
                    new Gallery
                    {
                        Title = "Youth Tech Mentorship Session",
                        Description = "High-school students building community web projects with mentors.",
                        ImageUrl = "/images/gallery/gallery-5.svg",
                        Category = "Youth Development"
                    },
                    new Gallery
                    {
                        Title = "Senior Luncheon & Wellness Morning",
                        Description = "Warm meals, laughter, and checkups hosted by SilverOak volunteers.",
                        ImageUrl = "/images/gallery/gallery-6.svg",
                        Category = "Elderly Care"
                    }
                };

                context.Galleries.AddRange(galleryItems);
                await context.SaveChangesAsync();
            }

            // 9. Seed About Us Pages (All 7 required pages)
            if (!await context.AboutPages.AnyAsync())
            {
                var aboutPages = new List<AboutPage>
                {
                    new AboutPage
                    {
                        Slug = "read-about-us",
                        Title = "Read About Us",
                        Subtitle = "Connecting compassionate donors with vetted grassroots NGOs on one transparent platform.",
                        BannerImageUrl = "/images/hero-charity.svg",
                        DisplayOrder = 1,
                        Content = "Give-AID was founded with a simple conviction: generosity works best when communities, donors, and verified NGOs collaborate openly.\n\nInstead of fragmented fundraising, Give-AID unites multiple non-profit organizations under one trustworthy hub where supporters can explore real welfare programmes, contribute directly to vetted causes, join volunteer drives, and track measurable social impact.\n\nEvery NGO listed on Give-AID undergoes governance verification, programme milestone reviews, and transparent reporting so every contribution reaches the communities that need it most."
                    },
                    new AboutPage
                    {
                        Slug = "what-we-do",
                        Title = "What We Do",
                        Subtitle = "Mobilizing funding, volunteers, and partner resources across eight core humanitarian pillars.",
                        BannerImageUrl = "/images/causes/children-welfare.svg",
                        DisplayOrder = 2,
                        Content = "Give-AID bridges the gap between everyday supporters and high-impact NGOs across Children Welfare, Education, Healthcare, Disability Inclusion, Women Empowerment, Youth Development, Elderly Care, and Poverty Relief.\n\nThrough our platform, donors can contribute securely to specific causes, receive instant transaction receipts, participate in upcoming field programmes, and invite friends to multiply collective impact. Simultaneously, our partner NGOs gain shared visibility, volunteer coordination tools, and corporate partnership links."
                    },
                    new AboutPage
                    {
                        Slug = "our-mission",
                        Title = "Our Mission",
                        Subtitle = "Building a resilient future where every person has access to dignity, care, and opportunity.",
                        BannerImageUrl = "/images/causes/education.svg",
                        DisplayOrder = 3,
                        Content = "Our mission is to democratize philanthropy by making charitable giving and civic volunteering transparent, accessible, and deeply personal.\n\nWe commit to:\n1. Accountability: Publishing clear cause goals, programme outcomes, and verifiable donation tracking.\n2. Collaboration: Empowering multiple NGOs to share resources rather than compete in silos.\n3. Inclusion: Designing programmes that uplift children, women, youth, seniors, and persons with disabilities equally."
                    },
                    new AboutPage
                    {
                        Slug = "our-team",
                        Title = "Our Team",
                        Subtitle = "Meet the coordinators, engineers, and NGO liaisons stewarding the Give-AID ecosystem.",
                        BannerImageUrl = "/images/causes/youth-development.svg",
                        DisplayOrder = 4,
                        Content = "Give-AID is guided by an interdisciplinary team of social sector leaders, community organizers, and civic technologists:\n\n• Elena Vance — Platform Operations Director: 14 years leading humanitarian grant programmes and NGO compliance.\n• Dr. Aris Thorne — Healthcare & Welfare Advisor: Coordinates mobile medical camp standards across partner clinics.\n• Maya Lin — Community & Volunteer Lead: Designs inclusive onboarding for youth and corporate volunteers.\n• David Okafor — Impact & Transparency Lead: Oversees programme metrics and annual partner audits."
                    },
                    new AboutPage
                    {
                        Slug = "career-with-us",
                        Title = "Career With Us",
                        Subtitle = "Join a purpose-driven team building technology and field networks for social good.",
                        BannerImageUrl = "/images/causes/women-empowerment.svg",
                        DisplayOrder = 5,
                        Content = "We are always looking for empathetic builders, programme coordinators, and donor-care specialists who want their daily work to strengthen communities.\n\nCurrent Openings:\n• NGO Partnership Coordinator (Hybrid — Chicago / Remote)\n• Full-Stack .NET Civic Engineer (Remote)\n• Field Programme Impact Analyst (Austin / Atlanta)\n• Volunteer Community Manager (Boston)\n\nTo express interest, reach out via our Contact Us page or submit a query in the Help Centre with the subject 'Career Inquiry'."
                    },
                    new AboutPage
                    {
                        Slug = "our-achievements",
                        Title = "Our Achievements",
                        Subtitle = "Milestones achieved together with thousands of donors, volunteers, and partner NGOs.",
                        BannerImageUrl = "/images/causes/healthcare.svg",
                        DisplayOrder = 6,
                        Content = "Since launching, the Give-AID coalition has achieved meaningful, measurable milestones:\n\n• 6,250+ individuals directly reached across food security, education, and mobile health programmes.\n• 100% NGO partner verification rate with annual governance reviews.\n• 4 flagship coalition NGOs coordinating cross-city volunteer drives.\n• 180+ mobility aids and 1,200+ school learning kits delivered directly to students and families."
                    },
                    new AboutPage
                    {
                        Slug = "our-supporters",
                        Title = "Our Supporters",
                        Subtitle = "Thanking the individual donors, corporate patrons, and volunteers who power every initiative.",
                        BannerImageUrl = "/images/causes/poverty-relief.svg",
                        DisplayOrder = 7,
                        Content = "Give-AID thrives because of compassionate individuals who give monthly, students who volunteer on weekends, and corporate allies who match employee generosity.\n\nOur Supporters Network includes:\n• Individual Monthly Changemakers across 18 cities\n• Corporate Matching Partners including Veridian Bank Group and Aurelia Tech Foundation\n• Logistics & Medical Volunteers from Solstice Health Systems and NorthStar Logistics\n\nEvery contribution—whether $10 or an afternoon at a shelter drive—creates lasting change."
                    }
                };

                context.AboutPages.AddRange(aboutPages);
                await context.SaveChangesAsync();
            }

            // 10. Seed Donations (sample realistic history)
            if (!await context.Donations.AnyAsync())
            {
                var causesList = await context.Causes.OrderBy(c => c.Id).ToListAsync();
                if (causesList.Count >= 8)
                {
                    var sampleDonations = new List<Donation>
                    {
                        new Donation
                        {
                            TransactionId = "GA-20261101-10421",
                            UserId = demoUser?.Id,
                            CauseId = causesList[0].Id,
                            DonorName = "Sarah Khan",
                            DonorEmail = demoUserEmail,
                            DonorPhone = "+1-555-0142",
                            DonorAddress = "128 Maple Street, Austin",
                            Amount = 250.00m,
                            PaymentMethod = PaymentMethodType.CreditCard,
                            CardLastFour = "4242",
                            CardHolderName = "SARAH KHAN",
                            Status = DonationStatus.Successful,
                            Notes = "For winter child nutrition packs.",
                            DonatedAt = DateTime.UtcNow.AddDays(-24),
                            CreatedAt = DateTime.UtcNow.AddDays(-24)
                        },
                        new Donation
                        {
                            TransactionId = "GA-20261110-20819",
                            UserId = demoUser?.Id,
                            CauseId = causesList[1].Id,
                            DonorName = "Sarah Khan",
                            DonorEmail = demoUserEmail,
                            DonorPhone = "+1-555-0142",
                            DonorAddress = "128 Maple Street, Austin",
                            Amount = 500.00m,
                            PaymentMethod = PaymentMethodType.DebitCard,
                            CardLastFour = "8814",
                            CardHolderName = "SARAH KHAN",
                            Status = DonationStatus.Successful,
                            Notes = "Supporting student STEM kits.",
                            DonatedAt = DateTime.UtcNow.AddDays(-12),
                            CreatedAt = DateTime.UtcNow.AddDays(-12)
                        },
                        new Donation
                        {
                            TransactionId = "GA-20261115-31504",
                            UserId = secondUser?.Id,
                            CauseId = causesList[2].Id,
                            DonorName = "Marcus Cole",
                            DonorEmail = secondUserEmail,
                            DonorPhone = "+1-555-0177",
                            DonorAddress = "84 Oakwood Lane, Seattle",
                            Amount = 350.00m,
                            PaymentMethod = PaymentMethodType.CreditCard,
                            CardLastFour = "5510",
                            CardHolderName = "MARCUS COLE",
                            Status = DonationStatus.Successful,
                            Notes = "Mobile clinic supplies.",
                            DonatedAt = DateTime.UtcNow.AddDays(-9),
                            CreatedAt = DateTime.UtcNow.AddDays(-9)
                        },
                        new Donation
                        {
                            TransactionId = "GA-20261120-41982",
                            UserId = secondUser?.Id,
                            CauseId = causesList[4].Id,
                            DonorName = "Marcus Cole",
                            DonorEmail = secondUserEmail,
                            DonorPhone = "+1-555-0177",
                            DonorAddress = "84 Oakwood Lane, Seattle",
                            Amount = 175.00m,
                            PaymentMethod = PaymentMethodType.DebitCard,
                            CardLastFour = "1902",
                            CardHolderName = "MARCUS COLE",
                            Status = DonationStatus.Successful,
                            Notes = "Women empowerment micro-grants.",
                            DonatedAt = DateTime.UtcNow.AddDays(-5),
                            CreatedAt = DateTime.UtcNow.AddDays(-5)
                        },
                        new Donation
                        {
                            TransactionId = "GA-20261124-52763",
                            UserId = null,
                            CauseId = causesList[7].Id,
                            DonorName = "Claire Bennett",
                            DonorEmail = "claire.bennett@example.com",
                            DonorPhone = "+1-555-0166",
                            DonorAddress = "90 Pine Ridge, Denver",
                            Amount = 1200.00m,
                            PaymentMethod = PaymentMethodType.CreditCard,
                            CardLastFour = "7731",
                            CardHolderName = "CLAIRE BENNETT",
                            Status = DonationStatus.Successful,
                            Notes = "Annual poverty relief contribution.",
                            DonatedAt = DateTime.UtcNow.AddDays(-3),
                            CreatedAt = DateTime.UtcNow.AddDays(-3)
                        },
                        new Donation
                        {
                            TransactionId = "GA-20261128-63410",
                            UserId = null,
                            CauseId = causesList[3].Id,
                            DonorName = "Omar Farooq",
                            DonorEmail = "omar.farooq@example.com",
                            DonorPhone = "+1-555-0123",
                            DonorAddress = "412 River View, Chicago",
                            Amount = 420.00m,
                            PaymentMethod = PaymentMethodType.DebitCard,
                            CardLastFour = "3390",
                            CardHolderName = "OMAR FAROOQ",
                            Status = DonationStatus.Pending,
                            Notes = "Mobility aid pledge.",
                            DonatedAt = DateTime.UtcNow.AddDays(-1),
                            CreatedAt = DateTime.UtcNow.AddDays(-1)
                        }
                    };

                    context.Donations.AddRange(sampleDonations);
                    await context.SaveChangesAsync();
                }
            }

            // 11. Seed Programme Participation
            if (!await context.ProgrammeParticipants.AnyAsync() && demoUser != null)
            {
                var upcomingProg = await context.Programmes.FirstOrDefaultAsync(p => p.Status == ProgrammeStatus.Upcoming);
                if (upcomingProg != null)
                {
                    context.ProgrammeParticipants.Add(new ProgrammeParticipant
                    {
                        ProgrammeId = upcomingProg.Id,
                        UserId = demoUser.Id,
                        FullName = demoUser.FullName,
                        Email = demoUser.Email!,
                        Phone = demoUser.PhoneNumber,
                        InterestMessage = "Happy to assist with weekend logistics and kit distribution.",
                        Status = ParticipationStatus.Approved,
                        JoinedAt = DateTime.UtcNow.AddDays(-4)
                    });
                    await context.SaveChangesAsync();
                }
            }

            // 12. Seed Queries & Replies
            if (!await context.Queries.AnyAsync() && demoUser != null && adminUser != null)
            {
                var q1 = new Query
                {
                    UserId = demoUser.Id,
                    Name = demoUser.FullName,
                    Email = demoUser.Email!,
                    Subject = "Tax receipt download for multiple donations",
                    Message = "Hello Give-AID team, can I view and print individual receipts for each of my past donations from my dashboard?",
                    Status = QueryStatus.Resolved,
                    CreatedAt = DateTime.UtcNow.AddDays(-6)
                };
                var q2 = new Query
                {
                    UserId = secondUser?.Id,
                    Name = secondUser?.FullName ?? "Marcus Cole",
                    Email = secondUser?.Email ?? secondUserEmail,
                    Subject = "Volunteering with medical team",
                    Message = "I am a pediatric nurse and would love to volunteer at the upcoming mobile health camp. Whom should I coordinate with?",
                    Status = QueryStatus.Open,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                };

                context.Queries.AddRange(q1, q2);
                await context.SaveChangesAsync();

                context.QueryReplies.Add(new QueryReply
                {
                    QueryId = q1.Id,
                    AdminUserId = adminUser.Id,
                    ReplyMessage = "Hi Sarah! Yes — visit your User Dashboard -> Donation History and click 'View Receipt' beside any successful transaction to print or save your official Give-AID receipt.",
                    RepliedAt = DateTime.UtcNow.AddDays(-5)
                });
                await context.SaveChangesAsync();
            }

            // 13. Seed Help Centre FAQs
            if (!await context.FaqItems.AnyAsync())
            {
                var faqs = new List<FaqItem>
                {
                    new FaqItem
                    {
                        Category = "How to Donate",
                        Question = "How do I make a donation on Give-AID?",
                        Answer = "Click 'Donate' in the top navigation or choose any cause on the homepage and click 'Donate Now'. Select your cause, enter an amount, fill in your donor details, choose Debit or Credit Card in our academic demo payment simulator, review your summary, and confirm to receive an instant Transaction ID and printable receipt.",
                        DisplayOrder = 1
                    },
                    new FaqItem
                    {
                        Category = "Donation Information",
                        Question = "Is my card information stored in the database?",
                        Answer = "No. Give-AID uses a simulated payment interface designed for academic demonstration. Actual card numbers and CVV codes are never stored in SQL Server—only a masked last-4-digit reference and unique Transaction ID are recorded for your receipt.",
                        DisplayOrder = 2
                    },
                    new FaqItem
                    {
                        Category = "How to Register",
                        Question = "How do I register a member account?",
                        Answer = "Click 'Register' in the navigation bar, complete your name, email, phone number, city, country, profession, and password, and submit. Once registered, you can access your User Dashboard to track donations, join programmes, invite friends, and submit queries.",
                        DisplayOrder = 3
                    },
                    new FaqItem
                    {
                        Category = "How to Join Programmes",
                        Question = "How can I participate in an upcoming NGO programme?",
                        Answer = "Log in to your member account, navigate to 'Upcoming Programmes', click 'Join Programme' on any active event, optionally add a short interest note, and confirm. Your participation status appears immediately in your User Dashboard, and duplicate sign-ups for the same programme are automatically prevented.",
                        DisplayOrder = 4
                    },
                    new FaqItem
                    {
                        Category = "Support",
                        Question = "How do I raise a query or contact an administrator?",
                        Answer = "Use the 'Submit a Query' form right here in the Help Centre or inside your User Dashboard. Administrators review incoming queries and reply directly so you can read responses and track status updates in your dashboard.",
                        DisplayOrder = 5
                    }
                };
                context.FaqItems.AddRange(faqs);
                await context.SaveChangesAsync();
            }

            // 14. Seed Contact Messages
            if (!await context.ContactMessages.AnyAsync())
            {
                context.ContactMessages.Add(new ContactMessage
                {
                    Name = "Priya Nair",
                    Email = "priya.nair@example.org",
                    Phone = "+1-555-0188",
                    Subject = "Corporate Volunteering Inquiry",
                    Message = "Our engineering team of 25 people would like to sponsor and volunteer at an upcoming education drive.",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                });
                await context.SaveChangesAsync();
            }

            // 15. Seed SiteSettings (Contact Us Info & Donation Page Content managed by Admin)
            if (!await context.SiteSettings.AnyAsync())
            {
                var settings = new List<SiteSetting>
                {
                    new SiteSetting { SettingKey = "Contact_Address", SettingGroup = "Contact", Label = "Office Address", SettingValue = "450 Solidarity Avenue, Suite 300, Chicago, IL 60601" },
                    new SiteSetting { SettingKey = "Contact_Email", SettingGroup = "Contact", Label = "Support Email", SettingValue = "support@giveaid.org" },
                    new SiteSetting { SettingKey = "Contact_Phone", SettingGroup = "Contact", Label = "Helpline Phone", SettingValue = "+1 (555) 234-8900" },
                    new SiteSetting { SettingKey = "Contact_Hours", SettingGroup = "Contact", Label = "Support Hours", SettingValue = "Monday – Saturday, 9:00 AM – 6:00 PM" },

                    new SiteSetting { SettingKey = "Donation_PageTitle", SettingGroup = "Donation", Label = "Donation Page Headline", SettingValue = "Fuel Verified Community Impact" },
                    new SiteSetting { SettingKey = "Donation_PageSubtitle", SettingGroup = "Donation", Label = "Donation Page Subtitle", SettingValue = "Choose a social cause, review your contribution, and generate an instant transparent receipt." },
                    new SiteSetting { SettingKey = "Donation_Instructions", SettingGroup = "Donation", Label = "Donation Instructions", SettingValue = "1. Choose any active social cause. 2. Enter your desired contribution amount ($5 or more). 3. Provide your donor details for receipt issuance. 4. Complete the simulated Debit/Credit Card step (academic demo only—no real card charges occur)." },
                    new SiteSetting { SettingKey = "Donation_FeaturedLinkLabel", SettingGroup = "Donation", Label = "Campaign Highlight Banner", SettingValue = "100% Transparent Coalition Giving — Instant Receipt Issued" }
                };

                context.SiteSettings.AddRange(settings);
                await context.SaveChangesAsync();
            }
        }
    }
}
