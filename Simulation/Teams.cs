namespace Riva;

// One entry per constructor. The order is shared by the car bake, paint and saved selection.
public record Team(string Name,string Model,int Number,string Paint,string Accent,string Wing,string WingText,
    string Endplate,string Front,string Top,float Nose,float Pod,int Louvres,float Sweep);

public static class Teams {
    public static readonly Team[] All={
        new("Ferrari",       "SF-26",   44,"E30819","FFFFFF","12131A","hp",        "IBM","UniCredit","Shell",     .99f,1f,   9,.042f),
        new("McLaren",       "MCL40",    1,"FF7800","111218","101117","mastercard","OKX","Dell","Google",      .94f,.97f, 8,.061f),
        new("Red Bull Racing","RB22",    3,"102B84","F51B36","111E51","ORACLE",    "Mobil 1","Ford","Red Bull", .93f,.96f,10,.036f),
        new("Mercedes",      "W17",     63,"B9C7CB","00E3C2","081418","PETRONAS",  "INEOS","IWC","AMG",        .89f,.93f, 7,.027f),
        new("Racing Bulls",  "VCARB 03",30,"F6FAFF","1351FF","132B80","VISA",      "HUGO","VISA","Cash App",    1.03f,.99f,10,.056f),
        new("Alpine",        "A526",    10,"0058DD","FF93CA","16255B","ALPINE",    "BWT","BWT","MSC",          .97f,.94f, 9,.025f),
        new("Haas",          "VF-26",   87,"F5F4EF","E30427","101117","TOYOTA",    "GR","HAAS","ZOOMEX",       1.08f,.99f,11,.044f),
        new("Audi",          "R26",     27,"ABAEB0","FF3012","100F12","Revolut",   "Audi","Revolut","bp",       .90f,.95f, 8,.051f),
        new("Williams",      "FW48",    55,"0734C4","39C1FF","081539","KOMATSU",   "Kraken","Barclays","DURACELL",.96f,.98f,10,.032f),
        new("Aston Martin",  "AMR26",   14,"006454","D1FF05","005347","aramco",    "BOSS","aramco","Honda",     .87f,.92f, 7,.058f),
        new("Cadillac",      "MAC-26",  11,"F4F4F2","151619","131418","Cadillac",  "IFS","TWG","Claro",         1.04f,.98f, 9,.039f)
    };
}
