using System;

int n = 6;
int i = 1;
string div = "";
while (i <= n)
{
	if (6 % i  == 0)
	{
		div = div + " " + i;
		

	}
	i++;
}

Console.WriteLine("all divisors of " + n + " is" + div);

