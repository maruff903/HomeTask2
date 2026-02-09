//Task1

// int max = int.MinValue;

// for (; ; )
// {
//     int n = Convert.ToInt32(Console.ReadLine());
//     if (n == 0) break;
//     if (n > max)
//     {
//         max = n;
//     }
// }
// Console.WriteLine(max);

//Task2

// int sum = 0;
// while (true)
// {
//     int n = Convert.ToInt32(Console.ReadLine());
//     if (n == 0) break;
//     sum += n;
// }
// Console.Write(sum);

//Task3

// int cnt = 0;
// for (; ; )
// {
//     int n = Convert.ToInt32(Console.ReadLine());
//     if (n == 0) break;
//     cnt++;
// }
// Console.Write(cnt);

//Task4

// double sum = 0;
// double cnt = 0;

// for (; ; )
// {
//     double n = Convert.ToDouble(Console.ReadLine());
//     if (n == 0) break;
//     sum += n;
//     cnt++;
// }
// double avg = sum / cnt;
// Console.Write(avg);

//Task5

// int a = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// for (; ; )
// {
//     int b = Convert.ToInt32(Console.ReadLine());
//     if (a == 0 && b == 0) break;
//     else
//     {
//         sum += a;

//     }
//     a = b;
// }

// System.Console.WriteLine(sum);

//Task6

// int a = int.Parse(Console.ReadLine());
// int cnt = 0;
// for (; ; )
// {
//     int b = int.Parse(Console.ReadLine());

//     if (b == 0) break;

//     if (b > a)
//     {
//         cnt++;
//     }
//     a = b;
// }
// Console.WriteLine(cnt);

//Task7

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// int cnt = 0;
// for (; ; )
// {
//     int c = Convert.ToInt32(Console.ReadLine());
//     if (c == 0)
//     {
//         break;
//     }

//     if (b > a && b > c)
//     {
//         cnt++;
//     }

//     a = b;
//     b = c;
// }
// Console.Write(cnt);

//Task8

// int a;
// int max = int.MinValue;
// int cnt = 0;
// for (; ; )
// {
//     a = Convert.ToInt32(Console.ReadLine());
//     if (a == 0)
//     {
//         break;
//     }
//     if (a > max)
//     {
//         max = a;
//         cnt = 0;
//     }
//     if (a == max)
//     {
//         cnt++;
//     }
// }
// Console.Write(cnt);

//Task9

// int a, max1 = -99999, max2 = -99999;
// for (; ; )
// {
//     a = Convert.ToInt32(Console.ReadLine());
//     if (a == 0) break;
//     if (a > max1)
//     {
//         max2 = max1;
//         max1 = a;
//     }
//     else if (a > max2)
//     {
//         max2 = a;
//     }
// }
// Console.Write(max2);

//Task10

// int a, cnt = 1, maxcnt = 1;
// a = int.Parse(Console.ReadLine());
// for (; ; )
// {
//     int b = int.Parse(Console.ReadLine());
//     if (b == 0) break;

//     if (b == a)
//     {
//         cnt++;
//     }
//     else
//     {
//         if (cnt > maxcnt)
//             maxcnt = cnt;
//         cnt = 1;
//     }

//     a = b;
// }

// if (cnt > maxcnt)
//     maxcnt = cnt;

// Console.Write(maxcnt);