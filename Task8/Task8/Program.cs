int numb = 678;
int save = 1;
int rem = 0;

while (numb != 0)
{
	numb = numb / 10;
	rem = rem - numb;
	Console.WriteLine(rem);
}
Console.WriteLine(numb);