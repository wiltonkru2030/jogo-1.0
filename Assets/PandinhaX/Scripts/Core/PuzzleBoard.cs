using System;
using System.Collections.Generic;

namespace PandinhaX.Core
{
    // IDs estáveis: as primeiras seis frutas são usadas na dificuldade inicial.
    public enum PuzzleFruit { Maca, Banana, Uva, Laranja, Pera, Morango, Melancia, Abacaxi, Pessego }
    public enum PuzzleStatus { Playing, Won, Lost }
    public enum PuzzleSwapResult { Accepted, InvalidPosition, NotAdjacent, NoMatch, Finished, InvalidPower, NoPower }
    public enum PuzzlePower { MarteloBambu, PatadaPanda, FrutaArcoIris, FogueteBambu, CocoExplosivo, FuracaoBambu }

    public enum PuzzleSpecial { None, RocketHorizontal, RocketVertical, Coconut, Rainbow }

    public enum PuzzleObstacle { None, CaixaMadeira, BlocoGelo, CercaBambu, Pedra, Cipo, Mel }

    public sealed class PuzzleObstaclePlacement
    {
        public int Row { get; }
        public int Column { get; }
        public PuzzleObstacle Kind { get; }
        public PuzzleObstaclePlacement(int row, int column, PuzzleObstacle kind)
        { Row=row; Column=column; Kind=kind; }
    }

    // Registro somente de leitura para reproduzir exatamente a resolução do motor.
    public sealed class PuzzleCascade
    {
        private readonly PuzzleFruit[,] before, after;
        private readonly int[,] distances;
        private readonly PuzzleSpecial[,] specialsBefore, specialsAfter;
        public int CreatedAt { get; }
        public PuzzleSpecial CreatedSpecial { get; }
        private readonly HashSet<int> removed;
        public int Rows => before.GetLength(0);
        public int Columns => before.GetLength(1);
        public int RemovedCount => removed.Count;
        public int Points { get; }
        internal PuzzleCascade(PuzzleFruit[,] before, PuzzleFruit[,] after, int[,] distances, HashSet<int> removed, int points, PuzzleSpecial[,] specialsBefore, PuzzleSpecial[,] specialsAfter, int createdAt, PuzzleSpecial createdSpecial)
        { this.before=before; this.after=after; this.distances=distances; this.removed=new HashSet<int>(removed); Points=points; this.specialsBefore=specialsBefore; this.specialsAfter=specialsAfter; CreatedAt=createdAt; CreatedSpecial=createdSpecial; }
        public PuzzleSpecial SpecialBefore(int row,int column)=>specialsBefore[row,column];
        public PuzzleSpecial SpecialAfter(int row,int column)=>specialsAfter[row,column];
        public PuzzleFruit Before(int row,int column) => before[row,column];
        public PuzzleFruit After(int row,int column) => after[row,column];
        public bool Removed(int row,int column) => removed.Contains(row*Columns+column);
        // Distância em casas desde a posição anterior, inclusive frutas novas acima do topo.
        public int DropDistance(int row,int column) => distances[row,column];
    }

    public sealed class PuzzleMove
    {
        public PuzzleSwapResult Result { get; }
        public int Removed { get; }
        public int Cascades { get; }
        public int Points { get; }
        public bool Shuffled { get; }
        public PuzzlePower? EarnedPower { get; }
        public int ObstaclesDestroyed { get; }
        public IReadOnlyList<PuzzleCascade> Frames { get; }
        internal PuzzleMove(PuzzleSwapResult result, int removed = 0, int cascades = 0,
            int points = 0, bool shuffled = false, PuzzlePower? earnedPower = null, int obstaclesDestroyed = 0, List<PuzzleCascade> frames = null)
        { Result = result; Removed = removed; Cascades = cascades; Points = points; Shuffled = shuffled; EarnedPower = earnedPower; ObstaclesDestroyed = obstaclesDestroyed; Frames = (frames ?? new List<PuzzleCascade>()).AsReadOnly(); }
    }

