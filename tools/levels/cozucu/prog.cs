using System; using System.Collections.Generic; using System.Linq; using System.Text.Json; using System.Diagnostics; using CayOcagi;
class P {
  static List<List<int>> Kl(List<List<int>> s)=>s.Select(g=>new List<int>(g)).ToList();
  static void Main(string[] a){
    var J=JsonDocument.Parse(System.IO.File.ReadAllText(a[0])).RootElement.GetProperty("levels"); int tur=int.Parse(a[1]);
    int n=0, eskiYok=0, yeniVar=0, yeniYok=0, bil=0, kotu=0; long enUzun=0; double top=0; var timerFark=0; var ornek=new List<string>(); int bas=0,basYok=0; double topH=0,topP=0;
    foreach(var L in J.EnumerateArray()){
      int no=L.GetProperty("n").GetInt32(); var g=new List<List<int>>(); foreach(var x in L.GetProperty("g").EnumerateArray()){var s=x.GetString(); g.Add(string.IsNullOrEmpty(s)?new List<int>():s.Split(',').Select(int.Parse).ToList());}
      var h=L.TryGetProperty("h",out var hh)?hh.EnumerateArray().Select(x=>x.GetInt32()).ToArray():new int[0];
      for(int k=0;k+1<h.Length;k+=2) if(h[k]<g.Count&&h[k+1]<g[h[k]].Count-1) g[h[k]][h[k+1]]|=CORules.Hid;
      var lids=new int[g.Count]; if(L.TryGetProperty("l",out var ll)&&ll.ValueKind==JsonValueKind.Array){var l=ll.EnumerateArray().Select(x=>x.GetInt32()).ToArray(); for(int k=0;k+1<l.Length;k+=2) if(l[k]<lids.Length) lids[l[k]]=l[k+1];}
      { var r=COSolver.Coz(Kl(g),(int[])lids.Clone(),out _,out _,out int len); bas++; if(r!=COSolver.Sonuc.Var){basYok++; Console.WriteLine($"BASLANGIC COZULMEDI {no} {r}");} else {topH+=len; topP+=L.GetProperty("par").GetInt32();} }
      for(int t=0;t<tur;t++){
        var rng=new Random(no*1000+t); var s=Kl(g); var ld=(int[])lids.Clone(); int adim=rng.Next(3,22);
        for(int m=0;m<adim;m++){ var mv=new List<(int,int,int)>(); for(int i=0;i<s.Count;i++) if(s[i].Count>0&&!CORules.IsGlassDone(s[i])) for(int j=0;j<s.Count;j++) if(CORules.CanPourAt(s,ld,i,j)){ CORules.TopRun(s[i],out int sc,out int sn); bool u=sn==s[i].Count; if(s[j].Count==0&&u&&!CORules.AnyTimer(ld)) continue; int p=1; if(s[j].Count>0){CORules.TopRun(s[j],out int dc,out _); if(dc==sc)p=5;} mv.Add((i,j,p)); }
          if(mv.Count==0) break; int tot=mv.Sum(x=>x.Item3), c=rng.Next(tot); var q=mv[0]; foreach(var x in mv){ if(c<x.Item3){q=x;break;} c-=x.Item3; }
          CORules.Pour(s[q.Item1],s[q.Item2]); CORules.OpenLids(s[q.Item2],ld); CORules.TickTimers(ld); if(CORules.IsSolved(s)) break; }
        if(CORules.IsSolved(s)) continue; n++;
        bool e=COSolverEski.FirstMove(s,ld,out _,out _); var w=Stopwatch.StartNew(); var r=COSolver.Coz(s,ld,out int f,out int to,out int len); long ms=w.ElapsedMilliseconds; top+=w.Elapsed.TotalMilliseconds; if(ms>enUzun) enUzun=ms;
        if(r==COSolver.Sonuc.Var){ yeniVar++; if(!e){eskiYok++; if(CORules.AnyTimer(ld)) timerFark++; if(ornek.Count<8) ornek.Add($"{no}({len})");}
          // cozumu sonuna kadar oyna, dogrula
          var z=Kl(s); var zl=(int[])ld.Clone(); int ad=0; while(!CORules.IsSolved(z)&&ad<200){ if(!COSolver.FirstMove(z,zl,out int ff,out int tt)||!CORules.CanPourAt(z,zl,ff,tt)){kotu++;break;} CORules.Pour(z[ff],z[tt]); CORules.OpenLids(z[tt],zl); CORules.TickTimers(zl); ad++; } if(ad>=200)kotu++; }
        else if(r==COSolver.Sonuc.Yok){ yeniYok++; if(e) {kotu++; Console.WriteLine("ESKI VAR YENI YOK "+no);} } else { bil++; if(e) Console.WriteLine("bilinmiyor ama eski var "+no); }
      } }
    Console.WriteLine($"durum {n}: yeni VAR {yeniVar}, bunlarda eski 'cikis yok' {eskiYok} (sayacli {timerFark}); kesin YOK {yeniYok}; bilinmiyor {bil}; kotu {kotu}; ort {top/n:F1} ms, en uzun {enUzun} ms; ornek {string.Join(" ",ornek)}; baslangic {bas} cozulmeyen {basYok}; ort hamle {topH/bas:F1} par {topP/bas:F1}");
  } }
