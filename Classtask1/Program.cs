List<Person> persons = new List<Person>
{
    new Person { Name = "Анна", Age = 27 },
    new Person { Name = "Иван", Age = 30 },
    new Person { Name = "Мария", Age = 22 },
    new Person { Name = "Дмитрий", Age = 35 },
    new Person { Name = "Елена", Age = 28 },
    new Person { Name = "Алексей", Age = 40 },
    new Person { Name = "Ольга", Age = 19 },
    new Person { Name = "Сергей", Age = 33 },
    new Person { Name = "Наталья", Age = 27 },
    new Person { Name = "Михаил", Age = 45 }
};

List<Car> cars = new List<Car>
{
    new Car { Model = "Toyota Camry", Year = 2018 },
    new Car { Model = "BMW X5", Year = 2020 },
    new Car { Model = "Mercedes C200", Year = 2019 },
    new Car { Model = "Audi A4", Year = 2021 },
    new Car { Model = "Honda Civic", Year = 2017 },
    new Car { Model = "Hyundai Sonata", Year = 2022 },
    new Car { Model = "Kia Sportage", Year = 2020 },
    new Car { Model = "Volkswagen Passat", Year = 2016 },
    new Car { Model = "Ford Focus", Year = 2015 },
    new Car { Model = "Nissan Qashqai", Year = 2023 }
};

//task1


// var names = persons
//             .AsParallel()
//             .Where(p => p.Age > 30)
//             .Select(p => p.Name);

// foreach (var item in names)
// {
//     System.Console.WriteLine(item);
// }
// var names1 = 
//         from p in persons
//         where p.Age > 30
//         select p.Name;

// foreach (var item in names1)
// {
//     System.Console.WriteLine(item);
// }


//task2

// var groupedParallel = persons
//     .AsParallel()
//     .GroupBy(p => p.Age)
//     .Select(g => new { Age = g.Key, Count = g.Count() });

// // Query syntax
// var grouped1 =
//     from p in persons
//     group p by p.Age into g
//     select new { Age = g.Key, Count = g.Count() };

// foreach (var item in grouped1)
// {
//     System.Console.WriteLine($"Age: {item.Age}, Count: {item.Count}");
// }


//task3

// var top5Parallel = persons
//     .AsParallel()
//     .AsOrdered()
//     .OrderByDescending(p => p.Age)
//     .Take(5)
//     .Select(p => p.Name);

// // Query syntax
// var top5Query =(
//     from p in persons
//     orderby p.Age descending
//     select p.Name into name
//     select name).Take(5);


// foreach (var item in top5Query)
// {
//     System.Console.WriteLine(item);
// }


//task5
// var groupedParallel = cars
//         .AsParallel()
//         .GroupBy(c => c.Year)
//         .Select(g => new { Year = g.Key, Count = g.Count() });

//     foreach (var item in groupedParallel)
//         System.Console.WriteLine($"Year: {item.Year}, Count: {item.Count}");


// var groupedQuery =
//     from c in cars
//     group c by c.Year into g
//     select new { Year = g.Key, Count = g.Count() };

// foreach (var item in groupedQuery)
// {
//     System.Console.WriteLine($"Year: {item.Year}, Count: {item.Count}");
// }