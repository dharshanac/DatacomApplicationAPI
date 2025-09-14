using DatacomApplicationAPI.Data;
using DatacomApplicationAPI.Entities;

public static class DataSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        if (!context.JobApplications.Any())
        {
            var applications = new List<JobApplication>
            {
                new() { CompanyName = "Microsoft", Position = "Software Engineer", Status = "Applied", DateApplied = DateTime.UtcNow },
                new() { CompanyName = "Google", Position = "Frontend Developer", Status = "Interview", DateApplied = DateTime.UtcNow.AddDays(-2) },
                new() { CompanyName = "Amazon", Position = "Backend Developer", Status = "Offer", DateApplied = DateTime.UtcNow.AddDays(-5) },
                new() { CompanyName = "Facebook", Position = "Full Stack Developer", Status = "Rejected", DateApplied = DateTime.UtcNow.AddDays(-3) },
                new() { CompanyName = "Apple", Position = "iOS Developer", Status = "Applied", DateApplied = DateTime.UtcNow.AddDays(-1) },
                new() { CompanyName = "Netflix", Position = "QA Engineer", Status = "Interview", DateApplied = DateTime.UtcNow.AddDays(-4) },
                new() { CompanyName = "Tesla", Position = "DevOps Engineer", Status = "Applied", DateApplied = DateTime.UtcNow.AddDays(-2) },
                new() { CompanyName = "Spotify", Position = "UI/UX Designer", Status = "Offer", DateApplied = DateTime.UtcNow.AddDays(-6) }
            };

            context.JobApplications.AddRange(applications);
            context.SaveChanges();
        }
    }
}