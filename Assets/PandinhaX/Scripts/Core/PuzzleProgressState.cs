using System;

namespace PandinhaX.Core
{
    [Serializable]
    public sealed class PuzzleProgressState
    {
        public int[] BestStars = new int[PuzzleLevels.Count];
        public int[] BestScores = new int[PuzzleLevels.Count];
        public int Unlocked = 1;

        public void Validate()
        {
            if (BestStars == null || BestScores == null || BestStars.Length != PuzzleLevels.Count ||
                BestScores.Length != PuzzleLevels.Count || Unlocked < 1 || Unlocked > PuzzleLevels.Count)
                throw new SaveDataException("Campanha de puzzle inválida.");
            for (int i = 0; i < PuzzleLevels.Count; i++)
            {
                if (BestStars[i] < 0 || BestStars[i] > 3 || BestScores[i] < 0 ||
                    (BestStars[i] == 0 && BestScores[i] != 0) ||
                    (BestStars[i] > 0 && BestScores[i] < PuzzleLevels.Get(i + 1).TargetScore) ||
                    (i + 1 < Unlocked && BestStars[i] == 0) ||
                    (i + 1 > Unlocked && BestStars[i] != 0))
                    throw new SaveDataException("Resultado de fase inválido.");
            }
        }
    }
}
