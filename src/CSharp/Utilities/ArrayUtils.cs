using System;

public static class ArrayUtils
{
    public static T[,] Reshape<T>(T[,] mat, int newRows, int newCols)
    {
        long totalElements = (long)mat.GetLength(0) * mat.GetLength(1);
        if ((long)newRows * newCols != totalElements)
            throw new ArgumentException("Le nombre d'éléments doit rester constant lors du reshape.");
        T[,] result = new T[newRows, newCols];
        int r = 0, c = 0;
        for (int i = 0; i < mat.GetLength(0); i++)
        {
            for (int j = 0; j < mat.GetLength(1); j++)
            {
                result[r, c] = mat[i, j];
                if (++c == newCols) { c = 0; r++; }
            }
        }
        return result;
    }
}
