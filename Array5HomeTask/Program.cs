//Task1

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {

//     arr[i] = Convert.ToInt32(Console.ReadLine());

// }

// Array.Reverse(arr);

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write(arr[i] + " ");
// }

//Task2

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = b; i < n - 1; i++)
// {
//     arr[i] = arr[i + 1];

// }
// n--;
// for (int i = 0; i < n; i++)w
// {
//     Console.Write(arr[i] + " ");
// }

//Task3

// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n + 1];

// for (int i = 0; i < n; i++)
//     arr[i] = Convert.ToInt32(Console.ReadLine());

// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());

// for (int i = n; i > b; i--)
//     arr[i] = arr[i - 1];

// arr[b] = c;

// for (int i = 0; i < arr.Length; i++)
//     Console.Write(arr[i] + " ");

//Task4

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(Console.ReadLine());

// int min = 0, max = 0;

// for (int i = 1; i < n; i++)
// {
//     if (arr[i] < arr[min]) min = i;
//     if (arr[i] > arr[max]) max = i;
// }


// int b = arr[min];
// arr[min] = arr[max];
// arr[max] = b;

// Console.WriteLine(string.Join(" ", arr));

//Task5

// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(Console.ReadLine());

// int cntmax = 0;
// int b = arr[0];

// for (int i = 0; i < n; i++)
// {
//     int cnt = 0;
//     for (int j = 0; j < n; j++)
//     {
//         if (arr[i] == arr[j])
//             cnt++;
//     }

//     if (cnt > cntmax)
//     {
//         cntmax = cnt;
//         b = arr[i];
//     }
// }

// Console.Write(b);

//Task6


// int n = Convert.ToInt32(Console.ReadLine());
// int cnt = 1;
// char[] arr = new char[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = 'I';
// }

// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = 1; i <= b; i++)
// {
//     int st = Convert.ToInt32(Console.ReadLine());
//     int sp =  Convert.ToInt32(Console.ReadLine());
//     for (int j = st - 1; j < sp; j++)
//     {
//         arr[j] = '.';
//     }
// }

// for (int i = 0; i < n; i++)
// {
//     Console.Write(arr[i]);
// }

//Task8

// string n = Console.ReadLine();
// int cnt = 0;

// for (int i = 0; i < n.Length; i++)
// {
//     if (char.IsDigit(n[i]))
//         cnt++;
// }

// Console.WriteLine(cnt);

//Task9

// string s = Console.ReadLine();

// for (int i = 0; i < s.Length; i++)
// {
//     Console.Write(s[i]);
//     if (i != s.Length - 1)
//         Console.Write("*");
// }


