using System;
using System.IO;
using System.Text.Json;
using PandinhaX.Core;

internal static class PuzzleIntegrationSmoke
{
    private const long Start=1800000000;
    private sealed class Codec : IGameSaveCodec
    {
        private static readonly JsonSerializerOptions Options=new JsonSerializerOptions{IncludeFields=true};
        public string Encode(GameSave save)=>JsonSerializer.Serialize(save,Options);
        public GameSave Decode(string json)=>JsonSerializer.Deserialize<GameSave>(json,Options);
    }
    private static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    private static void Win(PuzzleCampaign campaign)
    {
        Check(campaign.TryStart(1,42),"Iniciar primeira fase.");
        var b=campaign.ActiveBoard;
        while(b.Status==PuzzleStatus.Playing)
        {
            Check(b.TryFindMove(out int ar,out int ac,out int br,out int bc),"Dica.");
            b.TrySwap(ar,ac,br,bc);
        }
        Check(b.Status==PuzzleStatus.Won,"Vitória.");
    }
    public static void Run()
    {
        var dir=Path.Combine(Path.GetTempPath(),"pandinha-puzzle-"+Guid.NewGuid().ToString("N"));
        try
        {
            var store=new LocalSaveStore(dir,new Codec());
            var s=new GameSession(store,Start);
            Check(s.Tutorial.Step==TutorialStep.Pet,"Primeiro passo.");
            s.Tutorial.ObserveRoom("wardrobe");
            Check(s.Tutorial.Step==TutorialStep.Pet,"Não avançar fora da ordem.");
            Check(s.Pet(Start)&&s.Tutorial.Step==TutorialStep.Kitchen,"Carinho real.");
            foreach(var room in new[]{"kitchen","bathroom","bedroom","wardrobe"})s.Tutorial.ObserveRoom(room);
            Check(s.Progress.TutorialCompleted&&!s.Tutorial.Active,"Conclusão.");
            Check(s.Puzzle.CompletedCount==0&&s.Puzzle.TotalStars==0&&s.Puzzle.CanStart(1)&&!s.Puzzle.CanStart(2)&&!s.Puzzle.CanStart(0)&&!s.Puzzle.CanStart(101),"Mapa inicial.");
            Win(s.Puzzle);
            var pending=s.Puzzle.ActiveBoard;
            Check(!s.Puzzle.TryStart(1,99)&&ReferenceEquals(pending,s.Puzzle.ActiveBoard),"Preservar vitória pendente.");
            int before=s.Progress.Wallet.Coins;
            Check(s.Puzzle.RecordWin()&&s.Puzzle.Unlocked==2&&s.Progress.Wallet.Coins==before+32,"Primeira vitória.");
            Check(!s.Puzzle.RecordWin(),"Duplicação.");
            Check(s.Puzzle.CompletedCount==1&&s.Puzzle.TotalStars==s.Puzzle.Stars(1)&&s.Puzzle.CanStart(2)&&!s.Puzzle.CanStart(3),"Mapa após vitória.");
            s.SaveNow(Start);
            var restored=new GameSession(store,Start);
            Check(!restored.Tutorial.Active&&restored.Puzzle.Unlocked==2&&restored.Puzzle.Stars(1)>0&&restored.Progress.Wallet.Coins==before+32,"Persistência.");
            Check(restored.Puzzle.CompletedCount==1&&restored.Puzzle.TotalStars==s.Puzzle.TotalStars&&restored.Puzzle.BestScore(1)==s.Puzzle.BestScore(1),"Mapa restaurado.");
            Win(restored.Puzzle);
            Check(restored.Puzzle.RecordWin()&&restored.Progress.Wallet.Coins==before+32,"Sem prêmio repetido.");
            Check(restored.Puzzle.CompletedCount==1&&restored.Puzzle.TotalStars>=s.Puzzle.TotalStars,"Replay não duplica fases.");
            Check(restored.Puzzle.TryStart(2,42)&&!restored.Puzzle.TryStart(3,42),"Selecionar fase disponível.");
            restored.Tutorial.Restart();
            Check(restored.Tutorial.Active,"Repetir tutorial.");
            restored.Tutorial.Skip();
            Check(restored.Progress.TutorialCompleted,"Pular.");
            var legacy=GameSave.Create(Start);
            legacy.Version=4;legacy.Puzzle=null;legacy.Wallet.Coins=77;
            legacy.Validate();
            Check(legacy.Version==GameSave.CurrentVersion&&legacy.Puzzle.Unlocked==1&&legacy.Wallet.Coins==77,"Migração v4.");
        }
        finally {if(Directory.Exists(dir))Directory.Delete(dir,true);}
        Console.WriteLine("Pandinha X: integração puzzle e tutorial concluída.");
    }
}
