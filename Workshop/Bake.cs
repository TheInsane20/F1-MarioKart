using Riva.Workshop;
using var stream=File.Create(args[0]);using var output=new BinaryWriter(stream);
Fabrication.output=output;
new Coast().Build();for(int i=0;i<6;i++)new KartBuilder().Make(i);
output.Write(0);

