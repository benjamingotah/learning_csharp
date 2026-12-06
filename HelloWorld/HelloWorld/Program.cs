//int even = 24;
//int odd = 35;
//int result = even + odd;

//Console.WriteLine(result);


//using System.ComponentModel;

//String name = "Benjamin Gotah";
//Console.WriteLine($"I am {name}");

//for loops

//int result  = 0;
//for ( int i = 0; i < 10; i++)
//{
//    result += 1;
//    Console.WriteLine("Benjamin");
//}

//for each
//int[] num = [1, 2, 34, 66, 4, 33, 56, 78, 4, 24, 5, 536, 54, 33, 345, 6, 4, 33];
//int sum = 0;
//foreach(int i in num)
//{
//    if(i%2 == 0)
//    {
//        sum = sum + i;
//    }
//Console.WriteLine(sum);
//}

//String name = "Benjamin";
//String replace = name.Replace("Benjamin", "Bhern Jee");
//Console.WriteLine(name.ToLower());
//Console.WriteLine(replace);


//Console.WriteLine("Enter your full name: ");
//String name = Console.ReadLine();

//Console.WriteLine("My name is " +  name);



//List

using System.ComponentModel.DataAnnotations;

var names  = new List<string> {"Benjamin","Samuel", "Oqloo"};

for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine(names[i].ToUpper());
}

foreach (var name in names)
{
    Console.WriteLine(name.ToLower());
}

List<int> scores = [92,45,67,58,35,66,5,36,78,43,3,445,54];

IEnumerable<int> ScoreBucket = 
    from score in scores
    where score < 90
    orderby score
    select score;

foreach (var score in ScoreBucket)
{
    
    Console.WriteLine("The score is "+ score);
}