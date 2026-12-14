using KeyMaster.Models;
using KeyMaster.Services;

namespace KeyMaster.Endpoints;

public static class ApiEndpoints
{
    public static void MapKeyMasterApi(this WebApplication app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/health", () => Results.Ok(new
        {
            status = "ok",
            service = "KeyMaster",
            timestampUtc = DateTime.UtcNow
        }));

        api.MapGet("/lessons", (string? track, LessonRepository repo) =>
        {
            var tracks = repo.GetAllTracks();
            if (string.IsNullOrWhiteSpace(track) || string.Equals(track, "all", StringComparison.OrdinalIgnoreCase))
            {
                return Results.Ok(tracks);
            }

            var filtered = tracks
                .Where(t => string.Equals(t.TrackId, track, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return filtered.Count > 0
                ? Results.Ok(filtered)
                : Results.NotFound(new { error = $"Track '{track}' not found." });
        });

        api.MapGet("/lessons/{id}", (string id, LessonRepository repo) =>
        {
            var lesson = repo.FindLessonById(id);
            return lesson is not null
                ? Results.Ok(lesson)
                : Results.NotFound(new { error = $"Lesson '{id}' not found." });
        });

        api.MapGet("/keyboard", (string? mode, string? os, KeyboardLayoutService kbService) =>
        {
            return Results.Ok(kbService.BuildLayout(mode, os));
        });

        api.MapGet("/i18n", (LocalizationService i18n) =>
        {
            return Results.Ok(i18n.GetAllLocalizations());
        });

        api.MapGet("/i18n/{lang}", (string lang, LocalizationService i18n) =>
        {
            return Results.Ok(i18n.GetLocalization(lang));
        });

        api.MapPost("/sessions/evaluate", (SessionEvaluationRequest req, AnalyticsService analytics) =>
        {
            if (string.IsNullOrWhiteSpace(req.LessonId))
            {
                return Results.BadRequest(new { error = "LessonId is required." });
            }

            return Results.Ok(analytics.EvaluateSession(req));
        });

        api.MapGet("/sessions/stats", (AnalyticsService analytics) =>
        {
            return Results.Ok(analytics.GetOverallStats());
        });
    }
}
