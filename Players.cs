using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Hoops{
 class Athlete{
  public Transform root,torso,shade;
  public Transform[,] bone=new Transform[2,4],joint=new Transform[2,4];
  public Transform[] shoe=new Transform[2];
  public V p,velocity;public float phase,jump,reach,cool;
 }
 Athlete[] players=new Athlete[6];
 int[] jersey={7,11,33,23,0,21};
 void Make(int id){
  var a=players[id]=new Athlete();bool us=id<3;
  string kit=us?"097EC6":"DC224B",trim=us?"50EEFF":"FFAC4B";
  string skin=new[]{"BD6A42","763C29","EDAA70","8C4632","D5844B","693325"}[id];
  string hair=id==2?"91502B":"231A2A";
  a.root=Group("Player "+jersey[id]);a.torso=Group("Jersey",a.root);
  a.shade=Form(a.root,"472D36",U(.009f),new V(.82f,.012f,.59f));
  var t=a.torso;
  Form(t,kit,U(1.27f),new V(.59f,.78f,.388f));
  Box(t,kit,U(1.21f),.475f,.53f,.32f);
  Box(t,trim,U(.99f),.49f,.063f,.331f);
  Form(t,skin,U(1.65f),new V(.207f,.35f,.21f));
  Form(t,trim,U(1.59f),new V(.35f,.08f,.31f));
  Form(t,skin,U(1.882f),new V(.455f,.531f,.445f));
  Form(t,hair,U(2.045f),new V(.495f,id%3==1?.37f:.269f,.496f));
  if(id%3==0)for(int i=0;i<9;i++)Form(t,hair,new V(.172f*Cos(i*.7f),2.117f,.172f*Sin(i*.7f)),V.one*.217f);
  if(id%3==2)Form(t,hair,new V(0,2.2f,-.136f),V.one*.27f);
  Form(t,trim,U(2.004f),new V(.489f,.097f,.485f),PrimitiveType.Cylinder);
  Form(t,"54252B",new V(0,1.78f,.195f),new V(.114f,.021f,.025f));
  for(int i=0;i<2;i++){
   int s=2*i-1;
   Form(t,skin,new V(.213f*s,1.87f,0),new V(.087f,.14f,.105f));
   Form(t,dark,new V(.087f*s,1.889f,.205f),new V(.048f,.067f,.032f));
   Box(t,hair,new V(.085f*s,1.942f,.203f),.092f,.021f,.023f).Rotate(0,0,s*9);
   var num=Form(t,"FFFFFF",new V(0,1.257f,s*.2f),new V(.36f,.39f,1),PrimitiveType.Quad,true,"N"+jersey[id]);
   if(s==1)num.Rotate(0,180,0);
   Box(t,trim,new V(s*.238f,1.237f,0),.034f,.49f,.35f);
   Form(t,kit,new V(.137f*s,.879f,0),new V(.283f,.289f,.345f));
   for(int k=0;k<4;k++){
    float width=new[]{.25f,.153f,.154f,.122f}[k];
    a.bone[i,k]=Rod(a.root,k==0?kit:k==1?dark:k==3&&i==0?cream:skin,V.zero,V.up,width);
    a.joint[i,k]=Form(a.root,k==1?cream:skin,V.zero,V.one*(k==0?.17f:k==3?.143f:width));
   }
   a.shoe[i]=Form(a.root,cream,V.zero,new V(.208f,.175f,.362f));
   Box(a.shoe[i],trim,new V(0,-.32f,0),.97f,.26f,.97f);
  }
 }
 float Lift(Athlete a)=>a.jump>0?Sin(PI*Clamp01(a.jump/.64f))*.68f:0;
 void Pose(int id){
  var a=players[id];float pace=Clamp01(a.velocity.magnitude/4),swing=Sin(a.phase)*pace;
  float lift=Lift(a);bool holding=id==owner&&stage==Stage.Live;
  float charge=holding?Clamp01(power/.64f):0;
  float high=Max(charge,Clamp01(a.reach*4));
  float bounce=Abs(Sin(time*5.9f));
  if(stage==Stage.Shot&&dunk&&id==owner)lift*=1.48f;
  float up=lift+.045f*Abs(swing)+.012f*Sin(3*time+id)-charge*.13f;
  a.root.position=stage==Stage.Shot&&dunk&&id==owner?V.Lerp(a.p,hoop,.65f*Clamp01(anim/duration)):a.p;a.torso.localPosition=U(up);
  for(int i=0;i<2;i++){
   int s=i*2-1;
   V hip=new V(.14f*s,.93f+up,0);
   V ankle=new V(.176f*s,.135f+lift+Max(0,-Cos(a.phase)*s)*pace*.3f,s*swing*.38f);
   V knee=(hip+ankle)*.5f+V.forward*(.1f+.12f*pace+.12f*charge);
   V shoulder=new V(.278f*s,1.48f+up,0);
   V hand=new V(s*.386f,.93f+up,.19f-.39f*s*swing);
   if(holding&&i==1)hand=new V(.453f,.67f+.61f*bounce,.35f);
   if(!holding&&(id<3)!=(owner<3))hand=new V(.75f*s,1.32f+up,.18f);
   hand=V.Lerp(hand,new V(.115f*s,2.18f+up,.32f),high);
   V elbow=(hand+shoulder)*.5f+new V(.109f*s,-.068f,.29f*high-.143f*(1-high));
   Align(a.bone[i,0],hip,knee);Align(a.bone[i,1],knee,ankle);
   Align(a.bone[i,2],shoulder,elbow);Align(a.bone[i,3],elbow,hand);
   a.joint[i,0].localPosition=knee;a.joint[i,1].localPosition=ankle+U(.076f);
   a.joint[i,2].localPosition=shoulder;a.joint[i,3].localPosition=hand;
   a.shoe[i].localPosition=ankle+new V(0,-.037f,.063f);
  }
  if(holding){
   ball.position=a.root.TransformPoint(V.Lerp(new V(.45f,.18f+.93f*bounce,.36f),new V(0,2.04f,.45f),charge));
   if(bounce<.14f&&charge==0&&time>lastBounce+.34f){Sound(0,.51f);lastBounce=time;}
  }
 }
}
