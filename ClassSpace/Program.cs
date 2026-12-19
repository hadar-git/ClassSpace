using Microsoft.EntityFrameworkCore;
using DAL.Data;
using DAL.Repositories;
using System.Text.Json.Serialization;
using BLL.Services;
using BLL.Mapping;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var imagesFolder = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["ImagesFolder"]));
Directory.CreateDirectory(imagesFolder);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//========sql server===========
var connStr = builder.Configuration.GetConnectionString("SqlConnection");
if (string.IsNullOrWhiteSpace(connStr))
    throw new InvalidOperationException(
        "Connection string 'SqlConnection' is missing. " +
        "Set the environment variable ConnectionStrings__SqlConnection.");

builder.Services.AddDbContext<ClassSpaceDB>(options =>
    options.UseSqlServer(connStr));

//==========DAL================
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ITeacherSubjectRepository, TeacherSubjectRepository>();
builder.Services.AddScoped<IStudyUnitRepository, StudyUnitRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<IAssignmentUnitRepository, AssignmentUnitRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IVoteRepository, VoteRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();

//==========BLL================
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<IVoteService, VoteService>();
builder.Services.AddScoped<IMaterialService, MaterialService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<IAssignmentUnitService, AssignmentUnitService>();

builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IStudyUnitService, StudyUnitService>();
builder.Services.AddScoped<ITeacherSubjectService, TeacherSubjectService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddSingleton<IImageService>(new ImageService(imagesFolder));

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesFolder),
    RequestPath = "/images"
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();