using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
public partial class Hoops{
 enum Stage{Live,Pass,Shot,Dead,Over}
 Stage stage;
 bool menu=true,paused,muted,made,dunk;
 int size=2,owner,user,receiver,points,next,passes;
 int[] score=new int[2];
 float windup,time,power,decision,clock,anim,duration,lastBounce,notice,stamina=1,steal;
 string message="",feedback="";
 V origin,target;
 AudioSource fx,music;AudioClip[] sounds=new AudioClip[4];Texture2D logo;
 int Team=>owner/3;
 bool Active(int id)=>id%3<size;
 void Sound(int i,float vol=1){if(!muted)fx.PlayOneShot(sounds[i],vol);}
 void Start(){
  Application.targetFrameRate=90;cam=GetComponent<Camera>();
  logo=Resources.Load<Texture2D>("Logo");fx=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();
  music.clip=Resources.Load<AudioClip>("Beat");music.loop=true;music.volume=.38f;
  muted=PlayerPrefs.GetInt("quiet")==1;music.mute=muted;music.Play();
  int i=0;foreach(string n in new[]{"Bounce","Net","Rim","Horn"})sounds[i++]=Resources.Load<AudioClip>(n);
  Arena();for(i=0;i<6;i++)Make(i);Home();
 }
 void Home(){menu=true;paused=false;stage=Stage.Live;owner=user=0;power=0;marker.gameObject.SetActive(false);
  for(int i=0;i<6;i++){var a=players[i];a.root.gameObject.SetActive(i==0);a.p=P(1.82f,.57f);a.root.rotation=Quaternion.Euler(0,204,0);a.velocity=V.zero;a.jump=a.reach=0;}
 }
 void StartMatch(){menu=paused=false;score[0]=score[1]=0;marker.gameObject.SetActive(true);Check(0);}
 void Check(int team){
  owner=team*3;user=0;clock=14;windup=0;decision=1.8f;power=steal=0;stamina=1;stage=Stage.Live;passes=0;
  for(int i=0;i<6;i++){
   var a=players[i];a.root.gameObject.SetActive(Active(i));if(!Active(i))continue;
   int j=i%3;
   a.p=j==0?P(0,-3.7f):P(j==1?-5.4f:5.4f,.2f);
   if(i/3!=team)a.p=V.MoveTowards(a.p,hoop,2.05f);
   a.root.rotation=Quaternion.LookRotation((hoop-a.p).normalized*(i/3==team?1:-1));
   a.velocity=V.zero;a.jump=a.reach=a.cool=0;
  }
  Say(team==0?"Your ball":"Defend",.88f);
 }
 void Say(string text,float d){message=text;notice=d;}
 void Dead(int team,string text){stage=Stage.Dead;next=team;anim=0;power=windup=0;Say(text,1.24f);origin=ball.position;}
 float SpaceAt(int id){
  float d=30;for(int j=(1-id/3)*3;j<(1-id/3)*3+size;j++)d=Min(d,V.Distance(players[j].p,players[id].p));
  return d;
 }
 int Mate(){
  int pick=-1;float best=-100;
  for(int j=Team*3;j<Team*3+size;j++)if(j!=owner){
   float value=SpaceAt(j)-.21f*V.Distance(players[j].p,hoop);
   if(Team==0)value+=3*V.Dot(InputDir(),(players[j].p-players[owner].p).normalized);
   if(value>best){best=value;pick=j;}
  }
  return pick;
 }
 void Pass(){
  if(size<2||stage!=Stage.Live)return;
  receiver=Mate();stage=Stage.Pass;anim=power=0;passes++;
  origin=players[owner].p+U(1.4f);target=players[receiver].p+U(1.28f);
  duration=.13f+V.Distance(origin,target)*.027f;players[owner].reach=.27f;
 }
 void Shoot(float timing){
  Athlete a=players[owner];float dist=V.Distance(a.p,hoop);
  points=dist>=6.7f?3:2;
  float pressure=0;
  for(int j=(1-Team)*3;j<(1-Team)*3+size;j++){
   float d=V.Distance(players[j].p,a.p);
   pressure=Max(pressure,Clamp01((2.3f-d)/1.6f)*(players[j].jump>0?1:.5f));
  }
  dunk=dist<1.28f&&pressure<.7f;
  if(Team==1 && V.Distance(players[user].p,a.p)<1.62f&&players[user].jump>.08f&&players[user].jump<.56f){
   Sound(0);Dead(0,"Blocked!");return;
  }
  bool green=timing>=.64f&&timing<=.81f;
  float chance=Team==0?(green?1.08f:.77f-Abs(timing-.72f)*.94f)-Max(0,dist-6)*.06f-pressure*.48f:
   .65f+Max(0,4-dist)*.077f-.04f*Max(0,dist-4)-.56f*pressure;
  made=dunk||R.value<Clamp(chance,.045f,1);
  feedback=dunk?"SLAM":pressure>.72f?"CONTESTED":Team==1?"":green?"PERFECT":timing<.64f?"EARLY":"LATE";
  if(feedback!="")Say(feedback,.57f);
  a.jump=.64f;a.reach=.5f;
  origin=a.p+U(2.12f)+(hoop-a.p).normalized*.27f;
  target=rim+(made?V.zero:P(R.value<.5f?-.32f:.32f,-.07f));
  duration=dunk?.31f:.46f+.059f*dist;anim=power=0;stage=Stage.Shot;
 }
 void Resolve(){
  ball.position=target;
  if(made){
   score[Team]+=points;Sound(1);Dead(1-Team,(Team==0?"Tide":"Heatwave")+"   +"+points);
   if(score[Team]>=11){stage=Stage.Over;Sound(3,.54f);
    if(Team==0){string k="wins"+size;PlayerPrefs.SetInt(k,PlayerPrefs.GetInt(k)+1);PlayerPrefs.Save();}
   }
  }else{Sound(2);Dead(1-Team,"Off the rim");}
 }
 static bool Held(KeyCode k)=>Input.GetKey(k);
 static bool Key(KeyCode k)=>Input.GetKeyDown(k);
 V InputDir()=>P((Held(KeyCode.D)||Held(KeyCode.RightArrow)?1:0)-(Held(KeyCode.A)||Held(KeyCode.LeftArrow)?1:0),(Held(KeyCode.W)||Held(KeyCode.UpArrow)?1:0)-(Held(KeyCode.S)||Held(KeyCode.DownArrow)?1:0)).normalized;
 void OnApplicationFocus(bool f){if(!f&&!menu&&stage!=Stage.Over)paused=true;}
 void Live(float dt){
  clock-=dt;decision-=dt;steal-=dt;
  if(clock<=0){Sound(3);Dead(1-Team,"Shot clock violation");return;}
  if(Team==1&&Key(KeyCode.E)&&size>1)user=(user+1)%size;
  var p=players[user];var handler=players[owner];
  if(Team==0){
   if(Key(KeyCode.E)&&size>1){Pass();return;}
   if(Held(KeyCode.Space))power=Min(1.1f,power+dt);
   if(Input.GetKeyUp(KeyCode.Space)||power>=1.09f){Shoot(power);return;}
  }else{
   float distance=V.Distance(handler.p,p.p);
   if(Key(KeyCode.Space)&&p.cool<=0){p.jump=.64f;p.reach=.56f;p.cool=.87f;}
   if(Key(KeyCode.Q)&&steal<=0){
    steal=1.25f;
    if(distance<1.52f&&R.value<.6f){Sound(0);Dead(0,"Steal!");return;}
    Say(distance>1.52f?"Out of reach":"Ball protected",.5f);
   }
   if(windup>0){
    windup-=dt;
    power=Clamp01(1-windup/.57f)*.72f;
    if(windup<=0){Shoot(.72f);return;}
   }else if(decision<=0||clock<1.1f){
    if(size>1&&passes<2&&clock>4&&(SpaceAt(owner)<1.85f||R.value<.5f)){Pass();return;}
    if(V.Distance(handler.p,hoop)<4.6f||clock<7||R.value<.34f){windup=.57f;Say("Shot coming!",.52f);return;}
    decision=1.13f;
   }
  }
  for(int i=0;i<6;i++)if(Active(i)){
   var a=players[i];bool attack=i/3==Team;V aim=attack?hoop:players[(1-i/3)*3+i%3].p;
   V vel;
   if(i==user){
    bool sprint=(Held(KeyCode.LeftShift)||Held(KeyCode.RightShift))&&stamina>.03f;
    stamina=Clamp01(stamina+dt*(sprint?-.31f:.18f));vel=InputDir()*(power>0?1.35f:sprint?7.4f:5.35f);
   }else{
    V goal;
    if(i==owner)goal=windup>0?a.p:hoop+P(2.3f*Sin(time*1.65f),-1.14f);
    else if(attack)goal=P((i%3==1?-1:1)*(4.34f+Sin(time+i)),.5f+1.91f*Sin(time*1.33f+i));
    else{
     goal=V.MoveTowards(aim,hoop,1.14f);
     if(V.Distance(a.p,aim)<1.65f&&power>.48f&&a.cool<=0&&R.value<dt*2){a.jump=.64f;a.reach=.54f;a.cool=1.5f;}
    }
    vel=V.ClampMagnitude((goal-a.p)*3.2f,i==owner?3.05f:attack?3.8f:4.05f);
   }
   a.velocity=V.MoveTowards(a.velocity,vel,dt*31);a.p+=a.velocity*dt;
   if((aim-a.p).sqrMagnitude>.01f)a.root.rotation=Quaternion.Slerp(a.root.rotation,Quaternion.LookRotation(aim-a.p),1-Exp(-dt*13));
  }
  for(int i=0;i<6;i++)if(Active(i)){
   var a=players[i];
   for(int j=i+1;j<6;j++)if(Active(j)){
    V delta=a.p-players[j].p;float d=delta.magnitude;if(d<.85f){V push=delta.normalized*(.85f-d)*.5f;a.p+=push;players[j].p-=push;}
   }
   a.p=P(Clamp(a.p.x,-7.1f,7.1f),Clamp(a.p.z,-5.58f,5.45f));
  }
 }
 void Update(){
  float dt=Min(.05f,Time.deltaTime);
  if(Key(KeyCode.Escape)&&!menu&&stage!=Stage.Over)paused=!paused;
  if(paused)return;
  time+=dt;notice-=dt;
  if(menu){if(Key(KeyCode.Return))StartMatch();}
  else if(stage==Stage.Live)Live(dt);
  else{
   anim+=dt;
   if(stage==Stage.Pass||stage==Stage.Shot){
    float t=Clamp01(anim/duration);
    ball.position=V.Lerp(origin,target,t)+U(4*t*(1-t)*(stage==Stage.Pass?.42f:dunk?.21f:1.42f));
    if(t>=1){
     if(stage==Stage.Pass){owner=receiver;if(Team==0)user=owner;decision=1.39f;stage=Stage.Live;}
     else Resolve();
    }
   }else if(stage==Stage.Dead){
    ball.position=origin+P(made?0:anim*1.52f,-anim*.74f)-U(Min(origin.y-.19f,anim*anim*7));
    if(anim>1.25f)Check(next);
   }
  }
  for(int i=0;i<6;i++)if(menu?i==0:Active(i)){
   var a=players[i];a.jump=Max(0,a.jump-dt);a.reach=Max(0,a.reach-dt);a.cool-=dt;
   if(stage!=Stage.Live)a.velocity=V.zero;a.phase+=dt*a.velocity.magnitude*2.6f;Pose(i);
  }
  marker.position=players[user].p;
  ball.Rotate(300*dt,90*dt,0);shadow.position=P(ball.position.x,ball.position.z)+U(.014f);
  if(menu){cam.fieldOfView=38;cam.transform.position=new V(0,1.42f,-3.8f);cam.transform.LookAt(new V(.37f,1.26f,1));}
  else{cam.fieldOfView=47;float follow=players[user].p.x*.16f;
   cam.transform.position=V.Lerp(cam.transform.position,new V(follow,9.34f,-15.25f),1-Exp(-dt*5));
   if(cam.transform.position.z> -12)cam.transform.position=new V(follow,9.34f,-15.25f);
   cam.transform.LookAt(new V(follow*.48f,.7f,.32f));}
 }
}
