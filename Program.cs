// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
while(true)
{
    Console.WriteLine("How tall do you want the triangle to be?");
    int triangleHeight = int.Parse(Console.ReadLine());

    int[][] triangleArrays = new int[triangleHeight + 1][];

    for (int row = 0; row < triangleHeight; row++)
    {
        triangleArrays[row] = new int[row + 1];
    }

    triangleArrays[0][0] = 1;

    for (int row = 0; row < triangleHeight - 1; row++)
    {
        for (int col = 0; col < triangleArrays[row].Length; col++)
        {
            triangleArrays[row + 1][col] += triangleArrays[row][col];
            triangleArrays[row + 1][col + 1] += triangleArrays[row][col];
        }
    }

    for (int row = 0; row < triangleHeight; row++)
    {
        Console.Write(new string(' ', (triangleHeight - row) * 3));
        for (int col = 0; col < row; col++)
        {
            Console.Write("{0,6}", triangleArrays[row][col] + " ");
        }
        Console.WriteLine();
    }
}
