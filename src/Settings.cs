using System;
using System.IO;
using System.Xml.Serialization;

namespace SimRig.LmuIgnition {
 public sealed class Settings {
  public bool Enabled;
  public string DeviceId = "";
  public int ButtonNumber = 1;
  public bool Inverted;
  public int VirtualKey = 0x49;
  public static string FilePath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HaiOPaiRacing", "LmuIgnitionSync", "settings.xml"); } }
  public void Validate() {
   Guid id;
   if(ButtonNumber<1 || ButtonNumber>128)throw new ArgumentException("Button number must be between 1 and 128.");
   if(!KeyNames.IsSupported(VirtualKey))throw new ArgumentException("Choose a supported ignition key.");
   if(Enabled && !Guid.TryParse(DeviceId,out id))throw new ArgumentException("Select a controller before enabling synchronization.");
  }
  public static Settings Load() {
   if(!File.Exists(FilePath))return new Settings();
   using(var stream=File.OpenRead(FilePath)) {
    var value=(Settings)new XmlSerializer(typeof(Settings)).Deserialize(stream);value.Validate();return value;
   }
  }
  public void Save() {
   Validate();Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
   var temporary=FilePath+".tmp";
   using(var stream=File.Create(temporary))new XmlSerializer(typeof(Settings)).Serialize(stream,this);
   if(File.Exists(FilePath))File.Replace(temporary,FilePath,null);else File.Move(temporary,FilePath);
  }
 }
 public static class KeyNames {
  public static bool IsSupported(int key){return (key>=0x30&&key<=0x39)||(key>=0x41&&key<=0x5A)||(key>=0x70&&key<=0x7B);}
  public static string Name(int key){return key>=0x70 ? "F"+(key-0x6F) : ((char)key).ToString();}
 }
}
