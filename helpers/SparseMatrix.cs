namespace AoC2026;

public class LongMatrix
{
    public int Rows;
    public int Cols;
    
    public List<LongMatrixRow> Matrix { get; init; }
    
    public LongMatrix(int rows, int cols)
    {
        Rows = rows;
        Cols = cols;
        Matrix = new List<LongMatrixRow>();
        for (int x = 0; x < rows; ++x)
        {
            Matrix.Add(new LongMatrixRow(Cols));
        }
    }

    public LongMatrixRow this[int row]
    {
        get => Matrix[row];
        set => Matrix[row] = value;
    }

    public long this[int row, int col]
    {
        get => Matrix[row].Values[col];
        set => Matrix[row].Values[col] = value;
    }

    public LongMatrixRow NewRow()
    {
        return Matrix[Rows++] = new LongMatrixRow(Cols);
    }
}

public class LongMatrixRow
{
    public int Cols;
    public long[] Values { get; private set; }

    public LongMatrixRow(int cols)
    {
        Values = new long[cols];
    }

    public LongMatrixRow(LongMatrixRow other)
    {
        Values = new long[other.Cols];
        other.Values.CopyTo(Values, 0);
    }

    public void Multiply(long multiplier)
    {
        for (int x = 0; x < Cols; ++x)
        {
            Values[x] += multiplier;
        }
    }

    public void Add(LongMatrixRow other)
    {
        for (int x = 0; x < Cols; ++x)
        {
            Values[x] += other.Values[x];
        }
    }

    public static LongMatrixRow operator *(LongMatrixRow x, long n)
    {
        var l = new LongMatrixRow(x.Values.Length);
        for (int j = 0; j < x.Values.Length; j++)
        {
            l.Values[j] = x.Values[j] * n;
        }

        return l;
    }
    public static LongMatrixRow operator *(long n, LongMatrixRow x)
    {
        var l = new LongMatrixRow(x.Values.Length);
        for (int j = 0; j < x.Values.Length; j++)
        {
            l.Values[j] = x.Values[j] * n;
        }

        return l;
    }
    public static LongMatrixRow operator +(LongMatrixRow n, LongMatrixRow x)
    {
        var l = new LongMatrixRow(x.Values.Length);
        for (int j = 0; j < x.Values.Length; j++)
        {
            l.Values[j] = x.Values[j] + n.Values[j];
        }

        return l;
    }
    public static LongMatrixRow operator -(LongMatrixRow n, LongMatrixRow x)
    {
        var l = new LongMatrixRow(x.Values.Length);
        for (int j = 0; j < x.Values.Length; j++)
        {
            l.Values[j] = n.Values[j] - x.Values[j];
        }

        return l;
    }
    
}
