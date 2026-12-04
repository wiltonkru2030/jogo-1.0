using System;
using System.Reflection;
using PandinhaX.Core;

internal static class PuzzleSpecialSmoke
{
    private static void Check(bool ok,string message){if(!ok)throw new Exception("Especiais: "+message);}
    // Fixtures somente no teste. Nenhuma API de produção permite inserir peças.
    private static T Field<T>(PuzzleBoard b,string name)=>
        (T)typeof(PuzzleBoard).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(b);
    private static PuzzleBoard Fixture()
    {
        var b=new PuzzleBoard(42,6,6,6,20,10000000,boardPowers:true);
        var cells=Field<int[,]>(b,"cells");
        for(int r=0;r<6;r++)for(int c=0;c<6;c++)cells[r,c]=(r+c)%6;
        return b;
    }
    private static void Create(PuzzleSpecial expected)
    {
        var b=Fixture();var a=Field<int[,]>(b,"cells");
        if(expected==PuzzleSpecial.Coconut)
        {
            a[2,1]=a[2,3]=a[3,2]=a[4,2]=a[1,2]=0;
            a[2,4]=1;
        }
        else
        {
            a[2,0]=a[2,1]=a[2,3]=a[1,2]=0;
            a[2,4]=expected==PuzzleSpecial.Rainbow?0:1;
        }
        int ar=1,ac=2,br=2,bc=2;
        if(expected==PuzzleSpecial.RocketVertical)
        {
            for(int r=0;r<6;r++)for(int c=r+1;c<6;c++){int v=a[r,c];a[r,c]=a[c,r];a[c,r]=v;}
            ar=2;ac=1;
        }
        var move=b.TrySwap(ar,ac,br,bc);
        Check(move.Result==PuzzleSwapResult.Accepted&&b.MovesLeft==19,"troca "+expected);
        var f=move.Frames[0];
        Check(f.CreatedSpecial==expected&&f.CreatedAt>=0&&!f.Removed(f.CreatedAt/6,f.CreatedAt%6),"criação "+expected);
        int count=0,rr=-1,cc=-1;
        for(int r=0;r<6;r++)for(int c=0;c<6;c++)if(b.SpecialAt(r,c)==expected){count++;rr=r;cc=c;}
        Check(count==1,"preservação após gravidade "+expected);
        Check(b.PowerCount(PuzzlePower.FogueteBambu)==0&&b.PowerCount(PuzzlePower.CocoExplosivo)==0&&b.PowerCount(PuzzlePower.FrutaArcoIris)==0,"sem carga duplicada");
        var activation=b.TryActivateSpecial(rr,cc);
        Check(activation.Result==PuzzleSwapResult.Accepted&&b.MovesLeft==18,"ativação "+expected);
        Check(activation.Frames[0].SpecialBefore(rr,cc)==expected&&activation.Frames[0].Removed(rr,cc),"consumo "+expected);
    }
    public static void Run()
    {
        var kinds=new[]{PuzzleSpecial.RocketHorizontal,PuzzleSpecial.RocketVertical,PuzzleSpecial.Coconut,PuzzleSpecial.Rainbow};
        foreach(var kind in kinds)Create(kind);
        foreach(var first in kinds)foreach(var second in kinds)
        {
            var b=Fixture();var special=Field<PuzzleSpecial[,]>(b,"specials");
            special[2,2]=first;special[2,3]=second;
            var move=b.TrySwap(2,2,2,3);
            Check(move.Result==PuzzleSwapResult.Accepted&&b.MovesLeft==19,"combo "+first+" + "+second);
            var frame=move.Frames[0];
            Check(frame.Removed(2,2)&&frame.Removed(2,3)&&frame.RemovedCount<=36,"consumo sem duplicação");
            if(first==PuzzleSpecial.Rainbow&&second==PuzzleSpecial.Rainbow)Check(frame.RemovedCount==36,"limpeza total");
        }
        var chain=Fixture();var s=Field<PuzzleSpecial[,]>(chain,"specials");
        s[2,2]=PuzzleSpecial.RocketHorizontal;s[2,4]=PuzzleSpecial.RocketVertical;
        var hit=chain.TryActivateSpecial(2,2).Frames[0];
        Check(hit.RemovedCount==11&&hit.Removed(0,4)&&hit.Removed(2,0),"cadeia linha/coluna");
        var rainbow=Fixture();Field<PuzzleSpecial[,]>(rainbow,"specials")[2,2]=PuzzleSpecial.Rainbow;
        var colored=rainbow.TrySwap(2,2,2,3).Frames[0];
        for(int r=0;r<6;r++)for(int c=0;c<6;c++)
            if(colored.SpecialBefore(r,c)==PuzzleSpecial.None)
                Check(colored.Removed(r,c)==(colored.Before(r,c)==PuzzleFruit.Morango),"arco-íris usa cor vizinha");
        var shuffle=Fixture();Field<PuzzleSpecial[,]>(shuffle,"specials")[2,2]=PuzzleSpecial.Coconut;
        shuffle.TryUsePower(PuzzlePower.FuracaoBambu,0,0);
        int retained=0;for(int r=0;r<6;r++)for(int c=0;c<6;c++)if(shuffle.SpecialAt(r,c)==PuzzleSpecial.Coconut)retained++;
        Check(retained==1,"furacão preserva especial");
        Console.WriteLine("Puzzle: quatro especiais, 16 pares, reação em cadeia e cor alvo verificados.");
    }
}
