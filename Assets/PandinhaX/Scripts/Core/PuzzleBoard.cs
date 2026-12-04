using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    // IDs estáveis: as primeiras seis frutas são usadas na dificuldade inicial.
    public enum PuzzleFruit { Maca, Banana, Uva, Laranja, Pera, Morango, Melancia, Abacaxi, Pessego }
    public enum PuzzleStatus { Playing, Won, Lost }
    public enum PuzzleSwapResult { Accepted, InvalidPosition, NotAdjacent, NoMatch, Finished }

    public sealed class PuzzleMove
    {
        public PuzzleSwapResult Result { get; }
        public int Removed { get; }
        public int Cascades { get; }
        public int Points { get; }
        public bool Shuffled { get; }
        internal PuzzleMove(PuzzleSwapResult result, int removed = 0, int cascades = 0,
            int points = 0, bool shuffled = false)
        { Result = result; Removed = removed; Cascades = cascades; Points = points; Shuffled = shuffled; }
    }

    // Motor match-3 independente do Unity e da carteira. Coordenadas: linha 0 no topo.
    // O tabuleiro nunca é entregue por referência; a UI só solicita jogadas.
    public sealed class PuzzleBoard
    {
        private readonly int[,] cells;
        private readonly Random random;
        public int Rows { get; }
        public int Columns { get; }
        public int FruitCount { get; }
        public int MovesLeft { get; private set; }
        public int TargetScore { get; }
        public int Score { get; private set; }
        public PuzzleStatus Status { get; private set; }

        public PuzzleBoard(int seed, int rows = 8, int columns = 8, int fruitCount = 6,
            int moves = 25, int targetScore = 1500)
        {
            if (rows < 4 || rows > 12 || columns < 4 || columns > 12 ||
                fruitCount < 4 || fruitCount > 9 || moves < 1 || moves > 1000 ||
                targetScore < 1 || targetScore > 10000000)
                throw new ArgumentOutOfRangeException("Configuração de puzzle inválida.");
            Rows = rows; Columns = columns; FruitCount = fruitCount;
            MovesLeft = moves; TargetScore = targetScore;
            random = new Random(seed);
            cells = new int[rows, columns];
            Generate();
        }

        public PuzzleFruit Get(int row, int column)
        {
            if (!Inside(row, column)) throw new ArgumentOutOfRangeException();
            return (PuzzleFruit)cells[row, column];
        }

        public PuzzleFruit[,] Snapshot()
        {
            var copy = new PuzzleFruit[Rows, Columns];
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++) copy[r, c] = (PuzzleFruit)cells[r, c];
            return copy;
        }

        private bool Inside(int r, int c) => r >= 0 && r < Rows && c >= 0 && c < Columns;
        private void Swap(int ar, int ac, int br, int bc)
        {
            int v = cells[ar, ac]; cells[ar, ac] = cells[br, bc]; cells[br, bc] = v;
        }

        private HashSet<int> Matches()
        {
            var result = new HashSet<int>();
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns;)
                {
                    int end = c + 1;
                    while (end < Columns && cells[r, end] == cells[r, c]) end++;
                    if (cells[r, c] >= 0 && end - c >= 3)
                        for (int i = c; i < end; i++) result.Add(r * Columns + i);
                    c = end;
                }
            for (int c = 0; c < Columns; c++)
                for (int r = 0; r < Rows;)
                {
                    int end = r + 1;
                    while (end < Rows && cells[end, c] == cells[r, c]) end++;
                    if (cells[r, c] >= 0 && end - r >= 3)
                        for (int i = r; i < end; i++) result.Add(i * Columns + c);
                    r = end;
                }
            return result;
        }

        private bool MakesMatch(int ar, int ac, int br, int bc)
        {
            if (cells[ar, ac] == cells[br, bc]) return false;
            Swap(ar, ac, br, bc);
            try { return Matches().Count != 0; }
            finally { Swap(ar, ac, br, bc); }
        }

        // Dica determinística; não consome movimentos ou aleatoriedade.
        public bool TryFindMove(out int ar, out int ac, out int br, out int bc)
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                {
                    if (c + 1 < Columns && MakesMatch(r, c, r, c+1))
                    { ar = r; ac = c; br = r; bc = c+1; return true; }
                    if (r + 1 < Rows && MakesMatch(r, c, r+1, c))
                    { ar = r; ac = c; br = r+1; bc = c; return true; }
                }
            ar = ac = br = bc = -1; return false;
        }

        private void Generate()
        {
            for (int attempt = 0; attempt < 128; attempt++)
            {
                for (int r = 0; r < Rows; r++)
                    for (int c = 0; c < Columns; c++)
                    {
                        var options = new List<int>(FruitCount);
                        for (int v = 0; v < FruitCount; v++)
                            if (!(c >= 2 && cells[r,c-1] == v && cells[r,c-2] == v)
                                && !(r >= 2 && cells[r-1,c] == v && cells[r-2,c] == v))
                                options.Add(v);
                        cells[r,c] = options[random.Next(options.Count)];
                    }
                if (TryFindMove(out _, out _, out _, out _)) return;
            }
            // Fallback estável: padrão sem trincas e motivo 0-1-0 / 1-0-1.
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++) cells[r,c] = (r+c) % FruitCount;
            cells[0,0]=0; cells[0,1]=1; cells[0,2]=0;
            cells[1,0]=1; cells[1,1]=0; cells[1,2]=1;
            if (Matches().Count != 0 || !TryFindMove(out _, out _, out _, out _))
                throw new InvalidOperationException("Não foi possível gerar tabuleiro jogável.");
        }

        private void DropAndRefill()
        {
            for (int c = 0; c < Columns; c++)
            {
                int write = Rows - 1;
                for (int r = Rows - 1; r >= 0; r--)
                    if (cells[r,c] >= 0) cells[write--,c] = cells[r,c];
                while (write >= 0) cells[write--,c] = random.Next(FruitCount);
            }
        }

        public PuzzleMove TrySwap(int ar, int ac, int br, int bc)
        {
            if (Status != PuzzleStatus.Playing) return new PuzzleMove(PuzzleSwapResult.Finished);
            if (!Inside(ar,ac) || !Inside(br,bc)) return new PuzzleMove(PuzzleSwapResult.InvalidPosition);
            if (Math.Abs(ar-br)+Math.Abs(ac-bc) != 1) return new PuzzleMove(PuzzleSwapResult.NotAdjacent);
            if (!MakesMatch(ar,ac,br,bc)) return new PuzzleMove(PuzzleSwapResult.NoMatch);
            Swap(ar,ac,br,bc);
            MovesLeft--;
            int removed = 0, cascades = 0, points = 0;
            bool shuffled = false;
            var match = Matches();
            // Limite protege o tempo de execução; se atingido, estabiliza sem pontuar o descarte.
            while (match.Count > 0 && cascades < 100)
            {
                cascades++;
                removed += match.Count;
                points += match.Count * 10 * Math.Min(cascades, 5);
                foreach (int i in match) cells[i / Columns,i % Columns] = -1;
                DropAndRefill();
                match = Matches();
            }
            Score += points;
            if (match.Count > 0 || !TryFindMove(out _,out _,out _,out _))
            { Generate(); shuffled = true; }
            if (Score >= TargetScore) Status = PuzzleStatus.Won;
            else if (MovesLeft == 0) Status = PuzzleStatus.Lost;
            return new PuzzleMove(PuzzleSwapResult.Accepted, removed, cascades, points, shuffled);
        }
    }
}
