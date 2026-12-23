using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Riva;

// Paint in local panel coordinates. Each flank has its own readable lettering.
sealed class Plot {
    const string W="FFFFFF",K="0C0E14",R="EA0028",Y="FFDA00",N="10245A";
    readonly Graphics g;
    readonly Team t;
    readonly int id;
    bool flip;
    Plot(int team,Graphics graphics){
        id=team;t=Teams.All[id];g=graphics;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
    }
    static Color Ink(string hex)=>Color.FromArgb(Convert.ToInt32(hex,16)|unchecked((int)0xFF000000));
    void Rect(string c,float x,float y,float w,float h){
        using var b=new SolidBrush(Ink(c));g.FillRectangle(b,x,y,w,h);
    }
    void Circle(string c,float x,float y,float d,float h=0){
        if(h==0)h=d;
        using var b=new SolidBrush(Ink(c));g.FillEllipse(b,x-d/2,y-h/2,d,h);
    }
    void Poly(string c,params float[] coords){
        using var b=new SolidBrush(Ink(c));var pts=new PointF[coords.Length/2];
        for(int i=0;i<pts.Length;i++)pts[i]=new(coords[i*2],coords[i*2+1]);
        g.FillPolygon(b,pts);
    }
    void Stripe(string c,float width,params float[] a){
        using var p=new Pen(Ink(c),width);
        g.DrawBezier(p,a[0],a[1],a[2],a[3],a[4],a[5],a[6],a[7]);
    }
    void Text(string s,string c,float x,float y,float w,float h,bool italic=false,string face="Arial",float outline=0,string border=W){
        var save=g.Save();
        using var font=new FontFamily(face);
        using var path=new GraphicsPath();
        path.AddString(s,font,(int)(FontStyle.Bold|(italic?FontStyle.Italic:0)),146,new PointF(0,0),StringFormat.GenericTypographic);
        var bounds=path.GetBounds();
        g.TranslateTransform(x+(flip?w:0),y);g.ScaleTransform((flip?-w:w)/bounds.Width,h/bounds.Height);
        g.TranslateTransform(-bounds.Left,-bounds.Top);
        if(outline>0){
            using var p=new Pen(Ink(border),outline){LineJoin=LineJoin.Round};g.DrawPath(p,path);
        }
        using var ink=new SolidBrush(Ink(c));g.FillPath(ink,path);g.Restore(save);
    }
    void Mark(string mark,float x,float y,float w,float h,string c=W){
        var state=g.Save();bool mirror=flip&&mark!="Bull";
        g.TranslateTransform(x+(mirror?w:0),y);g.ScaleTransform((mirror?-1:1)*w/100,h/100);
        bool before=flip;flip=false;
        switch(mark){
        case "hp":
            Circle(W,50,50,100);Circle("007CC3",50,50,95);
            Text("hp",W,11,5,78,90,true);break;
        case "Shell":
            Poly(W,0,49,6,24,24,6,50,0,76,6,94,24,100,49,81,77,81,92,56,92,50,96,44,92,19,92,19,77);
            Poly("D71616",3,48,10,24,25,9,50,3,75,9,90,24,97,48,78,76,78,89,22,89,22,76);
            Poly(Y,10,47,15,26,29,14,50,9,71,14,85,26,90,47,71,73,71,81,29,81,29,73);
            for(int i=-3;i<=3;i++)Poly("D71616",49+i*14,7+i*i*4,52+i*14,7+i*i*4,50+i*4,80);
            break;
        case "Ferrari":
            Poly(K,3,2,97,2,94,65,82,83,50,100,18,83,6,65);
            Poly(Y,7,5,93,5,90,64,79,80,50,96,21,80,10,64);
            Rect("008648",8,5,84,4);Rect(W,8,9,84,4);Rect(R,8,13,84,4);
            Poly(K,18,34,29,22,48,26,57,19,54,30,62,40,57,47,66,59,62,70,70,83,61,83,52,68,41,74,35,68,47,60,38,47,24,50,17,44,25,40,34,41,42,35,32,30,21,37);
            Stripe(K,5,63,61,88,57,61,43,84,36);
            Text("S  F",K,24,78,51,9,true);break;
        case "Bull":
            Circle("FFCD00",50,51,44,96);
            float[] shape={1,70,8,68,5,50,12,61,15,46,19,42,19,30,26,30,36,17,48,20,58,29,68,26,76,14,81,18,86,40,91,42,98,23,99,30,92,52,83,50,79,37,73,43,66,66,74,76,72,80,60,70,62,51,50,57,39,54,33,60,42,76,41,83,30,78,21,87,15,85,25,71,28,59,20,60,17,75,10,88,7,84,9,76};
            var old=g.Save();g.TranslateTransform(-.9f,-1.7f);g.ScaleTransform(1.018f,1.044f);Poly("FFE06B",shape);g.Restore(old);
            Poly("E20932",shape);Poly(Y,12,69,16,67,15,71);Poly(Y,28,32,35,24,47,25,36,27);
            Stripe(R,1.6f,78,20,79,2,91,26,98,6);break;
        case "Star":
            using(var pen=new Pen(Ink(c),4))g.DrawEllipse(pen,3,3,94,94);
            Poly(c,50,2,57,46,92,74,50,58,8,74,43,46);break;
        case "Audi":
            using(var pen=new Pen(Ink(c),3.1f))for(int i=0;i<4;i++)g.DrawEllipse(pen,2+i*21.8f,4,30,92);
            break;
        case "GR":
            Rect(W,0,0,100,100);Rect(K,3,4,94,92);Poly("E4091D",56,4,97,4,97,96,43,96);
            Text("GR",W,10,19,80,62,true);break;
        case "MC":
            Circle("F61623",31,50,62,100);Circle("FFA20B",69,50,62,100);
            using(var b=new SolidBrush(Ink("FF5500"))){
                using var path=new GraphicsPath();path.AddEllipse(0,0,62,100);
                g.SetClip(path,CombineMode.Intersect);g.FillEllipse(b,38,0,62,100);
            }
            break;
        case "Ford":
            Circle(W,50,50,100,98);Circle("073991",50,50,95,88);
            Text("Ford",W,12,18,77,63,true,"Georgia");break;
        case "Microsoft":
            Rect("F55126",0,0,47,47);Rect("84BB04",53,0,47,47);
            Rect("08B1FB",0,53,47,47);Rect("FFBD01",53,53,47,47);break;
        case "Wings":
            Poly(c,0,15,38,15,45,5,55,5,62,15,100,15,90,65,56,90,50,97,44,90,10,65);
            for(int i=0;i<8;i++){
                Stripe("00483F",1,50,90,38,76,9,60,i*5+2,16);
                Stripe("00483F",1,50,90,62,76,91,60,98-i*5,16);
            }
            Rect("004238",29,30,42,32);Text("ASTON MARTIN",W,31,36,38,19);break;
        case "Cadillac":
            Poly(c,0,4,100,4,82,77,50,97,18,77);
            Poly(K,5,10,95,10,79,71,50,90,21,71);
            for(int i=0;i<4;i++)Rect(W,12+i*4,15+i*15,76-8*i,10);
            Rect(K,48,10,4,70);Rect(K,31,35,3,36);Rect(K,65,13,3,40);break;
        case "Chrome":
            Circle("E83F2C",50,50,97);
            using(var b=new SolidBrush(Ink("20A961")))g.FillPie(b,1,1,98,98,120,120);
            using(var b=new SolidBrush(Ink("F9C70B")))g.FillPie(b,1,1,98,98,0,120);
            Circle(W,50,50,48);Circle("207BFE",50,50,39);break;
        default:Text(mark,c,0,0,100,100);break;
        }
        flip=before;g.Restore(state);
    }
    void Side(bool right){
        var old=g.Save();flip=right;
        if(right){g.TranslateTransform(2048,768);g.ScaleTransform(-1,1);}
        g.ScaleTransform(1.024f,1.024f);g.SetClip(new Rectangle(0,0,2000,750));
        string basecoat=t.Paint,a=t.Accent;
        Rect(basecoat,0,0,2000,750);
        string num=W;
        switch(id){
        case 0:
            Stripe(W,435,433,69,1000,18,1165,137,1850,285);
            Stripe("079862",6,660,274,1030,173,1330,357,1790,492);
            Stripe(W,6,660,280,1030,179,1330,363,1790,498);
            Stripe("AE031B",8,660,286,1030,185,1330,369,1790,504);
            Mark("hp",935,119,196,196);Mark("Ferrari",793,198,112,143);
            Text("IBM",K,1171,232,172,55);
            Mark("Shell",313,446,186,186);
            Text("UniCredit",W,548,489,413,72,true);
            Text("CEVA",W,1015,509,162,49,true);
            Text("PERONI",W,574,591,194,31);Text("RICHARD MILLE",W,40,340,330,32);
            num=K;break;
        case 1:
            Poly(K,470,0,2010,0,2010,590,1304,460,665,316);
            Stripe(K,221,154,733,755,760,815,565,1901,426);
            Stripe("56CFFF",7,160,620,755,650,815,455,1901,316);
            Mark("MC",926,133,239,143);Text("mastercard",W,852,286,392,55);
            Text("OKX",K,334,464,340,119);Mark("Chrome",724,457,94,94);
            Text("Google",K,845,465,207,48);Text("DP WORLD",W,908,583,272,42);
            Text("DELL Technologies",K,51,339,431,40);num=basecoat;break;
        case 2:case 4:
            string dark=id==2?"101D51":"1938AA";
            Poly(dark,124,720,640,615,1033,398,1972,171,2010,740);
            Stripe(id==2?"066CFF":"004FFB",24,102,722,834,683,1243,301,1893,182);
            Stripe(id==2?R:"2DABFF",8,102,702,834,663,1243,281,1893,162);
            Mark("Bull",774,104,603,278);
            if(id==2){
                Text("ORACLE",W,307,484,645,93);
                Text("Red Bull",R,792,360,444,79,false,"Arial",6);
                Mark("Ford",998,554,161,63);
                Text("Mobil 1",W,50,322,235,52);Text("TAG HEUER",W,333,344,243,32);
            }else{
                Poly(W,154,411,1098,403,573,621,180,670);
                Text("VISA","122FA5",295,460,380,128,true);
                Rect("02CA52",714,456,87,87);Text("$",W,730,468,52,63,true);
                Text("Cash App",N,820,473,238,52);
                Text("HUGO",W,860,578,215,44);Mark("Ford",94,309,212,83);
            }
            break;
        case 3:
            for(int j=0;j<13;j++)for(int k=0;k<5;k++)
                Mark("Star",890+j*66+k%2*26,57+k*64,38,38,"909FA6");
            Stripe(K,618,-98,795,721,707,1105,802,2002,379);
            Stripe(a,27,-60,470,710,393,1101,481,2002,72);
            Mark("Star",959,135,180,180,K);Text("AMG",K,1178,243,180,43,true);
            Text("PETRONAS",W,350,485,611,90,true);
            Poly(a,259,548,340,453,332,547,293,582);Circle(K,304,544,32);
            Rect("820723",0,295,256,115);Text("INEOS",W,38,321,183,64);
            Text("IWC",K,341,336,123,38);
            Mark("Microsoft",777,585,49,49);Text("Microsoft",W,837,593,214,39);break;
        case 5:
            Poly("09245B",585,0,2000,0,2000,564,1460,408,818,341);
            Stripe(a,314,15,501,642,691,1132,464,1686,365);
            Stripe(W,10,0,651,642,841,1132,614,1686,515);
            Text("BWT","0056A9",319,465,553,137,true,"Arial",10);
            Text("MSC",W,904,186,344,90);
            Text("CRUISES",W,937,290,277,32);
            Text("ALPINE",W,35,307,348,50,true);Text("eni",K,972,492,135,57);
            break;
        case 6:
            Poly(K,590,0,2000,0,2000,633,1201,355,865,296);
            Stripe(a,82,43,671,615,680,1111,616,1642,179);
            Stripe(K,158,43,790,615,799,1111,735,1642,298);
            Text("HAAS",K,336,458,550,128,true);
            Mark("GR",901,151,202,143);Text("TOYOTA",W,1123,215,224,41);
            Text("GAZOO Racing",W,1123,270,218,31);
            Text("ZOOMEX",R,35,327,314,48);break;
        case 7:
            Poly(K,378,0,2000,0,2000,750,47,750);
            Poly(a,742,0,2000,0,2000,671,1362,480,916,370);
            Poly(a,169,750,294,484,235,750);
            Mark("Audi",912,180,409,134);
            Text("Revolut",W,325,464,570,125);
            Text("QATAR",W,956,483,195,51);Text("AIRWAYS",W,968,548,173,31);
            Text("Castrol","009654",10,322,206,47,true);
            Text("NEXO",W,357,333,167,36);break;
        case 8:
            Poly("081942",641,0,2000,0,2000,750,500,750,1188,537,1318,396,783,296);
            Stripe(W,40,36,277,691,726,804,126,2013,686);
            Stripe(a,12,36,317,691,766,804,166,2013,726);
            Text("DURACELL",W,831,191,432,73);
            Text("ATLASSIAN",W,375,482,655,92);
            Poly(W,246,569,285,481,328,569);Poly(W,287,477,310,450,366,569,342,569);
            Text("Barclays",W,45,340,275,42);Text("Kraken",W,822,605,212,42);
            break;
        case 9:
            Stripe("00372F",154,63,759,590,684,1400,806,2021,121);
            Stripe(a,15,63,682,590,607,1400,729,2021,44);
            Mark("Wings",743,245,144,85);
            Text("aramco",W,904,199,425,79);
            Text("cognizant",W,336,476,610,106);
            Text("HONDA",W,900,320,284,45);
            Text("BOSS",W,40,323,193,54);Text("coinbase",W,302,330,217,43);
            Text("Valvoline",W,1035,526,225,46);num=a;break;
        case 10:
            num=right?W:K;
            Rect(right?K:W,0,0,2000,750);
            for(int i=0;i<15;i++)Poly(right?"404245":"B9BCC0",820+39*i,750,1710+32*i,72,1810+22*i,65,839+39*i,750);
            Mark("Cadillac",879,159,321,172,num);
            Text("TWG",num,295,477,307,99,true);
            Text("IFS",num,699,480,197,89);Text("Claro",num,30,304,196,71);
            Text("Jim Beam",num,309,315,262,52,false,"Georgia");break;
        }
        Text(t.Number.ToString(),num,1401,298,152,101,true,"Arial",5,num==K?W:K);
        g.Restore(old);flip=false;
    }
    void Panels(){
        Rect(t.Wing,0,1536,1024,160);
        if(id==0){
            for(int j=0;j<3;j++)Mark("hp",120+j*320,1544,144,144);
        }else if(id==1){
            Mark("MC",117,1554,204,122);Text(t.WingText,W,345,1570,577,92);
        }else if(id==3){
            Mark("Star",78,1555,123,123);Text(t.WingText,W,251,1570,682,91,true);
        }else Text(t.WingText,W,97,1562,830,107,id is 4 or 5,id==10?"Georgia":"Arial");
        // Wide strip for the two curved tyre wall wordmarks.
        Rect("17181B",0,1696,1024,128);
        Text("PIRELLI","F63521",38,1740,423,59,true);
        Poly("F63521",62,1716,466,1716,458,1733,53,1733);
        Text("P ZERO","F63521",560,1724,401,72,true);
        string panel=id is 0 or 1 or 2 or 3 or 6 or 7 or 8 or 10?t.Wing:t.Paint;
        Rect(panel,0,1824,1024,224);
        if(id==0){
            Mark("Shell",378,1828,206,206);
        }else if(id==1){
            Mark("Chrome",107,1858,161,161);Text("Google",W,317,1879,517,122);
        }else if(id==7){
            Text("bp","B4EB17",377,1843,268,177);
        }else Text(t.Top,id==4?N:W,167,1870,690,132,id is 3 or 6);
        // Nose, from tip to bulkhead. Badges face the front of the car.
        string nose=id switch{2=>"112568",5=>t.Accent,6=>W,_=>t.Paint};
        string ink=id is 3 or 4 or 5 or 6 or 7 or 10?K:W;
        Rect(nose,1024,1536,1024,224);
        if(id==2)Rect(Y,1024,1536,144,224);
        if(id==10)Rect(K,1024,1536,1024,112);
        for(int j=0;j<2;j++)Rect(t.Accent,1024,1556+j*173,1024,11);
        var save=g.Save();g.TranslateTransform(1536,1648);g.RotateTransform(90);
        Text(t.Number.ToString(),ink,-71,41,142,177,true,"Arial",7,ink==K?W:K);
        string badge=id switch{0=>"Ferrari",1=>"MC",2=>"Bull",3=>"Star",4=>"VISA",5=>"BWT",6=>"GR",7=>"Audi",8=>"W",9=>"Wings",_=>"Cadillac"};
        Mark(badge,-57,269,114,99,ink);
        Mark(id==0?"hp":t.Front,-72,-158,144,id==0?144:61,ink);
        Text(t.WingText=="hp"?"IBM":t.WingText,ink,-82,-371,164,58,true);
        g.Restore(save);
        for(int side=0;side<2;side++){
            int x=1024+side*512;
            string field=id switch{0=>t.Paint,1=>t.Paint,5=>t.Accent,6=>W,7=>t.Accent,_=>t.Wing};
            bool light=id is 1 or 5 or 6;
            Rect(field,x,1760,512,288);
            Poly(t.Accent,x,1991,x+512,2026,x+512,2048,x,2048);
            string logo=side==0?t.Endplate:t.Front;
            if(logo=="BWT")Text("BWT","0066AB",x+66,1848,375,112,true,"Arial",8);
            else if(logo=="GR")Mark(logo,x+149,1828,214,144);
            else Mark(logo,x+62,1852,388,103,light?K:W);
        }
    }
    public static void Main(){
        Directory.CreateDirectory("Art/Paint");
        for(int i=0;i<Teams.All.Length;i++){
            using var bitmap=new Bitmap(2048,2048,PixelFormat.Format24bppRgb);
            using(var canvas=Graphics.FromImage(bitmap)){
                var paint=new Plot(i,canvas);
                paint.Side(false);paint.Side(true);paint.Panels();
            }
            bitmap.Save($"Art/Paint/team{i}.png",ImageFormat.Png);
        }
    }
}
