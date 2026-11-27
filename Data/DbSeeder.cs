using System;
using System.Collections.Generic;
using System.Linq;
using ngo_project_for_e_project.Helpers;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Data
{
    public static class DbSeeder
    {
        public static void Seed(sqldb context)
        {
            context.Database.EnsureCreated();

            var defaultPasswordHash = SecurityHelper.HashPassword("1234567890");

            var sameerUser = context.Users.FirstOrDefault(u => 
                u.Email.ToLower() == "sameer@gmail.com" || 
                u.Email.ToLower() == "sameer@giveaid.org" || 
                u.FullName.ToLower() == "sameer" ||
                u.FullName.ToLower() == "sameer hussain" ||
                u.FullName.ToLower() == "hammad bilal muhammar");

            if (sameerUser == null)
            {
                sameerUser = new User
                {
                    FullName = "Sameer Hussain",
                    Email = "sameer@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 1234567",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    Address = "Give-AID Headquarters, Main Boulevard",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "NGO Executive Director",
                    Company = "Give-AID Global Federation",
                    Designation = "Founder & Executive Director",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                context.Users.Add(sameerUser);
            }
            else
            {
                sameerUser.FullName = "Sameer Hussain";
                sameerUser.Email = "sameer@gmail.com";
                sameerUser.PasswordHash = defaultPasswordHash;
                sameerUser.Role = "Admin";
                sameerUser.Designation = "Founder & Executive Director";
                sameerUser.IsActive = true;
            }

            var hammadUser = context.Users.FirstOrDefault(u => u.Email.ToLower() == "hammad@gmail.com" || u.Email.ToLower() == "hammad@giveaid.org" || u.FullName.ToLower() == "hammad");
            if (hammadUser == null)
            {
                context.Users.Add(new User
                {
                    FullName = "Hammad",
                    Email = "hammad@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 2345678",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1996, 3, 15),
                    Address = "Give-AID Operations Centre",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "Operations Specialist",
                    Company = "Give-AID Foundation",
                    Designation = "Donor Member",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                hammadUser.FullName = "Hammad";
                hammadUser.Email = "hammad@gmail.com";
                hammadUser.PasswordHash = defaultPasswordHash;
                hammadUser.Role = "User";
                hammadUser.IsActive = true;
            }

            var bilalUser = context.Users.FirstOrDefault(u => u.Email.ToLower() == "bilal@gmail.com" || u.Email.ToLower() == "bilal@giveaid.org" || u.FullName.ToLower() == "bilal");
            if (bilalUser == null)
            {
                context.Users.Add(new User
                {
                    FullName = "Bilal",
                    Email = "bilal@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 4567890",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1996, 11, 10),
                    Address = "Give-AID Financial Hub",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "Finance Specialist",
                    Company = "Give-AID Foundation",
                    Designation = "Donor Member",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                bilalUser.FullName = "Bilal";
                bilalUser.Email = "bilal@gmail.com";
                bilalUser.PasswordHash = defaultPasswordHash;
                bilalUser.Role = "User";
                bilalUser.IsActive = true;
            }

            var muhammarUser = context.Users.FirstOrDefault(u => u.Email.ToLower() == "muhammar@gmail.com" || u.Email.ToLower() == "muhammar@giveaid.org" || u.FullName.ToLower() == "muhammar");
            if (muhammarUser == null)
            {
                context.Users.Add(new User
                {
                    FullName = "Muhammar",
                    Email = "muhammar@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 3456789",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1995, 7, 20),
                    Address = "Give-AID Regional Office",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "Programmes Specialist",
                    Company = "Give-AID Foundation",
                    Designation = "Donor Member",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                muhammarUser.FullName = "Muhammar";
                muhammarUser.Email = "muhammar@gmail.com";
                muhammarUser.PasswordHash = defaultPasswordHash;
                muhammarUser.Role = "User";
                muhammarUser.IsActive = true;
            }

            var zonainUser = context.Users.FirstOrDefault(u => u.Email.ToLower() == "zonain@gmail.com" || u.Email.ToLower() == "zonain@giveaid.org" || u.FullName.ToLower() == "zonain");
            if (zonainUser == null)
            {
                context.Users.Add(new User
                {
                    FullName = "Zonain",
                    Email = "zonain@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 5678901",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1997, 4, 25),
                    Address = "Give-AID Community Centre",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "Community Specialist",
                    Company = "Give-AID Foundation",
                    Designation = "Donor Member",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                zonainUser.FullName = "Zonain";
                zonainUser.Email = "zonain@gmail.com";
                zonainUser.PasswordHash = defaultPasswordHash;
                zonainUser.Role = "User";
                zonainUser.IsActive = true;
            }

            var adminAlias = context.Users.FirstOrDefault(u => u.Email.ToLower() == "admin@gmail.com" || u.Email.ToLower() == "admin@giveaid.org");
            if (adminAlias == null)
            {
                context.Users.Add(new User
                {
                    FullName = "Administrator",
                    Email = "admin@gmail.com",
                    PasswordHash = defaultPasswordHash,
                    Phone = "+92 300 7654321",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1995, 1, 1),
                    Address = "Give-AID Executive Office",
                    City = "Karachi",
                    Country = "Pakistan",
                    Occupation = "Administrator",
                    Company = "Give-AID Foundation",
                    Designation = "System Administrator",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                adminAlias.Email = "admin@gmail.com";
                adminAlias.PasswordHash = defaultPasswordHash;
                adminAlias.Role = "Admin";
                adminAlias.IsActive = true;
            }

            foreach (var existingUser in context.Users)
            {
                existingUser.PasswordHash = defaultPasswordHash;
            }

            context.SaveChanges();

            if (!context.Causes.Any())
            {
                var causes = new List<Cause>
                {
                    new Cause
                    {
                        Title = "Children Welfare & Nourishment Appeal",
                        Slug = "children",
                        Category = "children",
                        Description = "Providing daily balanced nutrition packs, health screenings, and clean clothes for underprivileged children living in vulnerable settlements.",
                        ImageUrl = "https://images.unsplash.com/photo-1488521787991-ed7bbaae773c?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 150000,
                        RaisedAmount = 118450,
                        SuggestedAmounts = "25,50,100,250",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Education for All & Girl Child Schooling",
                        Slug = "education",
                        Category = "education",
                        Description = "Funding school tuition fees, textbooks, digital literacy labs, and uniform kits for 5,000 children unable to afford basic education.",
                        ImageUrl = "https://images.unsplash.com/photo-1509062522246-3755977927d7?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 200000,
                        RaisedAmount = 142300,
                        SuggestedAmounts = "30,60,120,300",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Disabled Persons Rehabilitation & Wheelchairs",
                        Slug = "disabled",
                        Category = "disabled",
                        Description = "Supplying customized motorized wheelchairs, hearing aids, prosthetic limbs, and vocational skill workshops for individuals with physical challenges.",
                        ImageUrl = "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 90000,
                        RaisedAmount = 67800,
                        SuggestedAmounts = "50,100,200,500",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Women Economic Empowerment & Artisan Grants",
                        Slug = "women",
                        Category = "women",
                        Description = "Micro-grants and vocational tailoring and handicraft toolkits allowing marginalized mothers and widowed women to run sustainable home businesses.",
                        ImageUrl = "https://images.unsplash.com/photo-1542810634-71277d95dcbb?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 120000,
                        RaisedAmount = 88900,
                        SuggestedAmounts = "25,75,150,300",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Mobile Emergency Healthcare & Clinics",
                        Slug = "healthcare",
                        Category = "healthcare",
                        Description = "Operating mobile health vans staffed with registered doctors providing free diagnosis, medicine, and minor surgical procedures to rural families.",
                        ImageUrl = "https://images.unsplash.com/photo-1584515979956-d9f6e5d09982?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 175000,
                        RaisedAmount = 135200,
                        SuggestedAmounts = "40,80,160,400",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Clean Water Wells & Community Filtration",
                        Slug = "community",
                        Category = "community",
                        Description = "Installing deep solar-powered water boreholes and bio-sand filtration systems in drought-hit villages to permanently eliminate waterborne diseases.",
                        ImageUrl = "https://images.unsplash.com/photo-1541252260730-0412e8e2108e?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 85000,
                        RaisedAmount = 72400,
                        SuggestedAmounts = "25,50,100,200",
                        IsActive = true
                    },
                    new Cause
                    {
                        Title = "Youth Skill Development & Senior Care",
                        Slug = "youth",
                        Category = "youth",
                        Description = "Providing IT and vocational apprenticeships to youth, alongside day care and geriatric medical assistance for low-income elderly citizens.",
                        ImageUrl = "https://images.unsplash.com/photo-1517486808906-6ca8b3f04846?q=80&w=800&auto=format&fit=crop",
                        TargetAmount = 110000,
                        RaisedAmount = 54100,
                        SuggestedAmounts = "20,50,100,200",
                        IsActive = true
                    }
                };
                context.Causes.AddRange(causes);
                context.SaveChanges();
            }

            if (!context.Ngos.Any())
            {
                var ngos = new List<Ngo>
                {
                    new Ngo
                    {
                        Name = "Hope Child Relief Alliance",
                        LogoUrl = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?q=80&w=200&auto=format&fit=crop",
                        Description = "Dedicated to child welfare, schooling supplies, and orphan sponsorship programs across South Asia and Africa.",
                        ContactPerson = "Marcus Vance",
                        Email = "info@hopechildrelief.org",
                        Phone = "+1 (800) 902-1144",
                        City = "Chicago",
                        Website = "https://hopechildrelief.org",
                        EstablishedYear = 2012,
                        IsApproved = true
                    },
                    new Ngo
                    {
                        Name = "Global Water Aid Foundation",
                        LogoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?q=80&w=200&auto=format&fit=crop",
                        Description = "Engineers and volunteers constructing community-managed solar wells and clean sanitation centers in arid regions.",
                        ContactPerson = "Elena Rostova",
                        Email = "support@globalwateraid.org",
                        Phone = "+1 (888) 774-2900",
                        City = "San Francisco",
                        Website = "https://globalwateraid.org",
                        EstablishedYear = 2014,
                        IsApproved = true
                    },
                    new Ngo
                    {
                        Name = "Care & Mobility Special Foundation",
                        LogoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?q=80&w=200&auto=format&fit=crop",
                        Description = "Championing accessibility, custom prosthetics, and vocational independence for specially-challenged individuals.",
                        ContactPerson = "David Aluko",
                        Email = "contact@careandmobility.org",
                        Phone = "+1 (866) 332-9011",
                        City = "Boston",
                        Website = "https://careandmobility.org",
                        EstablishedYear = 2016,
                        IsApproved = true
                    },
                    new Ngo
                    {
                        Name = "Sahara Medical Emergency Corps",
                        LogoUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?q=80&w=200&auto=format&fit=crop",
                        Description = "Delivering emergency mobile medical teams, maternal surgical interventions, and vaccination clinics.",
                        ContactPerson = "Dr. Fatima Zahra",
                        Email = "operations@saharamedical.org",
                        Phone = "+1 (800) 651-7890",
                        City = "Houston",
                        Website = "https://saharamedical.org",
                        EstablishedYear = 2010,
                        IsApproved = true
                    },
                    new Ngo
                    {
                        Name = "EmpowerHer Global Collective",
                        LogoUrl = "https://images.unsplash.com/photo-1573497019940-1c28c88b4f3e?q=80&w=200&auto=format&fit=crop",
                        Description = "Empowering low-income women and young girls through STEM education, business incubator micro-loans, and legal advocacy.",
                        ContactPerson = "Rachel Nguyen",
                        Email = "hello@empowerherglobal.org",
                        Phone = "+1 (877) 412-9900",
                        City = "New York",
                        Website = "https://empowerherglobal.org",
                        EstablishedYear = 2017,
                        IsApproved = true
                    }
                };
                context.Ngos.AddRange(ngos);
                context.SaveChanges();
            }

            if (!context.Partners.Any())
            {
                var partners = new List<Partner>
                {
                    new Partner { Name = "Apex Global Holdings", Category = "Corporate", LogoUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?q=80&w=300&auto=format&fit=crop", Website = "https://apexholdings.example.com", Description = "Global corporate sponsor matching employee donations up to $500,000 annually." },
                    new Partner { Name = "Nexus Tech Solutions", Category = "Technology", LogoUrl = "https://images.unsplash.com/photo-1516321318423-f06f85e504b3?q=80&w=300&auto=format&fit=crop", Website = "https://nexustech.example.com", Description = "Providing digital classroom hardware and high-speed satellite connectivity." },
                    new Partner { Name = "Beacon Health Group", Category = "Healthcare", LogoUrl = "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?q=80&w=300&auto=format&fit=crop", Website = "https://beaconhealth.example.com", Description = "Donating pharmaceuticals, vaccines, and surgical supplies to mobile clinics." },
                    new Partner { Name = "Horizon Renewable Energy", Category = "Sustainability", LogoUrl = "https://images.unsplash.com/photo-1497435334941-8c899ee9e8e9?q=80&w=300&auto=format&fit=crop", Website = "https://horizonenergy.example.com", Description = "Equipping remote water boreholes and community clinics with solar power." },
                    new Partner { Name = "Sterling Capital Partners", Category = "Financial", LogoUrl = "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?q=80&w=300&auto=format&fit=crop", Website = "https://sterlingcap.example.com", Description = "Funding endowment trusts and conducting biannual independent transparency audits." },
                    new Partner { Name = "Vanguard Logistics Int.", Category = "Logistics", LogoUrl = "https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?q=80&w=300&auto=format&fit=crop", Website = "https://vanguardlogistics.example.com", Description = "Handling global air transport and customs clearance for relief supply containers." }
                };
                context.Partners.AddRange(partners);
                context.SaveChanges();
            }

            if (!context.Programmes.Any())
            {
                var programmes = new List<Programme>
                {
                    new Programme
                    {
                        Title = "Childhood Literacy & Digital Kit Drive",
                        Category = "Education",
                        Description = "Distributing 1,500 interactive tablet kits with curriculum textbooks to underprivileged community centers and village schools.",
                        ImageUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(10),
                        Venue = "Give-AID Community Hub, Manhattan Center",
                        Status = "Upcoming",
                        MaxParticipants = 250
                    },
                    new Programme
                    {
                        Title = "Special Needs Sports & Mobility Camp",
                        Category = "Special Children",
                        Description = "Adaptive athletics, wheelchair races, and professional physical therapy assessments for specially-challenged children.",
                        ImageUrl = "https://images.unsplash.com/photo-1576765608535-5f04d1e3f289?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(18),
                        Venue = "City Sports Arena, Brooklyn District",
                        Status = "Upcoming",
                        MaxParticipants = 180
                    },
                    new Programme
                    {
                        Title = "Clean Water Pipeline Inauguration",
                        Category = "Welfare",
                        Description = "Opening of three solar filtration well towers delivering safe drinking water to over 8,500 regional residents.",
                        ImageUrl = "https://images.unsplash.com/photo-1578496781985-452d4a934d50?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(25),
                        Venue = "Eastern Regional Water Center",
                        Status = "Upcoming",
                        MaxParticipants = 120
                    },
                    new Programme
                    {
                        Title = "Women Entrepreneurship Fair & Grant Ceremony",
                        Category = "Welfare",
                        Description = "Exhibition of artisanal products crafted by women micro-business owners, and distribution of expansion seed grants.",
                        ImageUrl = "https://images.unsplash.com/photo-1573496799652-408c2ac9fe98?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(-30),
                        Venue = "Metropolitan Exhibition Hall",
                        Status = "Completed",
                        MaxParticipants = 400
                    },
                    new Programme
                    {
                        Title = "Mobile Health Screening & Free Cataract Surgery Drive",
                        Category = "Healthcare",
                        Description = "Free ophthalmic checkups and cataract replacement surgeries performed by volunteer surgeons for 650 elderly villagers.",
                        ImageUrl = "https://images.unsplash.com/photo-1516574187841-cb9cc2ca948b?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(-60),
                        Venue = "Central Health Pavilion",
                        Status = "Completed",
                        MaxParticipants = 650
                    },
                    new Programme
                    {
                        Title = "Winter Warmth & Shelter Relief Distribution",
                        Category = "Welfare",
                        Description = "Distribution of 4,000 thermal blankets, woollen clothes, and emergency ration boxes to families in refugee camps.",
                        ImageUrl = "https://images.unsplash.com/photo-1469571486292-0ba58a3f068b?q=80&w=800&auto=format&fit=crop",
                        Date = DateTime.UtcNow.AddDays(-90),
                        Venue = "Northern Relief Station",
                        Status = "Completed",
                        MaxParticipants = 300
                    }
                };
                context.Programmes.AddRange(programmes);
                context.SaveChanges();
            }

            if (!context.AboutPages.Any())
            {
                var aboutPages = new List<AboutPage>
                {
                    new AboutPage
                    {
                        Slug = "what-we-do",
                        Title = "What We Do",
                        Subtitle = "Empowering Communities Through Transparent Welfare Action",
                        Content = "<p>Give-AID is a pioneering international platform established by corporate philanthropists and grassroots humanitarian leaders. We bridge compassionate individual donors directly to thoroughly vetted NGOs executing life-changing programs in education, healthcare, disability empowerment, and water security.</p><p>By maintaining zero administrative deduction on designated public donations and publishing real-time audited utilization reports, Give-AID ensures every single dollar accomplishes measurable, verified impact.</p>"
                    },
                    new AboutPage
                    {
                        Slug = "mission",
                        Title = "Our Mission & Vision",
                        Subtitle = "A World Free of Extreme Poverty and Preventable Suffering",
                        Content = "<p><strong>Our Mission:</strong> To mobilize global resources, empower community-led welfare organisations, and deploy sustainable humanitarian solutions that elevate vulnerable lives with dignity and hope.</p><p><strong>Our Vision:</strong> A transparent global welfare ecosystem where no child is denied education, no family lacks clean water or emergency medicine, and specially-challenged individuals enjoy full societal inclusion.</p>"
                    },
                    new AboutPage
                    {
                        Slug = "team",
                        Title = "Our Executive Leadership Team",
                        Subtitle = "Guided by Dedicated Project Architects & Humanitarian Leaders",
                        Content = "<p>Our governing leadership oversees all fund allocation, ensures field transparency, and vets every community welfare project.</p><ul><li><strong>Sameer Hussain</strong> – Founder & Executive Director</li><li><strong>Hammad</strong> – Operations & Strategy Lead</li><li><strong>Muhammar</strong> – Global Programmes Director</li><li><strong>Bilal</strong> – Finance & Audit Director</li><li><strong>Zonain</strong> – Community & Outreach Lead</li></ul>"
                    },
                    new AboutPage
                    {
                        Slug = "career",
                        Title = "Career With Give-AID",
                        Subtitle = "Turn Your Passion into Transformative Global Impact",
                        Content = "<p>Join a purpose-driven international team of coordinators, project managers, software engineers, and field auditors committed to solving pressing humanitarian challenges.</p><p>We offer competitive compensation, comprehensive health benefits, flexible remote-first options, and deep professional fulfillment. Explore open positions in field monitoring, donor operations, digital marketing, and software engineering.</p>"
                    },
                    new AboutPage
                    {
                        Slug = "achievements",
                        Title = "Our Key Milestones & Achievements",
                        Subtitle = "Over a Decade of Documented Humanitarian Service",
                        Content = "<p>Since our establishment, Give-AID has accomplished historic milestones:</p><ul><li>Over <strong>180,000+ lives directly impacted</strong> across 14 nations.</li><li>More than <strong>$12.5 Million USD mobilized</strong> for emergency relief and healthcare.</li><li><strong>350+ Associated NGOs</strong> thoroughly vetted and funded.</li><li>Awarded the <em>Global Transparency & NGO Governance Excellence Badge</em> for 5 consecutive years.</li></ul>"
                    },
                    new AboutPage
                    {
                        Slug = "supporters",
                        Title = "Our Patrons & Global Supporters",
                        Subtitle = "Standing on the Shoulders of Compassionate Giants",
                        Content = "<p>Give-AID was founded with initial institutional support from Fortune 500 corporations, private philanthropic foundations, and over 45,000 active recurring individual contributors.</p><p>We are profoundly grateful to our institutional patrons who underwrite all operational and administrative costs, ensuring 100% of public donations flow directly to the field.</p>"
                    },
                    new AboutPage
                    {
                        Slug = "read",
                        Title = "Read About Give-AID",
                        Subtitle = "In-Depth Insights into Our Operating Model and Field Methodologies",
                        Content = "<p>Learn about our rigorous four-stage vetting process for associated NGOs, our satellite-verified water borehole audit system, and how our smart donation allocation protocol prioritizes emergency relief within 48 hours of natural crises.</p><p>Download our annual reports and case studies detailing how community-led development creates generational self-reliance.</p>"
                    }
                };
                context.AboutPages.AddRange(aboutPages);
                context.SaveChanges();
            }

            if (!context.HelpArticles.Any())
            {
                var faqs = new List<HelpArticle>
                {
                    new HelpArticle { Category = "Donations", Question = "How is my donation processed and utilized?", Answer = "100% of your public donation goes directly toward your chosen cause. All bank transaction fees and administrative overheads are separately subsidized by our corporate patrons.", SortOrder = 1 },
                    new HelpArticle { Category = "Donations", Question = "Can I download an official tax-exempt receipt?", Answer = "Yes! Immediately upon completing your donation, an official digital receipt with transaction ID and tax deduction reference is generated and saved to your 'My Donations' portal.", SortOrder = 2 },
                    new HelpArticle { Category = "NGOs", Question = "How are associated NGOs vetted before appearing on Give-AID?", Answer = "Every NGO undergoes our mandatory 5-point verification check, including government registration validation, financial audit reviews, and in-person field inspections.", SortOrder = 3 },
                    new HelpArticle { Category = "Programmes", Question = "How do I show interest or volunteer for an upcoming programme?", Answer = "Registered members can simply click 'Show Interest' on any active programme in the Programmes directory to volunteer and receive event updates.", SortOrder = 4 },
                    new HelpArticle { Category = "Account", Question = "How do I track replies to my queries?", Answer = "Go to your User Dashboard and navigate to 'My Queries'. Whenever an administrator replies to your query, the response will be displayed with real-time status updates.", SortOrder = 5 }
                };
                context.HelpArticles.AddRange(faqs);
                context.SaveChanges();
            }

            var defaultGallery = new List<GalleryItem>
            {
                new GalleryItem { Title = "Classroom Literacy Session", Category = "Education", Caption = "Young students receiving interactive tablets and textbooks in a newly constructed solar learning lab.", ImageUrl = "/images/gallery/education-solar-lab.jpg" },
                new GalleryItem { Title = "Mobile Medical Clinic", Category = "Healthcare", Caption = "Volunteer doctor providing free pediatric examinations in a rural outreach camp.", ImageUrl = "/images/gallery/healthcare-mobile-clinic.jpg" },
                new GalleryItem { Title = "Solar Water Well Commissioning", Category = "Community", Caption = "Village community celebrating their first access to pure, safe drinking water from a deep solar borehole.", ImageUrl = "/images/gallery/community-water-well.jpg" },
                new GalleryItem { Title = "Women Micro-Artisan Workshop", Category = "Welfare", Caption = "Women participants mastering advanced textile weaving under the economic empowerment grant initiative.", ImageUrl = "/images/gallery/welfare-women-workshop.jpg" },
                new GalleryItem { Title = "Emergency Food Distribution", Category = "Food Relief", Caption = "Emergency ration cartons distributed to drought-affected families during relief missions.", ImageUrl = "/images/gallery/food-relief-distribution.jpg" },
                new GalleryItem { Title = "Special Athletes Championship", Category = "Community", Caption = "Adaptive sports athletes receiving medals at our annual special youth athletic meet.", ImageUrl = "/images/gallery/community-special-athletes.jpg" }
            };

            if (!context.GalleryItems.Any())
            {
                context.GalleryItems.AddRange(defaultGallery);
                context.SaveChanges();
            }
            else
            {
                bool galleryChanged = false;
                var existingGallery = context.GalleryItems.ToList();
                foreach (var item in defaultGallery)
                {
                    var match = existingGallery.FirstOrDefault(g => g.Title == item.Title);
                    if (match == null)
                    {
                        context.GalleryItems.Add(item);
                        galleryChanged = true;
                    }
                    else if (string.IsNullOrWhiteSpace(match.ImageUrl) || match.ImageUrl.Contains("unsplash.com", StringComparison.OrdinalIgnoreCase))
                    {
                        match.ImageUrl = item.ImageUrl;
                        galleryChanged = true;
                    }
                }
                if (galleryChanged)
                {
                    context.SaveChanges();
                }
            }

            if (!context.Donations.Any())
            {
                var sampleCause = context.Causes.FirstOrDefault();
                var sampleUser = context.Users.FirstOrDefault(u => u.Role == "User");
                if (sampleCause != null && sampleUser != null)
                {
                    var donation = new Donation
                    {
                        UserId = sampleUser.Id,
                        CauseId = sampleCause.Id,
                        Amount = 250.00m,
                        DonationDate = DateTime.UtcNow.AddDays(-3),
                        DonorName = sampleUser.FullName,
                        DonorEmail = sampleUser.Email,
                        DonorPhone = sampleUser.Phone,
                        DonorAddress = sampleUser.Address,
                        PaymentStatus = "Completed",
                        TransactionId = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper(),
                        Note = "Supporting the wonderful children's welfare initiative."
                    };
                    context.Donations.Add(donation);
                    context.SaveChanges();

                    var payment = new PaymentTransaction
                    {
                        DonationId = donation.Id,
                        TransactionId = donation.TransactionId,
                        CardType = "Visa",
                        CardHolderName = sampleUser.FullName,
                        MaskedCardNumber = "**** **** **** 4242",
                        Last4Digits = "4242",
                        ExpiryMonth = 12,
                        ExpiryYear = 2028,
                        Amount = 250.00m,
                        Status = "Success",
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    };
                    context.PaymentTransactions.Add(payment);
                    context.SaveChanges();
                }
            }
        }
    }
}
