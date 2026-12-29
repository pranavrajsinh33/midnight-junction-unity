using UnityEngine;
public partial class Junction {
 void Timber(int y,int h){
  R(0,y,480,h,Wood);
  for(int i=0;i<h*2;i++)R(Hash(i)%480,y+Hash(i+77)%h,Hash(i+2)%51+3,1,i%3==0?Oak:Dark);
  for(int j=y;j<y+h;j+=25)R(0,j,480,1,Dark);
 }
 void Key(int x,int y,int w,int h,string label,int color=Gold,bool bright=false){
  Box(x,y,w,h,Dark,Black);Box(x+1,y+1,w-2,h-3,bright?color:Wood,color);
  R(x+3,y+2,w-6,1,bright?Light:Oak);C(x+w/2,y+(h-8)/2,label,bright?Black:color);
 }
 void Draw(){
  bool title=mode==Mode.Title;
  Surround(title);Landscape(title);Timber(168,102);
  if(title){
   Box(66,13,348,54,Black,Bronze);Box(69,16,342,48,Iron,Gold);
   for(int i=0;i<2;i++){Stud(76+i*327,23);Stud(76+i*327,57);}
   C(241,26,"MIDNIGHT JUNCTION",Glow,3);C(240,24,"MIDNIGHT JUNCTION",Light,3);
   C(240,51,"-  MOUNTAIN RAILWAY  /  NIGHT WATCH  -",Gold);
   C(240,181,"SIGNAL BOX  07    *    BEST "+PlayerPrefs.GetInt("record").ToString("000")+" TRAINS",Paper);
   Key(10,202,110,34,"START SHIFT",Lamp,true);Key(126,202,110,34,"TUTORIAL",Light);
   Key(242,202,110,34,"ENDLESS");Key(358,202,112,34,"FIELD GUIDE");
   C(195,249,"NEW HERE? PLAY THE TUTORIAL FIRST.",Paper);Key(344,242,97,23,musicOff?"MUSIC OFF":"MUSIC ON");return;
  }
  Header();Desk();if(training&&mode==Mode.Play)DrawLesson();
  if(mode!=Mode.Play)Menu();
 }
 void Header(){
  R(0,0,480,25,Black);R(0,21,480,2,Brass);
  int seconds=Mathf.CeilToInt(remaining);
  Plate(0,0,110,21);C(55,7,"SHIFT "+shift.ToString("00")+" | "+(seconds/60)+":"+(seconds%60).ToString("00"),Light);
  Plate(111,0,102,21);C(162,7,"$ "+cash.ToString("0000"),Gold);
  Plate(214,0,99,21);
  for(int i=0;i<3;i++){
   int x=239+i*24;D(x,9,6,i<bulbs?Glow:Steel);D(x,9,4,i<bulbs?Lamp:Edge);R(x-3,14,7,2,Brass);
   L(x-2,7,x,12,i<bulbs?Light:Black);L(x,12,x+2,7,i<bulbs?Light:Black);
  }
  Plate(314,0,76,21);C(352,7,freeze>0?"FROZEN":new[]{"CLEAR","FOG","STORM","SURGE"}[weather],freeze>0?Ice:Paper);
  Key(395,1,18,20,"M",musicOff?Edge:Lamp);Key(416,1,18,20,"||");Key(437,1,18,20,"S",mute?Edge:Lamp);Key(458,1,18,20,"R",ambienceOff?Edge:Lamp);
 }
 void Desk(){
  for(int i=0;i<2;i++){int x=i==0?132:296;R(x-1,168,3,102,Steel);Stud(x,173);Stud(x,264);}
  Plate(4,172,124,94);C(66,179,"- TELEGRAPH -",Gold);
  int count=0;
  foreach(var v in queue){
   if(count==3||v.eta>42+(perk[1]?6:0))break;
   int y=191+count*23;
   bool fake=v.spoof&&v.eta>7;
   R(9,y,114,21,count==0?Cream:Paper);R(9,y,3,21,v.eta<4?Red:Bronze);
   T(15,y+3,v.id+(v.dir==1?">":"<"),Ink);T(58,y+3,fake?"T?":"T"+(v.track+1),Wax);
   T(76,y+3,v.weight+"T",Ink);T(99,y+3,(training&&TaskNow!=Action.Transit?"--":Mathf.Max(0,Mathf.CeilToInt(v.eta))+"S"),Ink);
   Box(15,y+14,102,5,Oak,Bronze);R(16,y+15,Mathf.Clamp((int)(v.eta*5),0,100),3,v.eta<4?Red:Brass);
   count++;
  }
  if(count==3&&queue.Count>3&&queue[3].eta<42+(perk[1]?6:0))T(109,179,"+1",Lamp);
  Plate(136,171,156,96);
  for(int i=0;i<3;i++){
   int x=162+i*52;
   C(x,178,new[]{"SW-A","SW-B","SID"}[i],Paper);
   Box(x-6,187,13,29,Black,Edge);
   int y=191+Mathf.RoundToInt(19*throwPos[i]);
   R(x-2,191,5,21,Bronze);R(x,191,1,21,Lamp);
   Box(x-13,y-4,27,10,i==2?Wax:Brass,Black);R(x-11,y-2,23,2,i==2?Red:Light);
   Box(x-19,216,39,12,route==i?Gold:Steel,route==i?Bronze:Edge);
   C(x,219,"T"+(i+1),route==i?Black:Paper);
   for(int j=0;j<3;j++){
    int bx=147+i*52+15*j;
    D(bx,238,7,Black);D(bx,238,5,signal[i]==j?colors[j]:new[]{Wax,Bronze,Steel}[j]);
    if(signal[i]==j){R(bx-2,235,4,1,Light);P(bx,245,Light);}
   }
  }
  R(141,249,146,13,Black);
  C(214,252,time<noticeUntil?notice:"ROUTE T"+(route+1)+" / "+new[]{"STOP","SLOW","CLEAR"}[signal[route]],Lamp);
  Box(300,172,140,94,Paper,Bronze);R(304,175,133,88,Cream);
  R(344,172,52,4,Glow);R(348,175,44,2,Lamp);
  if(dock==null||orders){
   C(370,181,"NIGHT ORDERS",Wax);
   R(311,191,118,1,Bronze);T(310,196,"HOLD IF ANY",Ink);
   T(310,208,"UV   FAKE / GHOST",Ink);T(310,220,"TAP  HOLLOW",Ink);T(310,232,"HEAT OVER "+limit+"C",Ink);
   C(370,251,dock==null?"T2 AUTO HALT":"TAP FOR MANIFEST",Wax);
  }else{
   C(370,181,dock.id+" / "+dock.weight+"T / "+(dock.type==3?"VEIL":"COAL"),Ink);
   R(311,191,118,1,Bronze);
   string[] results={dock.bad==4?"GHOST":dock.bad==1?"FAKE":"VALID",dock.bad==2?"HOLLOW":"SOLID",(limit+(dock.bad==3?12:-14))+"C"};
   for(int j=0;j<3;j++)T(310,197+j*13,new[]{"SEAL  ","HULL  ","HEAT  "}[j]+((dock.scan&(1<<j))>0?results[j]:"----"),Ink);
   C(370,239,dock.scan==7?"STAMP NOW":"SCAN ALL THREE",Wax);C(370,252,"TAP FOR ORDERS",Bronze);
  }
  for(int j=0;j<5;j++)Key(444,172+19*j,32,19,new[]{"UV","TAP","TEMP","PASS","HOLD"}[j],new[]{UV,Ice,Lamp,Green,Red}[j],dock!=null&&j<3&&(dock.scan&(1<<j))!=0);
 }
 void Menu(){
  Box(33,26,414,232,Dark,Brass);Box(36,29,408,226,Iron,Bronze);
  for(int i=0;i<2;i++){Stud(43+393*i,36);Stud(43+393*i,247);}
  if(mode==Mode.Guide){
   C(240,42,"FIELD GUIDE",Lamp,2);
   string[] lines={"1   READ THE FIRST SLIP. T1 / T2 / T3 IS THE TARGET.",
   "2   SW-A CHANGES T1 AND T2. SW-B OVERRIDES TO T3.",
   "3   TAP THE T1 / T2 / T3 LABEL TO SET THAT LAMP GREEN.",
   "    RED WAITS 5S. AMBER IS SLOW. AVOID BUSY TRACKS.",
   "4   T2 STOPS. TAP UV + TAP + TEMP. READ THE PAPER.",
   "    TAP PAPER TO CHECK ORDERS. ONE BAD TEST IS ENOUGH.",
   "5   BAD CARGO? PULL SID THEN HOLD. OTHERWISE PASS.",
   "    THE CLOCK KEEPS RUNNING. WATCH THE NEXT SLIP!",
   "6   T? REVEALS AT 7S. STORMS CAN FREEZE LEVERS.",
   "    THREE MISTAKES END YOUR RUN. M MUSIC / S FX / R RAIN."};
   for(int i=0;i<lines.Length;i++)T(66,70+i*14,lines[i],i%2==0?Light:Ice);
   Key(153,216,174,28,back==Mode.Play?"BEGIN WATCH":"BACK",Gold,true);
  }else if(mode==Mode.Depot){
   C(240,39,"RAILWAY DEPOT",Lamp,2);C(240,61,"SHIFT "+shift+" COMPLETE   /   $"+cash,Paper);
   for(int i=0;i<6;i++){
    int x=51+i%2*191,y=77+i/2*43;
    Key(x,y,186,24,upgrades[i]+(perk[i]?"  FITTED":"  $"+cost[i]),CanBuy(i)?Gold:Edge);
    C(x+93,y+27,benefits[i],Paper);
   }
   Key(149,213,182,30,"NEXT SHIFT",Lamp,true);
  }else{
   C(240,67,mode==Mode.Pause?"PAUSED":mode==Mode.Won?"DAWN BREAKS":"LINE CLOSED",Lamp,2);
   C(240,105,mode==Mode.Lost?cause:mode==Mode.Won?"FIVE NIGHTS COMPLETE":"NIGHT WATCH",Paper);
   C(240,126,"SHIFT "+shift+"   /   "+cleared+" CLEARED   /   $"+cash,Ice);
   Key(140,150,200,28,mode==Mode.Pause?"RESUME":"NEW RUN",Lamp,true);
   if(mode==Mode.Pause)Key(140,182,200,28,"FIELD GUIDE");
   Key(140,214,200,28,"MAIN MENU");
  }
 }
 bool CanBuy(int i)=>cash>=cost[i]&&!perk[i]&&(i!=0||bulbs<3);
 void Click(int x,int y){
  if(x<0||x>=480||y<0||y>=270||debounce>0)return;
  bool Hit(int a,int b,int w,int h)=>x>=a&&x<a+w&&y>=b&&y<b+h;
  Sound(0);
  if(mode==Mode.Title){
   if(Hit(344,242,97,23)){musicOff=!musicOff;Volumes();}
   else if(Hit(126,202,110,34))Practice();
   else if(Hit(358,202,112,34)){back=mode;mode=Mode.Guide;}
   else if(Hit(10,202,110,34)||Hit(242,202,110,34)){Begin(x>170);back=Mode.Play;mode=Mode.Guide;}
   return;
  }
  if(mode==Mode.Guide){if(Hit(153,216,174,28)){mode=back;debounce=.18f;}return;}
  if(mode==Mode.Depot){
   if(Hit(149,213,182,30)){shift++;StartShift();return;}
   for(int i=0;i<6;i++)if(Hit(51+i%2*191,77+i/2*43,186,36)&&CanBuy(i)){
    cash-=cost[i];if(i==0)bulbs++;else perk[i]=true;Sound(2);
   }
   return;
  }
  if(mode!=Mode.Play){
   if(Hit(140,150,200,28)){if(mode==Mode.Pause)mode=Mode.Play;else Begin(endless);}
   else if(mode==Mode.Pause&&Hit(140,182,200,28)){back=mode;mode=Mode.Guide;}
   else if(Hit(140,214,200,28)){mode=Mode.Title;flash=0;}
   return;
  }
  if(y<24&&x>=392){if(x<414)musicOff=!musicOff;else if(x<436)mode=Mode.Pause;else if(x<457)mute=!mute;else ambienceOff=!ambienceOff;Volumes();return;}
  if(training&&!PracticeInput(x,y))return;
  for(int i=0;i<3;i++){
   if(Hit(139+52*i,216,46,12)){signal[i]=2;Note("T"+(i+1)+" CLEAR",1);return;}
   if(Hit(139+52*i,175,46,41)){
    if(freeze>0){Note("POINTS FROZEN");return;}
    lever[i]=!lever[i];Sound(4);Note(i==2?(lever[i]?"SIDING READY":"SIDING OFF"):"ROUTE T"+(route+1),1);return;
   }
   if(Hit(140+52*i,228,45,21)){signal[i]=(x-140-i*52)/15;Note("T"+(i+1)+" "+new[]{"STOP","CAUTION","CLEAR"}[signal[i]],1);return;}
  }
  if(dock==null)return;
  if(Hit(300,172,140,94))orders=!orders;
  if(Hit(443,172,36,95)){
   int j=(y-172)/19;if(j<3){dock.scan|=1<<j;orders=false;Sound(j==1?4:2);}else Stamp(j==4);
  }
 }
}
