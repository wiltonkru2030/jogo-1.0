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
        Check(PuzzleGesture.TryDestination(2,2,6,6,50,10,20,out int gr,out int gc) && gr==2 && gc==3,"Deslize direita");
        Check(PuzzleGesture.TryDestination(2,2,6,6,-50,10,20,out gr,out gc) && gr==2 && gc==1,"Deslize esquerda");
        Check(PuzzleGesture.TryDestination(2,2,6,6,10,50,20,out gr,out gc) && gr==1 && gc==2,"Deslize acima");
        Check(PuzzleGesture.TryDestination(2,2,6,6,10,-50,20,out gr,out gc) && gr==3 && gc==2,"Deslize abaixo");
        Check(!PuzzleGesture.TryDestination(0,0,6,6,-50,0,20,out gr,out gc),"Deslize fora do tabuleiro");
        Check(!PuzzleGesture.TryDestination(2,2,6,6,5,4,20,out gr,out gc),"Toque curto não é deslize");
        Check(!PuzzleGesture.TryDestination(2,2,6,6,float.NaN,0,20,out gr,out gc),"Delta inválido");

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
                Check(result.Frames.Count==result.Cascades,"um quadro por cascata");
                int totalRemoved=0,totalPoints=0;
                for(int f=0;f<result.Frames.Count;f++)
                {
                    var frame=result.Frames[f];
                    totalRemoved+=frame.RemovedCount;totalPoints+=frame.Points;
                    int marked=0;
                    for(int col=0;col<frame.Columns;col++)
                    {
                        int missing=0;
                        for(int row=0;row<frame.Rows;row++)
                        {
                            if(frame.Removed(row,col)){marked++;missing++;}
                            if(f>0) Check(frame.Before(row,col)==result.Frames[f-1].After(row,col),"continuidade");
                            Check((int)frame.After(row,col)>=0 && (int)frame.After(row,col)<b.FruitCount,"fruta reposta");
                        }
                        int dest=frame.Rows-1;
                        for(int row=frame.Rows-1;row>=0;row--)
                            if(!frame.Removed(row,col))
                            {
                                Check(frame.DropDistance(dest,col)==dest-row && frame.After(dest,col)==frame.Before(row,col),"gravidade preserva fruta");
                                dest--;
                            }
                        while(dest>=0){Check(frame.DropDistance(dest,col)==missing,"entrada acima do topo");dest--;}
                    }
                    Check(marked==frame.RemovedCount,"remoções por quadro");
                }
                Check(totalRemoved==result.Removed && totalPoints==result.Points,"totais dos quadros");
                if(!result.Shuffled)
                {
                    var last=result.Frames[result.Frames.Count-1];
                    for(int row=0;row<b.Rows;row++)
                        for(int col=0;col<b.Columns;col++)
                            Check(last.After(row,col)==b.Get(row,col),"estado final");
                }
            }
            Check(b.Status==PuzzleStatus.Lost && b.MovesLeft==0,"fim por movimentos");
            Check(b.TrySwap(0,0,0,1).Result==PuzzleSwapResult.Finished,"fim bloqueia jogada");
        }
        var winner=new PuzzleBoard(42,moves:1,targetScore:1);
        Check(winner.TryFindMove(out int a,out int b1,out int c1,out int d),"dica vitória");
        winner.TrySwap(a,b1,c1,d);
        Check(winner.Status==PuzzleStatus.Won,"vitória tem prioridade");
        // Confere os poderes iniciais e o consumo único das cargas.
        var manual=new PuzzleBoard(91,moves:25,targetScore:10000000);
        Check(manual.TryUsePower((PuzzlePower)999,0,0).Result==PuzzleSwapResult.InvalidPower,"poder inválido");
        Check(manual.TryUsePower(PuzzlePower.MarteloBambu,-1,0).Result==PuzzleSwapResult.InvalidPosition,"alvo inválido");
        Check(manual.PowerCount(PuzzlePower.MarteloBambu)==1,"alvo inválido consumiu carga");
        var hammer=manual.TryUsePower(PuzzlePower.MarteloBambu,0,0);
        Check(hammer.Result==PuzzleSwapResult.Accepted && hammer.Removed>=1 && manual.PowerCount(PuzzlePower.MarteloBambu)==0,"martelo");
        Check(manual.TryUsePower(PuzzlePower.MarteloBambu,0,0).Result==PuzzleSwapResult.NoPower,"carga duplicada");
        var paw=manual.TryUsePower(PuzzlePower.PatadaPanda,0,0);
        Check(paw.Result==PuzzleSwapResult.Accepted && paw.Removed>=4 && Stable(manual),"patada na borda");
        var shuffle=manual.TryUsePower(PuzzlePower.FuracaoBambu,-1,-1);
        Check(shuffle.Shuffled && shuffle.Points==0 && manual.MovesLeft==25 && Stable(manual),"furacão");
        // Busca reproduzível por combinações premiadas e testa cada poder conquistado.
        var seen=new System.Collections.Generic.HashSet<PuzzlePower>();
        for(int seed=0;seed<200 && seen.Count<3;seed++)
        {
            var board=new PuzzleBoard(seed,fruitCount:4,moves:50,targetScore:10000000);
            while(board.Status==PuzzleStatus.Playing && seen.Count<3)
            {
                Check(board.TryFindMove(out int ar,out int ac,out int br,out int bc),"dica em combo");
                var move=board.TrySwap(ar,ac,br,bc);
                if(!move.EarnedPower.HasValue || board.Status!=PuzzleStatus.Playing) continue;
                var power=move.EarnedPower.Value;
                int count=board.PowerCount(power), moves=board.MovesLeft;
                int minimum=power==PuzzlePower.FogueteBambu?board.Rows:power==PuzzlePower.CocoExplosivo?9:1;
                if(power==PuzzlePower.FrutaArcoIris)
                {
                    minimum=0;
                    var fruit=board.Get(3,3);
                    for(int r=0;r<board.Rows;r++)
                        for(int c=0;c<board.Columns;c++)
                            if(board.Get(r,c)==fruit) minimum++;
                }
                var used=board.TryUsePower(power,3,3,true);
                Check(count>0 && used.Result==PuzzleSwapResult.Accepted && used.Removed>=minimum,"efeito de "+power);
                Check(board.PowerCount(power)==count-1 && board.MovesLeft==moves && Stable(board),"consumo de "+power);
                seen.Add(power);
            }
        }
        Check(seen.Count==3,"não exercitou os três poderes conquistáveis");
        Console.WriteLine("Puzzle: seis poderes exercitados.");
        // Objetivos e camadas fixas: a fruta continua sendo removida e contada.
        var reference=new PuzzleBoard(73);
        var fruitTarget=reference.Get(0,0);
        var targets=new System.Collections.Generic.Dictionary<PuzzleFruit,int> {{fruitTarget,1}};
        var goalBoard=new PuzzleBoard(73,targetScore:1,fruitTargets:targets,
            placements:new[]{new PuzzleObstaclePlacement(0,0,PuzzleObstacle.BlocoGelo)});
        Check(!goalBoard.ObjectivesComplete && goalBoard.ObstaclesRemaining==1,"objetivos iniciais");
        var goalHit=goalBoard.TryUsePower(PuzzlePower.MarteloBambu,0,0);
        Check(goalHit.ObstaclesDestroyed==1 && goalBoard.FruitCollected(fruitTarget)>=1 &&
            goalBoard.ObstaclesRemaining==0 && goalBoard.Status==PuzzleStatus.Won,"vitória por objetivos");
        int collectedTotal=0;
        for(int i=0;i<goalBoard.FruitCount;i++) collectedTotal+=goalBoard.FruitCollected((PuzzleFruit)i);
        Check(collectedTotal==goalHit.Removed,"contagem por fruta");
        var obstacles=new PuzzleBoard(101,targetScore:10000000,placements:new[]{
            new PuzzleObstaclePlacement(0,0,PuzzleObstacle.Pedra),
            new PuzzleObstaclePlacement(0,1,PuzzleObstacle.CaixaMadeira),
            new PuzzleObstaclePlacement(1,0,PuzzleObstacle.CercaBambu),
            new PuzzleObstaclePlacement(1,1,PuzzleObstacle.Mel),
            new PuzzleObstaclePlacement(0,2,PuzzleObstacle.Cipo),
            new PuzzleObstaclePlacement(2,0,PuzzleObstacle.BlocoGelo)});
        Check(obstacles.ObstaclesRemaining==6 && obstacles.ObstacleDurability(0,0)==3,"seis obstáculos");
        var first=obstacles.TryUsePower(PuzzlePower.PatadaPanda,1,1);
        Check(first.Result==PuzzleSwapResult.Accepted && obstacles.ObstacleDurability(0,0)==2,"pedra só perde uma vida por poder");
        Check(obstacles.ObstacleAt(0,2)==PuzzleObstacle.None && obstacles.ObstacleAt(2,0)==PuzzleObstacle.None,"cipó e gelo");
        Check(obstacles.ObstacleDurability(0,1)<=1 && obstacles.ObstacleDurability(1,0)<=1 && obstacles.ObstacleDurability(1,1)<=1,"camadas resistentes");
        obstacles.TryUsePower(PuzzlePower.MarteloBambu,0,0);
        Check(obstacles.ObstacleDurability(0,0)==1,"segundo impacto na pedra");
        var remaining=obstacles.ObstaclesRemaining;
        obstacles.TryUsePower(PuzzlePower.FuracaoBambu,0,0);
        Check(obstacles.ObstaclesRemaining==remaining && obstacles.ObstacleDurability(0,0)==1,"furacão preserva camadas");
        Check(obstacles.TryFindMove(out int oa,out int ob,out int oc,out int od),"dica com obstáculos");
        obstacles.TrySwap(oa,ob,oc,od);
        Check(obstacles.ObstacleDurability(0,0)==1,"combinação normal não quebra pedra");
        var impossible=new PuzzleBoard(8,moves:1,targetScore:1,fruitTargets:new System.Collections.Generic.Dictionary<PuzzleFruit,int>{{PuzzleFruit.Maca,100000}});
        Check(impossible.TryFindMove(out int ia,out int ib,out int ic,out int id),"dica objetivo incompleto");
        impossible.TrySwap(ia,ib,ic,id);
        Check(impossible.Status==PuzzleStatus.Lost && impossible.Score>=1 && !impossible.ObjectivesComplete,"pontuação sozinha não vence");
        bool invalid=false;
        try { new PuzzleBoard(1,placements:new[]{new PuzzleObstaclePlacement(0,0,PuzzleObstacle.Mel),new PuzzleObstaclePlacement(0,0,PuzzleObstacle.Cipo)}); }
        catch(ArgumentException){invalid=true;}
        Check(invalid,"obstáculos duplicados");
        invalid=false;
        try { new PuzzleBoard(1,fruitTargets:new System.Collections.Generic.Dictionary<PuzzleFruit,int>{{PuzzleFruit.Pessego,1}}); }
        catch(ArgumentException){invalid=true;}
        Check(invalid,"fruta fora da fase");
        Console.WriteLine("Puzzle: seis obstáculos e objetivos verificados.");
        for(int level=1;level<=PuzzleLevels.Count;level++)
        {
            var config=PuzzleLevels.Get(level);
            var board=config.CreateBoard(1000+level);
            Check(config.Id==level && Stable(board) && board.MovesLeft==config.Moves &&
                board.ObstaclesRemaining==config.Obstacles.Count,"fase "+level);
            Check(board.TryFindMove(out _,out _,out _,out _),"fase sem jogada "+level);
            foreach(var goal in config.Goals) Check(board.FruitTarget(goal.Key)==goal.Value,"meta da fase");
        }
        var campaign=new PuzzleCampaign();
        Check(campaign.Unlocked==1 && !campaign.TryStart(2,1) && !campaign.RecordWin(),"bloqueio inicial");
        Check(campaign.TryStart(1,42) && !campaign.RecordWin(),"não premiar partida aberta");
        var active=campaign.ActiveBoard;
        while(active.Status==PuzzleStatus.Playing)
        {
            Check(active.TryFindMove(out int la,out int lb,out int lc,out int ld),"dica de campanha");
            active.TrySwap(la,lb,lc,ld);
        }
        Check(active.Status==PuzzleStatus.Won && campaign.RecordWin(),"vitória da primeira fase");
        Check(campaign.Unlocked==2 && campaign.Stars(1)>=1 && campaign.BestScore(1)==active.Score,"progresso");
        Check(!campaign.RecordWin() && campaign.TryStart(2,42) && !campaign.TryStart(3,42),"registro único e desbloqueio");
        Console.WriteLine("Puzzle: 100 fases inicializadas; desbloqueio e estrelas verificados.");


        Console.WriteLine("Puzzle: 50 sementes, 500 jogadas e vitória verificados.");
    }
}
