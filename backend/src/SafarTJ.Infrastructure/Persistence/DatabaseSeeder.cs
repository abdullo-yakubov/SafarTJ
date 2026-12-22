using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SafarTJ.Domain.Entities;
using Location = SafarTJ.Domain.Entities.Location;

namespace SafarTJ.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // 1. Seed Locations if empty
        if (!await context.Locations.AnyAsync())
        {
            var locations = new List<Location>
            {
                new()
                {
                    Name = "Гиссарская крепость",
                    Type = LocationType.Attraction,
                    RegionId = 5, // РРП
                    Geom = new Point(68.5311, 38.5344) { SRID = 4326 },
                    Description = "Величественная крепость с 2500-летней историей, бывшая резиденция наместника бухарского эмира.",
                    Verified = true
                },
                new()
                {
                    Name = "Худжандская крепость",
                    Type = LocationType.Attraction,
                    RegionId = 3, // Согд
                    Geom = new Point(69.6168, 40.2848) { SRID = 4326 },
                    Description = "Древняя фортификация на берегу Сырдарьи, основанная в VI-V веках до н.э. Александром Македонским.",
                    Verified = true
                },
                new()
                {
                    Name = "Крепость Ямчун",
                    Type = LocationType.Attraction,
                    RegionId = 2, // ГБАО
                    Geom = new Point(72.2611, 36.9697) { SRID = 4326 },
                    Description = "Знаменитая 'Крепость огнепоклонников' III века до н.э., возвышающаяся над рекой Пяндж в Ваханской долине.",
                    Verified = true
                },
                new()
                {
                    Name = "Древний Пенджикент",
                    Type = LocationType.Attraction,
                    RegionId = 3, // Согд
                    Geom = new Point(67.5804, 39.4940) { SRID = 4326 },
                    Description = "Руины согдийского города V-VIII веков, известного как 'Помпеи Центральной Азии'.",
                    Verified = true
                },
                new()
                {
                    Name = "Поселение Саразм",
                    Type = LocationType.Attraction,
                    RegionId = 3, // Согд
                    Geom = new Point(67.4583, 39.5083) { SRID = 4326 },
                    Description = "Объект всемирного наследия ЮНЕСКО, одно из старейших поселений оседлого земледелия в Центральной Азии (IV-III тысячелетия до н.э.).",
                    Verified = true
                },
                new()
                {
                    Name = "Крепость Хулбук",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(69.6417, 37.7944) { SRID = 4326 },
                    Description = "Средневековый дворец и цитадель IX-XI веков в Восейском районе, столица древней области Хутталь.",
                    Verified = true
                },
                new()
                {
                    Name = "Аджина-Тепа",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(68.8500, 37.8000) { SRID = 4326 },
                    Description = "Буддийский монастырь VII-VIII веков, где была найдена легендарная 13-метровая статуя 'Будда в нирване'.",
                    Verified = true
                },
                new()
                {
                    Name = "Чилучор Чашма",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(68.0417, 37.3333) { SRID = 4326 },
                    Description = "Священное место 'Сорок четыре родника' в Шахритузском районе с целебными источниками.",
                    Verified = true
                },
                new()
                {
                    Name = "Крепость Кахкаха",
                    Type = LocationType.Attraction,
                    RegionId = 2, // ГБАО
                    Geom = new Point(71.6214, 36.7211) { SRID = 4326 },
                    Description = "Оборонительное сооружение Кушанской эпохи (II в. до н.э. - IV в. н.э.) в селении Намадгут Ваханской долины.",
                    Verified = true
                },
                new()
                {
                    Name = "Крепость Муг Тепе",
                    Type = LocationType.Attraction,
                    RegionId = 3, // Согд
                    Geom = new Point(69.0069, 39.9169) { SRID = 4326 },
                    Description = "Исторический холм и древнее укрепление в городе Истаравшан, упоминающееся со времен походов Александра Великого.",
                    Verified = true
                },
                new()
                {
                    Name = "Мавзолей Мир Саид Алии Хамадони",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(69.8000, 37.9000) { SRID = 4326 },
                    Description = "Историко-культурный мемориальный комплекс XIV-XV веков в Кулябе, посвященный великому мыслителю Востока.",
                    Verified = true
                },
                new()
                {
                    Name = "Долина Чильдухтарон",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(70.0211, 38.0833) { SRID = 4326 },
                    Description = "Долина Сорока Девушек — уникальные природные каменные замки и овеянное легендами средневековое ущелье.",
                    Verified = true
                },
                new()
                {
                    Name = "Искандеркуль",
                    Type = LocationType.Attraction,
                    RegionId = 3, // Согд
                    Geom = new Point(68.3700, 39.0800) { SRID = 4326 },
                    Description = "Живописное горное озеро в Фанских горах, овеянное мифами и названное в честь Александра Македонского.",
                    Verified = true
                },
                new()
                {
                    Name = "Древнее городище Карон",
                    Type = LocationType.Attraction,
                    RegionId = 2, // ГБАО
                    Geom = new Point(70.8122, 38.4877) { SRID = 4326 },
                    Description = "Забытый древний город Карон на высоте 2000 метров, называемый 'Мачу-Пикчу Таджикистана'.",
                    Verified = true
                },
                new()
                {
                    Name = "Храм Окса (Тахти Сангин)",
                    Type = LocationType.Attraction,
                    RegionId = 4, // Хатлон
                    Geom = new Point(68.3200, 37.1000) { SRID = 4326 },
                    Description = "Древний эллинистический храм IV-II веков до н.э. у слияния Вахша и Пянджа, родина Амударьинского клада.",
                    Verified = true
                }
            };

            context.Locations.AddRange(locations);
            await context.SaveChangesAsync();
        }

        // 2. Seed Routes and RoutePoints if empty
        if (!await context.Routes.AnyAsync())
        {
            var routes = new List<Route>
            {
                new()
                {
                    Name = "Памирский тракт (М41)",
                    Description = "Один из самых высокогорных и легендарных автомобильных маршрутов мира, проходящий через ГБАО от Душанбе до Хорога и далее в Мургаб и Ош.",
                    Difficulty = "Hard",
                    EstimatedDays = 7,
                    RegionId = 2, // ГБАО
                    Status = RouteStatus.Open
                },
                new()
                {
                    Name = "Фанские горы и Семь озер (Хафт Кул)",
                    Description = "Потрясающий треккинговый маршрут через каскад семи разноцветных озер, перевалы Фанских гор и культовое озеро Искандеркуль.",
                    Difficulty = "Medium",
                    EstimatedDays = 6,
                    RegionId = 3, // Согд
                    Status = RouteStatus.Open
                },
                new()
                {
                    Name = "По Ваханскому коридору",
                    Description = "Исторический маршрут вдоль бурной реки Пяндж на границе с Афганистаном с видами на заснеженные вершины Гиндукуша и руины древних крепостей.",
                    Difficulty = "Medium",
                    EstimatedDays = 4,
                    RegionId = 2, // ГБАО
                    Status = RouteStatus.Caution
                },
                new()
                {
                    Name = "Легенды Древнего Согда",
                    Description = "Историко-культурное путешествие, связывающее древнее городище Саразм, Пенджикент, Mug Tepe в Истаравшане и крепость в Худжанде.",
                    Difficulty = "Easy",
                    EstimatedDays = 5,
                    RegionId = 3, // Согд
                    Status = RouteStatus.Open
                },
                new()
                {
                    Name = "Исторический Юг (Хатлон)",
                    Description = "Маршрут по древней земле Хатлона к средневековой крепости Хулбук в Восе, буддийскому монастырю Аджина-Тепа и святыням Куляба.",
                    Difficulty = "Easy",
                    EstimatedDays = 3,
                    RegionId = 4, // Хатлон
                    Status = RouteStatus.Open
                },
                new()
                {
                    Name = "Загадочный Ягноб",
                    Description = "Этнографический трек к труднодоступным поселениям ягнобцев — прямых потомков древних согдийцев, сохранивших уникальный язык и быт.",
                    Difficulty = "Hard",
                    EstimatedDays = 5,
                    RegionId = 3, // Согд
                    Status = RouteStatus.Open
                }
            };

            context.Routes.AddRange(routes);
            await context.SaveChangesAsync();

            // Link RoutePoints using coordinates / locations
            // Let's retrieve seeded locations to construct RoutePoints
            var dbLocations = await context.Locations.ToListAsync();

            // Pamir Highway Route Points
            var r1 = routes[0];
            var pts1 = new List<RoutePoint>
            {
                new() { RouteId = r1.Id, SequenceOrder = 1, Geom = new Point(68.77, 38.56) { SRID = 4326 }, Notes = "Старт в Душанбе" },
                new() { RouteId = r1.Id, SequenceOrder = 2, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Карон"))?.Id, Geom = new Point(70.8122, 38.4877) { SRID = 4326 }, Notes = "Остановка на древнем городище Карон" },
                new() { RouteId = r1.Id, SequenceOrder = 3, Geom = new Point(71.55, 37.49) { SRID = 4326 }, Notes = "Прибытие в Хорог" },
                new() { RouteId = r1.Id, SequenceOrder = 4, Geom = new Point(73.97, 37.98) { SRID = 4326 }, Notes = "Конец отрезка в Мургабе" }
            };

            // Fann Mountains Route Points
            var r2 = routes[1];
            var pts2 = new List<RoutePoint>
            {
                new() { RouteId = r2.Id, SequenceOrder = 1, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Пенджикент"))?.Id, Geom = new Point(67.5804, 39.4940) { SRID = 4326 }, Notes = "Старт из Пенджикента" },
                new() { RouteId = r2.Id, SequenceOrder = 2, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Искандеркуль"))?.Id, Geom = new Point(68.3700, 39.0800) { SRID = 4326 }, Notes = "Финиш на озере Искандеркуль" }
            };

            // Wakhan Corridor Route Points
            var r3 = routes[2];
            var pts3 = new List<RoutePoint>
            {
                new() { RouteId = r3.Id, SequenceOrder = 1, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Кахкаха"))?.Id, Geom = new Point(71.6214, 36.7211) { SRID = 4326 }, Notes = "Крепость Кахкаха" },
                new() { RouteId = r3.Id, SequenceOrder = 2, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Ямчун"))?.Id, Geom = new Point(72.2611, 36.9697) { SRID = 4326 }, Notes = "Крепость Ямчун" }
            };

            // Ancient Sogd Route Points
            var r4 = routes[3];
            var pts4 = new List<RoutePoint>
            {
                new() { RouteId = r4.Id, SequenceOrder = 1, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Саразм"))?.Id, Geom = new Point(67.4583, 39.5083) { SRID = 4326 }, Notes = "Древнейший Саразм" },
                new() { RouteId = r4.Id, SequenceOrder = 2, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Муг Тепе"))?.Id, Geom = new Point(69.0069, 39.9169) { SRID = 4326 }, Notes = "Крепость Муг Тепе в Истаравшане" },
                new() { RouteId = r4.Id, SequenceOrder = 3, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Худжандская"))?.Id, Geom = new Point(69.6168, 40.2848) { SRID = 4326 }, Notes = "Худжандская крепость" }
            };

            // Khatlon Route Points
            var r5 = routes[4];
            var pts5 = new List<RoutePoint>
            {
                new() { RouteId = r5.Id, SequenceOrder = 1, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Аджина-Тепа"))?.Id, Geom = new Point(68.8500, 37.8000) { SRID = 4326 }, Notes = "Монастырь Аджина-Тепа" },
                new() { RouteId = r5.Id, SequenceOrder = 2, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Хулбук"))?.Id, Geom = new Point(69.6417, 37.7944) { SRID = 4326 }, Notes = "Крепость Хулбук" },
                new() { RouteId = r5.Id, SequenceOrder = 3, LocationId = dbLocations.FirstOrDefault(l => l.Name.Contains("Хамадони"))?.Id, Geom = new Point(69.8000, 37.9000) { SRID = 4326 }, Notes = "Мавзолей в Кулябе" }
            };

            context.RoutePoints.AddRange(pts1);
            context.RoutePoints.AddRange(pts2);
            context.RoutePoints.AddRange(pts3);
            context.RoutePoints.AddRange(pts4);
            context.RoutePoints.AddRange(pts5);
            await context.SaveChangesAsync();
        }
    }
}
