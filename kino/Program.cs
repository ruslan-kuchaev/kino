using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using kino.Data;
using kino.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddRazorPages();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<User>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    
    context.Database.EnsureCreated();
    
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }
    
    if (!await roleManager.RoleExistsAsync("User"))
    {
        await roleManager.CreateAsync(new IdentityRole("User"));
    }
    
    var adminEmail = "admin@kinodoom.ru";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new User { UserName = adminEmail, Email = adminEmail };
        await userManager.CreateAsync(admin, "admin123");
        await userManager.AddToRoleAsync(admin, "Admin");
    }
    
    if (!context.Movies.Any())
    {
        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Рыцарь Семи Королевств",
                Year = 2026,
                Genre = "Фэнтези",
                Description = "Столетие спустя после событий «Игры престолов» два маловероятных героя странствуют по Вестеросу в поисках славы, золота и рыцарских приключений."
            },
            new Movie
            {
                Title = "Горничная",
                Year = 2025,
                Genre = "Триллер",
                Description = "Психологический триллер о горничной, которая работает в роскошном отеле и становится свидетелем загадочных событий."
            },
            new Movie
            {
                Title = "Ландыш",
                Year = 2023,
                Genre = "Мелодрама",
                Description = "История о любви и предательстве в современной России, где главная героиня пытается найти свое место в жизни."
            },
            new Movie
            {
                Title = "Сказка о царе Салтане",
                Year = 2025,
                Genre = "Фэнтези",
                Description = "Экранизация классической сказки Пушкина с современными спецэффектами и звездным актерским составом."
            },
            new Movie
            {
                Title = "Интерстеллар",
                Year = 2014,
                Genre = "Фантастика",
                Description = "Когда засуха приводит человечество к продовольственному кризису, коллектив исследователей и учёных отправляется сквозь червоточину в путешествие, чтобы превзойти прежние ограничения для космических путешествий человека."
            },
            new Movie
            {
                Title = "Начало",
                Year = 2010,
                Genre = "Фантастика",
                Description = "Кобб — талантливый вор, лучший из лучших в опасном искусстве извлечения: он крадёт ценные секреты из глубин подсознания во время сна, когда человеческий разум наиболее уязвим."
            },
            new Movie
            {
                Title = "Зелёная миля",
                Year = 1999,
                Genre = "Драма",
                Description = "Пол Эджкомб — начальник блока смертников в тюрьме «Холодная гора», расположенной в штате Луизиана. Он повествует своему другу о событиях 1932 года, когда в блок был заключён Джон Коффи."
            },
            new Movie
            {
                Title = "Побег из Шоушенка",
                Year = 1994,
                Genre = "Драма",
                Description = "Бухгалтер Энди Дюфрейн обвинён в убийстве собственной жены и её любовника. Оказавшись в тюрьме под названием Шоушенк, он сталкивается с жестокостью и беззаконием."
            }
        };
        
        context.Movies.AddRange(movies);
        await context.SaveChangesAsync();
        
        var actors = new List<Actor>
        {
            new Actor 
            { 
                Name = "Мэттью МакКонахи",
                Biography = "Американский актёр и продюсер. Лауреат премий «Оскар» и «Золотой глобус». Известен по ролям в фильмах «Интерстеллар», «Далласский клуб покупателей», «Волк с Уолл-стрит».",
                BirthDate = new DateTime(1969, 11, 4)
            },
            new Actor 
            { 
                Name = "Энн Хэтэуэй",
                Biography = "Американская актриса. Лауреат премий «Оскар», «Золотой глобус» и BAFTA. Известна по ролям в фильмах «Дьявол носит Prada», «Отверженные», «Интерстеллар».",
                BirthDate = new DateTime(1982, 11, 12)
            },
            new Actor 
            { 
                Name = "Джессика Честейн",
                Biography = "Американская актриса и продюсер. Лауреат премий «Оскар» и «Золотой глобус». Известна по ролям в фильмах «Интерстеллар», «Игра Молли», «Глаза Тэмми Фэй».",
                BirthDate = new DateTime(1977, 3, 24)
            },
            new Actor 
            { 
                Name = "Леонардо ДиКаприо",
                Biography = "Американский актёр и продюсер. Лауреат премий «Оскар», «Золотой глобус» и BAFTA. Известен по ролям в фильмах «Титаник», «Начало», «Выживший», «Волк с Уолл-стрит».",
                BirthDate = new DateTime(1974, 11, 11)
            },
            new Actor 
            { 
                Name = "Джозеф Гордон-Левитт",
                Biography = "Американский актёр, режиссёр и продюсер. Известен по ролям в фильмах «Начало», «Тёмный рыцарь: Возрождение легенды», «500 дней лета».",
                BirthDate = new DateTime(1981, 2, 17)
            },
            new Actor 
            { 
                Name = "Эллиот Пейдж",
                Biography = "Канадский актёр и продюсер. Номинант на премию «Оскар». Известен по ролям в фильмах «Начало», «Джуно», «Люди Икс».",
                BirthDate = new DateTime(1987, 2, 21)
            },
            new Actor 
            { 
                Name = "Том Хэнкс",
                Biography = "Американский актёр, режиссёр и продюсер. Двукратный лауреат премии «Оскар». Известен по ролям в фильмах «Форрест Гамп», «Зелёная миля», «Спасти рядового Райана».",
                BirthDate = new DateTime(1956, 7, 9)
            },
            new Actor 
            { 
                Name = "Дэвид Морс",
                Biography = "Американский актёр. Известен по ролям в фильмах «Зелёная миля», «Контакт», «Двенадцать обезьян».",
                BirthDate = new DateTime(1953, 10, 11)
            },
            new Actor 
            { 
                Name = "Майкл Кларк Дункан",
                Biography = "Американский актёр. Номинант на премию «Оскар» за роль в фильме «Зелёная миля». Также известен по ролям в фильмах «Армагеддон», «Остров».",
                BirthDate = new DateTime(1957, 12, 10)
            },
            new Actor 
            { 
                Name = "Тим Роббинс",
                Biography = "Американский актёр, режиссёр и продюсер. Лауреат премии «Оскар». Известен по ролям в фильмах «Побег из Шоушенка», «Таинственная река», «Игрок».",
                BirthDate = new DateTime(1958, 10, 16)
            },
            new Actor 
            { 
                Name = "Морган Фриман",
                Biography = "Американский актёр, режиссёр и продюсер. Лауреат премии «Оскар». Известен по ролям в фильмах «Побег из Шоушенка», «Семь», «Миллион долларов».",
                BirthDate = new DateTime(1937, 6, 1)
            },
            new Actor 
            { 
                Name = "Боб Гантон",
                Biography = "Американский актёр. Известен по ролям в фильмах «Побег из Шоушенка», «Эйс Вентура», «Патч Адамс».",
                BirthDate = new DateTime(1945, 11, 15)
            }
        };
        
        context.Actors.AddRange(actors);
        await context.SaveChangesAsync();
        
        var movieActorsList = new List<MovieActor>
        {
            new MovieActor { MovieId = movies[4].Id, ActorId = actors[0].Id, Role = "Купер" },
            new MovieActor { MovieId = movies[4].Id, ActorId = actors[1].Id, Role = "Амелия Бранд" },
            new MovieActor { MovieId = movies[4].Id, ActorId = actors[2].Id, Role = "Мёрф" },
            
            new MovieActor { MovieId = movies[5].Id, ActorId = actors[3].Id, Role = "Кобб" },
            new MovieActor { MovieId = movies[5].Id, ActorId = actors[4].Id, Role = "Артур" },
            new MovieActor { MovieId = movies[5].Id, ActorId = actors[5].Id, Role = "Ариадна" },
            
            new MovieActor { MovieId = movies[6].Id, ActorId = actors[6].Id, Role = "Пол Эджкомб" },
            new MovieActor { MovieId = movies[6].Id, ActorId = actors[7].Id, Role = "Брут Хауэлл" },
            new MovieActor { MovieId = movies[6].Id, ActorId = actors[8].Id, Role = "Джон Коффи" },
            
            new MovieActor { MovieId = movies[7].Id, ActorId = actors[9].Id, Role = "Энди Дюфрейн" },
            new MovieActor { MovieId = movies[7].Id, ActorId = actors[10].Id, Role = "Эллис Бойд Реддинг" },
            new MovieActor { MovieId = movies[7].Id, ActorId = actors[11].Id, Role = "Надзиратель Нортон" }
        };
        
        context.MovieActors.AddRange(movieActorsList);
        await context.SaveChangesAsync();
        
        var users = new List<User>();
        var userEmails = new[] { "ivan@mail.ru", "maria@mail.ru", "alex@mail.ru", "olga@mail.ru", "dmitry@mail.ru" };
        
        foreach (var email in userEmails)
        {
            var user = new User { UserName = email, Email = email };
            await userManager.CreateAsync(user, "user123");
            await userManager.AddToRoleAsync(user, "User");
            users.Add(user);
        }
        
        var random = new Random();
        var reviewTexts = new[]
        {
            "Отличный фильм! Очень понравился сюжет и актёрская игра.",
            "Шедевр! Пересматриваю уже в третий раз.",
            "Неплохо, но ожидал большего от этого фильма.",
            "Потрясающая работа режиссёра. Рекомендую всем!",
            "Интересная история, но местами затянуто.",
            "Один из лучших фильмов, что я видел!",
            "Средненько. Можно посмотреть один раз.",
            "Великолепная операторская работа и саундтрек!",
            "Не понравилось. Слишком предсказуемо.",
            "Очень атмосферный фильм, погружает с головой.",
            "Актёры играют превосходно! Браво!",
            "Интересная задумка, но реализация подкачала.",
            "Смотрел всей семьёй, всем понравилось!",
            "Глубокий смысл, заставляет задуматься.",
            "Отличное кино для вечернего просмотра."
        };
        
        foreach (var movie in movies)
        {
            var usersForMovie = users.OrderBy(x => random.Next()).Take(random.Next(3, 6)).ToList();
            
            foreach (var user in usersForMovie)
            {
                var rating = new Rating
                {
                    MovieId = movie.Id,
                    UserId = user.Id,
                    Score = random.Next(6, 11),
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 30))
                };
                context.Ratings.Add(rating);
                
                if (random.Next(0, 2) == 0)
                {
                    var review = new Review
                    {
                        MovieId = movie.Id,
                        UserId = user.Id,
                        Content = reviewTexts[random.Next(reviewTexts.Length)],
                        CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 30))
                    };
                    context.Reviews.Add(review);
                }
            }
        }
        
        await context.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();