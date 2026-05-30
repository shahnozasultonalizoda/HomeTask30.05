List<Car> cars = new List<Car>
{
    new Car { Model = "BMW",     Price = 50000, Color = "Black",  Year = 2020 },
    new Car { Model = "Audi",    Price = 45000, Color = "White",  Year = 2021 },
    new Car { Model = "Tesla",   Price = 70000, Color = "Red",    Year = 2022 },
    new Car { Model = "Toyota",  Price = 30000, Color = "Blue",   Year = 2019 },
    new Car { Model = "Honda",   Price = 25000, Color = "Silver", Year = 2018 },
    new Car { Model = "Mercedes",Price = 80000, Color = "Black",  Year = 2023 },
    new Car { Model = "Ford",    Price = 20000, Color = "White",  Year = 2017 }
};

List<Order> orders = new List<Order>
{
    new Order { Customer = "Alice",   Value = 1500 },
    new Order { Customer = "Bob",     Value = 3000 },
    new Order { Customer = "Alice",   Value = 700  },
    new Order { Customer = "Charlie", Value = 5000 },
    new Order { Customer = "Bob",     Value = 1200 },
    new Order { Customer = "Diana",   Value = 4500 },
    new Order { Customer = "Charlie", Value = 800  }
};

List<Employee> employees = new List<Employee>
{
    new Employee { Name = "Alice",   Department = "IT",      Position = "Developer" },
    new Employee { Name = "Bob",     Department = "HR",      Position = "Manager"   },
    new Employee { Name = "Charlie", Department = "IT",      Position = "Manager"   },
    new Employee { Name = "Diana",   Department = "HR",      Position = "Developer" },
    new Employee { Name = "Edward",  Department = "Finance", Position = "Analyst"   },
    new Employee { Name = "Fiona",   Department = "IT",      Position = "Developer" },
    new Employee { Name = "George",  Department = "Finance", Position = "Manager"   }
};

// var averagePrice = cars.Average(car => car.Price);

// var expensiveCars = cars.Where(car => car.Price > averagePrice)
//                         .OrderByDescending(car => car.Price);

// foreach (var item in expensiveCars)
// {
//     System.Console.WriteLine($"{item.Model} {item.Price} {item.Color} {item.Year}");
// }

// var totalExpensiveCars = expensiveCars.Sum(car => car.Price);

// System.Console.WriteLine($"{averagePrice :C}");
// System.Console.WriteLine(expensiveCars);
// System.Console.WriteLine(totalExpensiveCars);

//task2

// var res = orders.GroupBy(o => o.Customer)
//                 .Select(g => new
//                 {
//                     Customer = g.Key,
//                     Total = g.Sum(o => o.Value),
//                     Count = g.Count(),
//                     Average = g.Average(o => o.Value)

//                 });
// foreach (var item in res)
// {
//     System.Console.WriteLine(item);
// }


// var groupedQuery =
//     from o in orders
//     group o by o.Customer into g
//     select new
//     {
//         Customer = g.Key,
//         Total    = g.Sum(o => o.Value),
//         Count    = g.Count(),
//         Average  = g.Average(o => o.Value)
//     };

// foreach (var item in groupedQuery)
// {
//     System.Console.WriteLine($"{item.Customer}: " +
//                              $"Total={item.Total}, " +
//                              $"Count={item.Count}, " +
//                              $"Average={item.Average:F2}");
// }

//task3

// var res3 = cars
//                 .AsParallel()
//                 .AsOrdered()
//                 .OrderByDescending(c => c.Price)
//                 .Take(3)
//                 .Select (c => new{ c.Model , c.Year , c.Price } );


// foreach (var item in res3)
// {
//     System.Console.WriteLine(item);
// }

//task4
// var uniqueColors = cars
//         .AsParallel()
//         .Select(c => c.Color)
//         .Distinct();

// foreach (var color in uniqueColors)
// {
//     System.Console.WriteLine(color);
// }


// var uniqueColors1 = (
//             from c in cars
//             select c.Color)
//             .Distinct();

// foreach (var color in uniqueColors1)
// {
//     System.Console.WriteLine(color);
// }

//task5
// Method syntax
// var sorted = employees
//     .OrderBy(e => e.Department)
//     .ThenBy(e => e.Position)
//     .ThenBy(e => e.Name);

// foreach (var item in sorted)
// {
//     System.Console.WriteLine($"{item.Department,-10} {item.Position,-12} {item.Name}"); 
// }



// // Query syntax
// var sortedQuery =
//     from e in employees
//     orderby e.Department, e.Position, e.Name
//     select e;

// foreach (var item in sorted){
//     System.Console.WriteLine($"{item.Department} {item.Position} {item.Name}");
// }

