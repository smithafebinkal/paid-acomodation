using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Models;
namespace StarlingHome.Api.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Accommodations.AnyAsync()) return;
        var property = new Accommodation {
            Name="Starling Home", Slug="starling-home",
            Description="Co-living accommodation in Kunnumpuram, Kakkanad, Kochi.",
            Address="Lane 4, Kunnumpuram, Kakkanad, Kochi, Kerala 682030",
            Location="Kakkanad, Kochi", Phone="+91 98470 42110",
            Email="hello@starlinghome.in", IsPublished=true, MonthlyFrom=7500
        };
        property.RoomTypes = [
            new RoomType { Name="Twin Sharing", Description="Two beds and dual study desks.", MonthlyRent=7500, TotalCapacity=3 },
            new RoomType { Name="Single Study", Description="Private room with study desk.", MonthlyRent=11500, TotalCapacity=2 },
            new RoomType { Name="Deluxe Single", Description="Private room with attached bathroom.", MonthlyRent=13500, TotalCapacity=1 }
        ];
        db.Accommodations.Add(property);
        db.KnowledgeDocuments.AddRange(
            new KnowledgeDocument { Title="Amenities", Category="Facilities", Content="Wi-Fi, shared washing machine, inverter backup, two-wheeler parking, shared pantry and housekeeping." },
            new KnowledgeDocument { Title="Location", Category="Location", Content="Starling Home is in Kunnumpuram, Kakkanad, Kochi, with access to Infopark." }
        );
        await db.SaveChangesAsync();
    }
}
