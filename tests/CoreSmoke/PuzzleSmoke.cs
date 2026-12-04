using System;
using PandinhaX.Core;

internal static class PuzzleSmoke
{
    private static void Check(bool ok, string msg)
    { if (!ok) throw new Exception("Puzzle: " + msg); }

    private static bool Stable(PuzzleBoard b)
    {
        for (int r=0;r<b.Rows;r++)
            for (int c=0;c<b.Columns;c++)
            {
                var v=b.Get(r,c);
                if ((int)v<0 || (int)v>=b.FruitCount) return false;
                if (c>=2 && v==b.Get(r,c-1) && v==b.Get(r,c-2)) return false;
                if (r>=2 && v==b.Get(r-1,c) && v==b.Get(r-2,c)) return false;
            }
        return true;
    }

    private static bool Equal(PuzzleFruit[,] a, PuzzleFruit[,] b)
    {
        for(int r=0;r<a.GetLength(0);r++)
            for(int c=0;c<a.GetLength(1);c++)
                if(a[r,c]!=b[r,c]) return false;
        return true;
    }

    public static void Run()
    {
        for(int seed=0;seed<50;seed++)
        {
            var b=new PuzzleBoard(seed, moves:10, targetScore:10000000);
            var same=new PuzzleBoard(seed, moves:10, targetScore:10000000);
            Check(Stable(b) && Equal(b.Snapshot(),same.Snapshot()),"geração inicial");
            var before=b.Snapshot();
            Check(b.TrySwap(-1,0,0,0).Result==PuzzleSwapResult.InvalidPosition,"limites");
            Check(b.TrySwap(0,0,1,1).Result==PuzzleSwapResult.NotAdjacent,"diagonal");
            bool rejected=false;
            for(int r=0;r<b.Rows && !rejected;r++)
                for(int c=0;c<b.Columns-1 && !rejected;c++)
                    if(b.Get(r,c)==b.Get(r,c+1))
                    {
                        Check(b.TrySwap(r,c,r,c+1).Result==PuzzleSwapResult.NoMatch,"troca igual");
                        rejected=true;
                    }
            Check(Equal(before,b.Snapshot()) && b.MovesLeft==10 && b.Score==0,"jogada inválida alterou estado");
            var snapshot=b.Snapshot();
            snapshot[0,0]=(PuzzleFruit)99;
            Check((int)b.Get(0,0)!=99,"snapshot mutável");
            while(b.Status==PuzzleStatus.Playing)
            {
                int score=b.Score, moves=b.MovesLeft;
                Check(b.TryFindMove(out int ar,out int ac,out int br,out int bc),"tabuleiro travado");
                var result=b.TrySwap(ar,ac,br,bc);
                Check(result.Result==PuzzleSwapResult.Accepted && result.Removed>=3 && result.Cascades>=1,"combinação");
                Check(b.Score==score+result.Points && b.MovesLeft==moves-1 && Stable(b),"resolução");
            }
            Check(b.Status==PuzzleStatus.Lost && b.MovesLeft==0,"fim por movimentos");
            Check(b.TrySwap(0,0,0,1).Result==PuzzleSwapResult.Finished,"fim bloqueia jogada");
        }
        var winner=new PuzzleBoard(42,moves:1,targetScore:1);
        Check(winner.TryFindMove(out int a,out int b1,out int c1,out int d),"dica vitória");
        winner.TrySwap(a,b1,c1,d);
        Check(winner.Status==PuzzleStatus.Won,"vitória tem prioridade");
        Console.WriteLine("Puzzle: 50 sementes, 500 jogadas e vitória verificados.");
    }
}