    // Motor match-3 independente do Unity e da carteira. Coordenadas: linha 0 no topo.
    // O tabuleiro nunca é entregue por referência; a UI só solicita jogadas.
    public sealed class PuzzleBoard
    {
        private readonly int[,] cells;
        private readonly PuzzleSpecial[,] specials;
        private readonly bool boardPowers;
        private readonly Random random;
        // Camadas fixas sobre as casas; não ocupam vagas nem impedem gravidade.
        private readonly PuzzleObstacle[,] obstacles;
        private readonly int[,] durability;
        private readonly int[] fruitGoals = new int[9];
        private readonly int[] collected = new int[9];
        public int ObstaclesRemaining { get; private set; }
        // Estoque temporário da partida; não debita a carteira compartilhada.
        private readonly int[] powers = new int[6];
        private const int MaxPower = 99;
        public int Rows { get; }
        public int Columns { get; }
        public int FruitCount { get; }
        public int MovesLeft { get; private set; }
        public int TargetScore { get; }
        public int Score { get; private set; }
        public PuzzleStatus Status { get; private set; }

        public PuzzleBoard(int seed, int rows = 8, int columns = 8, int fruitCount = 6,
            int moves = 25, int targetScore = 1500,
            IReadOnlyDictionary<PuzzleFruit,int> fruitTargets = null,
            IEnumerable<PuzzleObstaclePlacement> placements = null, bool boardPowers = false)
        {
            if (rows < 4 || rows > 12 || columns < 4 || columns > 12 ||
                fruitCount < 4 || fruitCount > 9 || moves < 1 || moves > 1000 ||
                targetScore < 1 || targetScore > 10000000)
                throw new ArgumentOutOfRangeException("Configuração de puzzle inválida.");
            Rows = rows; Columns = columns; FruitCount = fruitCount;
            MovesLeft = moves; TargetScore = targetScore;
            random = new Random(seed);
            cells = new int[rows, columns];
            specials = new PuzzleSpecial[rows,columns];
            this.boardPowers=boardPowers;
            obstacles = new PuzzleObstacle[rows, columns];
            durability = new int[rows, columns];
            if (fruitTargets != null)
                foreach (var goal in fruitTargets)
                {
                    int i = (int)goal.Key;
                    if (i < 0 || i >= FruitCount || goal.Value < 1 || goal.Value > 100000)
                        throw new ArgumentOutOfRangeException(nameof(fruitTargets));
                    fruitGoals[i] = goal.Value;
                }
            if (placements != null)
                foreach (var p in placements)
                {
                    if (p == null || !Inside(p.Row,p.Column) || (int)p.Kind <= (int)PuzzleObstacle.None ||
                        (int)p.Kind > (int)PuzzleObstacle.Mel || obstacles[p.Row,p.Column] != PuzzleObstacle.None)
                        throw new ArgumentException("Posicionamento de obstáculo inválido ou duplicado.", nameof(placements));
                    obstacles[p.Row,p.Column] = p.Kind;
                    durability[p.Row,p.Column] = InitialDurability(p.Kind);
                    ObstaclesRemaining++;
                }
            // Cargas de demonstração para validar os poderes manuais; balanceamento provisório.
            powers[(int)PuzzlePower.MarteloBambu] = 1;
            powers[(int)PuzzlePower.PatadaPanda] = 1;
            powers[(int)PuzzlePower.FuracaoBambu] = 1;
            Generate();
        }

        public PuzzleFruit Get(int row, int column)
        {
            if (!Inside(row, column)) throw new ArgumentOutOfRangeException();
            return (PuzzleFruit)cells[row, column];
        }

        public PuzzleSpecial SpecialAt(int row,int column)
        { if(!Inside(row,column))throw new ArgumentOutOfRangeException(); return specials[row,column]; }

        private PuzzleSpecial[,] SpecialSnapshot() => (PuzzleSpecial[,])specials.Clone();

        public PuzzleFruit[,] Snapshot()
        {
            var copy = new PuzzleFruit[Rows, Columns];
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++) copy[r, c] = (PuzzleFruit)cells[r, c];
            return copy;
        }

