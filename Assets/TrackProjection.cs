using UnityEngine;

public partial class Junction {
 // Near rail elevation in screen coordinates. All paths use the same datum at the throat.
 static float RailY(float x,int path){
  if(path==3)return Mathf.SmoothStep(122,73,(x-306)/154);
  return 122+(path-1)*31*Mathf.SmoothStep(0,1,(x-15)/126);
 }
 static int Rail(int x,int path)=>Mathf.RoundToInt(RailY(x,path));
 static int Gauge(int y)=>y<100?5:y<142?6:7;
 void TrackBed(){
  R(0,84,480,80,Iron);
  for(int i=0;i<750;i++)R(Hash(i)%480,84+Hash(i+8)%80,Hash(i+36)%5+1,1,i%5==0?Edge:Steel);
  // Stone retaining wall behind the emergency spur.
  for(int x=358;x<480;x++){
   int y=Rail(x,3);
   R(x,y,1,Mathf.Max(0,88-y),Steel);
   if(x%10==0)R(x,y,1,Mathf.Max(0,88-y),Iron);
  }
  for(int i=0;i<3;i++)Bed(i,0,480);
  Bed(3,306,480);
  for(int i=0;i<3;i++)Rails(i,0,480);
  Rails(3,306,480);
  // The points rotate visually onto the selected route.
  for(int x=15;x<73;x++){
   int y=Rail(x,route);
   P(x,y,Gold);P(x+4,y-Gauge(y),Brass);
  }
  if(lever[2]||yard.Exists(v=>v.held))for(int x=306;x<366;x++)P(x,Rail(x,3),Gold);
  // Planked inspection platform with a vertical lip and hazard stripe.
  R(158,125,165,10,Black);
  for(int j=0;j<5;j++)R(161-j,124+j,163,1,j%2==0?Oak:Wood);
  for(int x=161;x<320;x+=9)L(x,128,x+3,124,Bronze);
  R(157,129,164,1,Brass);R(158,131,162,2,Wood);
  for(int x=160;x<320;x+=10)R(x,129,5,1,Light);
 }
 void PlatformEdge(){
  for(int x=161;x<320;x+=23){R(x,130,3,5,Iron);P(x+1,131,Edge);}
 }
 void Bed(int path,int start,int end){
  for(int x=start;x<end;x++){
   int y=Rail(x,path),g=Gauge(y);
   R(x,y-g-2,1,g+7,Steel);P(x,y+4,Black);
   if(Hash(x)%3==0)P(x,y+3,Edge);
  }
  for(int x=start;x<end;x+=8){
   int y=Rail(x,path),g=Gauge(y);
   for(int j=-2;j<=g+2;j++){
    int u=x+(j+2)*5/(g+4);
    R(u,y-j,4,1,Black);R(u,y-j,3,1,j%3==0?Wood:Oak);
    if(j==0||j==g)P(u+1,y-j+1,Bronze);
   }
  }
 }
 void Rails(int path,int start,int end){
  for(int x=start;x<end;x++){
   int y=Rail(x,path);
   for(int k=0;k<2;k++){
    int px=x+4*k,py=y-k*Gauge(y);
    R(px,py,1,3,Black);P(px,py+1,Edge);
    P(px,py,x%19<4?Ice:Rain);
   }
  }
 }
}
