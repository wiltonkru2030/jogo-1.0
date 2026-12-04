using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PandinhaX.Core
{
    // Configuração determinística e imutável de cada fase; balanceamento inicial.
    public sealed class PuzzleLevel
    {
        public int Id { get; }
        public int Size { get; }
        public int FruitCount { get; }
        public int Moves { get; }
        public int TargetScore { get; }
        public int TwoStarScore => TargetScore * 3 / 2;
        public int ThreeStarScore => TargetScore * 2;
        public IReadOnlyDictionary<PuzzleFruit,int> Goals { get; }
        public IReadOnlyList<PuzzleObstaclePlacement> Obstacles { get; }
        public bool Challenge => Id % 10 == 0;
        internal PuzzleLevel(int id, int size, int fruits, int moves, int score,
            Dictionary<PuzzleFruit,int> goals, List<PuzzleObstaclePlacement> obstacles)
        {
            Id=id; Size=size; FruitCount=fruits; Moves=moves; TargetScore=score;
            Goals=new ReadOnlyDictionary<PuzzleFruit,int>(goals);
            Obstacles=obstacles.AsReadOnly();
        }
        public PuzzleBoard CreateBoard(int seed) =>
            new PuzzleBoard(seed,Size,Size,FruitCount,Moves,TargetScore,Goals,Obstacles,boardPowers:true);
        internal int Stars(PuzzleBoard board)
        {
            if(board==null || board.Status!=PuzzleStatus.Won) return 0;
            return board.Score>=ThreeStarScore?3:board.Score>=TwoStarScore?2:1;
        }
    }

    public static class PuzzleLevels
    {
        public const int Count=100;
        public static PuzzleLevel Get(int id)
        {
            if(id<1 || id>Count) throw new ArgumentOutOfRangeException(nameof(id));
            int tier=(id-1)/10;
            int size=id<=5?6:id<=20?7:8;
            int fruits=id<=5?4:id<=25?5:id<=60?6:id<=85?7:8;
            int moves=30-tier+(id%10==0?3:0);
            int score=180+id*12+(id%10==0?80:0);
            var goals=new Dictionary<PuzzleFruit,int>();
            if(id>=3) goals[(PuzzleFruit)((id-3)%fruits)]=5+tier*2;
            if(id>=16) goals[(PuzzleFruit)((id-2)%fruits)]=4+tier;
            var obstacles=new List<PuzzleObstaclePlacement>();
            // Introduz obstáculos de forma gradual, sem pedras múltiplas.
            // Pedra exige três poderes: adiada para fases com combos mais frequentes.
            int amount=id<6?0:Math.Min(10,1+(id-6)/9);
            int[] positions=new int[size*size];
            for(int i=0;i<positions.Length;i++) positions[i]=i;
            // PRNG inteiro estável para posicionamentos, independente da versão de Random.
            uint rng=(uint)id*2654435761u;
            var allowed=new List<PuzzleObstacle>{PuzzleObstacle.BlocoGelo};
            if(id>=12) allowed.Add(PuzzleObstacle.CaixaMadeira);
            if(id>=22) allowed.Add(PuzzleObstacle.Cipo);
            if(id>=32) allowed.Add(PuzzleObstacle.CercaBambu);
            if(id>=42) allowed.Add(PuzzleObstacle.Mel);
            // Pedra permanece disponível no motor, mas fora do catálogo até testar solvabilidade.
            for(int i=0;i<amount;i++)
            {
                rng=unchecked(rng*1664525u+1013904223u);
                int pick=i+(int)(rng%(uint)(positions.Length-i));
                int p=positions[pick]; positions[pick]=positions[i]; positions[i]=p;
                obstacles.Add(new PuzzleObstaclePlacement(p/size,p%size,allowed[(id+i)%allowed.Count]));
            }
            return new PuzzleLevel(id,size,fruits,moves,score,goals,obstacles);
        }
    }

    // A partida fica em memória; resultados e desbloqueio pertencem ao save.
    // A carteira é opcional para testes isolados; primeira vitória rende moedas.
    public sealed class PuzzleCampaign
    {
        private readonly PuzzleProgressState progress;
        private readonly EconomyService economy;
        public int Unlocked => progress.Unlocked;
        public int CompletedCount
        {
            get { int count=0; foreach(int stars in progress.BestStars) if(stars>0) count++; return count; }
        }
        public int TotalStars
        {
            get { int count=0; foreach(int stars in progress.BestStars) count+=stars; return count; }
        }
        public bool CanStart(int id) => id>=1 && id<=Unlocked && id<=PuzzleLevels.Count;
        public PuzzleCampaign() : this(new PuzzleProgressState(), null) {}
        public PuzzleCampaign(PuzzleProgressState progress, EconomyService economy)
        { this.progress = progress ?? throw new ArgumentNullException(nameof(progress)); this.economy = economy; progress.Validate(); }
        public PuzzleLevel ActiveLevel { get; private set; }
        public PuzzleBoard ActiveBoard { get; private set; }
        private bool recorded;
        public int Stars(int id) { PuzzleLevels.Get(id); return progress.BestStars[id-1]; }
        public int BestScore(int id) { PuzzleLevels.Get(id); return progress.BestScores[id-1]; }
        public bool TryStart(int id,int seed)
        {
            if(!CanStart(id) || (ActiveBoard!=null && ActiveBoard.Status==PuzzleStatus.Won && !recorded)) return false;
            ActiveLevel=PuzzleLevels.Get(id);
            ActiveBoard=ActiveLevel.CreateBoard(seed);
            recorded=false;
            return true;
        }
        public bool Recorded => recorded;
        public bool RecordWin()
        {
            if(recorded || ActiveBoard==null || ActiveBoard.Status!=PuzzleStatus.Won) return false;
            int id=ActiveLevel.Id;
            bool first = progress.BestStars[id-1] == 0;
            if (first && economy != null && !economy.Grant(30 + 2 * id, 0)) return false;
            progress.BestStars[id-1]=Math.Max(progress.BestStars[id-1],ActiveLevel.Stars(ActiveBoard));
            progress.BestScores[id-1]=Math.Max(progress.BestScores[id-1],ActiveBoard.Score);
            progress.Unlocked=Math.Min(PuzzleLevels.Count,Math.Max(Unlocked,id+1));
            recorded=true;
            return true;
        }
    }
}
