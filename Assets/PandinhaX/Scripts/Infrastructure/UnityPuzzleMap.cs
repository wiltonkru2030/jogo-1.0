using System;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class PuzzleLevelNode
    {
        public Button button;
        public Text number, stars;
        public Image icon;
    }

    // Vinte nós reutilizados por página. O desbloqueio sempre vem da campanha.
    public sealed class UnityPuzzleMap : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityPuzzlePanel puzzle;
        [SerializeField] private PuzzleLevelNode[] nodes;
        [SerializeField] private Sprite lockedIcon, currentIcon, completedIcon;
        [SerializeField] private Text heading, summary, details, playLabel;
        [SerializeField] private Button previous, next, play;
        private int page, selected;
        private bool wired;
        private const int PageSize=20;
        private PuzzleCampaign Campaign => saves==null||saves.Session==null?null:saves.Session.Puzzle;
        private int PageCount => (PuzzleLevels.Count+PageSize-1)/PageSize;

        private void OnEnable()
        {
            if(!wired)
            {
                for(int i=0;i<nodes.Length;i++)
                { int slot=i; nodes[i].button.onClick.AddListener(()=>Select(page*PageSize+slot+1)); }
                wired=true;
            }
            if(Campaign==null)return;
            selected=Campaign.ActiveLevel==null?Campaign.Unlocked:Campaign.ActiveLevel.Id;
            page=(selected-1)/PageSize;
            Render();
        }
        public void Previous(){if(page>0){page--;selected=0;Render();}}
        public void Next(){if(page+1<PageCount){page++;selected=0;Render();}}
        private void Select(int id)
        {
            if(Campaign==null||!Campaign.CanStart(id))return;
            selected=id;Render();UnityGameAudio.Play(FeedbackCue.Click);
        }
        public void Play()
        {
            if(Campaign==null||!Campaign.CanStart(selected))return;
            puzzle.PlayFromMap(selected);
        }
        private void Render()
        {
            var campaign=Campaign;if(campaign==null)return;
            heading.text="Fases "+(page*PageSize+1)+"–"+Math.Min(PuzzleLevels.Count,(page+1)*PageSize);
            summary.text=campaign.CompletedCount+"/"+PuzzleLevels.Count+" concluídas  •  "+campaign.TotalStars+"/"+(PuzzleLevels.Count*3)+" estrelas";
            previous.interactable=page>0;next.interactable=page+1<PageCount;
            for(int i=0;i<nodes.Length;i++)
            {
                int id=page*PageSize+i+1;
                var node=nodes[i];node.button.gameObject.SetActive(id<=PuzzleLevels.Count);
                if(id>PuzzleLevels.Count)continue;
                int stars=campaign.Stars(id);
                bool unlocked=campaign.CanStart(id);
                node.number.text=id.ToString();
                node.stars.text=unlocked?new string('★',stars)+new string('☆',3-stars):"Bloqueada";
                node.icon.sprite=!unlocked?lockedIcon:stars>0?completedIcon:currentIcon;
                node.button.interactable=unlocked;
                node.button.targetGraphic.color=id==selected?new Color32(255,201,102,255):unlocked?new Color32(244,235,232,255):new Color32(213,219,216,255);
            }
            play.interactable=campaign.CanStart(selected);
            if(!play.interactable){details.text="Escolha uma fase disponível.";playLabel.text="Jogar";return;}
            var level=PuzzleLevels.Get(selected);
            bool same=campaign.ActiveLevel!=null&&campaign.ActiveLevel.Id==selected&&campaign.ActiveBoard!=null&&campaign.ActiveBoard.Status==PuzzleStatus.Playing;
            bool pending=campaign.ActiveBoard!=null&&campaign.ActiveBoard.Status==PuzzleStatus.Won&&!campaign.Recorded;
            bool abandon=campaign.ActiveBoard!=null&&campaign.ActiveBoard.Status==PuzzleStatus.Playing&&!same;
            details.text="Fase "+selected+(level.Challenge?" · Desafio":"")+"  |  Meta: "+level.TargetScore+"  |  Recorde: "+campaign.BestScore(selected)
                +(abandon?"\nIniciar outra fase descarta a partida atual.":"");
            playLabel.text=pending?"Registrar vitória":same?"Continuar":campaign.Stars(selected)>0?"Repetir fase":"Jogar";
        }
    }
}
