using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
namespace StickmanVR.Game {
 public class StickmanVRBootstrap:MonoBehaviour {
  [SerializeField] private Transform player;
  [SerializeField] private int columns=10;
  [SerializeField] private float tileSpacing=1.35f;
  [SerializeField] private bool buildOnStart=true;
  readonly List<GameObject> generated=new List<GameObject>();
  List<MissionData> missions; TextMesh statusText; int currentMission=-1; bool missionComplete;
  void Start(){
   if(FindFirstObjectByType<XRInteractionManager>()==null)
    new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();
   if(buildOnStart)BuildHub();
  }
  [ContextMenu("Build Museum Hub")] public void BuildHub(){
   ClearGenerated(); missions=MissionCatalog.CreateAll(); currentMission=-1; missionComplete=false;
   CreateBlock("Museum Floor",new Vector3(0,-.15f,0),new Vector3(20,.3f,20),new Color(.18f,.2f,.24f));
   CreateBlock("Back Wall",new Vector3(0,2.5f,9.8f),new Vector3(20,5,.3f),new Color(.12f,.14f,.18f));
   CreateBlock("Left Wall",new Vector3(-9.8f,2.5f,0),new Vector3(.3f,5,20),new Color(.12f,.14f,.18f));
   CreateBlock("Right Wall",new Vector3(9.8f,2.5f,0),new Vector3(.3f,5,20),new Color(.12f,.14f,.18f));
   CreateLabel("STICKMAN VR — MISSION ARCHIVE",new Vector3(0,4.2f,8.9f),.42f,Color.white);
   CreateLabel("Select any of the 100 mission tiles with your controller",new Vector3(0,3.55f,8.85f),.18f,Color.cyan);
   for(int i=0;i<missions.Count;i++){int index=i,row=i/columns,col=i%columns;float x=(col-(columns-1)*.5f)*tileSpacing,z=5.9f-row*tileSpacing;
    GameObject tile=CreateBlock($"Mission {i+1:00}",new Vector3(x,.45f,z),new Vector3(1.12f,.35f,.9f),ColorFor(i));
    AddLabel(tile.transform,$"{i+1:00}",new Vector3(0,.35f,-.05f),.28f,Color.white);AddSelect(tile,()=>LaunchMission(index));
   }
   CreateStickman("Museum Guide",new Vector3(0,0,-7.2f),new Color(.95f,.82f,.25f),"Welcome! Select any of the 100 mission tiles to begin.");
   CreateLabel("100 ORIGINAL OPERATIONS",new Vector3(0,2.5f,-7.1f),.2f,Color.white);
   statusText=CreateLabel("100 missions ready",new Vector3(0,1.8f,-7.05f),.16f,Color.cyan);
  }
  void LaunchMission(int index){
   if(missions==null||index<0||index>=missions.Count)return;
   currentMission=index;missionComplete=false;ClearGenerated();MissionData m=missions[index];
   CreateBlock("Mission Floor",new Vector3(0,-.15f,0),new Vector3(14,.3f,14),new Color(.2f,.22f,.25f));
   CreateBlock("Mission Backdrop",new Vector3(0,2.5f,6.9f),new Vector3(14,5,.25f),new Color(.1f,.13f,.18f));
   CreateLabel(m.title.ToUpperInvariant(),new Vector3(0,4.3f,6.45f),.32f,Color.white);
   CreateLabel(m.briefing,new Vector3(0,3.7f,6.4f),.13f,Color.cyan);
   CreateStickman("Mission Contact",new Vector3(-3.2f,0,1.4f),new Color(.25f,.8f,.95f),"I'm your contact. Grab the gear, then choose one of the three approaches.");
   CreateStickman("Security Officer",new Vector3(3.2f,0,1.4f),new Color(.95f,.35f,.3f),"I'm watching this area. You might be able to distract me.");
   for(int i=0;i<m.props.Length;i++){float x=(i-1)*2.2f;GameObject prop=CreateBlock(m.props[i],new Vector3(x,.65f,-1.2f),new Vector3(.65f,.65f,.65f),ColorFor(i+m.number));
    Rigidbody rb=prop.AddComponent<Rigidbody>();rb.mass=.35f;XRGrabInteractable grab=prop.AddComponent<XRGrabInteractable>();grab.throwOnDetach=true;
    AddLabel(prop.transform,m.props[i],new Vector3(0,.75f,0),.11f,Color.white);
   }
   CreateLabel("CHOOSE YOUR APPROACH — SELECT A STATION",new Vector3(0,2.4f,-5.8f),.2f,Color.yellow);
   for(int i=0;i<3;i++){int choice=i;GameObject station=CreateBlock($"Approach {i+1}",new Vector3((i-1)*3.2f,.65f,-4.1f),new Vector3(2.4f,1.1f,.8f),ColorFor(i+5));
    AddLabel(station.transform,m.choices[i],new Vector3(0,.72f,-.02f),.105f,Color.white);AddSelect(station,()=>CompleteMission(choice));
   }
   statusText=CreateLabel("Mission in progress",new Vector3(0,1.7f,-6.2f),.16f,Color.cyan);CreateReturnStation();
  }
  void CompleteMission(int choice){
   if(missionComplete||currentMission<0)return;missionComplete=true;MissionData m=missions[currentMission];
   if(statusText!=null)statusText.text=$"ENDING {choice+1}: {m.outcomes[choice]}";
   CreateLabel($"MISSION {m.number:00} COMPLETE",new Vector3(0,2.05f,-6.2f),.18f,Color.green);
   PlayerPrefs.SetInt("StickmanVR.Mission."+m.number,1);PlayerPrefs.Save();
  }
  void CreateReturnStation(){GameObject s=CreateBlock("Return to Mission Archive",new Vector3(0,.55f,-6.5f),new Vector3(2.2f,.7f,.5f),new Color(.25f,.35f,.65f));AddLabel(s.transform,"RETURN TO ARCHIVE",new Vector3(0,.55f,0),.13f,Color.white);AddSelect(s,BuildHub);}
  void CreateStickman(string label,Vector3 pos,Color color,string dialogue){
   GameObject root=new GameObject(label);root.transform.position=pos;generated.Add(root);
   Part(root.transform,PrimitiveType.Sphere,new Vector3(0,1.65f,0),new Vector3(.42f,.42f,.42f),color);
   Part(root.transform,PrimitiveType.Cylinder,new Vector3(0,1.05f,0),new Vector3(.18f,.55f,.18f),Color.black);
   Part(root.transform,PrimitiveType.Cylinder,new Vector3(-.28f,1.05f,0),new Vector3(.09f,.45f,.09f),color,new Vector3(0,0,-25));
   Part(root.transform,PrimitiveType.Cylinder,new Vector3(.28f,1.05f,0),new Vector3(.09f,.45f,.09f),color,new Vector3(0,0,25));
   Part(root.transform,PrimitiveType.Cylinder,new Vector3(-.12f,.38f,0),new Vector3(.1f,.42f,.1f),Color.black,new Vector3(0,0,-8));
   Part(root.transform,PrimitiveType.Cylinder,new Vector3(.12f,.38f,0),new Vector3(.1f,.42f,.1f),Color.black,new Vector3(0,0,8));
   GameObject hit=GameObject.CreatePrimitive(PrimitiveType.Capsule);hit.name=label+" Interaction";hit.transform.SetParent(root.transform,false);hit.transform.localPosition=new Vector3(0,1,0);hit.transform.localScale=new Vector3(.65f,1.05f,.65f);hit.GetComponent<Renderer>().enabled=false;
   AddSelect(hit,()=>ShowDialogue(dialogue));AddLabel(root.transform,label,new Vector3(0,2.05f,0),.13f,Color.white);
  }
  void ShowDialogue(string message){if(statusText!=null)statusText.text=message;}
  GameObject CreateBlock(string label,Vector3 pos,Vector3 scale,Color color){GameObject o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=label;o.transform.position=pos;o.transform.localScale=scale;Renderer r=o.GetComponent<Renderer>();r.material=new Material(Shader.Find("Standard"));r.material.color=color;generated.Add(o);return o;}
  void Part(Transform parent,PrimitiveType type,Vector3 pos,Vector3 scale,Color color,Vector3 rotation=default){GameObject p=GameObject.CreatePrimitive(type);p.transform.SetParent(parent,false);p.transform.localPosition=pos;p.transform.localScale=scale;p.transform.localEulerAngles=rotation;p.GetComponent<Renderer>().material.color=color;}
  void AddSelect(GameObject target,UnityEngine.Events.UnityAction action){XRSimpleInteractable interactable=target.AddComponent<XRSimpleInteractable>();interactable.selectEntered.AddListener(_=>action());}
  TextMesh CreateLabel(string text,Vector3 pos,float size,Color color){GameObject o=new GameObject("World Label");o.transform.position=pos;TextMesh t=o.AddComponent<TextMesh>();t.text=text;t.fontSize=48;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=color;generated.Add(o);return t;}
  void AddLabel(Transform parent,string text,Vector3 pos,float size,Color color){GameObject o=new GameObject("Label");o.transform.SetParent(parent,false);o.transform.localPosition=pos;TextMesh t=o.AddComponent<TextMesh>();t.text=text;t.fontSize=40;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=color;}
  Color ColorFor(int seed){return Color.HSVToRGB(Mathf.Repeat(seed*.137f,1f),.58f,.85f);}
  void ClearGenerated(){foreach(GameObject o in generated)if(o!=null)Destroy(o);generated.Clear();statusText=null;}
 }
}
