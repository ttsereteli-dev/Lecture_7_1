using Lecture_7_1.Context;
using Lecture_7_1.Entities;

public class Program
{
    public delegate bool Predicate(int x);
    public delegate bool Predicate2<T>(T x);
    public delegate int Function(int x);
    public delegate R Function2<T,R>(T x);

    public delegate int Function3(int acc, int h);

    public static bool isEven(int x)
    {
        return x % 2 == 0;
    }
    public static bool isOdd(int x)
    {
        return x % 2 == 1;
    }
    public static void Main(string[] args)
    {

        var appDbContext = new AppDbContext();
        
        appDbContext.Products.Add(new Product()
        {
            Name = "name1",
            Description = "des1",
        });
        
        
        appDbContext.SaveChanges();



        var product = appDbContext.Products.Find(1);
        Console.WriteLine(product.Name);
        
        
        product.Name = "name2";
        appDbContext.SaveChanges();
        
        

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        var list = new List<int>();
        list.AddRange(new []{1,2,3,4,5,6,7,78,8,9});

        List<int> even_numbers = list.Where(x => x % 2 == 0).ToList();

        Console.WriteLine(string.Join(",", even_numbers));

        Predicate isEven = Program.isEven;
        
        Predicate isOdd = Program.isOdd;

        Console.WriteLine(isEven(2));
        Console.WriteLine(isOdd(3));
        
        Predicate moreThanFive = x => x > 5;


        var res = filter(list,isEven);
        var res2 = filter(list, x=> x > 8 );
        
        var res3 = filter2(list,x=> x > 8);
        
        var stringList = new List<string>();
        stringList.AddRange(new  string[]{"sdas","Das","Das"});

        var res4 = filter2(stringList, x => x.Length > 5);

        Console.WriteLine(string.Join(",", res));
        Console.WriteLine(string.Join(",", res2));


        var mapped = list.Select(x => x * x).ToList();

        Function square = Square;
        Function plus2 = x=> x + 2;
            
        Console.WriteLine(string.Join(",", mapped));
        
        var sum = list.Aggregate(0, (acc, h) => acc + h);

        List<List<int>> listOfLists = [[1, 2, 3, 4],[4,5,6,7,8],[9,10,11,12,13]];

        var longestList = listOfLists
            .Aggregate(new List<int>(), (acc, h) =>
            {
                return acc.Count > h.Count ? acc : h;
            } );

        Console.WriteLine(string.Join(",", longestList));
        
        // a0 a1 a2 a3 a4 a5 a6 a7 ....... an -> an an-2 an-4 ..... a0 a1 a3 a5 ... an-1
        
        // [0,1,2,3,4,5,6] -> [6,4,2,0,1,3,5]
        // []
        // [0]
        // [0,1]
        // [2,0,1]
        List<int> ll = [0, 1, 2, 3, 4, 5, 6];
        
        var res5 = ll
            .Aggregate(new List<int>(), (acc, h) =>
            {
                if (acc.Count % 2 == 0)
                {
                    acc.Insert(0,h);
                }
                else
                {
                    acc.Add(h);
                }
                
                return acc;
            } );

        Console.WriteLine(string.Join(",", res5));


        List<(int, int)> pairList = [(11, 2), (3, 5), (7, 8)];

        Func<int, int> f = pairList
            .Aggregate(new Func<int, int>(_ => throw new ArgumentException("bad argument")),
                (f, h) =>
                {
                    return y => y == h.Item1 ? h.Item2 : f(y);
                });
       // f // throw new ArgumentException("bad argument")) 
      //f  // if y == 11 then 2 else throw new ArgumentException("bad argument"))  
     // f  // if y==3 then 5 else if y == 11 then 2 else fail 
        // if y == 7 then 8 else if y==3 then 5 else if y == 11 then 2 else fail 
        
        Console.WriteLine(f(11)); // 2
        Console.WriteLine(f(3)); // 5
        Console.WriteLine(f(7)); // 8
        
        
        
        
        
        
        // [1,2,3,4,5,6,7,8] acc = 0    f 
        // [2,3,4,5,6,7,8] acc = 1    f 
        // [3,4,5,6,7,8] acc = 3    f 
        // [4,5,6,7,8] acc = 6    f 
        
        
        var prod = Reduce(list,1,(acc,h)=> acc * h);
        Console.WriteLine(prod);
        
        
        var sort = list.OrderBy(x => x).ToList();

        var count = list.Count(x => x % 2 == 0);
        
        var first = list.First(x => x % 2 == 0);
        var firstOrDefault = list.FirstOrDefault(x => x % 2 == 0,97587);
        
        
        var avg =  list.Average();
        
        var min =  list.MinBy(x => x);
        
        var max =  list.Max();
        
        var s = list.Any();
        var all =  list.All(x => x % 2 == 0);
        

    }
    // დავუშვათ შემოდის აკვადრატების ფუნქცია  დააბრუნე ახალი ფუნქცია რომელიც თუ შემოსული არგუმენტი 5 ის ტოლია დააბრუნებს 8ს
    private Func<int, int> Update(Func<int, int> func)
    {
        return x =>
        {
            if (x == 5)
            {
                return 8;
            }

            return func(x);
        };
    }


    public static int Square(int x)
    {
        return x * x;
    }
    

    public static List<int> filter(List<int> numbers, Predicate predicate)
    {
        List<int> result = new List<int>();
        foreach (var number in numbers)
        {
            if (predicate(number))
            {
                result.Add(number);
            }
        }
        return result;
    }
    
    public static List<T> filter2<T>(List<T> numbers, Predicate2<T> predicate)
    {
        List<T> result = new List<T>();
        foreach (var number in numbers)
        {
            if (predicate(number))
            {
                result.Add(number);
            }
        }
        return result;
    }

    public static List<int> Select(List<int> numbers, Function f)
    {
        List<int> result = new List<int>();
        foreach (var item in numbers)
        {
            result.Add(f(item));
        }
        return result;
    }

    public static List<R> Select2<T,R>(List<T> list, Function2<T,R> f)
    {
        List<R> result = new List<R>();
        foreach (var item in list)
        {
            result.Add(f(item));
        }
        return result;
    }

    public static int Reduce(List<int> numbers,int acc, Function3 f)
    {
        foreach (var item in numbers)
        {
            acc = f(acc , item);
        }
        return acc;
    }

    public static R Reduce2<T, R>(List<T> list, R acc, Func<R, T, R> f)
    {
        foreach (var item in list)
        {
            acc = f(acc , item);
        }
        return acc;
    }
    
}