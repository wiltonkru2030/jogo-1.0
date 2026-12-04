using PandinhaX.Core;
using PandinhaX.Infrastructure;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.EditorTools
{
    public static partial class PandinhaSceneBuilder
    {
        private static GameObject BuildPuzzleMap(Transform parent,UnitySaveController saves,UnityPuzzlePanel puzzle,UnityLobbyModalController modals)
        {
            const string icons="Puzzle/Icons/";
            var root=Box(parent,"Campaign map",.12f,.07f,.88f,.93f);
            AddColor(root,Cream);
            var b=root.transform;
            var controller=root.AddComponent<UnityPuzzleMap>();
            Label(b,"Title","Jardim das frutas",.025f,.89f,.62f,.99f,45,Dark);
            MakeButton(b,"Close","Voltar ao Panda",.72f,.90f,.975f,.985f,modals.Close);
            var summary=Label(b,"Summary","",.025f,.81f,.975f,.89f,28,Dark);
            var heading=Label(b,"Page heading","",.30f,.73f,.70f,.81f,28,Dark);
            var prev=MakeButton(b,"Previous","‹",.045f,.735f,.23f,.805f,controller.Previous);
            var next=MakeButton(b,"Next","›",.77f,.735f,.955f,.805f,controller.Next);
            var nodes=new PuzzleLevelNode[20];
            // Trilha serpenteante: cinco colunas por quatro linhas.
            for(int i=0;i<nodes.Length;i++)
            {
                int row=i/5,col=i%5;
                if(row%2==1)col=4-col;
                float x=.035f+col*.19f;
                float y=.585f-row*.135f;
                var button=MakeButton(b,"Level "+i,"",x,y,x+.17f,y+.12f,null);
                var number=Label(button.transform,"Number","",.40f,.38f,.97f,.97f,30,Dark);
                var icon=ImageAt(button.transform,"State",null,.035f,.35f,.37f,.98f);
                var stars=Label(button.transform,"Stars","",.02f,.03f,.98f,.36f,20,Dark);
                nodes[i]=new PuzzleLevelNode{button=button,number=number,stars=stars,icon=icon};
            }
            var details=Label(b,"Details","",.035f,.04f,.69f,.16f,25,Dark);
            var play=MakeButton(b,"Play","Jogar",.71f,.045f,.965f,.15f,controller.Play);
            Bind(controller,"saves",saves,"puzzle",puzzle,"heading",heading,"summary",summary,"details",details,
                "previous",prev,"next",next,"play",play,"playLabel",play.GetComponentInChildren<Text>(),
                "lockedIcon",Import(Art+icons+"nivel_bloqueado.png",true),
                "currentIcon",Import(Art+icons+"nivel_atual.png",true),
                "completedIcon",Import(Art+icons+"concluido.png",true));
            var so=new SerializedObject(controller);
            var list=so.FindProperty("nodes");list.arraySize=nodes.Length;
            for(int i=0;i<nodes.Length;i++)
            {
                var item=list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("button").objectReferenceValue=nodes[i].button;
                item.FindPropertyRelative("number").objectReferenceValue=nodes[i].number;
                item.FindPropertyRelative("stars").objectReferenceValue=nodes[i].stars;
                item.FindPropertyRelative("icon").objectReferenceValue=nodes[i].icon;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            root.SetActive(false);
            return root;
        }
    }
}
