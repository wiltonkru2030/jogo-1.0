using System;
using PandinhaX.Core;
using PandinhaX.Infrastructure;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

namespace PandinhaX.EditorTools
{
    public static partial class PandinhaSceneBuilder
    {
        private static GameObject ModalCard(Transform parent, string name, out Transform body)
        {
            var overlay = Panel(parent, name, new Color32(53,48,53,190));
            overlay.GetComponent<Image>().raycastTarget = true;
            var card = Box(overlay.transform, "Content", .12f, .07f, .88f, .93f);
            AddColor(card, Cream);
            body = card.transform;
            return overlay;
        }

        private static GameObject BuildSettings(Transform parent, UnitySaveController saves, UnityLobbyModalController modals)
        {
            Transform b;
            var panel = ModalCard(parent, "Settings", out b);
            var controller = panel.AddComponent<UnitySettingsPanel>();
            Label(b, "Title", "Configurações", .04f, .87f, .75f, .98f, 48, Dark);
            MakeButton(b, "Close", "Fechar", .80f, .89f, .97f, .97f, modals.Close);
            Label(b, "Info", "Preferências locais • áudio e vibração serão aplicados quando os serviços estiverem disponíveis.", .04f,.77f,.96f,.87f, 25, Dark);
            Label(b, "Music", "Música", .04f, .65f, .25f, .75f, 32, Dark);
            var music = PreferenceSlider(b, "Music slider", .28f,.66f,.78f,.74f);
            var mv = Label(b, "Music value", "", .80f,.65f,.96f,.75f,32,Dark);
            Label(b, "Effects", "Efeitos sonoros", .04f,.53f,.25f,.63f,32,Dark);
            var effects = PreferenceSlider(b, "Effects slider", .28f,.54f,.78f,.62f);
            var ev = Label(b, "Effects value", "", .80f,.53f,.96f,.63f,32,Dark);
            var toggleGo = Box(b, "Vibration", .05f,.42f,.12f,.50f);
            var toggleBg = AddColor(toggleGo, Color.white);
            toggleBg.raycastTarget = true;
            var check = AddColor(Box(toggleGo.transform, "Check", .15f,.15f,.85f,.85f), Mint);
            var vibration = toggleGo.AddComponent<Toggle>();
            vibration.targetGraphic = toggleBg; vibration.graphic = check;
            Label(b, "Vibration label", "Vibração", .13f,.42f,.34f,.50f,32,Dark);
            var qv = Label(b, "Quality", "", .40f,.42f,.96f,.50f,30,Dark);
            Label(b,"Quality heading","Qualidade gráfica (preferência)",.04f,.31f,.43f,.40f,28,Dark);
            string[] ids = {"low","medium","high"};
            string[] names = {"Baixa","Média","Alta"};
            for (int i=0;i<3;i++)
            {
                float x=.45f+i*.17f;
                var btn=MakeButton(b,ids[i],names[i],x,.31f,x+.15f,.40f,null);
                UnityEventTools.AddStringPersistentListener(btn.onClick,controller.SetQuality,ids[i]);
            }
            MakeButton(b,"Account","Minha conta",.04f,.18f,.32f,.28f,modals.OpenAccount);
            MakeButton(b,"Help","Como jogar",.36f,.18f,.64f,.28f,modals.OpenHelp);
            MakeButton(b,"Privacy","Privacidade",.68f,.18f,.96f,.28f,modals.OpenPrivacy);
            var feedback = Label(b,"Feedback","",.04f,.025f,.63f,.13f,26,Dark);
            MakeButton(b,"Save","Salvar",.68f,.03f,.96f,.13f,controller.SavePreferences);
            UnityEventTools.AddPersistentListener(music.onValueChanged,controller.MusicChanged);
            UnityEventTools.AddPersistentListener(effects.onValueChanged,controller.EffectsChanged);
            UnityEventTools.AddPersistentListener(vibration.onValueChanged,controller.VibrationChanged);
            Bind(controller,"saves",saves,"music",music,"effects",effects,"vibration",vibration,
                "musicValue",mv,"effectsValue",ev,"qualityValue",qv,"feedback",feedback);
            panel.SetActive(false);
            return panel;
        }

