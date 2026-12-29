using UnityEngine;
using System;
public partial class Junction {
 const int W=480,H=270;
 const int Black=0,Sky=1,Ridge=2,Iron=3,Steel=4,Edge=5,Dark=6,Wood=7,Oak=8,Bronze=9,Brass=10,Gold=11,Paper=12,Cream=13,Ink=14,Lamp=15,Light=16,Glow=17,Rain=18,Ice=19,UV=20,Red=21,Amber=22,Green=23,Ghost=24,Wax=25;
 Color32[] pal=new Color32[26],pixels=new Color32[W*H];
 Texture2D screen;
 Rect frame;
 int top,bottom=270;
 void InitPixels(){
  string[] hex="0E1218 171F2A 243142 1B1E24 2D323B 49515E 1E1410 2A1D17 3E2A20 6E5023 A67B33 D4A94E C9BA9E E8DCC4 2B2420 F4C26B FFE3A3 8C5A2B 647E96 9CB4C9 7A5AF8 E03E3E F0A52B 34C759 4DE1C1 A32F2F".Split(' ');
  for(int i=0;i<hex.Length;i++){int c=Convert.ToInt32(hex[i],16);pal[i]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);}
  screen=new Texture2D(W,H,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
 }
 void P(int x,int y,int c){if((uint)x<W&&y>=top&&y<bottom)pixels[(269-y)*480+x]=pal[c];}
 void R(int x,int y,int w,int h,int c){
  int l=Math.Max(0,x),r=Math.Min(480,x+w),end=Math.Min(bottom,y+h);
  if(r<=l)return;
  for(int j=Math.Max(top,y);j<end;j++)Array.Fill(pixels,pal[c],(269-j)*480+l,r-l);
 }
 void Box(int x,int y,int w,int h,int c,int b){R(x,y,w,h,b);R(x+1,y+1,w-2,h-2,c);}
 void D(int x,int y,int r,int c){for(int i=-r;i<=r;i++){int a=(int)Math.Sqrt(r*r+r/2-i*i);R(x-a,y+i,a*2+1,1,c);}}
 void L(int x,int y,int u,int v,int c){int n=Math.Max(1,Math.Max(Math.Abs(x-u),Math.Abs(y-v)));for(int i=0;i<=n;i++)P(x+(u-x)*i/n,y+(v-y)*i/n,c);}
 const string abc="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-+.:/?!$<>|%=*[]";
 static readonly string[] glyph=("7E1111117E 7F49494936 3E41414122 7F4141221C 7F49494941 7F09090901 3E41495172 7F0808087F 00417F4100 2040413F01 7F08142241 7F40404040 7F020C027F 7F0408107F 3E4141413E 7F09090906 3E4151215E 7F09192946 2649494932 01017F0101 3F4040403F 1F2040201F 7F2018207F 6314081463 0304780403 6151494543 3E5149453E 00427F4000 6249514946 2241494936 1814127F10 2745454539 3C4A494930 0171090503 3649494936 064949291E 0808080808 08083E0808 0060600000 0036360000 6010080403 0201510906 00005F0000 244A7F2A12 0814224100 0041221408 00007F0000 6313086463 1414141414 14083E0814 007F414100 0041417F00").Split(' ');
 static readonly byte[][] letters=Array.ConvertAll(glyph,s=>Hex(s));
 static byte[] Hex(string s){byte[] b=new byte[5];for(int i=0;i<5;i++)b[i]=Convert.ToByte(s.Substring(i*2,2),16);return b;}
 void T(int x,int y,string s,int c,int z=1){
  foreach(char ch in s){
   int i=abc.IndexOf(ch);
   if(i>=0)for(int a=0;a<5;a++)for(int b=0;b<7;b++)if((letters[i][a]&(1<<b))!=0)R(x+a*z,y+b*z,z,z,c);
   x+=6*z;
  }
 }
 void C(int x,int y,string s,int c,int z=1)=>T(x-(s.Length*6-1)*z/2,y,s,c,z);
 void Stud(int x,int y){D(x,y,2,Black);D(x,y,1,Edge);P(x,y-1,Ice);}
 void Plate(int x,int y,int w,int h,int fill=Iron){
  Box(x,y,w,h,Steel,Black);R(x+1,y+1,w-2,1,Edge);Box(x+3,y+3,w-6,h-6,fill,Black);
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint)return;
  GUI.color=Color.white;GUI.DrawTexture(frame,screen,ScaleMode.StretchToFill,false);
 }
}
