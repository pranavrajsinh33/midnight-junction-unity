using UnityEngine;
public partial class Junction {
 int Hash(int i){unchecked{uint a=(uint)i*2654435761u;a=(a^(a>>15))*2246822519u;return (int)((a^(a>>13))&65535);}}
 void Pine(int x,int y,int h,int c){
  R(x,y-h,1,h,c);
  for(int i=2;i<h-2;i++){int n=i/5+i%4-2;R(x-n,y-h+i,n*2+1,1,c);}
 }
 void Landscape(bool title){
  top=title?0:25;bottom=164;
  R(0,top,480,164,flash>0?Ice:Sky);
  D(383,43,26,Ridge);D(383,43,18,Rain);D(383,43,15,Ice);
  for(int i=0;i<84;i++){int x=(Hash(i)+(int)(time*3))%580-80;R(x,Hash(i+200)%61,Hash(i+30)%57+5,1,i%4==0?Edge:Ridge);}
  for(int k=0;k<2;k++)for(int x=0;x<480;x++){
   int a=x+(int)(time*(k+1)*.5f);
   int y=56+k*12+(int)(10*Mathf.Sin(a*.034f+k*3)+6*Mathf.Sin(a*.082f)+2*Mathf.Sin(a*.32f))+Hash(a)%3;
   R(x,y,1,89-y,k==0?Edge:Ridge);
   if(k==0&&Hash(a)%5<3)R(x,y,1,Hash(a)%4+1,Rain);
  }
  for(int i=0;i<120;i++)Pine(i*4,85,10+Hash(i)%22,Sky);
  for(int i=0;i<72;i++)Pine(i*7,90,13+Hash(i+18)%29,Black);
  for(int i=0;i<11;i++){
   int x=115+Hash(i+98)%181,y=68+Hash(i)%9;
   R(x,y,16,16,Iron);for(int j=0;j<6;j++)R(x+j-2,y-j,20-2*j,1,Black);
   R(x+2,y+2,3,3,Gold);R(x+8,y+2,2,3,Lamp);
  }
  for(int x=38;x<480;x+=135){
   R(x,38,3,51,Black);R(x-8,43,19,2,Black);
   for(int j=-6;j<=6;j+=6){R(x+j,40,2,4,Black);P(x+j,40,Edge);}
   for(int i=0;i<135;i++){int y=41+i*(135-i)/390;P(x+i,y,Black);P(x+i,y+4,Black);}
  }
  TrackBed();
  int lx=322+(int)(Mathf.Sin(time*2)*3);
  R(341,68,3,61,Black);R(318,67,26,3,Black);L(322,68,lx,78,Black);
  D(lx,82,6,Bronze);Box(lx-3,77,7,10,Lamp,Black);R(lx-1,79,3,6,Light);
  for(int i=0;i<3;i++){
   int y=91+i*31;
   R(149,y-23,3,22,Black);Box(145,y-27,11,20,Steel,Black);
   for(int j=0;j<3;j++)D(150,y-23+6*j,2,j==signal[i]?colors[j]:Black);
   if(queue.Count>0&&queue[0].track==i&&queue[0].eta<4&&time%1<.6f)D(queue[0].dir==1?13:467,y-12,4,Amber);
  }
  if(title){
   float pos=(time*48+278)%632;
   Engine(pos-4,1,1,(int)((time*48+278)/632)%4,pos,false,false);
  }else{
   // Draw the most distant stock first, even if it entered last.
   for(int layer=0;layer<4;layer++)foreach(var t in yard){
    int path=t.held?3:t.track;
    int depth=t.held&&t.x>378?0:t.track+1;
    if(layer==depth)Engine(t.x,path,t.dir,t.type,t.travel,t==dock,t.held&&t.dir<0);
   }
  }
  PlatformEdge();
  if(weather==1||weather==2)for(int i=0;i<220;i++)R((Hash(i)+(int)(time*12))%560-80,49+Hash(i+12)%111,Hash(i+17)%44,1,i%5==0?Rain:Ridge);
  for(int i=0;i<(weather==2?360:120);i++){
   int y=(Hash(i)+(int)(time*(72+i%4*18)))%165;
   int x=(Hash(i+130)-(int)(time*38)+480000)%480;
   L(x,y,x-1,y+3,i%6==0?Rain:Edge);if(y>159)R(x,163,3,1,Ice);
  }
  top=0;bottom=270;
  R(0,164,480,4,Black);R(0,164,480,1,Edge);
  for(int i=0;i<2;i++){R(i*476,0,4,164,Black);R(i*476+2,0,1,164,Edge);for(int j=31;j<164;j+=41)Stud(i*475+2,j);}
 }
}
