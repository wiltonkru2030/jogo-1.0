using PandinhaX.Core;
using PandinhaX.Infrastructure;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.EditorTools
{
    public static partial class PandinhaSceneBuilder
    {
        private static UnityTutorialGuide BuildTutorial(GameObject controllers, Transform controls, UnitySaveController saves, UnityOpeningController opening)
        {
            var guide=controllers.AddComponent<UnityTutorialGuide>();
            var banner=Box(controls,"Tutorial",.23f,.785f,.77f,.855f);
            AddColor(banner,Cream);
            var label=Label(banner.transform,"Instruction","",.015f,.04f,.80f,.96f,25,Dark);
            MakeButton(banner.transform,"Skip","Pular",.82f,.10f,.985f,.90f,guide.Skip);
            Bind(guide,"saves",saves,"opening",opening,"banner",banner,"instruction",label);
            banner.SetActive(false);
            return guide;
        }

        private static GameObject BuildPuzzle(Transform parent,UnitySaveController saves,UnityOpeningController opening,UnityLobbyModalController modals)
        {
            const string p="Puzzle/Icons/";
            // Frutas que já existem no catálogo alimentar são reaproveitadas.
            string[] paths={"Food/maca","Food/banana","Food/uva",p+"laranja",p+"pera","Food/morango","Food/melancia",p+"abacaxi",p+"pessego"};
            string[] obstaclePaths={"caixa_madeira","bloco_gelo","cerca_bambu","pedra","cipo","mel"};
            string[] powerPaths={"martelo_bambu","patada_panda","fruta_arco_iris","foguete_bambu","coco_explosivo","furacao_bambu"};
            var fruits=new Sprite[9];var obstacles=new Sprite[6];
            var specialSprites=new[]{Import(Art+p+"foguete_bambu.png",true),Import(Art+p+"foguete_bambu.png",true),Import(Art+p+"coco_explosivo.png",true),Import(Art+p+"fruta_arco_iris.png",true)};
            for(int i=0;i<fruits.Length;i++)fruits[i]=Import(Art+paths[i]+".png",true);
            for(int i=0;i<obstacles.Length;i++)obstacles[i]=Import(Art+p+obstaclePaths[i]+".png",true);
            Transform b;
            var panel=ModalCard(parent,"Puzzle",out b);
            var controller=panel.AddComponent<UnityPuzzlePanel>();
            var title=Label(b,"Title","Puzzle de Frutas",.025f,.90f,.62f,.99f,40,Dark);
            MakeButton(b,"Map","Fases",.64f,.91f,.80f,.985f,controller.OpenMap);
            MakeButton(b,"Exit","Voltar",.82f,.91f,.975f,.985f,modals.Close);
            var status=Label(b,"Status","",.025f,.82f,.70f,.90f,28,Dark);
            var goals=Label(b,"Goals","",.025f,.74f,.70f,.82f,25,Dark);
            var gridGo=Box(b,"Board",.025f,.13f,.70f,.73f);
            gridGo.AddComponent<RectMask2D>();
            var grid=gridGo.AddComponent<GridLayoutGroup>();
            grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=8;
            grid.spacing=new Vector2(4,4);grid.childAlignment=TextAnchor.MiddleCenter;
            var cells=new PuzzleCellView[64];
            for(int i=0;i<64;i++)
            {
                var cell=Box(gridGo.transform,"Cell "+i,0,0,1,1);
                var bg=AddColor(cell,Color.white);bg.raycastTarget=true;
                var btn=cell.AddComponent<PuzzleFruitButton>();btn.targetGraphic=bg;btn.transition=Selectable.Transition.None;
                var fruit=ImageAt(cell.transform,"Fruit",null,.05f,.05f,.95f,.95f);
                var obstacle=ImageAt(cell.transform,"Obstacle",null,.52f,.0f,1f,.48f);
                var hp=Label(cell.transform,"Durability","",.60f,.0f,1f,.36f,23,Dark);
                var direction=Label(cell.transform,"Rocket direction","",.02f,.66f,.40f,.98f,24,Dark);
                cells[i]=new PuzzleCellView{button=btn,fruit=fruit,obstacle=obstacle,durability=hp,direction=direction};
            }
            Label(b,"Powers","Ajudas",.73f,.80f,.97f,.89f,30,Dark);
            var powers=new Button[6];var counts=new Text[6];
            for(int i=0;i<6;i++)
            {
                int helperRow=i==0?0:i==1?1:2;
                float x=.755f;float y=.63f-helperRow*.15f;
                var button=MakeButton(b,"Power "+i,"",x,y,x+.19f,y+.14f,null);
                ImageAt(button.transform,"Icon",Import(Art+p+powerPaths[i]+".png",true),.05f,.20f,.95f,.97f);
                counts[i]=Label(button.transform,"Count","0",.02f,0,.98f,.27f,22,Dark);
                powers[i]=button;
                // Especiais de combinação aparecem na própria grade, não como cargas laterais.
                if(i==2||i==3||i==4)button.gameObject.SetActive(false);
            }
            MakeButton(b,"Hint","Dica",.73f,.17f,.97f,.25f,controller.Hint);
            var retry=MakeButton(b,"Retry","Reiniciar",.73f,.08f,.97f,.16f,controller.Retry);
            var next=MakeButton(b,"Next","Próxima fase",.73f,.005f,.97f,.075f,controller.NextLevel);
            var feedback=Label(b,"Feedback","",.025f,.02f,.70f,.12f,26,Dark);
            var map=BuildPuzzleMap(panel.transform,saves,controller,modals);
            Bind(controller,"gameView",b.gameObject,"mapView",map,"saves",saves,"opening",opening,"grid",grid,"title",title,"status",status,"goals",goals,"feedback",feedback,"next",next,"nextText",next.GetComponentInChildren<Text>(),"retry",retry);
            var so=new SerializedObject(controller);
            var list=so.FindProperty("cells");list.arraySize=cells.Length;
            for(int i=0;i<cells.Length;i++)
            {
                var el=list.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("button").objectReferenceValue=cells[i].button;
                el.FindPropertyRelative("fruit").objectReferenceValue=cells[i].fruit;
                el.FindPropertyRelative("obstacle").objectReferenceValue=cells[i].obstacle;
                el.FindPropertyRelative("durability").objectReferenceValue=cells[i].durability;
                el.FindPropertyRelative("direction").objectReferenceValue=cells[i].direction;
            }
            SetArray(so,"specialSprites",specialSprites);SetArray(so,"fruits",fruits);SetArray(so,"obstacles",obstacles);SetArray(so,"powers",powers);SetArray(so,"powerCounts",counts);
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return panel;
        }
        private static void SetArray(SerializedObject so,string field,UnityEngine.Object[] values)
        {
            var list=so.FindProperty(field);list.arraySize=values.Length;
            for(int i=0;i<values.Length;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=values[i];
        }
    }
}
