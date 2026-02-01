int x = 2;
int y = 3;
int z = 4;
int min = 0;
string var = "";

if (x < y && x < z)
{
	min = x;
	var = "x";
}
else if (y < x && y < z)
{
	min = y;
	var = "y";
}
else
{
	min = z;
	var = "z";
}

Console.WriteLine("minimum of x,y,z is " + var + ":" + min);
