using System;

namespace PandinhaX.Core
{
    // Delta em coordenadas da interface: X cresce à direita e Y para cima.
    public static class PuzzleGesture
    {
        public static bool TryDestination(int row, int column, int rows, int columns,
            float deltaX, float deltaY, float threshold, out int targetRow, out int targetColumn)
        {
            targetRow = row; targetColumn = column;
            if (rows <= 0 || columns <= 0 || row < 0 || row >= rows || column < 0 || column >= columns ||
                threshold <= 0 || float.IsNaN(threshold) || float.IsInfinity(threshold) ||
                float.IsNaN(deltaX) || float.IsInfinity(deltaX) || float.IsNaN(deltaY) || float.IsInfinity(deltaY) ||
                Math.Max(Math.Abs(deltaX), Math.Abs(deltaY)) < threshold) return false;
            if (Math.Abs(deltaX) >= Math.Abs(deltaY)) targetColumn += deltaX > 0 ? 1 : -1;
            else targetRow += deltaY > 0 ? -1 : 1;
            return targetRow >= 0 && targetRow < rows && targetColumn >= 0 && targetColumn < columns;
        }
    }
}