        private static Slider PreferenceSlider(Transform b,string name,float x0,float y0,float x1,float y1)
        {
            var bar=Bar(b,name,x0,y0,x1,y1);
            bar.GetComponent<Image>().raycastTarget=true;
            var handle=AddColor(Box(bar.transform,"Handle",0,.03f,0,.97f),Dark);
            handle.rectTransform.sizeDelta=new Vector2(24,0);
            handle.raycastTarget=true;
            bar.handleRect=handle.rectTransform;
            bar.targetGraphic=handle;
            bar.interactable=true;
            return bar;
        }

        private static GameObject BuildInfoPanel(Transform parent,string name,string title,string message,UnityLobbyModalController modals)
        {
            Transform b;
            var panel=ModalCard(parent,name,out b);
            Label(b,"Title",title,.06f,.78f,.94f,.96f,48,Dark);
            Label(b,"Message",message,.08f,.18f,.92f,.76f,34,Dark);
            MakeButton(b,"Back","Voltar",.36f,.035f,.64f,.15f,modals.Close);
            panel.SetActive(false);
            return panel;
        }

        private static GameObject BuildRewardPanel(Transform parent,bool achievements,UnitySaveController saves,
            UnityOpeningController opening,UnityLobbyModalController modals)
        {
            Transform b;
            var panel=ModalCard(parent,achievements?"Achievements":"Missions",out b);
            var controller=panel.AddComponent<UnityRewardPanel>();
            Label(b,"Title",achievements?"Conquistas":"Missões diárias",.04f,.87f,.76f,.98f,48,Dark);
            MakeButton(b,"Close","Fechar",.80f,.89f,.97f,.97f,modals.Close);
            int count=achievements?7:5;
            var cards=new RewardCardBinding[count];
            for(int i=0;i<count;i++)
            {
                float h=.70f/count;
                float y=.82f-(i+1)*h;
                var row=Box(b,"Reward "+i,.035f,y,.965f,y+h-.008f);
                AddColor(row,Color.white);
                var title=Label(row.transform,"Name","",.015f,.38f,.39f,.97f,30,Dark);
                var detail=Label(row.transform,"Progress detail","",.40f,.43f,.73f,.97f,25,Dark);
                var progress=Bar(row.transform,"Progress",.04f,.10f,.70f,.30f);
                var button=MakeButton(row.transform,"Claim","Coletar",.76f,.13f,.98f,.87f,null);
                cards[i]=new RewardCardBinding{title=title,detail=detail,progress=progress,claim=button,buttonText=button.GetComponentInChildren<Text>()};
            }
            var feedback=Label(b,"Feedback","",.035f,.02f,.965f,.105f,28,Dark);
            Bind(controller,"saves",saves,"opening",opening,"feedback",feedback);
            var so=new SerializedObject(controller);
            so.FindProperty("achievements").boolValue=achievements;
            var list=so.FindProperty("cards");list.arraySize=cards.Length;
            for(int i=0;i<cards.Length;i++)
            {
                var el=list.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("title").objectReferenceValue=cards[i].title;
                el.FindPropertyRelative("detail").objectReferenceValue=cards[i].detail;
                el.FindPropertyRelative("progress").objectReferenceValue=cards[i].progress;
                el.FindPropertyRelative("claim").objectReferenceValue=cards[i].claim;
                el.FindPropertyRelative("buttonText").objectReferenceValue=cards[i].buttonText;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);
            return panel;
        }

        private static void BuildCalendar(GameObject overlay,Transform body,UnitySaveController saves,Text status,Button collect)
        {
            var calendar=overlay.AddComponent<UnityGiftCalendar>();
            var days=new Text[7];var tiles=new Image[7];
            for(int i=0;i<7;i++)
            {
                float x=.04f+(i%4)*.23f;
                float y=i<4?.49f:.23f;
                var tile=Box(body,"Day "+(i+1),x,y,x+.21f,y+.24f);
                tiles[i]=AddColor(tile,Color.white);
                days[i]=Label(tile.transform,"Day label","",.03f,.03f,.97f,.97f,29,Dark);
            }
            Bind(calendar,"saves",saves,"status",status,"collect",collect);
            var so=new SerializedObject(calendar);
            var list=so.FindProperty("days");list.arraySize=7;
            for(int i=0;i<7;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=days[i];
            list=so.FindProperty("tiles");list.arraySize=7;
            for(int i=0;i<7;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=tiles[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
