using MatrixApi.Models;

namespace MatrixApi.Services
{
    public class BoxService
    {
        private BoxState _box;

        public void CreateBox(int rows,int columns)
        {
            _box = new BoxState(rows, columns);
        }
        public char[,] GetBox()
        {
            if (_box == null)
            {
                return null;
            }
            return _box.Grid;
        }
        public bool DropItem(char type,int column)
        {
            if (_box == null)
            {
                return false;
            }
            if (column < 1 || column > _box.Columns)
                return false;

            for(int i = _box.Rows-1; i >= 0; i--)
            {
                if (_box.Grid[i, column-1] == '.')
                {
                    _box.Grid[i, column-1] = type;
                    return true;
                }
            }
            return false;
        }

        public char[][] GetBoxAsJagged()
        {
            if (_box == null) return null;
            int rows =_box.Rows;
            int cols = _box.Columns;
            char[][] jagged = new char[rows][];
            for(int i = 0; i < rows; i++)
            {
                jagged[i] = new char[cols];
                for (int j = 0; j < cols; j++)
                {
                    jagged[i][j] = _box.Grid[i, j];
                }
            }
            return jagged;
        }

    }
}
