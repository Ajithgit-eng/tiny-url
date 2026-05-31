using Microsoft.EntityFrameworkCore;
using TinyUrl.Api.Data;
using TinyUrl.Api.Helpers;
using TinyUrl.Api.Models;

namespace TinyUrl.Api.Routes
{
    public static class UrlRoutes
    {
        public static void MapUrlRoutes(this WebApplication app)
        {
            // POST /api/add
            app.MapPost("/api/add", async (AppDbContext db, TinyUrlAddDto dto) =>
            {
                var code = ShortCodeGenerator.Generate();
                var entry = new TinyUrlEntry
                {
                    OriginalUrl = dto.OriginalUrl,
                    ShortCode = code,
                    IsPrivate = dto.IsPrivate,
                    Clicks = 0,
                    CreatedAt = DateTime.UtcNow
                };
                db.TinyUrls.Add(entry);
                await db.SaveChangesAsync();
                return Results.Ok(entry);
            });

            // GET /api/public
            app.MapGet("/api/public", async (AppDbContext db, string? search) =>
            {
                var query = db.TinyUrls.Where(x => !x.IsPrivate);
                if (!string.IsNullOrEmpty(search))
                    query = query.Where(x => x.OriginalUrl.Contains(search) || x.ShortCode.Contains(search));
                return await query.ToListAsync();
            });

            // GET /{code} - redirect to original URL
            app.MapGet("/{code}", async (AppDbContext db, string code) =>
            {
                var entry = await db.TinyUrls.FirstOrDefaultAsync(x => x.ShortCode == code);
                if (entry == null) return Results.NotFound();
                entry.Clicks++;
                await db.SaveChangesAsync();
                return Results.Redirect(entry.OriginalUrl);
            });

            // DELETE /api/delete/{code}
            app.MapDelete("/api/delete/{code}", async (AppDbContext db, string code) =>
            {
                var entry = await db.TinyUrls.FirstOrDefaultAsync(x => x.ShortCode == code);
                if (entry == null) return Results.NotFound();
                db.TinyUrls.Remove(entry);
                await db.SaveChangesAsync();
                return Results.Ok();
            });

            // PUT /api/update/{code}
            app.MapPut("/api/update/{code}", async (AppDbContext db, string code, TinyUrlAddDto dto) =>
            {
                var entry = await db.TinyUrls.FirstOrDefaultAsync(x => x.ShortCode == code);
                if (entry == null) return Results.NotFound();
                entry.OriginalUrl = dto.OriginalUrl;
                entry.IsPrivate = dto.IsPrivate;
                await db.SaveChangesAsync();
                return Results.Ok(entry);
            });

            // DELETE /api/delete-all
            app.MapDelete("/api/delete-all", async (AppDbContext db) =>
            {
                db.TinyUrls.RemoveRange(db.TinyUrls);
                await db.SaveChangesAsync();
                return Results.Ok();
            });
        }
    }

    public record TinyUrlAddDto(string OriginalUrl, bool IsPrivate);
}