using System;
using System.IO;
using System.Xml.Serialization;
using SimRig.LmuIgnition;
class SettingsTests {
 static void Check(bool value,string label){if(!value)throw new Exception(label);}
 static void Invalid(Settings s){try{s.Validate();}catch(ArgumentException){return;}throw new Exception("Invalid configuration accepted");}
 static void Main(){
  var s=new Settings();s.Validate();Check(!s.Enabled,"fresh installation must be disabled");
  Invalid(new Settings{Enabled=true});Invalid(new Settings{ButtonNumber=0});Invalid(new Settings{ButtonNumber=129});Invalid(new Settings{VirtualKey=0x5B});
  s=new Settings{Enabled=true,DeviceId=Guid.NewGuid().ToString(),ButtonNumber=128,Inverted=true,VirtualKey=0x7B};s.Validate();
  var serializer=new XmlSerializer(typeof(Settings));var writer=new StringWriter();serializer.Serialize(writer,s);
  var loaded=(Settings)serializer.Deserialize(new StringReader(writer.ToString()));loaded.Validate();
  Check(loaded.DeviceId==s.DeviceId&&loaded.ButtonNumber==128&&loaded.Inverted&&loaded.VirtualKey==0x7B&&loaded.Enabled,"settings round trip");
  Check(KeyNames.Name(0x49)=="I"&&KeyNames.Name(0x70)=="F1"&&KeyNames.Name(0x7B)=="F12","key names");
  Console.WriteLine("Settings validation and serialization checks passed.");
 }
}
