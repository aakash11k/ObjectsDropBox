namespace MatrixApi.Models;

public class BoxState
{
    public int Rows { get; set; }
    public int Columns { get; set; }
    public char[,] Grid { get; set; }
    public BoxState(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        Grid = new char[rows, columns];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Grid[i, j] = '.';
            }
        }
    }
}