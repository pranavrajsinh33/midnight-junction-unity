using UnityEngine;
public partial class Junction {
 readonly Color32[][] models=new Color32[4][];
 readonly int[] chassis=new int[136];
 static readonly int[] axles={6,13,28,35,49,56,71,78};
 // Project the body of each wagon along the chord between its two bogies.
 // Wheels ride the actual rail independently of the rigid body.
 void Engine(float nose,int path,int d,int kind,float travel,bool stopped,bool reversing){
  var sprite=models[kind]??(models[kind]=TrainModels.Make(kind,false));
  int x=Mathf.RoundToInt(nose);
  int X(int i)=>x+d*(i-135);
  for(int car=0;car<3;car++){
   int start=43*car,end=car==2?136:start+43;
   int a=start+7,b=end-8;
   float ya=RailY(X(a),path),yb=RailY(X(b),path);
   for(int i=start;i<end;i++){
    int px=X(i),rail=Rail(px,path);
    chassis[i]=Mathf.RoundToInt(ya+(yb-ya)*(i-a)/(b-a));
    R(px,rail-4,1,4,Black);
    if(i%4!=0)P(px-1,rail+2,Iron);
   }
  }
  int lampY=chassis[133]-(kind==0||kind==2?12:13);
  float pulse=.5f+.5f*Mathf.Sin(time*3.2f+kind*1.7f);
  if(kind!=3&&!reversing)Beam(x,lampY,d,path,pulse,stopped);
  if(kind==1||kind==3)for(int i=0;i<14;i++){
   float age=(time*2+i*.91f)%12;
   int cx=X(125)-d*Mathf.RoundToInt(age*(stopped?1.1f:3.5f));
   int cy=chassis[125]-27-(int)(age*1.6f+Mathf.Sin(time*3+i));
   D(cx,cy,1+(int)(age*.34f),kind==3?(i%4==1?Ghost:Ridge):i%3==0?Edge:Steel);
  }
  // Oblique extrusion. Roof planes and end caps are drawn back to front.
  for(int z=5;z>=0;z--){
   for(int i=0;i<136;i++){
    int px=X(i)+z,py=chassis[i]-28-z;
    if((uint)px>=480)continue;
    for(int j=0;j<24;j++){
     var c=sprite[j*136+i];if(c.a==0)continue;
     int y=py+j;if(y<top||y>=bottom)continue;
     if(z>0){
      bool roof=j==0||sprite[(j-1)*136+i].a==0;
      if(roof){
       int tint=z==5?Ice:z==1?Edge:Rain;
       if(kind==1&&i<43)tint=z==5?Edge:Steel;
       if(i%13==0)tint=Edge;
       c=pal[tint];
      }else c=pal[z==5?Black:j%5==0?Edge:Steel];
     }
     pixels[(269-y)*480+px]=c;
    }
   }
  }
  int paint=kind==3?Ghost:kind==2?Paper:Gold;
  foreach(int i in axles)Wheel(X(i),path,3,travel,d,paint);
  if(kind==1||kind==3){
   for(int i=95;i<=119;i+=12)Wheel(X(i),path,5,travel,d,paint);
   Wheel(X(130),path,3,travel,d,paint);
   // Coupling rod joins the three synchronized crank pins.
   int ox=d*Mathf.RoundToInt(2*Mathf.Cos(travel/5)),oy=Mathf.RoundToInt(2*Mathf.Sin(travel/5));
   for(int i=95;i<119;i+=12){
    int a=X(i),b=X(i+12);
    L(a+ox,Rail(a,path)-5+oy,b+ox,Rail(b,path)-5+oy,paint);
    P(a+ox,Rail(a,path)-5+oy,Light);
   }
  }else for(int i=93;i<133;i+=11)Wheel(X(i),path,4,travel,d,paint);
  int lamp=x+(d>0?2:-1);
  bool dark=kind==3&&!stopped;
  if(!dark){
   int tint=kind==3?Ghost:reversing?Red:Lamp;
   int r=stopped?3:4+Mathf.RoundToInt(pulse*3);
   for(int v=-r;v<=r;v++)for(int u=-r;u<=r;u++){
    int dist=u*u+v*v;
    if(dist<=r*r&&Hash(101*u+v)%100<55-dist*48/(r*r))P(lamp+u,lampY+v,tint);
   }
   D(lamp,lampY,2,tint);D(lamp,lampY,1,reversing?Red:pulse>.28f?Light:Gold);
  }
 }
 void Wheel(int x,int path,int r,float travel,int d,int paint){
  int y=Rail(x,path)-r;
  D(x,y,r,Black);D(x,y,r-1,Edge);D(x,y,r-2,Black);
  float angle=travel/r;
  int u=d*Mathf.RoundToInt((r-1)*Mathf.Cos(angle)),v=Mathf.RoundToInt((r-1)*Mathf.Sin(angle));
  L(x-u,y-v,x+u,y+v,Rain);
  L(x-v,y+u,x+v,y-u,Edge);
  P(x+u,y+v,Ice);P(x,y,paint);
 }
 void Beam(int x,int y,int d,int path,float pulse,bool stopped){
  int length=stopped?33+(int)(pulse*12):66+(int)(pulse*23);
  for(int i=0;i<length;i++){
   int px=x+d*i,half=2+i/6;
   if((uint)px>=480)continue;
   int mid=y+i/12;
   for(int j=-half;j<=half;j++){
    int power=100-i*77/length-Mathf.Abs(j)*64/half;
    if(power>Hash(j+i*53)%100)P(px,mid+j,power>79?Light:power>60?Lamp:power>37?Gold:Bronze);
   }
   if(i%8<6&&i>5)P(px,Rail(px,path),i<length/2?Lamp:Brass);
  }
 }
}
