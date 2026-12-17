using UnityEngine;
using static UnityEngine.Mathf;
public partial class Hoops {
 Color white=Color.white,ink=Hex("101830"),amber=Hex(gold),aqua=Hex(blue),rose=Hex(red),panel=new Color(.04f,.06f,.15f,.92f);
 void Box(float x,float y,float w,float h,Color c,float r=8)=>GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,r);
 void Text(float x,float y,float w,float h,string msg,int sz,Color col,bool left=false){
  var s=new GUIStyle(GUI.skin.label){fontSize=sz,fontStyle=FontStyle.Bold,alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter};
  s.normal.textColor=col;GUI.Label(new Rect(x,y,w,h),msg,s);
 }
 bool Btn(float x,float y,float w,float h,string t,bool active=false,int fs=19){
  var r=new Rect(x,y,w,h);bool over=r.Contains(Event.current.mousePosition);
  Box(x,y,w,h,over?white:active?amber:Hex("293254"));
  Text(x,y,w,h,t,fs,over||active?ink:white);
  if(!GUI.Button(r,"",GUIStyle.none))return false;
  Sound(0,.4f);return true;
 }
 void Mute(){
  if(Btn(1092,24,156,43,muted?"Sound off":"Sound on",false,16)){
   muted=!muted;music.mute=muted;PlayerPrefs.SetInt("quiet",muted?1:0);PlayerPrefs.Save();
  }
 }
 void OnGUI(){
  if(!cam||players[0]==null)return;
  float sc=Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*sc)/2,(Screen.height-720*sc)/2),Quaternion.identity,Vector3.one*sc);
  if(menu){
   Mute();Box(55,41,535,638,panel,23);
   Text(98,70,420,29,"R O O F T O P    /    S E R I E S",16,aqua,true);
   GUI.DrawTexture(new Rect(90,111,450,207),logo,ScaleMode.ScaleToFit);
   Text(97,339,428,35,"SELECT MATCHUP",18,white,true);
   for(int n=1;n<=3;n++)if(Btn(98+(n-1)*154,386,141,72,n+"v"+n,size==n,29))size=n;
   Text(97,468,448,42,"First to 11    /    14s shot clock    /    "+PlayerPrefs.GetInt("wins"+size)+" wins",18,white);
   if(Btn(98,528,448,63,"PLAY  "+size+"v"+size,true,23))StartMatch();
   if(Btn(98,609,101,40,"Quit",false,16))Application.Quit();
   Text(205,605,344,50,"Single player  /  CPU opponents",17,aqua);
   return;
  }
  Box(332,21,616,72,panel,12);
  Text(345,22,145,69,"TIDE",24,aqua);Text(481,20,58,72,score[0].ToString(),36,white);
  Box(572,28,136,58,clock<4?rose:amber);
  Text(573,29,134,55,Max(0,CeilToInt(clock)).ToString()+" s",28,ink);
  Text(737,20,58,72,score[1].ToString(),36,white);Text(790,22,153,69,"HEATWAVE",21,rose);
  Box(40,26,214,56,panel);Text(40,25,214,52,size+"v"+size+"   /   FIRST TO 11",17,white);
  Box(45,73,204*stamina,5,aqua);
  if(!paused&&stage!=Stage.Over){
   if(Btn(1111,29,129,46,"Pause"))paused=true;
   if(notice>0){Box(470,112,340,50,panel);Text(470,112,340,50,message,22,amber);}
   if(power>0&&Team==0){
    Box(434,568,412,55,panel);Box(452,591,376,12,white);
    Box(452+376*.64f,585,376*.17f,24,Hex("2AE690"));
    Box(448+376*Clamp01(power),579,8,36,ink);
   }
   Box(101,650,1078,49,panel);
   string actions=Team==0?"Hold Space, release in green to shoot"+(size>1?"     E  Pass":""):"Space  Block     Q  Steal"+(size>1?"     E  Switch":"");
   Text(103,650,1074,49,"WASD  Move     Shift  Sprint     "+actions+"     Esc  Pause",18,white);return;
  }
  Mute();Box(371,157,538,420,panel,22);
  bool won=score[0]>score[1];
  Text(372,180,536,80,paused?"PAUSED":won?"YOU WIN":"GAME OVER",45,amber);
  Text(372,259,536,48,paused?"You control the player with the blue ring":score[0]+"    —    "+score[1],21,white);
  if(Btn(471,330,338,58,paused?"Resume":"Rematch",true)){if(paused)paused=false;else StartMatch();}
  if(Btn(471,406,338,55,"Restart game"))StartMatch();
  if(Btn(471,479,338,55,"Main menu"))Home();
 }
}