        public int PowerCount(PuzzlePower power)
        {
            int i = (int)power;
            if (i < 0 || i >= powers.Length) throw new ArgumentOutOfRangeException(nameof(power));
            return powers[i];
        }

        public int FruitTarget(PuzzleFruit fruit) => fruitGoals[FruitIndex(fruit)];
        public int FruitCollected(PuzzleFruit fruit) => collected[FruitIndex(fruit)];
        private int FruitIndex(PuzzleFruit fruit)
        {
            int i=(int)fruit;
            if(i<0 || i>=FruitCount) throw new ArgumentOutOfRangeException(nameof(fruit));
            return i;
        }

        public PuzzleObstacle ObstacleAt(int row,int column)
        {
            if(!Inside(row,column)) throw new ArgumentOutOfRangeException();
            return obstacles[row,column];
        }

        public int ObstacleDurability(int row,int column)
        {
            if(!Inside(row,column)) throw new ArgumentOutOfRangeException();
            return durability[row,column];
        }

        private static int InitialDurability(PuzzleObstacle kind)
        {
            switch(kind)
            {
                case PuzzleObstacle.CaixaMadeira:
                case PuzzleObstacle.CercaBambu:
                case PuzzleObstacle.Mel: return 2;
                case PuzzleObstacle.Pedra: return 3;
                default: return 1;
            }
        }

        public bool ObjectivesComplete
        {
            get
            {
                if(Score<TargetScore || ObstaclesRemaining!=0) return false;
                for(int i=0;i<FruitCount;i++)
                    if(collected[i]<fruitGoals[i]) return false;
                return true;
            }
        }

        // Uma camada recebe no máximo um dano por etapa de resolução.
        // Madeira/bambu também recebem dano por vizinhança ortogonal.
        // Pedra só recebe dano por efeito direto de poder, não por cascata.
        private int DamageObstacles(HashSet<int> removed, bool directPower)
        {
            int destroyed=0;
            for(int r=0;r<Rows;r++)
                for(int c=0;c<Columns;c++)
                {
                    var kind=obstacles[r,c];
                    if(kind==PuzzleObstacle.None) continue;
                    bool hit=removed.Contains(r*Columns+c);
                    if(!hit && (kind==PuzzleObstacle.CaixaMadeira || kind==PuzzleObstacle.CercaBambu))
                    {
                        hit=(r>0 && removed.Contains((r-1)*Columns+c))
                            || (r+1<Rows && removed.Contains((r+1)*Columns+c))
                            || (c>0 && removed.Contains(r*Columns+c-1))
                            || (c+1<Columns && removed.Contains(r*Columns+c+1));
                    }
                    if(!hit || (kind==PuzzleObstacle.Pedra && !directPower)) continue;
                    if(--durability[r,c]==0)
                    {
                        obstacles[r,c]=PuzzleObstacle.None;
                        ObstaclesRemaining--;
                        destroyed++;
                    }
                }
            return destroyed;
        }

        private bool Inside(int r, int c) => r >= 0 && r < Rows && c >= 0 && c < Columns;
        private void Swap(int ar, int ac, int br, int bc)
        {
            int v = cells[ar, ac]; cells[ar, ac] = cells[br, bc]; cells[br, bc] = v;
            var s=specials[ar,ac]; specials[ar,ac]=specials[br,bc]; specials[br,bc]=s;
        }

        private int MatchValue(int r,int c) => specials[r,c]==PuzzleSpecial.None?cells[r,c]:-1;

