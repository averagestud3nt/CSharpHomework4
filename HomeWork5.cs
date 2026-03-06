using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class HomeWork5
    {
        static void Main(string[] args)
        {
            Matrix matrix = new Matrix(3, 3);
            matrix.fillAuto();
            Matrix matrix2 = new Matrix(5, 5);
            matrix2.fillAuto();
            Console.WriteLine(matrix);
            Console.WriteLine(matrix2);

            Matrix matrix3 = matrix + 1;
            Console.WriteLine(matrix3);
        }
    }

    public class Matrix
    {
        int[][]? m_matrix;
        int m_row;
        int m_col;

        public Matrix() : this(5,5) { }

        public Matrix(int rows, int cols)
        {
            m_row = rows;
            m_col = cols;

            m_matrix = new int[rows][];

            for (int i = 0; i < rows; ++i)
            {
                m_matrix[i] = new int[cols];
            }
        }

        public void fillAuto()
        {
            for (int i = 0; i < m_row; i++)
            {
                for (int j = 0; j < m_col; j++)
                {
                    m_matrix[i][j] = i + j;
                }
            }
        }

        public void fillManual()
        {
            for (int i = 0; i < m_row; i++)
            {
                for (int j = 0; j < m_col; j++)
                {
                    m_matrix[i][j] = Console.Read();
                }
            }
        }

        public int findMax()
        {
            int max = m_matrix[0][0];

            for (int i = 0; i < m_row; i++)
            {
                for (int j = 0; j < m_col; j++)
                {
                    if (max < m_matrix[i][j])
                        max = m_matrix[i][j];
                }
            }

            return max;
        }

        public int findMin()
        {
            int min = m_matrix[0][0];

            for (int i = 0; i < m_row; i++)
            {
                for (int j = 0; j < m_col; j++)
                {
                    if (min > m_matrix[i][j])
                        min = m_matrix[i][j];
                }
            }

            return min;
        }

        public static Matrix operator+(Matrix lhv, int number)
        {
            Matrix newMatrix = new Matrix(lhv.m_row, lhv.m_col);

            for (int i = 0; i < lhv.m_row; i++)
            {
                for (int j = 0; j < lhv.m_col; j++)
                {
                    newMatrix.m_matrix[i][j] = lhv.m_matrix[i][j] + number;
                }
            }
            return newMatrix;
        }

        public static Matrix operator -(Matrix lhv, int number)
        {
            Matrix newMatrix = new Matrix(lhv.m_row, lhv.m_col);

            for (int i = 0; i < lhv.m_row; i++)
            {
                for (int j = 0; j < lhv.m_col; j++)
                {
                    newMatrix.m_matrix[i][j] = lhv.m_matrix[i][j] + number;
                }
            }
            return newMatrix;
        }

        public static Matrix operator *(Matrix lhv, int number)
        {
            Matrix newMatrix = new Matrix(lhv.m_row, lhv.m_col);

            for (int i = 0; i < lhv.m_row; i++)
            {
                for (int j = 0; j < lhv.m_col; j++)
                {
                    newMatrix.m_matrix[i][j] = lhv.m_matrix[i][j] * number;
                }
            }
            return newMatrix;
        }

        public static Matrix operator *(Matrix lhv, Matrix rhv)
        {
            int newRow;
            if (lhv.m_row > rhv.m_row)
            {
                newRow = rhv.m_row;
            }
            else
            {
                newRow = lhv.m_row;
            }   

            int newCol;
            if (lhv.m_col > rhv.m_col)
            {
                newCol = rhv.m_col;
            }
            else
            {
                newCol = lhv.m_col;
            }


            Matrix newMatrix = new Matrix(newRow, newCol);

            for (int i = 0; i < newRow; i++)
            {
                for (int j = 0; j < newCol; j++)
                {
                    newMatrix.m_matrix[i][j] = lhv.m_matrix[i][j] * rhv.m_matrix[i][j];
                }
            }
            return newMatrix;
        }

        public static bool operator ==(Matrix lhv, Matrix rhv)
        {
            if (lhv.m_row != rhv.m_row || lhv.m_col != rhv.m_col)
            {
                return false;
            }

            for (int i = 0; i < lhv.m_row; i++)
            {
                for (int j = 0; j < lhv.m_col; j++)
                {
                    if (lhv.m_matrix[i][j] != rhv.m_matrix[i][j])
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool operator !=(Matrix lhv, Matrix rhv)
        {
            if (lhv.m_row != rhv.m_row || lhv.m_col != rhv.m_col)
            {
                return true;
            }

            for (int i = 0; i < lhv.m_row; i++)
            {
                for (int j = 0; j < lhv.m_col; j++)
                {
                    if (lhv.m_matrix[i][j] != rhv.m_matrix[i][j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public override string ToString()
        {
            string temp = "";
            for (int i = 0; i < m_row; i++)
            {
                for (int j = 0; j < m_col; j++)
                {
                    temp += $"{m_matrix[i][j]} ";
                }
                temp += "\n";
            }
            return temp;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (ReferenceEquals(obj, null))
            {
                return false;
            }

            throw new NotImplementedException();
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_matrix);
        }
    }
}
