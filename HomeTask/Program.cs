//task1

int[] numbers = [3, 1, 4, 1, 5, 9, 2, 6] ;

var sorted = numbers.OrderBy(n => n).ToList();

int count = sorted.Count();

double median;

if(count % 2 == 1)
{
    median = sorted.ElementAt(count/2);
}

else
{
    median = (sorted.ElementAt(count / 2 -1)
            + sorted.ElementAt(count / 2))/2.0;
}

System.Console.WriteLine(median);

//task2

//Intersect()
int[] A = [1,2,3,4];
int[] B = [2,3,5,6];
int[] C = [2,3,7,8];

var res = A.Intersect(B).Intersect(C);



System.Console.WriteLine(string.Join(" , " , res));


//Contains()


var res1 = A.Where(x =>
            B.Contains(x) &&
            C.Contains(x));

System.Console.WriteLine(string.Join(" , " , res1));

//task3

