
using System.Linq;

// //TASk 1
// var nums = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };

// var sorted = nums.OrderBy(n => n).ToList();
// var count = nums.Count();

// var mediana = new[]
// {
//     sorted.ElementAt(count / 2 - 1),
//     sorted.ElementAt(count / 2)
// }.Average();   
// System.Console.WriteLine(mediana);

//TASK 2

// var a = new List<int> { 1, 2, 3, 4 };
// var b = new List<int> { 2, 3, 5, 6 };
// var c = new List<int> { 2, 3, 7, 8 };

// var list1 = a
//     .Intersect(b)
//     .Intersect(c)
//     .ToList();
// foreach (var i in list1)
// {
//     System.Console.Write(i + " ");
// }

//Task 4

// var a = new List<string> { "a", "b", "a", "c", "b", "a" };
// int n = 2;

// var result = a
//         .AsParallel()
//         .GroupBy(b => b)
//         .OrderByDescending(c => c.Count())
//         .Take(n)
//         .Select(d => new{ d.Key, Count = d.Count()})
//         .ToList();

// foreach (var i in result)
// {
//     System.Console.WriteLine(i.Key + " x " + i.Count);
// }

//TASK 5
// var books = new List<Book>
// {
//     new Book { Title = "C#", Author = "Albahari" },
//     new Book { Title = "C#", Author = "Albahari" },
//     new Book { Title = "LINQ", Author = "Rattz" }
// };

// var result = books
//         .Select(b => (b.Title, b.Author))
//         .Distinct()
//         .ToList();

// foreach (var i in result)
// {
//     System.Console.WriteLine(i.Title + " || " + i.Author);
// }
    
// class Book
// {
//     public string Title { get; set; }
//     public string Author { get; set; }
// }

//TASK 6

// var nums = new List<int>{1, 5, 12, 7, 3 , 9};
// int min = 4;
// int max = 10;

// var result = nums
//     .Where(x => x > min && x < max)
//     .ToList();

// foreach (var i in result)
// {
//     System.Console.Write(i + " ");
// }

// Task-7

// var students = new List<Student>
// {
//     new Student {Name = "Alice", Age = 22},
//     new Student { Name = "Bob", Age = 19 },
//     new Student { Name = "Carol", Age = 20 }
// };

// int threshold = 20;
// var olderStudent1 = students
//     .Where(s => s.Age > threshold);

// var youngerOrEquil1 = students
//     .Where(s => s.Age <= threshold)
//     .OrderByDescending(o => o.Age);


// foreach (var student in olderStudent1)
// {
//     Console.WriteLine($"Name: {student.Name} | Age: {student.Age}");
// }

// foreach (var student in youngerOrEquil1)
// {
//     Console.WriteLine($"Name: {student.Name} | Age: {student.Age}");
// }


// var olderStudent2 = students
//     .GroupBy(g => g.Age > threshold);

// foreach (var student in olderStudent2)
// {
//     Console.WriteLine($"Key: {student.Key}");
//     foreach (var dannie in student)
//     {
//         Console.WriteLine($"{dannie.Name} - {dannie.Age}");
//     }
//     Console.WriteLine();
// }

// var olderStudent3 = students
//     .ToLookup(g => g.Age > threshold);

// foreach (var student in olderStudent3)
// {
//     Console.WriteLine($"Key: {student.Key}");
//     foreach (var dannie in student)
//     {
//         Console.WriteLine($"{dannie.Name} - {dannie.Age}");
//     }
//     Console.WriteLine();
// }


// Task-8

// var numbers = new List<int>{1, 2, 2, 3, 3, 3, 4};
// int N = 2;

// var groups1 = numbers
//     .GroupBy(x => x);

// foreach (var group in groups1)
// {
//     Console.WriteLine($"Number: {group.Key} | Count: {group.Count()}");
// }


// var groups2 = numbers
//     .GroupBy(x => x)
//     .Where(g => g.Count() == N);

// foreach (var group in groups2)
// {
//     Console.WriteLine($"Key: {group.Key}");
// }


// var result = numbers
//     .GroupBy(x => x)
//     .Where(g => g.Count() == N)
//     .Select(g => g.Key);

// foreach (var item in result)
// {
//     Console.WriteLine(item);
// }


// Task-9

// var words = new List<string> { "cat", "elephant", "ox", "dog" };

// var result1 = words
//     .OrderByDescending(w => w.Length)
//     .Take(1);

// foreach (var word in result1)
// {
//     Console.WriteLine($"Longest word: {word}");
// }


// var result2 = words
//     .OrderByDescending(w => w.Length)
//     .First();

// Console.WriteLine($"Longest word: {result2}");


// var result3 = words
//     .MaxBy(w => w.Length);

// Console.WriteLine($"Longest word: {result3}");



// Task-10

// var numbers = new List<int> { 199, 200, 155, 1999 };

// var result1 = numbers
//     .Select(n => new
//     {
//         Number = n,
//         Sum = n.ToString()
//                .Sum(c => c - '0')
//     });

// foreach (var item in result1)
// {
//     Console.WriteLine($"{item.Number} -> {item.Sum}");
// }


// var result2 = numbers
//     .Select(n => new
//     {
//         Number = n,
//         Sum = n.ToString()
//                 .Sum(c => c - '0')
//     }).OrderByDescending(x => x.Sum);

// foreach (var item in result2)
// {
//     Console.WriteLine($"{item.Number} -> {item.Sum}");
// }

