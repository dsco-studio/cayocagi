using System; using System.Collections.Generic; using System.Linq; using System.Text; using System.Text.Json; using System.Threading.Tasks; using CayOcagi;
// "Sira Bende" bolumleri: caylar musterilerin istedigi SIRAYLA tamamlanir. Her aday oyunun kendi cozucusuyle (sira kisitli) cozulur ve oynatilarak dogrulanir.
// Kullanim: dotnet out/sira.dll <levels.json> <cikis.json> [adet]
class P {
  static List<List<int>> Kl(List<List<int>> s)=>s.Select(g=>new List<int>(g)).ToList();
  // cozucuyu adim adim oynatir: tamamlanma sirasi + hamle sayisi (sira kisiti bozulursa null)
  static List<int> Oynat(List<List<int>> b,int[] sira,out int hamle){ var s=Kl(b); var ld=new int[s.Count]; var r=new List<int>(); hamle=0; while(!CORules.IsSolved(s)&&hamle<160){ if(COSolver.Coz(s,ld,out int f,out int t,out _,120000,sira)!=COSolver.Sonuc.Var) return null; CORules.Pour(s[f],s[t]); hamle++; if(CORules.IsGlassDone(s[t])){ int c=CORules.Col(s[t][0]); if(sira!=null&&sira[r.Count]!=c) return null; r.Add(c);} } return CORules.IsSolved(s)?r:null; }
  static int Ters(List<int> a,int[] b){ int n=0; for(int i=0;i<b.Length;i++) for(int j=i+1;j<b.Length;j++) if(a.IndexOf(b[i])>a.IndexOf(b[j])) n++; return n; }
  static void Main(string[] a){
    var J=JsonDocument.Parse(System.IO.File.ReadAllText(a[0])).RootElement.GetProperty("levels"); int adet=a.Length>2?int.Parse(a[2]):50; var kume=new Dictionary<int,List<int[]>>();
    foreach(var L in J.EnumerateArray()){ var c=L.GetProperty("g").EnumerateArray().SelectMany(x=>(x.GetString()??"").Split(',',StringSplitOptions.RemoveEmptyEntries)).Select(int.Parse).Distinct().OrderBy(x=>x).ToArray(); if(c.Contains(12)||c.Contains(13)) continue; if(!kume.TryGetValue(c.Length,out var l)) kume[c.Length]=l=new List<int[]>(); l.Add(c); }
    var son=new string[adet+1]; var oz=new string[adet+1];
    Parallel.For(1,adet+1,new ParallelOptions{MaxDegreeOfParallelism=2},k=>{
      int C=k<=2?4:k<=6?5:k<=13?6:k<=23?7:k<=36?8:9; if(!kume.ContainsKey(C)) C=kume.Keys.Where(x=>x<C).Max(); var rng=new Random(k*7919+11); double enP=-1; string en=null,ozet=null; int dene=0,iyi=0; int hedef=k<=2?6:14;
      while(iyi<hedef&&dene<400){ dene++; var renk=kume[C][rng.Next(kume[C].Count)]; var d=renk.SelectMany(c=>Enumerable.Repeat(c,4)).ToArray(); for(int i=d.Length-1;i>0;i--){int j=rng.Next(i+1);(d[i],d[j])=(d[j],d[i]);}
        var b=new List<List<int>>(); for(int i=0;i<C;i++) b.Add(d.Skip(i*4).Take(4).ToList()); b.Add(new List<int>()); b.Add(new List<int>()); bool kotu=false; int yan=0; foreach(var g in b){ if(CORules.IsGlassDone(g)) kotu=true; for(int i=1;i<g.Count;i++) if(g[i]==g[i-1]) yan++; } if(kotu||yan>C/2+1) continue;
        if(COSolver.Coz(b,new int[b.Count],out _,out _,out int L0,60000)!=COSolver.Sonuc.Var) continue; var dogal=Oynat(b,null,out int l0); if(dogal==null) continue;
        for(int q=0;q<5;q++){ var sr=renk.ToArray(); for(int i=sr.Length-1;i>0;i--){int j=rng.Next(i+1);(sr[i],sr[j])=(sr[j],sr[i]);} int ters=Ters(dogal,sr); if(ters<C-2) continue;
          if(COSolver.Coz(b,new int[b.Count],out _,out _,out int L1,90000,sr)!=COSolver.Sonuc.Var) continue; var o=Oynat(b,sr,out int l1); if(o==null) continue; double p=(l1-l0)*1.0+ters*0.25-(l1>L0*2.0?6:0); iyi++; if(p>enP){ enP=p; int m=(int)Math.Ceiling(l1*(k<=3?1.9:k<=12?1.65:k<=30?1.5:1.42))+(k<=3?6:4);
            var sb=new StringBuilder(); sb.Append("{\"n\":").Append(k).Append(",\"g\":[").Append(string.Join(",",b.Select(g=>"\""+string.Join(",",g)+"\""))).Append("],\"h\":[],\"tag\":\"sira\",\"par\":").Append(l1).Append(",\"m\":").Append(m).Append(",\"s\":[").Append(string.Join(",",sr)).Append("]}"); en=sb.ToString(); ozet=$"{k}: renk {C} serbest {l0} sirali {l1} ters {ters} sinir {m}"; } } }
      son[k]=en; oz[k]=ozet??$"{k}: BULUNAMADI ({dene})"; Console.WriteLine(oz[k]); });
    System.IO.File.WriteAllText(a[1],"{\"version\":1,\"levels\":["+string.Join(",",son.Skip(1).Where(x=>x!=null))+"]}"); Console.WriteLine("yazildi "+son.Skip(1).Count(x=>x!=null));
  } }
