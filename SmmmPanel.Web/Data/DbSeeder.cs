using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Models;
using SmmmPanel.Web.Models.Auth;
using TaskStatus = SmmmPanel.Web.Models.TaskStatus;

namespace SmmmPanel.Web.Data
{
    public static class DbSeeder
    {
        public static async Task Seed(IServiceProvider serviceProvider)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                // Ensure Database Created
                // await context.Database.EnsureCreatedAsync(); 

                // 1. ROLES
                string[] roles = { "SMMM", "Senior", "Junior", "Intern" };
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // 2. USERS
                if (!await userManager.Users.AnyAsync())
                {
                    var usersDemo = new List<ApplicationUser>
                    {
                        new ApplicationUser { UserName = "admin@smmm.com", Email = "admin@smmm.com", FullName = "Burak Yılmaz (SMMM)", EmailConfirmed = true },
                        new ApplicationUser { UserName = "senior@smmm.com", Email = "senior@smmm.com", FullName = "Ayşe Demir (Senior)", EmailConfirmed = true },
                        new ApplicationUser { UserName = "junior@smmm.com", Email = "junior@smmm.com", FullName = "Mehmet Can (Junior)", EmailConfirmed = true },
                        new ApplicationUser { UserName = "stajyer@smmm.com", Email = "stajyer@smmm.com", FullName = "Zeynep Genç (Stajyer)", EmailConfirmed = true }
                    };

                    var password = "Password123!";
                    
                    await userManager.CreateAsync(usersDemo[0], password);
                    await userManager.AddToRoleAsync(usersDemo[0], "SMMM");

                    await userManager.CreateAsync(usersDemo[1], password);
                    await userManager.AddToRoleAsync(usersDemo[1], "Senior");

                    await userManager.CreateAsync(usersDemo[2], password);
                    await userManager.AddToRoleAsync(usersDemo[2], "Junior");

                    await userManager.CreateAsync(usersDemo[3], password);
                    await userManager.AddToRoleAsync(usersDemo[3], "Intern");
                }

                // FETCH START: Get all users again to ensure we have IDs
                var users = await userManager.Users.ToListAsync();
                if (users.Count == 0) return; // Should not happen

                // 3. COMPANIES
                if (!await context.Companies.AnyAsync())
                {
                    var companiesDemo = new List<Company>
                    {
                        new Company { Name = "Teknoloji A.Ş.", TaxNumber = "1234567890", TaxOffice = "Maslak", RiskLevel = RiskLevel.Low, Email = "info@tekno.com" },
                        new Company { Name = "Beta İnşaat Ltd.", TaxNumber = "2233445566", TaxOffice = "Beşiktaş", RiskLevel = RiskLevel.Medium, Email = "info@beta.com" },
                        new Company { Name = "Gamma Gıda Sanayi", TaxNumber = "9988776655", TaxOffice = "Kadıköy", RiskLevel = RiskLevel.High, Email = "muhasebe@gamma.com" },
                        new Company { Name = "Delta Lojistik", TaxNumber = "1122334455", TaxOffice = "Ümraniye", RiskLevel = RiskLevel.Critical, Email = "finans@delta.com" }, 
                        new Company { Name = "Epsilon Yazılım", TaxNumber = "5566778899", TaxOffice = "Levent", RiskLevel = RiskLevel.Low, Email = "contact@epsilon.com" }
                    };
                    await context.Companies.AddRangeAsync(companiesDemo);
                    await context.SaveChangesAsync();
                }

                // FETCH AGAIN
                var companies = await context.Companies.ToListAsync();


                // 4. TASKS
                if (!await context.Tasks.AnyAsync() && companies.Count > 0)
                {
                    var tasks = new List<TaskItem>();
                    var rnd = new Random();
                    var taskTitles = new[] { "KDV Beyannamesi", "SGK Bildirgesi", "Muhtasar Beyanname", "Geçici Vergi", "Banka İşlemleri", "Maaş Bordroları", "Fatura Kontrolü" };
                    
                    // General Random Tasks
                    for (int i = 0; i < 15; i++)
                    {
                        var company = companies[rnd.Next(companies.Count)];
                        var assignedUser = users[rnd.Next(users.Count)];
                        var status = (TaskStatus)rnd.Next(0, 5);
                        
                        var daysOffset = rnd.Next(-10, 10); 
                        var dueDate = DateTime.Now.AddDays(daysOffset);

                        tasks.Add(new TaskItem
                        {
                            Title = $"{taskTitles[rnd.Next(taskTitles.Length)]} - {company.Name}",
                            Description = "Otomatik oluşturulan test görevi.",
                            CompanyId = company.Id,
                            AssignedToId = assignedUser.Id,
                            Status = status,
                            RiskLevel = (TaskRiskLevel)rnd.Next(0, 3),
                            DueDate = dueDate,
                            CreatedAt = DateTime.Now.AddDays(-15)
                        });
                    }

                    // Specific Scenarios (Safe Access)
                    if (companies.Count > 3 && users.Count > 1)
                    {
                        // Critical Delay Task
                        tasks.Add(new TaskItem 
                        { 
                            Title = "ACİL: KDV Ödemesi", 
                            CompanyId = companies[3].Id, // Delta Lojistik logic if index 3 exists
                            AssignedToId = users[1].Id, 
                            Status = TaskStatus.InProgress, 
                            DueDate = DateTime.Now.AddDays(1), 
                            RiskLevel = TaskRiskLevel.High 
                        });
                        
                        // Completed Tasks
                        tasks.Add(new TaskItem { Title = "Biten İş 1", CompanyId = companies[0].Id, AssignedToId = users[1].Id, Status = TaskStatus.Approved, DueDate = DateTime.Now.AddDays(-2) });
                    }

                    await context.Tasks.AddRangeAsync(tasks);
                    await context.SaveChangesAsync();
                }

