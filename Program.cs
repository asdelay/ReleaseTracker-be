using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ReleaseDb>(opt => opt.UseInMemoryDatabase("ReleaseDb"));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", HelloWorld);
var releaseGroup = app.MapGroup("/releases");

releaseGroup.MapGet("/", GetRelease);
releaseGroup.MapGet("/{id}", GetReleaseById);
releaseGroup.MapPost("/", CreateRelease);
releaseGroup.MapPatch("/{id}", ChangeReleaseStatus);

app.Run();

static IResult HelloWorld()
{
    return TypedResults.Ok("Hello World");
}

static async Task<IResult> GetRelease(ReleaseDb db)
{
    return TypedResults.Ok(await db.Releases.ToListAsync());
}

static async Task<IResult> GetReleaseById(int id, ReleaseDb db)
{
    return await db.Releases.FindAsync(id)
        is Release release
            ? TypedResults.Ok(release)
            : TypedResults.NotFound();
}
static async Task<IResult> CreateRelease(ReleaseDb db, CreateReleaseDto dto)
{
    if (await db.Releases.AnyAsync(r => r.Version == dto.Version))
        return TypedResults.Conflict($"Release of version {dto.Version} already exists");

    if (!Utils.IsVersionCorrect(dto.Version)) return TypedResults.BadRequest("Please enter Version in '0.0.0' format");

    var release = new Release
    {
        Version = dto.Version,
        Notes = dto.Notes,
    };

    db.Releases.Add(release);
    await db.SaveChangesAsync();

    return TypedResults.Created($"/releases/{release.Id}", dto);
}
static async Task<IResult> ChangeReleaseStatus(int id, ReleaseDb db, UpdateReleaseDto dto)
{
    var release = await db.Releases.FindAsync(id);

    if (release is null) return TypedResults.NotFound("This Release does not exist");

    if (!Utils.CanChangeReleaseStatus(release.Status, dto.releaseStatus))
        return TypedResults.Conflict("Wrong release status");

    release.Status = dto.releaseStatus.Value;

    await db.SaveChangesAsync();
    return TypedResults.Ok();
}