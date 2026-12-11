using System;
using System.Collections.Generic;
namespace StickmanVR.Game {
 [Serializable] public class MissionData {
  public int number; public string title; public string location; public string objective; public string briefing;
  public string[] props; public string[] choices; public string[] outcomes;
 }
 public static class MissionCatalog {
  static readonly string[] Locations={"The Grand Museum","Clockwork Tower","Skyline Casino","Subterranean Lab","Royal Train","Desert Research Base","Floating Fortress","Arctic Vault","Neon Spaceport","The Sunken Archive"};
  static readonly string[] Objectives={"recover the missing prototype","rescue the captured inventor","retrieve the coded ledger","stop the runaway machine","find the hidden power core","deliver the mysterious package","expose the double agent","escape before the lockdown","secure the lost map","swap the priceless exhibit"};
  static readonly string[][] PropSets={
   new[]{"Magnetic key","Foam decoy","Tiny drone"},new[]{"Clockwork wrench","Smoke capsule","Spring boots"},new[]{"VIP badge","Hologram coin","Grapple launcher"},new[]{"Scanner tablet","Cooling canister","Rubber duck"},new[]{"Conductor whistle","Parcel hook","Ticket punch"},new[]{"Signal beacon","Sand sled","Solar mirror"},new[]{"Gravity glove","Shield disc","Zipline spool"},new[]{"Thermal lens","Ice anchor","Warm blanket"},new[]{"Access prism","Pulse magnet","Cargo tag"},new[]{"Pressure gauge","Pearl lantern","Bubble shield"}
  };
  public static List<MissionData> CreateAll(){
   var list=new List<MissionData>(100);
   for(int i=0;i<100;i++){int l=i/10,o=i%10; string loc=Locations[l], objective=Objectives[o];
    list.Add(new MissionData{number=i+1,title=$"{loc}: Operation {i+1:00}",location=loc,objective=objective,
     briefing=$"Your assignment: {objective} at {loc}. Explore, speak with the crew, collect gear, then choose your approach.",
     props=(string[])PropSets[l].Clone(),
     choices=new[]{"Careful approach: plan and use a disguise.","Bold approach: improvise with nearby equipment.","Unexpected approach: try an unusual gadget."},
     outcomes=new[]{"Clean getaway! Preparation paid off and the crew completed the objective.","Chaotic success! The plan went sideways, but quick thinking saved the mission.","A spectacular detour! The gadget caused a surprise and opened another route."}});
   } return list;
  }
 }
}