        private HashSet<int> Matches()
        {
            var result = new HashSet<int>();
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns;)
                {
                    int end = c + 1;
                    while (end < Columns && MatchValue(r,end) == MatchValue(r,c)) end++;
                    if (MatchValue(r,c) >= 0 && end - c >= 3)
                        for (int i = c; i < end; i++) result.Add(r * Columns + i);
                    c = end;
                }
            for (int c = 0; c < Columns; c++)
                for (int r = 0; r < Rows;)
                {
                    int end = r + 1;
                    while (end < Rows && MatchValue(end,c) == MatchValue(r,c)) end++;
                    if (MatchValue(r,c) >= 0 && end - r >= 3)
                        for (int i = r; i < end; i++) result.Add(i * Columns + c);
                    r = end;
                }
            return result;
        }

        private bool MakesMatch(int ar, int ac, int br, int bc)
        {
            if (specials[ar,ac]!=PuzzleSpecial.None || specials[br,bc]!=PuzzleSpecial.None) return true;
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
            Array.Clear(specials,0,specials.Length);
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

        private int[,] DropAndRefill()
        {
            var distances=new int[Rows,Columns];
            for (int c = 0; c < Columns; c++)
            {
                int write = Rows - 1;
                for (int r = Rows - 1; r >= 0; r--)
                    if (cells[r,c] >= 0)
                    {
                        distances[write,c]=write-r;
                        specials[write,c]=specials[r,c];
                        cells[write--,c]=cells[r,c];
                    }
                int missing=write+1;
                while (write >= 0)
                {
                    distances[write,c]=missing;
                    specials[write,c]=PuzzleSpecial.None;
                    cells[write--,c]=random.Next(FruitCount);
                }
            }
            return distances;
        }

        // Premia uma carga por troca: 5 em linha > cruzamento L/T > 4 em linha.
        // Cascatas aumentam a pontuação, mas não geram cargas adicionais.
        private PuzzlePower? DetectPower()
        {
            var horizontal = new HashSet<int>();
            var vertical = new HashSet<int>();
            int longest = 0;
            for (int r=0; r<Rows; r++)
                for (int c=0; c<Columns;)
                {
                    int end=c+1;
                    while(end<Columns && cells[r,end]==cells[r,c]) end++;
                    if(end-c>=3)
                    {
                        longest=Math.Max(longest,end-c);
                        for(int i=c;i<end;i++) horizontal.Add(r*Columns+i);
                    }
                    c=end;
                }
            for (int c=0; c<Columns; c++)
                for (int r=0; r<Rows;)
                {
                    int end=r+1;
                    while(end<Rows && cells[end,c]==cells[r,c]) end++;
                    if(end-r>=3)
                    {
                        longest=Math.Max(longest,end-r);
                        for(int i=r;i<end;i++) vertical.Add(i*Columns+c);
                    }
                    r=end;
                }
            if(longest>=5) return PuzzlePower.FrutaArcoIris;
            if(horizontal.Overlaps(vertical)) return PuzzlePower.CocoExplosivo;
            if(longest>=4) return PuzzlePower.FogueteBambu;
            return null;
        }

        public PuzzleMove TrySwap(int ar, int ac, int br, int bc)
        {
            if (Status != PuzzleStatus.Playing) return new PuzzleMove(PuzzleSwapResult.Finished);
            if (!Inside(ar,ac) || !Inside(br,bc)) return new PuzzleMove(PuzzleSwapResult.InvalidPosition);
            if (Math.Abs(ar-br)+Math.Abs(ac-bc) != 1) return new PuzzleMove(PuzzleSwapResult.NotAdjacent);
            if (!MakesMatch(ar,ac,br,bc)) return new PuzzleMove(PuzzleSwapResult.NoMatch);
            var sa=specials[ar,ac];var sb=specials[br,bc];
            Swap(ar,ac,br,bc);
            MovesLeft--;
            if(sa!=PuzzleSpecial.None || sb!=PuzzleSpecial.None)
            {
                var targets=new HashSet<int>{ar*Columns+ac,br*Columns+bc};
                if(sa!=PuzzleSpecial.None && sb!=PuzzleSpecial.None)
                    AddCombo(targets,sa,sb,br,bc);
                if(sa==PuzzleSpecial.Rainbow && sb==PuzzleSpecial.None) AddColor(targets,cells[ar,ac]);
                if(sb==PuzzleSpecial.Rainbow && sa==PuzzleSpecial.None) AddColor(targets,cells[br,bc]);
                return Resolve(targets,null,true,skipRainbowAtA:sb==PuzzleSpecial.Rainbow?ar*Columns+ac:-1,skipRainbowAtB:sa==PuzzleSpecial.Rainbow?br*Columns+bc:-1);
            }
            if(boardPowers)
            {
                var matches=Matches();
                int at; PuzzleSpecial special=FindSpecial(br,bc,ar,ac,out at);
                return Resolve(matches,null,false,at,special);
            }
            var earned = DetectPower();
            if (earned.HasValue)
            {
                int i=(int)earned.Value;
                if (powers[i]<MaxPower) powers[i]++;
                else earned=null;
            }
            return Resolve(Matches(), earned);
        }

        // Poderes consomem uma carga, não um movimento. A UI informa apenas alvo e orientação.
        public PuzzleMove TryUsePower(PuzzlePower power, int row, int column, bool vertical = false)
        {
            if (Status != PuzzleStatus.Playing) return new PuzzleMove(PuzzleSwapResult.Finished);
            int index=(int)power;
            if (index<0 || index>=powers.Length) return new PuzzleMove(PuzzleSwapResult.InvalidPower);
            if (power!=PuzzlePower.FuracaoBambu && !Inside(row,column))
                return new PuzzleMove(PuzzleSwapResult.InvalidPosition);
            if (powers[index]==0) return new PuzzleMove(PuzzleSwapResult.NoPower);
            var targets=new HashSet<int>();
            switch(power)
            {
                case PuzzlePower.MarteloBambu: targets.Add(row*Columns+column); break;
                case PuzzlePower.PatadaPanda:
                    for(int r=row-1;r<=row+1;r++)
                        for(int c=column-1;c<=column+1;c++)
                            if(Inside(r,c)) targets.Add(r*Columns+c);
                    break;
                case PuzzlePower.FrutaArcoIris:
                    int fruit=cells[row,column];
                    for(int r=0;r<Rows;r++)
                        for(int c=0;c<Columns;c++)
                            if(cells[r,c]==fruit) targets.Add(r*Columns+c);
                    break;
                case PuzzlePower.FogueteBambu:
                    if(vertical) for(int r=0;r<Rows;r++) targets.Add(r*Columns+column);
                    else for(int c=0;c<Columns;c++) targets.Add(row*Columns+c);
                    break;
                case PuzzlePower.CocoExplosivo:
                    // Explosão em cruz de alcance 2, distinta da patada 3x3.
                    for(int d=-2;d<=2;d++)
                    {
                        if(Inside(row+d,column)) targets.Add((row+d)*Columns+column);
                        if(Inside(row,column+d)) targets.Add(row*Columns+column+d);
                    }
                    break;
                case PuzzlePower.FuracaoBambu:
                    powers[index]--;
                    Shuffle();
                    return new PuzzleMove(PuzzleSwapResult.Accepted, shuffled:true);
            }
            powers[index]--;
            return Resolve(targets, null, true);
        }

        // Escolhe apenas uma peça especial por troca, na casa da fruta movida quando possível.
        private PuzzleSpecial FindSpecial(int br,int bc,int ar,int ac,out int at)
        {
            var runs=new List<(List<int> cells,bool vertical)>();
            for(int r=0;r<Rows;r++)
                for(int c=0;c<Columns;)
                {
                    int end=c+1,v=MatchValue(r,c);
                    while(end<Columns&&MatchValue(r,end)==v)end++;
                    if(v>=0&&end-c>=3){var list=new List<int>();for(int i=c;i<end;i++)list.Add(r*Columns+i);runs.Add((list,false));}
                    c=end;
                }
            for(int c=0;c<Columns;c++)
                for(int r=0;r<Rows;)
                {
                    int end=r+1,v=MatchValue(r,c);
                    while(end<Rows&&MatchValue(end,c)==v)end++;
                    if(v>=0&&end-r>=3){var list=new List<int>();for(int i=r;i<end;i++)list.Add(i*Columns+c);runs.Add((list,true));}
                    r=end;
                }
            int dest=br*Columns+bc,source=ar*Columns+ac;
            foreach(var run in runs)if(run.cells.Count>=5){at=run.cells.Contains(dest)?dest:run.cells.Contains(source)?source:run.cells[2];return PuzzleSpecial.Rainbow;}
            foreach(var h in runs)if(!h.vertical)
                foreach(var v in runs)if(v.vertical)
                    foreach(int i in h.cells)if(v.cells.Contains(i)){at=i;return PuzzleSpecial.Coconut;}
            foreach(var run in runs)if(run.cells.Count>=4)
            {at=run.cells.Contains(dest)?dest:run.cells.Contains(source)?source:run.cells[1];return run.vertical?PuzzleSpecial.RocketVertical:PuzzleSpecial.RocketHorizontal;}
            at=-1;return PuzzleSpecial.None;
        }
        private void AddColor(HashSet<int> set,int color)
        {for(int r=0;r<Rows;r++)for(int c=0;c<Columns;c++)if(specials[r,c]==PuzzleSpecial.None&&cells[r,c]==color)set.Add(r*Columns+c);}
        private int MostCommonColor()
        {
            var counts=new int[FruitCount];for(int r=0;r<Rows;r++)for(int c=0;c<Columns;c++)if(specials[r,c]==PuzzleSpecial.None)counts[cells[r,c]]++;
            int best=0;for(int i=1;i<counts.Length;i++)if(counts[i]>counts[best])best=i;return best;
        }
        private void AddRow(HashSet<int> set,int r){if(r>=0&&r<Rows)for(int c=0;c<Columns;c++)set.Add(r*Columns+c);}
        private void AddColumn(HashSet<int> set,int c){if(c>=0&&c<Columns)for(int r=0;r<Rows;r++)set.Add(r*Columns+c);}
        private void AddSquare(HashSet<int> set,int r,int c,int radius)
        {for(int y=r-radius;y<=r+radius;y++)for(int x=c-radius;x<=c+radius;x++)if(Inside(y,x))set.Add(y*Columns+x);}
        private void AddCombo(HashSet<int> set,PuzzleSpecial a,PuzzleSpecial b,int r,int c)
        {
            if(a==PuzzleSpecial.Rainbow&&b==PuzzleSpecial.Rainbow){for(int i=0;i<Rows*Columns;i++)set.Add(i);return;}
            if(a==PuzzleSpecial.Rainbow||b==PuzzleSpecial.Rainbow)
            {
                int color=MostCommonColor();
                var other=a==PuzzleSpecial.Rainbow?b:a;
                for(int y=0;y<Rows;y++)for(int x=0;x<Columns;x++)
                    if(specials[y,x]==PuzzleSpecial.None&&cells[y,x]==color)
                    {
                        set.Add(y*Columns+x);
                        if(other==PuzzleSpecial.Coconut)AddSquare(set,y,x,1);
                        else if(other==PuzzleSpecial.RocketVertical)AddColumn(set,x);
                        else AddRow(set,y);
                    }
                return;
            }
            if(a==PuzzleSpecial.Coconut&&b==PuzzleSpecial.Coconut){AddSquare(set,r,c,3);return;}
            int radius=a==PuzzleSpecial.Coconut||b==PuzzleSpecial.Coconut?1:0;
            for(int d=-radius;d<=radius;d++){AddRow(set,r+d);AddColumn(set,c+d);}
        }
        private bool ExpandSpecials(HashSet<int> set,int skipRainbowAtA,int skipRainbowAtB)
        {
            var queue=new Queue<int>(set);var triggered=new HashSet<int>();
            while(queue.Count>0)
            {
                int i=queue.Dequeue(),r=i/Columns,c=i%Columns;
                var kind=specials[r,c];if(kind==PuzzleSpecial.None||!triggered.Add(i))continue;
                var added=new HashSet<int>();
                switch(kind)
                {
                    case PuzzleSpecial.RocketHorizontal:AddRow(added,r);break;
                    case PuzzleSpecial.RocketVertical:AddColumn(added,c);break;
                    case PuzzleSpecial.Coconut:AddSquare(added,r,c,1);break;
                    case PuzzleSpecial.Rainbow:if(i!=skipRainbowAtA&&i!=skipRainbowAtB)AddColor(added,MostCommonColor());break;
                }
                foreach(int target in added)if(set.Add(target))queue.Enqueue(target);
            }
            return triggered.Count>0;
        }
        public PuzzleMove TryActivateSpecial(int row,int column)
        {
            if(Status!=PuzzleStatus.Playing)return new PuzzleMove(PuzzleSwapResult.Finished);
            if(!Inside(row,column))return new PuzzleMove(PuzzleSwapResult.InvalidPosition);
            if(specials[row,column]==PuzzleSpecial.None)return new PuzzleMove(PuzzleSwapResult.NoPower);
            MovesLeft--;
            return Resolve(new HashSet<int>{row*Columns+column},null,true);
        }
        private void RegenerateKeepingSpecials()
        {
            var retained=new List<PuzzleSpecial>();
            foreach(var special in specials)if(special!=PuzzleSpecial.None)retained.Add(special);
            Generate();
            for(int i=0;i<retained.Count;i++)specials[i/Columns,i%Columns]=retained[i];
            // Caso nenhum poder exista, Generate já garante jogada normal.
        }

        private void Shuffle()
        {
            var pool=new int[Rows*Columns];
            for(int i=0;i<pool.Length;i++) pool[i]=cells[i/Columns,i%Columns]+FruitCount*(int)specials[i/Columns,i%Columns];
            for(int attempt=0;attempt<128;attempt++)
            {
                for(int i=pool.Length-1;i>0;i--)
                {
                    int j=random.Next(i+1), value=pool[i]; pool[i]=pool[j]; pool[j]=value;
                }
                for(int i=0;i<pool.Length;i++){cells[i/Columns,i%Columns]=pool[i]%FruitCount;specials[i/Columns,i%Columns]=(PuzzleSpecial)(pool[i]/FruitCount);}
                if(Matches().Count==0 && TryFindMove(out _,out _,out _,out _)) return;
            }
            // Se não for possível preservar a distribuição, regenera sem pontuação.
            RegenerateKeepingSpecials();
        }

        private PuzzleMove Resolve(HashSet<int> match, PuzzlePower? earned, bool directPower = false, int createdAt = -1, PuzzleSpecial createdSpecial = PuzzleSpecial.None, int skipRainbowAtA = -1, int skipRainbowAtB = -1)
        {
            int removed=0, cascades=0, points=0, destroyed=0;
            bool shuffled=false;
            var frames=new List<PuzzleCascade>();
            while(match.Count>0 && cascades<100)
            {
                cascades++;
                bool activated=ExpandSpecials(match,cascades==1?skipRainbowAtA:-1,cascades==1?skipRainbowAtB:-1);
                var beforeSpecials=SpecialSnapshot();
                if(cascades==1 && createdAt>=0) match.Remove(createdAt);
                removed+=match.Count;
                int stepPoints=match.Count*10*Math.Min(cascades,5);
                points+=stepPoints;
                var before=Snapshot();
                destroyed+=DamageObstacles(match,activated || (directPower && cascades==1));
                if(cascades==1 && createdAt>=0) specials[createdAt/Columns,createdAt%Columns]=createdSpecial;
                foreach(int i in match)
                {
                    int r=i/Columns,c=i%Columns;
                    if(specials[r,c]==PuzzleSpecial.None) collected[cells[r,c]]++;
                    specials[r,c]=PuzzleSpecial.None;
                    cells[r,c]=-1;
                }
                var distances=DropAndRefill();
                frames.Add(new PuzzleCascade(before,Snapshot(),distances,match,stepPoints,beforeSpecials,SpecialSnapshot(),cascades==1?createdAt:-1,cascades==1?createdSpecial:PuzzleSpecial.None));
                match=Matches();
            }
            Score+=points;
            if(match.Count>0 || !TryFindMove(out _,out _,out _,out _))
            { RegenerateKeepingSpecials(); shuffled=true; }
            if(ObjectivesComplete) Status=PuzzleStatus.Won;
            else if(MovesLeft==0) Status=PuzzleStatus.Lost;
            return new PuzzleMove(PuzzleSwapResult.Accepted,removed,cascades,points,shuffled,earned,destroyed,frames);
        }
    }
}
