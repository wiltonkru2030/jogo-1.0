using System;
using System.Collections;
using System.Collections.Generic;
using PandinhaX.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.Infrastructure
{
    [Serializable]
    public sealed class PuzzleCellView
    {
        public Button button;
        public Image fruit, obstacle;
        public Text durability, direction;
    }

    // Partida em memória, campanha persistida. A UI nunca fornece pontuação ou prêmio.
    public sealed class UnityPuzzlePanel : MonoBehaviour
    {
        [SerializeField] private UnitySaveController saves;
        [SerializeField] private UnityOpeningController opening;
        [SerializeField] private GridLayoutGroup grid;
        [SerializeField] private GameObject gameView, mapView;
        [SerializeField] private PuzzleCellView[] cells;
        [SerializeField] private Sprite[] fruits, obstacles, specialSprites;
        [SerializeField] private Button[] powers;
        [SerializeField] private Text[] powerCounts;
        [SerializeField] private Text title, status, goals, feedback, nextText;
        [SerializeField] private Button next, retry;
        private int selected = -1, hintA = -1, hintB = -1, level = 1;
        private PuzzlePower? selectedPower;
        private bool wired;
        private float nextTap;
        private bool swapping;
        private RectTransform movingA, movingB;
        private Vector2 originA, originB;
        private Vector2 lastGridSize;
        private int lastColumns, lastRows;
        private PuzzleCampaign Campaign => saves == null || saves.Session == null ? null : saves.Session.Puzzle;
        private PuzzleBoard Board => Campaign?.ActiveBoard;
        private static readonly string[] FruitNames = {"Maçã","Banana","Uva","Laranja","Pera","Morango","Melancia","Abacaxi","Pêssego"};

        private void OnEnable()
        {
            if (!wired)
            {
                for (int i = 0; i < cells.Length; i++) { int slot = i; cells[i].button.onClick.AddListener(() => Tap(slot));
                    var gesture = cells[i].button as PuzzleFruitButton;
                    if (gesture == null) gesture = cells[i].button.GetComponent<PuzzleFruitButton>();
                    if (gesture != null) gesture.Configure(this, slot); }
                for (int i = 0; i < powers.Length; i++) { int slot = i; powers[i].onClick.AddListener(() => SelectPower(slot)); }
                wired = true;
            }
            if (Campaign == null) return;
            OpenMap();
        }
        private void LateUpdate() { if (IsOpen && !swapping && Board != null) Resize(); }
        private void Resize()
        {
            if (grid == null || Board == null) return;
            int n = Board.Columns;
            var rect = ((RectTransform)grid.transform).rect;
            if (lastGridSize == rect.size && lastColumns == n && lastRows == Board.Rows) return;
            lastGridSize = rect.size; lastColumns = n; lastRows = Board.Rows;
            float size = Mathf.Max(1, Mathf.Min((rect.width - (n-1)*grid.spacing.x)/n,
                (rect.height - (Board.Rows-1)*grid.spacing.y)/Board.Rows));
            grid.constraintCount = n; grid.cellSize = new Vector2(size,size);
        }
        private void ClearSelection() { selected = hintA = hintB = -1; selectedPower = null; }
        private bool ModalOpen => opening != null && opening.Flow.Modal == LobbyModal.Puzzle && opening.Flow.Screen == OpeningScreen.Lobby;
        private bool IsOpen => ModalOpen && (gameView == null || gameView.activeSelf);

        public void OpenMap()
        {
            if (!ModalOpen || swapping || Campaign == null || mapView == null || gameView == null) return;
            ClearSelection();
            gameView.SetActive(false);
            mapView.SetActive(true);
        }

        public void PlayFromMap(int id)
        {
            if (!ModalOpen || swapping || Campaign == null || mapView == null || !mapView.activeSelf || !Campaign.CanStart(id)) return;
            bool pending=Board!=null && Board.Status==PuzzleStatus.Won && !Campaign.Recorded;
            bool resume=Board!=null && Campaign.ActiveLevel.Id==id && Board.Status==PuzzleStatus.Playing;
            mapView.SetActive(false);
            gameView.SetActive(true);
            if(pending || resume)
            {
                level=Campaign.ActiveLevel.Id; ClearSelection(); ResetFruitVisuals();
                if(pending) FinishWin(); else feedback.text="Partida retomada.";
                Refresh(); return;
            }
            StartLevel(id);
        }
        private void StartLevel(int id)
        {
            if (Campaign == null || !Campaign.TryStart(id, Guid.NewGuid().GetHashCode())) return;
            ResetFruitVisuals();
            level = id; ClearSelection(); feedback.text = "Deslize frutas. Toque em um poder ou combine dois poderes vizinhos."; Refresh();
        }
        public void Retry()
        {
            if (swapping || !IsOpen || Board == null || (Board.Status == PuzzleStatus.Won && !Campaign.Recorded)) return;
            StartLevel(level);
        }
        public void NextLevel()
        {
            if (swapping || !IsOpen || Board == null) return;
            if (Board.Status == PuzzleStatus.Won && !Campaign.Recorded) { FinishWin(); Refresh(); return; }
            if (Board.Status == PuzzleStatus.Won && Campaign.Recorded && level < Campaign.Unlocked) StartLevel(level+1);
        }
        public void Hint()
        {
            if (swapping || !IsOpen || Board == null || Board.Status != PuzzleStatus.Playing) return;
            ClearSelection();
            if (Board.TryFindMove(out int ar,out int ac,out int br,out int bc))
            { hintA=ar*Board.Columns+ac; hintB=br*Board.Columns+bc; feedback.text="Troque as duas frutas destacadas."; }
            Refresh();
        }
        private void SelectPower(int index)
        {
            if (swapping || !IsOpen || Board == null || Board.Status != PuzzleStatus.Playing) return;
            var power=(PuzzlePower)index;
            if (Board.PowerCount(power)<=0) return;
            ClearSelection(); selectedPower=power;
            if (power==PuzzlePower.FuracaoBambu) Resolve(Board.TryUsePower(power,0,0));
            else { feedback.text="Escolha a fruta alvo."; Refresh(); }
        }
        private void Tap(int index)
        {
            if (swapping || !IsOpen || Board == null || Board.Status != PuzzleStatus.Playing || index>=Board.Rows*Board.Columns || Time.unscaledTime<nextTap) return;
            nextTap=Time.unscaledTime+.08f;
            int r=index/Board.Columns,c=index%Board.Columns;
            hintA=hintB=-1;
            if (selectedPower.HasValue) { var p=selectedPower.Value; ClearSelection(); Resolve(Board.TryUsePower(p,r,c)); return; }
            if (selected<0 && Board.SpecialAt(r,c)!=PuzzleSpecial.None) { ClearSelection(); Resolve(Board.TryActivateSpecial(r,c)); return; }
            if (selected==index) { selected=-1; Refresh(); return; }
            if (selected<0 || Math.Abs(selected/Board.Columns-r)+Math.Abs(selected%Board.Columns-c)!=1)
            { selected=index; Refresh(); return; }
            int old=selected; ClearSelection();
            StartCoroutine(AnimateSwap(old,index));
        }
        public void Swipe(int index, Vector2 from, Vector2 to, Camera camera)
        {
            if (swapping || !IsOpen || Board == null || Board.Status != PuzzleStatus.Playing ||
                index < 0 || index >= Board.Rows*Board.Columns || selectedPower.HasValue) return;
            var rect = (RectTransform)grid.transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,from,camera,out var a) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,to,camera,out var b)) return;
            var delta = b-a;
            if (!PuzzleGesture.TryDestination(index/Board.Columns,index%Board.Columns,Board.Rows,Board.Columns,
                delta.x,delta.y,Mathf.Max(1f,grid.cellSize.x*.25f),out int r,out int c)) return;
            ClearSelection();
            StartCoroutine(AnimateSwap(index,r*Board.Columns+c));
        }

        private IEnumerator AnimateSwap(int a,int b)
        {
            swapping=true;
            movingA=cells[a].fruit.rectTransform; movingB=cells[b].fruit.rectTransform;
            originA=movingA.anchoredPosition; originB=movingB.anchoredPosition;
            Vector3 worldDelta=movingB.position-movingA.position;
            Vector2 offsetA=movingA.parent.InverseTransformVector(worldDelta);
            Vector2 offsetB=movingB.parent.InverseTransformVector(-worldDelta);
            yield return Tween(originA,originA+offsetA,originB,originB+offsetB);
            var board=Board;
            if (board==null || !IsOpen) { ResetSwap(); yield break; }
            var result=board.TrySwap(a/board.Columns,a%board.Columns,b/board.Columns,b%board.Columns);
            if (result.Result!=PuzzleSwapResult.Accepted)
                yield return Tween(originA+offsetA,originA,originB+offsetB,originB);
            ResetSwap();
            Resolve(result);
        }

        private IEnumerator Tween(Vector2 a0,Vector2 a1,Vector2 b0,Vector2 b1)
        {
            float t=0;
            while(t<.12f)
            {
                t+=Time.unscaledDeltaTime;
                float f=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.12f));
                movingA.anchoredPosition=Vector2.Lerp(a0,a1,f);
                movingB.anchoredPosition=Vector2.Lerp(b0,b1,f);
                yield return null;
            }
        }
        private void ResetSwap()
        {
            if(movingA!=null)movingA.anchoredPosition=originA;
            if(movingB!=null)movingB.anchoredPosition=originB;
            movingA=movingB=null;swapping=false;
        }
        private void OnDisable() { StopAllCoroutines(); ResetSwap(); ResetFruitVisuals(); }

        private void Resolve(PuzzleMove move)
        {
            ClearSelection();
            if (move.Result!=PuzzleSwapResult.Accepted)
            {
                feedback.text="Essa troca não forma uma combinação.";
                UnityGameAudio.Play(FeedbackCue.Error);
                Refresh();
                return;
            }
            // Registra a vitória antes de qualquer espera visual: fechar o modal
            // durante a animação não perde o prêmio nem repete a transação.
            if (Board.Status==PuzzleStatus.Won) FinishWin();
            string finalMessage=Board.Status==PuzzleStatus.Won ? feedback.text :
                Board.Status==PuzzleStatus.Lost ? "Fim dos movimentos. Tente novamente!" :
                "+"+move.Points+" pontos"+(move.Shuffled?" · Tabuleiro reorganizado":"");
            if(move.Frames.Count==0) { feedback.text=finalMessage; Refresh(); return; }
            StartCoroutine(AnimateCascades(move, finalMessage));
        }

        private IEnumerator AnimateCascades(PuzzleMove move,string finalMessage)
        {
            swapping=true;
            foreach(var cell in cells) cell.button.interactable=false;
            foreach(var button in powers) button.interactable=false;
            next.interactable=false;retry.interactable=false;
            int step=0;
            foreach(var frame in move.Frames)
            {
                step++;
                for(int r=0;r<frame.Rows;r++)
                    for(int c=0;c<frame.Columns;c++)
                    {
                        var image=cells[r*frame.Columns+c].fruit;
                        SetPiece(cells[r*frame.Columns+c],frame.Before(r,c),frame.SpecialBefore(r,c));
                        image.rectTransform.anchoredPosition=Vector2.zero;
                        image.rectTransform.localScale=Vector3.one;
                        image.color=Color.white;
                    }
                feedback.text=(step>1?"Combo x"+step+" · ":"")+"+"+frame.Points+" pontos";
                UnityGameAudio.Play(FeedbackCue.Play);
                float t=0;
                while(t<.13f)
                {
                    t+=Time.unscaledDeltaTime;
                    float f=Mathf.Clamp01(t/.13f);
                    for(int r=0;r<frame.Rows;r++)
                        for(int c=0;c<frame.Columns;c++)
                            if(frame.Removed(r,c))
                            {
                                var image=cells[r*frame.Columns+c].fruit;
                                image.color=new Color(1,1,1,1-f);
                                image.rectTransform.localScale=Vector3.one*(1+.18f*Mathf.Sin(f*Mathf.PI));
                            }
                    yield return null;
                }
                float pitch=grid.cellSize.y+grid.spacing.y;
                int maxDrop=0;
                for(int r=0;r<frame.Rows;r++)
                    for(int c=0;c<frame.Columns;c++)
                    {
                        var image=cells[r*frame.Columns+c].fruit;
                        int distance=frame.DropDistance(r,c);
                        maxDrop=Mathf.Max(maxDrop,distance);
                        SetPiece(cells[r*frame.Columns+c],frame.After(r,c),frame.SpecialAfter(r,c));
                        image.rectTransform.localScale=Vector3.one;
                        image.color=Color.white;
                        image.rectTransform.anchoredPosition=new Vector2(0,pitch*distance);
                    }
                float duration=Mathf.Min(.42f,.16f+.035f*maxDrop);
                t=0;
                while(t<duration)
                {
                    t+=Time.unscaledDeltaTime;
                    float f=Mathf.Clamp01(t/duration);
                    // Aceleração da gravidade: chega ao destino sem atravessar casas.
                    float remaining=1-f*f;
                    for(int r=0;r<frame.Rows;r++)
                        for(int c=0;c<frame.Columns;c++)
                            cells[r*frame.Columns+c].fruit.rectTransform.anchoredPosition=
                                new Vector2(0,pitch*frame.DropDistance(r,c)*remaining);
                    yield return null;
                }
                ResetFruitVisuals();
            }
            // O snapshot final inclui eventual reorganização por falta de jogadas.
            swapping=false;
            feedback.text=finalMessage;
            Refresh();
        }

        private void ResetFruitVisuals()
        {
            if(cells==null)return;
            foreach(var cell in cells)
            {
                if(cell==null||cell.fruit==null)continue;
                cell.fruit.rectTransform.anchoredPosition=Vector2.zero;
                cell.fruit.rectTransform.localScale=Vector3.one;
                cell.fruit.color=Color.white;
            }
        }

        private void FinishWin()
        {
            if (!Campaign.Recorded && !Campaign.RecordWin())
            { feedback.text="Não foi possível registrar a vitória. Verifique o saldo e tente novamente."; return; }
            bool saved=saves.TrySave();
            feedback.text=saved?"Vitória! Progresso registrado.":saves.LastError;
            UnityGameAudio.Play(saved?FeedbackCue.Reward:FeedbackCue.Error);
        }
        private void SetPiece(PuzzleCellView view,PuzzleFruit fruit,PuzzleSpecial special)
        {
            int index=(int)special-1;
            view.fruit.sprite=index>=0&&specialSprites!=null&&index<specialSprites.Length&&specialSprites[index]!=null?specialSprites[index]:fruits[(int)fruit];
            if(view.direction!=null)view.direction.text=special==PuzzleSpecial.RocketHorizontal?"↔":special==PuzzleSpecial.RocketVertical?"↕":"";
        }

        private void Refresh()
        {
            var b=Board;if(b==null)return;
            Resize();
            title.text="Puzzle de Frutas · Fase "+level+" / "+PuzzleLevels.Count+"  ·  Estrelas "+Campaign.Stars(level)+"/3";
            status.text="Pontos "+b.Score+" / "+b.TargetScore+"  |  Movimentos "+b.MovesLeft+"  |  Recorde "+Campaign.BestScore(level);
            var targets=new List<string>();
            for(int i=0;i<b.FruitCount;i++) if(b.FruitTarget((PuzzleFruit)i)>0)
                targets.Add(FruitNames[i]+" "+b.FruitCollected((PuzzleFruit)i)+"/"+b.FruitTarget((PuzzleFruit)i));
            targets.Add("Obstáculos: "+b.ObstaclesRemaining);
            goals.text=string.Join("  ·  ",targets);
            for(int i=0;i<cells.Length;i++)
            {
                var v=cells[i];bool visible=i<b.Rows*b.Columns;
                v.button.gameObject.SetActive(visible); if(!visible)continue;
                int r=i/b.Columns,c=i%b.Columns;
                SetPiece(v,b.Get(r,c),b.SpecialAt(r,c));
                int obstacle=(int)b.ObstacleAt(r,c);
                v.obstacle.enabled=obstacle>0; if(obstacle>0)v.obstacle.sprite=obstacles[obstacle-1];
                v.durability.text=obstacle>0?b.ObstacleDurability(r,c).ToString():"";
                v.button.targetGraphic.color=i==selected||i==hintA||i==hintB?new Color32(255,201,102,255):Color.white;
                v.button.interactable=b.Status==PuzzleStatus.Playing;
            }
            for(int i=0;i<powers.Length;i++)
            {
                int n=b.PowerCount((PuzzlePower)i);powerCounts[i].text=n.ToString();
                powers[i].interactable=b.Status==PuzzleStatus.Playing&&n>0;
            }
            next.interactable=b.Status==PuzzleStatus.Won&&(!Campaign.Recorded||level<Campaign.Unlocked);
            nextText.text=!Campaign.Recorded&&b.Status==PuzzleStatus.Won?"Registrar vitória":"Próxima fase";
            retry.interactable=b.Status!=PuzzleStatus.Won||Campaign.Recorded;
        }
    }
}