                // 4.1 ALERTS (Safe Check)
                if (companies.Count >= 4 && !await context.CompanyAlerts.AnyAsync())
                {
                    context.CompanyAlerts.Add(new CompanyAlert { CompanyId = companies[3].Id, Title = "Vergi Borcu", Message = "Yapılandırma bozuldu, acil ödeme gerekli.", Type = AlertType.Danger, CreatedAt = DateTime.Now.AddDays(-2) });
                    context.CompanyAlerts.Add(new CompanyAlert { CompanyId = companies[2].Id, Title = "Belge Eksikliği", Message = "Geçen ayın banka ekstreleri eksik.", Type = AlertType.Warning, CreatedAt = DateTime.Now.AddDays(-5) });
                    await context.SaveChangesAsync();
                }


                // 5. WIKI
                if (!await context.WikiArticles.AnyAsync() && users.Count > 0)
                {
                    var wikiArticles = new List<WikiArticle>
                    {
                        new WikiArticle { 
                            Title = "Limited Şirket Kuruluş Adımları", 
                            Category = "Mevzuat", 
                            Content = "<p><strong>Limited Şirket</strong> kurarken dikkat edilmesi gerekenler...</p><ul><li>Mersis kaydı</li><li>Noter onayı</li><li>Ticaret Odası tescili</li></ul>", 
                            Tags = "kuruluş, limited, ticaret odası",
                            CreatedById = users[0].Id 
                        },
                         new WikiArticle { 
                            Title = "KDV İade Süreci", 
                            Category = "Vergi Usul", 
                            Content = "<p>KDV iadesi almak için gerekli belgeler:</p><ol><li>İndirilecek KDV listesi</li><li>Yüklenilen KDV listesi</li></ol>", 
                            Tags = "kdv, iade, vergi",
                            CreatedById = users.Count > 1 ? users[1].Id : users[0].Id 
                        }
                    };
                    await context.WikiArticles.AddRangeAsync(wikiArticles);
                    await context.SaveChangesAsync();
                }

                // 6. DECLARATIONS
                if (!await context.Declarations.AnyAsync() && companies.Count > 0)
                {
                    var rnd = new Random();
                    var declarations = new List<Declaration>();
                    foreach (var company in companies)
                    {
                        // KDV (Last Month)
                        declarations.Add(new Declaration
                        {
                            CompanyId = company.Id,
                            Type = DeclarationType.KDV,
                            Period = DateTime.Now.AddMonths(-1),
                            Status = DeclarationStatus.Approved,
                            Amount = (decimal)(rnd.NextDouble() * 5000 + 100),
                            CreatedAt = DateTime.Now.AddDays(-5)
                        });

                         // Muhtasar
                        declarations.Add(new Declaration
                        {
                            CompanyId = company.Id,
                            Type = DeclarationType.Muhtasar,
                            Period = DateTime.Now,
                            Status = DeclarationStatus.Pending,
                            Amount = (decimal)(rnd.NextDouble() * 2000 + 500),
                            CreatedAt = DateTime.Now.AddDays(-1)
                        });
                        
                        // SGK
                         declarations.Add(new Declaration
                        {
                            CompanyId = company.Id,
                            Type = DeclarationType.SGK,
                            Period = DateTime.Now,
                            Status = DeclarationStatus.Submitted,
                            Amount = (decimal)(rnd.NextDouble() * 10000 + 3000),
                            CreatedAt = DateTime.Now
                        });
                    }
                    await context.Declarations.AddRangeAsync(declarations);
                    await context.SaveChangesAsync();
                }

                // 7. FINANCIAL TRANSACTIONS
                if (!await context.FinancialTransactions.AnyAsync() && companies.Count > 0)
                {
                    var rnd = new Random();
                    var transactions = new List<FinancialTransaction>();
                    // Incomes
                    foreach (var company in companies)
                    {
                         for(int j=0; j<2; j++) 
                         {
                             transactions.Add(new FinancialTransaction
                             {
                                 CompanyId = company.Id,
                                 Date = DateTime.Now.AddDays(-rnd.Next(1, 30)),
                                 Description = "Muhasebe Hizmet Bedeli",
                                 Amount = 2500,
                                 Type = TransactionType.Income,
                                 Category = TransactionCategory.ServiceFee
                             });
                         }
                    }
                    
                    // Expenses
                    for (int i = 0; i < 5; i++)
                    {
                        var comp = companies[rnd.Next(companies.Count)];
                        transactions.Add(new FinancialTransaction
                        {
                             CompanyId = comp.Id,
                             Date = DateTime.Now.AddDays(-rnd.Next(1, 10)),
                             Description = "Noter Masrafı (Ödeme Bekliyor)",
                             Amount = 450,
                             Type = TransactionType.Expense,
                             Category = TransactionCategory.Notary
                        });
                    }
                    await context.FinancialTransactions.AddRangeAsync(transactions);
                    await context.SaveChangesAsync();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("DB SEEDING ERROR: " + ex.Message);
            }
        }
    }
}
