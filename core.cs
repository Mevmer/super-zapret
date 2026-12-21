using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using System.Security.Cryptography;
partial class Menu {
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static void Verify(){
 using(var sha=SHA256.Create())foreach(string s in Files.entries){
 var t=s.Split('|');
 if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(Path.Combine(root,t[0])))).Replace("-","").ToLowerInvariant()!=t[1])throw new Exception("Изменён файл "+t[0]+". Восстанови его из архива.");
 }}
 static bool Active(){return Process.GetProcessesByName("winws").Length+Process.GetProcessesByName("winws2").Length>0;}
 static ProcessStartInfo Info(string args,bool check){
 string bin=Path.Combine(root,"bin");
 args=System.Text.RegularExpressions.Regex.Replace(args,@"=([\w./-]+\.(?:txt|bin))(?= |$)",m=>"=\""+Path.GetFullPath(Path.Combine(bin,m.Groups[1].Value))+"\"");
 var info=new ProcessStartInfo(Path.Combine(bin,"winws.exe"),(check?"--dry-run ":"")+args){WorkingDirectory=bin,UseShellExecute=true,Verb="runas"};
 if(check)info.WindowStyle=ProcessWindowStyle.Hidden;
 return info;
 }
}
partial class Menu {
 static int All {get{return (1<<Names.Length)-1;}}
 
 static string[] Names={"Spotify","Telegram","Discord","YouTube","Roblox"};
 static string[] Domains={"spotify.com,spotifycdn.com,spotifycdn.net,scdn.co,pscdn.co,spotify.net,spoti.fi","telegram.org,t.me,telegram.me,telegra.ph,telegram-cdn.org,telegramdownload.com","discord.com,discord.gg,discordapp.com,discordapp.net,discord.media,discordcdn.com","youtube.com,googlevideo.com,ytimg.com,youtu.be","roblox.com,rbxcdn.com,rblx.com,rbx.com"};
 static string Build(int mask){
 string[] f=File.ReadAllText(root+"fast.txt").Split(new[]{" --new "},StringSplitOptions.None);
 string[] r=File.ReadAllText(root+"reserve.txt").Split(new[]{" --new "},StringSplitOptions.None);
 var a=new System.Collections.Generic.List<string>();
 for(int i=0;i<Names.Length;i++){
 if((mask&(1<<i))==0)continue;
 string domains="--hostlist-domains="+Domains[i];
 a.Add(r[0].Substring(r[0].IndexOf("--filter-udp=")).Replace("--hostlist=../lists/list-general.txt --hostlist=../lists/list-google.txt",domains));
 a.Add(r[4].Replace("--hostlist=../lists/list-general.txt",domains));
 }
 if((mask&2)!=0)f[5]=r[5];
 if((mask&4)!=0)f[2]=r[2];
 if((mask&8)!=0)f[3]=r[3];
 int cut=f[0].IndexOf("--filter-udp=");
 string header=f[0].Substring(0,cut);f[0]=f[0].Substring(cut);
 a.AddRange(f);
 return header+String.Join(" --new ",a);
 }
 static Process child;
 static void Stop(){
 if(child==null)return;
 if(!child.HasExited)child.Kill();
 if(!child.WaitForExit(3500))throw new Exception("Фильтр не остановился. Повторный запуск отменён.");
 child.Dispose();child=null;
 }
 static void Switch(int mask){
 Verify();Stop();if(Active())throw new Exception("Уже работает другой Zapret.");
 var si=Info(mask<0?File.ReadAllText(root+"reserve.txt"):Build(mask),false);si.CreateNoWindow=true;si.UseShellExecute=false;si.Verb="";
 child=Process.Start(si);
 if(child.WaitForExit(950))throw new Exception("winws завершился. Код "+child.ExitCode);

 }
}
