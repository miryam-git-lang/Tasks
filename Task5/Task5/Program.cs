int n = 1;
int m = 100;
int count = 0;

for(int i = n;  i < m; i++)
{

if (i % 3 == 0) 
{
	count ++;
}

}

Console.WriteLine(count + " numbers from " + n + " to " + m + " that are divisible by 3");