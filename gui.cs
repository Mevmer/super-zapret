using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Principal;
partial class Menu:Form {
 static string[] urls={"open.spotify.com/","apresolve.spotify.com/?type=accesspoint","web.telegram.org/k/","telegram.org/","discord.com/","discord.com/api/v10/gateway","www.youtube.com/","i.ytimg.com/vi/jNQXAC9IVRw/default.jpg","www.roblox.com/","users.roblox.com/v1/users/1"};
 static string[] marks={"spotify","accesspoint","telegram","telegram","discord","gateway.discord.gg","youtube","JFIF","roblox","isBanned"};
 static string[] desc={"Плеер и список серверов","Веб-клиент и сайт","Сайт и адрес шлюза","Сайт и миниатюра","Сайт и API пользователей"};
 static string[] modes={"Авто","Быстрый","Резервный"};
 static int Probe(int n){
 var t=Stopwatch.StartNew();
 try{
 var q=(HttpWebRequest)WebRequest.Create("https://"+urls[n]);
 q.Timeout=5500;q.ReadWriteTimeout=5500;q.AllowAutoRedirect=false;q.Proxy=null;q.KeepAlive=false;
 q.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
 using(var r=(HttpWebResponse)q.GetResponse())using(var stream=r.GetResponseStream()){
 if(r.StatusCode!=HttpStatusCode.OK)return 0;
 byte[] buf=new byte[65536];int pos=0;
 while(pos<buf.Length&&t.ElapsedMilliseconds<6500){
 int len=stream.Read(buf,pos,buf.Length-pos);if(len==0)break;pos+=len;
 if(System.Text.Encoding.ASCII.GetString(buf,0,pos).IndexOf(marks[n],StringComparison.OrdinalIgnoreCase)>=0)return (int)t.ElapsedMilliseconds+1;
 }}}
 catch(WebException e){if(e.Response!=null)e.Response.Close();}catch(IOException){}
 return 0;
 }
 static Task<int[]> Test(){return Task.WhenAll(Enumerable.Range(0,10).Select(n=>Task.Run(()=>Probe(n))));}
 static int Score(int[] x,int i){return (x[2*i]>0?1:0)+(x[2*i+1]>0?1:0);}
 static Color C(string s){return ColorTranslator.FromHtml("#"+s);}
 Color mint=C("55EBC0"),dim=C("A3B2C7"),card=C("192432"),ink=C("101821"),light=C("F3F7FD"),amber=C("FFD185");
 Label status,note,foot;
 Label[] results=new Label[5],times=new Label[5],rules=new Label[5];
 Button toggle,check;Button[] tabs=new Button[3];
 NotifyIcon tray;Timer timer=new Timer();ToolTip tip=new ToolTip();
 bool busy,ending;int mode,mask;DateTime next=DateTime.MaxValue,cool;
 static bool Running {get{return child!=null&&!child.HasExited;}}
 static bool Admin {get{return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);}}
 string settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SuperZapret","mode.txt");
 Label L(string s,int x,int y,int w,int h,float size,Color fg,Color bg,bool bold=false){
 var c=new Label{Bounds=new Rectangle(x,y,w,h),Text=s,ForeColor=fg,BackColor=bg,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
 Controls.Add(c);c.BringToFront();return c;}
 Button B(string s,int x,int y,int w,int h,Action click){
 var b=new Button{Bounds=new Rectangle(x,y,w,h),Text=s,Font=new Font("Segoe UI",10,FontStyle.Bold),BackColor=card,ForeColor=light,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=delegate{click();};Controls.Add(b);b.BringToFront();return b;}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);using(var brush=new SolidBrush(card)){e.Graphics.FillRectangle(brush,26,74,682,109);for(int i=0;i<5;i++)e.Graphics.FillRectangle(brush,26,285+i*55,682,53);}} Menu(){
 Text="super-zapret";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);BackColor=ink;ClientSize=new Size(734,606);MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;
 Controls.Add(new PictureBox{Bounds=new Rectangle(26,20,34,34),Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom});
 L("super-zapret",71,15,300,42,18,light,ink,true);
 B("В трей",594,20,114,34,()=>Hide());
 DoubleBuffered=true;
 status=L("",46,85,392,46,19,light,card,true);
 note=L("",47,132,432,30,10,dim,card);
 toggle=B("",498,103,188,51,()=>Toggle());
 for(int i=0;i<3;i++){int j=i;tabs[i]=B(modes[i],26+i*148,199,142,39,()=>SelectMode(j));}
 check=B("Проверить сеть",498,199,210,39,()=>Check());
 L("СЕРВИС",40,251,260,32,9,dim,ink,true);L("ПРОФИЛЬ",300,251,126,32,9,dim,ink,true);L("ОТВЕТЫ HTTPS",445,251,145,32,9,dim,ink,true);L("ВРЕМЯ",608,251,96,32,9,dim,ink,true);
 string[] colors={"46DB89","58BCFA","9496FF","FF686D","D0DBEF"};
 for(int i=0;i<5;i++){
 int y=285+i*55;
 L("",26,y+10,4,33,10,light,C(colors[i]));
 L(Names[i],42,y+2,247,26,11,light,card,true);L(desc[i],42,y+26,247,22,9,dim,card);
 rules[i]=L("—",300,y,140,53,10,dim,card);
 results[i]=L("Нет данных",445,y,154,53,10,dim,card,true);
 times[i]=L("—",608,y,98,53,10,dim,card);}
 foot=L("Проверка сети доступна и при выключенном фильтре.",26,565,682,35,9,dim,ink);
 tray=new NotifyIcon{Icon=Icon,Text=Text,Visible=true};tray.DoubleClick+=delegate{Restore();};
 var cm=new ContextMenuStrip();cm.Items.Add("Открыть",null,delegate{Restore();});cm.Items.Add("Включить / выключить",null,delegate{Toggle();});cm.Items.Add("Выход",null,delegate{Close();});tray.ContextMenuStrip=cm;
 Resize+=delegate{if(WindowState==FormWindowState.Minimized)Hide();};
 FormClosing+=delegate(object o,FormClosingEventArgs e){if(busy){ending=true;e.Cancel=true;foot.Text="Завершаю проверку…";return;}Stop();tray.Visible=false;tray.Dispose();};
 int saved=0;try{int.TryParse(File.ReadAllText(settings),out saved);}catch{}
 mode=Math.Max(0,Math.Min(2,saved));UpdateUI();
 timer.Interval=1000;timer.Tick+=delegate{if(busy)return;if(child!=null&&!Running){Stop();UpdateUI();foot.Text="Фильтр завершился. Проверь другие сетевые программы.";}if(Running&&mode==0&&DateTime.Now>=next)Check();};timer.Start();
 }
 void Restore(){Show();WindowState=FormWindowState.Normal;Activate();}
 void SelectMode(int m){if(busy)return;if(Running){foot.Text="Сначала выключи фильтр, затем выбери режим.";return;}mode=m;try{Directory.CreateDirectory(Path.GetDirectoryName(settings));File.WriteAllText(settings,m.ToString());}catch{}UpdateUI();}
 void UpdateUI(){
 bool on=Running;
 status.Text=on?"Фильтр включён":"Фильтр выключен";status.ForeColor=on?mint:light;
 note.Text=on?"Чтобы сменить режим, выключи фильтр.":mode==0?"Автоподбор для каждого сервиса раз в минуту.":"Фиксированный профиль без автопереключения.";
 toggle.Text=on?"Выключить":"Включить";toggle.BackColor=on?C("324355"):mint;toggle.ForeColor=on?light:ink;
 tray.Text="super-zapret • "+status.Text;
 for(int i=0;i<3;i++){tabs[i].BackColor=i==mode?C("21544F"):card;tabs[i].ForeColor=i==mode?mint:dim;tabs[i].Enabled=!busy;}
 for(int i=0;i<5;i++)rules[i].Text=!on?"—":(mask&(1<<i))!=0?"Резервный":"Быстрый";
 toggle.Enabled=check.Enabled=!busy;
 }
 void Done(){busy=false;UpdateUI();if(ending)Close();}
 void Error(Exception e){Restore();foot.Text=e.GetBaseException().Message;tip.SetToolTip(foot,foot.Text);}
 async void Toggle(){
 if(busy)return;
 if(Running){Stop();UpdateUI();foot.Text="Фильтр остановлен. В таблице остался последний замер.";return;}
 try{
 Verify();if(Active())throw new Exception("Сначала закрой другой запущенный Zapret.");
 if(!Admin){Process.Start(new ProcessStartInfo(Application.ExecutablePath,"/start"+mode){UseShellExecute=true,Verb="runas"});Close();return;}
 busy=true;UpdateUI();status.Text="Запуск…";mask=mode==2?-1:0;cool=DateTime.MinValue;
 await Task.Run(()=>Switch(mask));Done();if(!ending)Check();
 }catch(Exception e){Error(e);Done();}
 }
 async void Check(){
 if(busy)return;busy=true;UpdateUI();foot.Text="Проверяю 10 адресов…";
 try{
 var x=await Test();
 if(mode==0&&Running&&!ending&&DateTime.Now>=cool&&x.Any(v=>v==0)){
 foot.Text="Повторная проверка недоступных адресов…";await Task.Delay(1500);var retry=await Test();int bad=0;
 for(int i=0;i<5;i++)if(Score(x,i)<2&&Score(retry,i)<2)bad|=1<<i;
 x=retry;
 if(bad!=0&&!ending){
 foot.Text="Проверяю другой профиль…";int candidate=mask^bad;
 try{
 await Task.Run(()=>Switch(candidate));var y=await Test();int keep=mask;
 for(int i=0;i<5;i++)if((bad&(1<<i))!=0&&Score(y,i)>Score(x,i))keep^=1<<i;
 if(keep!=candidate){await Task.Run(()=>Switch(keep));y=await Test();}
 mask=keep;x=y;
 }catch{Switch(mask);throw;}
 cool=DateTime.Now.AddMinutes(5);
 }}
 for(int i=0;i<5;i++){
 int n=Score(x,i);results[i].Text=n+" из 2";results[i].ForeColor=n==2?mint:amber;
 times[i].Text=n==0?"—":Math.Max(x[i*2],x[i*2+1])+" мс";
 string detail=String.Join("\n",new[]{2*i,2*i+1}.Select(k=>urls[k]+"  "+(x[k]>0?x[k]+" мс":"нет подтверждения")));
 tip.SetToolTip(results[i],detail);tip.SetToolTip(times[i],detail);}
 foot.Text=DateTime.Now.ToString("HH:mm:ss")+"   •   Время более медленного ответа. Наведи на результат для подробностей.";
 }catch(Exception e){Error(e);}finally{next=DateTime.Now.AddMinutes(1);Done();}
 }
 [STAThread] static int Main(string[] args){
 Application.EnableVisualStyles();ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 string arg=args.Length==0?"":args[0];
 try{
 Verify();
 if(arg=="/verify")return 0;
 if(arg=="/trial"){
 int sum=0;
 try{foreach(int m in new[]{0,-1,5}){Switch(m);var v=Test().Result;sum<<=10;for(int i=0;i<10;i++)if(v[i]==0)sum|=1<<i;}return sum;}finally{Stop();}}
 var form=new Menu();
 if(arg=="/smoke" && Admin){int rc=1;form.Shown+=async delegate{form.mode=1;form.toggle.PerformClick();while(form.busy)await Task.Delay(150);if(Running){form.Hide();form.Restore();form.toggle.PerformClick();if(!Running)rc=0;}form.Close();};Application.Run(form);return rc;} if(arg=="/preview"){
 form.Shown+=async delegate{form.Check();while(form.busy)await Task.Delay(150);
 using(var bmp=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(Path.Combine(root,"preview.png"));}form.Close();};}
 if(Admin&&new[]{"/start0","/start1","/start2"}.Contains(arg))form.Shown+=delegate{form.SelectMode(arg[6]-'0');form.Toggle();};
 Application.Run(form);return 0;
 }catch(Exception e){if(arg!="/trial"&&arg!="/verify")MessageBox.Show(e.Message,"super-zapret");return 1100000000;}
 }
}



