using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using GameReaderCommon;
using SimHub.Plugins;
using SharpDX.DirectInput;

namespace SimRig.LmuIgnition {
 [PluginName("Hai-o-Pai Racing — LMU Ignition Sync")]
 [PluginAuthor("Hai-o-Pai Racing")]
 [PluginDescription("Synchronizes a maintained controller switch with LMU ignition after a one-second driving-entry delay.")]
 public sealed class LmuIgnitionPlugin:IPlugin,IDataPlugin,IWPFSettingsV2 {
  public PluginManager PluginManager{get;set;}
  public string LeftMenuTitle{get{return "LMU Ignition Sync";}}
  public ImageSource PictureIcon{get{return null;}}
  readonly object sync=new object();
  readonly SyncGate gate=new SyncGate();readonly EntryDelay entry=new EntryDelay();
  DirectInput input;Joystick controller;Settings settings=new Settings();
  long nextPoll,nextBind,releaseAt,learnUntil;byte pendingKey,pendingScan;
  bool releasePending,learning;bool[] previousButtons;
  bool? lastSwitch;string status="Disabled — select your switch in settings.";
  string learningResult="";

  [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr window,out uint processId);
  [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern uint MapVirtualKey(uint code,uint mapType);
  static long Now(){return Stopwatch.GetTimestamp()*1000/Stopwatch.Frequency;}
  static bool LmuFocused(){uint pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);try{using(var p=Process.GetProcessById((int)pid))return p.ProcessName.Equals("Le Mans Ultimate",StringComparison.OrdinalIgnoreCase);}catch{return false;}}
  void Release(){if(releasePending){keybd_event(pendingKey,pendingScan,2,UIntPtr.Zero);releasePending=false;}}
  void Disconnect(){Release();if(controller!=null){controller.Dispose();controller=null;}gate.Reset();lastSwitch=null;previousButtons=null;}
  void Log(string text){SimHub.Logging.Current.Info("[Hai-o-Pai LMU Ignition] "+text);}
  public void Init(PluginManager manager){lock(sync){PluginManager=manager;input=new DirectInput();try{settings=Settings.Load();}catch(Exception e){settings=new Settings();status="Settings could not be loaded: "+e.Message;Log(status);}}}
  public void End(PluginManager manager){lock(sync){Disconnect();if(input!=null){input.Dispose();input=null;}}}

  public void DataUpdate(PluginManager manager,ref GameData data){lock(sync){
   long now=Now();if(releasePending&&now>=releaseAt)Release();
   if(now<nextPoll || input==null)return;nextPoll=now+50;
   bool inCar=data.GameRunning&&data.NewData!=null&&string.Equals(data.GameName,"LMU",StringComparison.OrdinalIgnoreCase)&&!data.GameInMenu&&!data.GamePaused&&!data.GameReplay;
   bool ready=entry.Tick(inCar,now);
   if(entry.Entered){gate.Reset();Log("Driving entry detected; waiting 1000 ms.");}
   if(!inCar){Release();gate.Reset();}
   if(!settings.Enabled&&!learning){status="Disabled.";return;}
   try {
    if(controller==null){
     if(now<nextBind)return;nextBind=now+3000;
     Guid id;if(!Guid.TryParse(settings.DeviceId,out id)){status="Choose a controller.";return;}
     foreach(var device in input.GetDevices(DeviceClass.GameControl,DeviceEnumerationFlags.AttachedOnly))if(device.InstanceGuid==id){controller=new Joystick(input,id);controller.Acquire();gate.Reset();break;}
     if(controller==null){status="Selected controller disconnected; waiting to reconnect.";return;}
    }
    controller.Poll();var buttons=controller.GetCurrentState().Buttons;
    if(learning){
     if(previousButtons!=null){
      var changed=new List<int>();
      for(int i=0;i<buttons.Length;i++)if(buttons[i]&&(i>=previousButtons.Length||!previousButtons[i]))changed.Add(i+1);
      if(changed.Count==1){settings.ButtonNumber=changed[0];learning=false;learningResult="Detected button "+changed[0]+". Check ON polarity, then Save.";gate.Reset();}
      else if(changed.Count>1){learning=false;learningResult="Several buttons changed. Enter the desired button number manually.";}
     }
     previousButtons=(bool[])buttons.Clone();
     if(now>=learnUntil){learning=false;learningResult="Learning timed out. Use an OFF → ON movement or enter the button number manually.";}
     status="Learning: leave switch OFF briefly, then switch ON.";
     return;
    }
    int index=settings.ButtonNumber-1;
    if(index>=buttons.Length)throw new InvalidOperationException("Selected button is not available on this controller.");
    bool desired=buttons[index]^settings.Inverted;
    if(lastSwitch!=desired){lastSwitch=desired;Log("Switch="+(desired?"ON":"OFF"));}
    if(!inCar){status="Switch="+(desired?"ON":"OFF")+"; waiting for driving entry.";return;}
    int ignition=data.NewData.EngineIgnitionOn;
    if(ignition<0){Release();gate.Reset();status="Ignition telemetry unavailable; no key sent.";return;}
    bool actual=ignition!=0;
    status="Switch="+(desired?"ON":"OFF")+" | LMU="+(actual?"ON":"OFF")+(ready?"":" | Waiting 1 second");
    bool focused=LmuFocused();if(!focused){Release();status+=" | Waiting for LMU focus";}
    if(gate.Tick(desired,actual,now,ready&&!releasePending&&focused)){
     pendingKey=(byte)settings.VirtualKey;pendingScan=(byte)MapVirtualKey(pendingKey,0);
     if(pendingScan==0)throw new InvalidOperationException("No keyboard scan code found for the selected ignition key.");
     keybd_event(pendingKey,pendingScan,0,UIntPtr.Zero);releasePending=true;releaseAt=now+100;
     Log("Request "+(desired?"ON":"OFF")+" via "+KeyNames.Name(pendingKey));
    }
   }catch(Exception e){Disconnect();status=e.Message;nextBind=now+3000;Log("Input unavailable: "+e.Message);}
  }}

