int x = 17;
int y = 3;
int max = 0;

for (int i = 1; i <= x; i++) 
{
	if (i % y == 0)
		max = i;

	if (i < max)
	{
		max = i; 
	}

	
}
Console.WriteLine(max);