using Riva;
using Riva.Workshop;
using System.IO.Compression;
Circuit.Select(args.Length>1&&args[1]=="monaco");
using var file=File.Create(args[0]);
using var stream=new GZipStream(file,CompressionLevel.Fastest);
using var output=new BinaryWriter(stream);
Fabrication.output=output;
new Coast().Build();
for(int i=0;i<6;i++)new KartBuilder().Make(i);
output.Write(0);
if(args.Length>2){
    using var log=File.CreateText(args[2]);
    for(float s=0;s<Circuit.length;s+=.5f){
        var v=Circuit.At(s);
        log.WriteLine($"{s},{v.X},{v.Y},{v.Z},{Circuit.Bend(s)}");
    }
}
