// SPDX-License-Identifier: CC0-1.0
// Side elevation sprites. X increases towards the engine nose. Y=27 is the rail.
using UnityEngine;
public static class TrainModels {
 public const int Width=136, Height=30;
 public static readonly string[] Names={"AlpineExpress","CopperFreight","PostalArrow","Wraith"};
 public static Color32[] Make(int model,bool withWheels=true){
  Color32[] p=new Color32[Width*Height];
  const int K=0x0E1218,S=0x243142,E=0x49515E,B=0x647E96,I=0x9CB4C9,
   O=0x3E2A20,A=0xA67B33,Y=0xD4A94E,L=0xFFE3A3,R=0xA32F2F,
   C=0x4DE1C1,W=0xE8DCC4,H=0x2D323B;
  int trim=new[]{Y,A,W,C}[model];
  void Fill(int x,int y,int w,int h,int rgb){
   Color32 ink=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
   for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)p[j*Width+i]=ink;
  }
  void Frame(int x,int y,int w,int h,int rgb){
   Fill(x,y,w,h,K);Fill(x+1,y+1,w-2,h-2,rgb);
  }
  void Wheel(int x,int radius){
   if(!withWheels)return;
   int y=28-radius;
   for(int i=-radius;i<=radius;i++)for(int j=-radius;j<=radius;j++){
    int d=i*i+j*j;
    if(d<=radius*radius+1)Fill(x+i,y+j,1,1,d<2?trim:d>(radius-1)*(radius-1)?K:d>(radius-2)*(radius-2)?B:K);
   }
  }
  Fill(0,21,135,3,K);
  for(int car=0;car<2;car++){
   int u=car*43;
   foreach(int dx in new[]{6,13,28,35})Wheel(u+dx,3);
   Fill(u+2,22,38,1,trim);
   switch(model){
    case 0: // Dining coaches with clerestory roofs.
     Frame(u+1,6,40,16,S);Fill(u+4,5,34,2,B);Fill(u+8,4,26,1,I);
     Fill(u+2,17,38,2,A);
     for(int i=4;i<39;i+=6){Frame(u+i,9,6,7,Y);Fill(u+i+1,10,4,2,L);}
     break;
    case 1: // Open ore hopper and cross-braced goods van.
     if(car==0){
      for(int i=3;i<38;i++){int y=8+((i*17)%5)/2+Mathf.Abs(20-i)/4;Fill(u+i,y,1,16-y,K);Fill(u+i,y,1,1,E);}
      for(int j=0;j<10;j++)Fill(u+1+j/2,12+j,40-j,1,O);
      Fill(u+1,12,40,2,A);for(int i=6;i<38;i+=7)Fill(u+i,14,2,7,0x8C5A2B);
     }else{
      Frame(u+1,5,40,17,O);Fill(u+2,5,38,2,E);
      for(int i=3;i<40;i+=4)Fill(u+i,7,1,14,0x1E1410);
      for(int i=0;i<14;i++){Fill(u+4+i,7+i,2,1,A);Fill(u+35-i,7+i,2,1,A);}
      Frame(u+17,7,8,15,0x8C5A2B);Fill(u+19,11,4,3,W);
     }break;
    case 2: // Royal mail red with ivory envelope insignia.
     Frame(u+1,7,40,15,R);Fill(u+2,7,38,2,W);Fill(u+2,18,38,2,W);
     Frame(u+4,10,7,7,S);Frame(u+31,10,7,7,S);
     Fill(u+15,10,12,7,L);
     for(int i=0;i<6;i++){Fill(u+15+i,10+i/2,1,1,R);Fill(u+26-i,10+i/2,1,1,R);}
     break;
    case 3: // Pointed chapel windows.
     Frame(u+2,9,38,13,S);
     for(int i=5;i<40;i+=8){
      for(int j=0;j<5;j++)Fill(u+i- j+2,4+j,1+2*j,1,K);
      Fill(u+i,10,5,8,C);Fill(u+i+1,8,3,3,C);Fill(u+i+2,11,1,7,S);
     }
     Fill(u+2,20,38,1,C);break;
   }
  }
  if(model==0||model==2){
   bool mail=model==2;
   for(int i=0;i<16;i++){
    int end=mail?128+Mathf.Min(6,i):116+Mathf.Min(18,i*2);
    Fill(87,6+i,end-87,1,K);Fill(88,6+i,end-90,1,i<2?I:i<5?B:mail?R:S);
   }
   Fill(89,16,44,2,trim);Fill(90,19,40,1,mail?Y:B);
   Frame(110,9,12,6,L);Fill(116,10,1,4,K);
   for(int i=0;i<4;i++)Fill(91+i*4,10,2,5,K);
   if(mail){Fill(93,2,22,2,K);Fill(97,4,14,2,E);Fill(123,10,6,5,Y);}
   else {Fill(89,5,27,1,W);Fill(90,8,17,1,I);}
   for(int x=93;x<133;x+=11)Wheel(x,4);
   Fill(131,15,4,3,L);
  }else{
   bool ghost=model==3;
   Frame(87,4,20,18,ghost?S:O);Fill(85,3,24,2,ghost?C:B);
   for(int i=0;i<2;i++)Frame(89+8*i,6,8,9,ghost?C:Y);
   Frame(106,10,26,12,H);Fill(107,11,23,2,ghost?C:E);
   Fill(106,16,25,1,trim);Fill(111,7,6,4,K);
   Fill(122,3,6,8,K);Fill(120,2,10,3,trim);
   Fill(130,12,4,10,K);Fill(131,14,4,3,ghost?S:L);
   for(int x=95;x<=119;x+=12)Wheel(x,5);
   Wheel(130,3);if(withWheels)Fill(95,24,25,1,trim);
   if(ghost)for(int i=0;i<8;i++)Fill(86+i*6,18,1,3+(i%3)*2,C);
  }
  // Cast iron beams, sprung bogies and copper trim.
  for(int i=0;i<3;i++){
   int u=i*43;
   Fill(u+2,21,38,1,K);
   for(int j=4;j<40;j+=6)Fill(u+j,21,1,1,E);
   if(i<2){
    Fill(u+40,17,2,6,H);Fill(u+40,18,1,1,Y);
    Fill(u+16,23,9,2,E);Fill(u+17,24,7,1,K);
    if(model==0){
     Fill(u+2,18,38,1,Y);
     for(int j=5;j<39;j+=6){Fill(u+j,12,4,1,A);Fill(u+j,13,1,2,L);}
    }else if(model==2){
     Fill(u+4,11,5,2,B);Fill(u+32,11,5,2,B);
     Fill(u+12,10,1,8,K);Fill(u+28,10,1,8,K);
    }else if(model==3){
     for(int j=5;j<40;j+=8){Fill(u+j,13,5,1,S);Fill(u+j+1,9,1,3,W);}
    }
   }
  }
  if(model==1||model==3){
   Fill(89,15,15,1,trim);Fill(90,18,12,1,K);
   for(int i=0;i<3;i++){
    Fill(109+i*9,10,2,10,K);Fill(110+i*9,11,1,7,trim);
   }
   Fill(111,7,6,1,trim);Fill(122,6,6,1,trim);
   Fill(119,20,15,1,E);Fill(131,19,4,2,trim);
  }else{
   Fill(91,9,15,1,K);Fill(91,14,15,1,E);
   Fill(110,14,12,1,A);Fill(111,10,4,1,W);Fill(117,10,4,1,W);
   Fill(107,10,1,10,K);Fill(122,10,1,10,K);
   Fill(129,19,5,1,H);
  }
  Fill(1,17,2,2,model==3?C:0xE03E3E);
  return p;
 }
}
