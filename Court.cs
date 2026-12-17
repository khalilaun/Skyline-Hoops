using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using System.Collections.Generic;
public partial class Hoops:MonoBehaviour{
 Camera cam;
 Dictionary<string,Material> materials=new Dictionary<string,Material>();
 static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 const string cream="FFF8DA",dark="151D35",blue="18CDFF",red="FF395B",gold="FFBC3C";
 static V P(float x,float z)=>new V(x,0,z);
 static V U(float y)=>V.up*y;
 static V hoop=P(0,4),rim=hoop+U(3.05f);
 Transform Group(string label,Transform parent=null){
  var t=new GameObject(label).transform;t.SetParent(parent,false);return t;
 }
 Transform Form(Transform parent,string color,V p,V size,PrimitiveType type=PrimitiveType.Sphere,bool flat=false,string tex=""){
  var obj=GameObject.CreatePrimitive(type);Destroy(obj.GetComponent<Collider>());
  var t=obj.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=size;
  string key=color+flat+tex;
  if(!materials.TryGetValue(key,out var mat)){
   mat=new Material(Resources.Load<Shader>("Street"));mat.color=Hex(color);
   if(flat)mat.SetFloat("_Flat",1);
   if(tex!="")mat.mainTexture=Resources.Load<Texture2D>(tex);
   materials[key]=mat;
  }
  obj.GetComponent<Renderer>().sharedMaterial=mat;return t;
 }
 Transform Box(Transform root,string c,V p,float w,float h,float l,bool flat=false)=>Form(root,c,p,new V(w,h,l),PrimitiveType.Cube,flat);
 void Align(Transform bone,V a,V b){
  bone.localPosition=(a+b)/2;
  bone.localRotation=Quaternion.FromToRotation(V.up,b-a);
  var s=bone.localScale;s.y=(b-a).magnitude*.5f;bone.localScale=s;
 }
 Transform Rod(Transform par,string c,V a,V b,float w,bool flat=false){
  var t=Form(par,c,V.zero,new V(w,1,w),PrimitiveType.Cylinder,flat);Align(t,a,b);return t;
 }
 void Ring(Transform root,string col,V center,float radius,float w,int n=36){
  V At(int i)=>center+P(Cos(2*PI*i/n),Sin(2*PI*i/n))*radius;
  for(int i=0;i<n;i++)Rod(root,col,At(i),At(i+1),w,true);
 }
 Transform ball,shadow,marker;
 void Arena(){
  var root=Group("Skyline Park");
  var ground=Form(root,"FFFFFF",V.zero,new V(18,14,1),PrimitiveType.Quad,true,"Court");ground.Rotate(90,0,0);
  Box(root,dark,P(0,6.35f)+U(1.66f),.32f,3.32f,.34f);
  Box(root,"EE6E32",P(0,6.35f)+U(.86f),.48f,1.72f,.47f);
  Rod(root,dark,new V(0,2.58f,6.35f),new V(0,3.5f,4.51f),.19f);
  Box(root,dark,new V(0,3.51f,4.46f),2.09f,1.31f,.11f);
  Box(root,"416080",new V(0,3.51f,4.394f),1.99f,1.19f,.026f);
  foreach(int s in new[]{-1,1}){
   Box(root,cream,new V(s*.96f,3.51f,4.36f),.048f,1.17f,.04f,true);
   Box(root,cream,new V(0,3.51f+s*.56f,4.36f),1.96f,.045f,.04f,true);
   Box(root,cream,new V(.35f*s,3.34f,4.36f),.038f,.54f,.04f,true);
   Box(root,cream,new V(0,3.34f+s*.25f,4.36f),.74f,.038f,.04f,true);
  }
  Box(root,"FF5025",new V(0,3.05f,4.34f),.23f,.09f,.24f,true);
  Ring(root,"FF542B",rim,.306f,.052f);
  for(int i=0;i<14;i++){
   float a=2*PI*i/14;
   foreach(int s in new[]{-1,1})Rod(root,cream,rim+P(Cos(a),Sin(a))*.29f,rim-U(.46f)+P(Cos(a+s*.76f),Sin(a+s*.76f))*.19f,.012f,true);
  }
  Ring(root,cream,rim-U(.46f),.19f,.012f,18);
  for(int s=-1;s<=1;s+=2){
   for(int j=-4;j<=4;j++)Box(root,dark,P(s*8.85f,j*1.6f)+U(.74f),.065f,1.48f,.065f);
   for(int j=0;j<4;j++)Box(root,dark,P(s*8.85f,0)+U(.14f+j*.44f),.07f,.045f,14);
   Box(root,dark,P(s*7.6f,6.76f)+U(2.78f),.1f,5.56f,.1f);
   Box(root,dark,new V(s*7.6f,5.44f,6.76f),1.68f,.49f,.17f);
   for(int j=-2;j<=2;j++)Box(root,cream,new V(s*7.6f+j*.315f,5.44f,6.65f),.26f,.34f,.05f,true);
   for(int j=0;j<4;j++)Box(root,dark,P(0,6.85f)+U(.16f+j*.46f),18,.055f,.06f);
   for(int j=1;j<6;j++)Box(root,dark,P(j*1.72f*s,6.85f)+U(.81f),.06f,1.64f,.07f);
   Box(root,s>0?red:blue,P(s*4.48f,6.8f)+U(.31f),8.91f,.18f,.12f,true);
  }
  ball=Group("Basketball");Form(ball,"FF7122",V.zero,V.one*.34f);
  for(int j=0;j<3;j++){var t=Group("Seams",ball);Ring(t,"361D23",V.zero,.17f,.011f,24);t.localEulerAngles=new V(j==1?90:0,0,j==2?90:0);}
  shadow=Form(null,"573B38",V.zero,new V(.33f,.008f,.27f));
  marker=Group("Controlled player");Ring(marker,"41F6FF",U(.024f),.57f,.064f);
 }
}
