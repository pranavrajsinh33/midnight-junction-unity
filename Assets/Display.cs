using UnityEngine;
public partial class Junction {
 // Keep the 480x270 command desk at a uniform scale inside the safe area.
 // The backing texture covers the physical display, including notch margins.
 int stride=W,rows=H,left,above;
 int right=>stride-left-W;
 int below=>rows-above-H;
 int Index(int x,int y)=>(rows-1-y-above)*stride+x+left;
 void Layout(int width,int height,Rect safe){
  if(width<=0||height<=0)return;
  if(safe.width<=0||safe.height<=0)safe=new Rect(0,0,width,height);
  float scale=Mathf.Min(safe.width/W,safe.height/H);
  int w=Mathf.Max(W,Mathf.CeilToInt(width/scale)),h=Mathf.Max(H,Mathf.CeilToInt(height/scale));
  left=Mathf.Clamp(Mathf.RoundToInt(safe.center.x*w/width-W*.5f),0,w-W);
  above=Mathf.Clamp(Mathf.RoundToInt((height-safe.center.y)*h/height-H*.5f),0,h-H);
  if(w!=stride||h!=rows){
   stride=w;rows=h;pixels=new Color32[w*h];
   screen.Reinitialize(w,h,TextureFormat.RGBA32,false);
   screen.filterMode=FilterMode.Point;
  }
  frame=new Rect(0,0,width,height);
 }
 Vector2Int ToDesk(Vector2 v)=>new Vector2Int(Mathf.FloorToInt(v.x*stride/frame.width)-left,
  Mathf.FloorToInt((frame.height-v.y)*rows/frame.height)-above);

 // Extend the scene outside the interactive area. Both wings are drawn in
 // local coordinates, with the right wing mirrored at the window post.
 void Surround(bool title){
  if(left+right+above+below==0)return;
  void Fill(int x,int y,int w,int h,int c){
   int a=Mathf.Max(-left,x),b=Mathf.Min(W+right,x+w);
   if(a>=b)return;
   int end=Mathf.Min(H+below,y+h);
   for(int j=Mathf.Max(-above,y);j<end;j++)System.Array.Fill(pixels,pal[c],Index(a,j),b-a);
  }
  void Beam(int y,int height){
   Fill(-left,y,stride,height,Wood);
   for(int j=0;j<height;j++){
    if(j%15==0)Fill(-left,y+j,stride,1,Dark);
    for(int x=-left;x<W+right;x+=46)Fill(x+Hash(x+j)%34,y+j,8+Hash(x-j)%14,1,j%2==0?Oak:Dark);
   }
   for(int j=0;j<height;j+=30){
    Fill(-left,y+j,stride,4,Iron);Fill(-left,y+j,stride,1,Brass);
    for(int x=-left+12;x<W+right;x+=32)Fill(x,y+j+1,2,2,Edge);
   }
  }
  Beam(-above,above);Beam(H,below);
  for(int side=0;side<2;side++){
   int extent=side==0?left:right;
   if(extent==0)continue;
   int seed=side*389;
   void B(int x,int y,int w,int h,int c){
    int a=Mathf.Max(0,x),b=Mathf.Min(extent,x+w);
    if(a<b)Fill(side==0?-b:W+a,y,b-a,h,c);
   }
   B(0,0,extent,164,flash>0?Ice:Sky);
   for(int x=0;x<extent;x++){
    int i=seed+x;
    int y=50+(int)(11*Mathf.Sin(i*.075f))+Hash(i)%4;
    B(x,y,1,92-y,Edge);B(x,y+7,1,87,Ridge);
    if(Hash(i)%8==1)B(x,Hash(i+3)%40,1,1,Ice);
   }
   for(int x=0;x<extent+9;x+=6){
    int h=24+Hash(x+seed)%28;
    for(int j=0;j<h;j++){
     int n=j/6+j%4;
     B(x-n,89-h+j,n*2+1,1,x%12==0?Black:Sky);
    }
   }
   // Portal masonry hides the train spawn points beyond the switch.
   for(int x=0;x<extent;x++){
    int y=side==0?94:46;
    y+=Mathf.Min(12,x/3);
    B(x,y,1,164-y,Steel);B(x,y,1,2,Rain);
    for(int j=y+3;j<164;j++){
     if(j%6==0||(x+6*(j/6%2))%12==0)B(x,j,1,1,Iron);
     else if(Hash(j*87+x)%13==0)B(x,j,1,1,Edge);
    }
   }
   for(int i=side==0?1:-1;i<(side==0?2:3);i++){
    int rail=i<0?73:91+i*31;
    int span=Mathf.Min(20,extent);
    for(int x=0;x<span;x++){
     int h=18+Mathf.RoundToInt(Mathf.Sqrt(span*span-x*x)*.48f);
     B(x,rail-h-3,1,h+7,Edge);B(x,rail-h,1,h+2,Black);
     B(x,rail-5,1,1,Steel);B(x,rail,1,1,Edge);
    }
    B(span+3,rail-15,6,10,Black);B(span+4,rail-13,4,6,Glow);B(span+5,rail-12,2,4,Lamp);
   }
   for(int i=0;i<extent/3;i++){
    int x=Hash(i+seed)%extent,y=(Hash(i+88)+(int)(time*86))%164;
    B(x,y,1,3,Edge);
   }
   if(!title){
    B(0,0,extent,25,Iron);B(0,21,extent,2,Brass);
    for(int x=4;x<extent;x+=14){B(x,8,5,5,Black);B(x+1,9,3,3,Brass);}
   }
   B(0,164,extent,4,Black);B(0,164,extent,1,Edge);
   B(0,168,extent,102,Wood);
   for(int j=0;j<102;j++){
    if(j%25==0)B(0,168+j,extent,1,Dark);
    B(Hash(j)%extent,168+j,Hash(j+8)%36+4,1,j%3==0?Oak:Dark);
   }
   if(extent>=35){
    int mid=extent/2;
    // Caged brass lantern on each end of the desk.
    for(int j=-32;j<=32;j++){
     int half=(int)(Mathf.Sqrt(1024-j*j)*.55f);
     B(mid-half,218+j,half*2,1,Oak);
    }
    B(mid-10,191,20,53,Dark);B(mid-8,196,16,43,Bronze);
    B(mid-6,200,12,35,Glow);B(mid-4,203,8,29,Lamp);
    B(mid-2,209,4,19+(int)(2*Mathf.Sin(time*5)),Light);
    foreach(int j in new[]{194,205,229,239}){
     B(mid-11,j,22,3,Dark);B(mid-10,j,20,1,Brass);
    }
    B(mid-5,187,10,5,Bronze);B(mid-13,244,26,3,Brass);
   }
   B(extent-3,0,3,270,Iron);B(extent-3,0,1,270,Edge);
  }
 }
}