  sealed class DeviceChoice {public string Id,Name;public override string ToString(){return Name;}}
  public Control GetWPFSettingsControl(PluginManager manager){
   var panel=new StackPanel{Margin=new Thickness(18),MaxWidth=650,HorizontalAlignment=HorizontalAlignment.Left};
   panel.Children.Add(new TextBlock{Text="Hai-o-Pai Racing · LMU Ignition Sync",FontSize=22,Margin=new Thickness(0,0,0,12)});
   panel.Children.Add(new TextBlock{Text="Test build 0.1.0 · Configure with LMU closed. A maintained ON/OFF switch is required.",TextWrapping=TextWrapping.Wrap});
   var enabled=new CheckBox{Content="Enable synchronization",Margin=new Thickness(0,12,0,8)};
   var deviceBox=new ComboBox{MinWidth=420,Margin=new Thickness(0,4,0,8)};
   var buttonBox=new TextBox{Width=90,HorizontalAlignment=HorizontalAlignment.Left};
   var inverted=new CheckBox{Content="Invert switch (released means ON)",Margin=new Thickness(0,8,0,8)};
   var keyBox=new ComboBox{Width=90,HorizontalAlignment=HorizontalAlignment.Left};
   var keys=new List<int>();for(int k=0x30;k<=0x39;k++)keys.Add(k);for(int k=0x41;k<=0x5A;k++)keys.Add(k);for(int k=0x70;k<=0x7B;k++)keys.Add(k);
   foreach(int k in keys)keyBox.Items.Add(KeyNames.Name(k));
   lock(sync){enabled.IsChecked=settings.Enabled;buttonBox.Text=settings.ButtonNumber.ToString();inverted.IsChecked=settings.Inverted;keyBox.SelectedIndex=keys.IndexOf(settings.VirtualKey);}
   var feedback=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,12,0,8)};
   var live=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,12,0,8)};
   Action refresh=()=>{lock(sync){deviceBox.Items.Clear();if(input==null)return;foreach(var d in input.GetDevices(DeviceClass.GameControl,DeviceEnumerationFlags.AttachedOnly)){var choice=new DeviceChoice{Id=d.InstanceGuid.ToString(),Name=d.ProductName};deviceBox.Items.Add(choice);if(choice.Id==settings.DeviceId)deviceBox.SelectedItem=choice;}}};
   var refreshButton=new Button{Content="Refresh controllers",Margin=new Thickness(0,4,0,8)};refreshButton.Click+=(s,e)=>{try{refresh();}catch(Exception ex){feedback.Text=ex.Message;}};
   var learn=new Button{Content="Learn switch (15 seconds)",Margin=new Thickness(0,8,0,8)};
   learn.Click+=(s,e)=>{lock(sync){var d=deviceBox.SelectedItem as DeviceChoice;if(d==null){feedback.Text="Choose a controller first.";return;}Disconnect();settings.Enabled=false;enabled.IsChecked=false;settings.DeviceId=d.Id;learning=true;previousButtons=null;learningResult="";learnUntil=Now()+15000;nextBind=0;feedback.Text="Move the switch OFF, wait briefly, then ON. Synchronization is disabled during learning.";}};
   var save=new Button{Content="Save settings",Margin=new Thickness(0,8,0,8)};
   save.Click+=(s,e)=>{try{lock(sync){var d=deviceBox.SelectedItem as DeviceChoice;int number;if(!int.TryParse(buttonBox.Text,out number))throw new ArgumentException("Enter a button number.");var next=new Settings{Enabled=enabled.IsChecked==true,DeviceId=d==null?"":d.Id,ButtonNumber=number,Inverted=inverted.IsChecked==true,VirtualKey=keyBox.SelectedIndex<0?0:keys[keyBox.SelectedIndex]};next.Validate();next.Save();Disconnect();settings=next;learning=false;entry.Tick(false,Now());nextBind=0;feedback.Text="Saved. Check the live switch state before entering the car.";}}catch(Exception ex){feedback.Text=ex.Message;}};
   panel.Children.Add(enabled);panel.Children.Add(new TextBlock{Text="Controller"});panel.Children.Add(deviceBox);panel.Children.Add(refreshButton);
   panel.Children.Add(new TextBlock{Text="Button number (1-based, like the Windows controller panel)"});panel.Children.Add(buttonBox);panel.Children.Add(learn);panel.Children.Add(inverted);
   panel.Children.Add(new TextBlock{Text="LMU ignition key (must match the binding in LMU)"});panel.Children.Add(keyBox);panel.Children.Add(save);panel.Children.Add(feedback);panel.Children.Add(live);
   panel.Children.Add(new TextBlock{Text="Entry delay: 1 second. Key presses only go to focused LMU. SimHub must remain running. If the initial switch state is wrong, move it once OFF → ON; some controllers do not report held inputs immediately.",TextWrapping=TextWrapping.Wrap});
   try{refresh();}catch(Exception ex){feedback.Text=ex.Message;}
   var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(200)};
   timer.Tick+=(s,e)=>{lock(sync){live.Text=status;if(learningResult.Length>0){feedback.Text=learningResult;buttonBox.Text=settings.ButtonNumber.ToString();learningResult="";}}};
   var view=new UserControl{Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
   view.Loaded+=(s,e)=>timer.Start();view.Unloaded+=(s,e)=>timer.Stop();return view;
  }
 }
}
