int product1 = 16;
int	product2 = 15;
int product3 = 12;
int sum = 0;

if(product1 < product2 && product1 < product3 )
{
	product1 = 0;
}
else if (product2 < product1 && product2 < product3 )
{
	product2 = 0;
}
else
{
	product3 = 0;
}

sum = product1 + product2 + product3;

Console.WriteLine(sum);