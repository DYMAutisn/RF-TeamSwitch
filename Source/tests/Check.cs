using System;
using System.Collections.Generic;
using TeamSwitch;
namespace UnityEngine {
 public class Transform { public Transform parent; public int GetSiblingIndex()=>0; public void SetParent(Transform t,bool f){parent=t;} public void SetSiblingIndex(int i){} }
 public static class Debug { public static void LogException(Exception e){throw e;} }
}
class SpawnPoint {}
class MinimapUi {
 public static MinimapUi instance=new MinimapUi(); public SpawnPoint selectedSpawnPoint;
 public static void SelectSpawnPoint(SpawnPoint s){instance.selectedSpawnPoint=s;}
}
class ScoreboardActorEntry {public UnityEngine.Transform transform=new UnityEngine.Transform();}
class ScoreboardUi {
 public static ScoreboardUi instance; public UnityEngine.Transform team0Panel=new UnityEngine.Transform(),team1Panel=new UnityEngine.Transform();
 public Dictionary<int,List<ScoreboardActorEntry>> entriesOfTeam=new Dictionary<int,List<ScoreboardActorEntry>>{{0,new List<ScoreboardActorEntry>()},{1,new List<ScoreboardActorEntry>()}};
}
class Actor {public int team,teamActorIndex; public bool dead=true,isScheduledToSpawn; public ScoreboardActorEntry scoreboardEntry=new ScoreboardActorEntry();}
class LocalPlayer {public static Actor actor;}
class GameManager {public static GameManager instance=new GameManager(); public GameManager gameModeParameters=>this; public int playerTeam; public static int PlayerTeam()=>instance.playerTeam;}
class ActorManager {
 public static ActorManager instance; public static bool fail;
 public int[] nextActorIndexTeam=new int[2]; public int interactionIteratorTeam0=1,interactionIteratorTeam1=1;
 public bool[,] actorsCanSeeEachOther; public float[,] actorsDistance;
 public List<Actor>[] teams={new List<Actor>(),new List<Actor>()};
 public static List<Actor> ActorsOnTeam(int t)=>instance.teams[t];
 public static List<Actor> AliveActorsOnTeam(int t)=>new List<Actor>();
 public static void ApplyGlobalTeamSkin(Actor a){}
 void UpdateInteractionTime(){}
 void SetupLookupTablesPlayerTeam(){if(fail){fail=false;throw new Exception("injected");}}
 public void SetupLookupTables2d(){int a=Math.Max(64,nextActorIndexTeam[0]),b=Math.Max(64,nextActorIndexTeam[1]);actorsCanSeeEachOther=new bool[a,b];actorsDistance=new float[a,b];}
}
class Check {
 static void Assert(bool ok){if(!ok)throw new Exception("Mismatch");}
 static void Main(){int n=0;
 foreach(int side in new[]{0,1}) foreach(int count in new[]{1,3,64,65}) foreach(int slot in new[]{0,count-1}) {
  var m=ActorManager.instance=new ActorManager(); var b=ScoreboardUi.instance=new ScoreboardUi();
  for(int t=0;t<2;t++)for(int j=0;j<count;j++) { var a=new Actor{team=t,teamActorIndex=j};m.teams[t].Add(a);m.nextActorIndexTeam[t]++;b.entriesOfTeam[t].Add(a.scoreboardEntry);a.scoreboardEntry.transform.parent=t==0?b.team0Panel:b.team1Panel; }
  m.SetupLookupTables2d(); GameManager.instance.playerTeam=side;
  var p=LocalPlayer.actor=m.teams[side][slot]; var score=p.scoreboardEntry;
  for(int k=0;k<50;k++) {
   int before=p.team, to=1-before;var point=MinimapUi.instance.selectedSpawnPoint=new SpawnPoint();
   ActorManager.fail=k%5==0; bool rejected=false;
   try{Transfer.Move(to);}catch(System.Reflection.TargetInvocationException){rejected=true;}
   Assert(rejected==(k%5==0)); Assert(p.team==(rejected?before:to)&&p.team==GameManager.PlayerTeam());
   Assert(MinimapUi.instance.selectedSpawnPoint==(rejected?point:null));
   Assert(score.transform.parent==(p.team==0?b.team0Panel:b.team1Panel));
   Assert(m.teams[0].Count+m.teams[1].Count==2*count);
   for(int t=0;t<2;t++) { Assert(m.teams[t].Count==m.nextActorIndexTeam[t]&&m.teams[t].Count==b.entriesOfTeam[t].Count&&m.teams[t].Count<=m.actorsDistance.GetLength(t)); Assert(b.entriesOfTeam[t].Contains(score)==(p.team==t));
    for(int j=0;j<m.teams[t].Count;j++)Assert(m.teams[t][j].team==t&&m.teams[t][j].teamActorIndex==j); }
   n++;
  }
  p.isScheduledToSpawn=true;try{Transfer.Move(1-p.team);throw new Exception("queued");}catch(InvalidOperationException){}
 }
 for(int side=0;side<2;side++) {
  var seen=new bool[8,8];var d=new float[8,8];
  for(int i=0;i<8;i++)for(int j=0;j<8;j++){seen[i,j]=true;d[i,j]=10*i+j;}
  Transfer.FixPairs(seen,d,side,1,4,3);
  for(int j=0;j<3;j++)Assert(side==0?d[1,j]==40+j:d[j,1]==10*j+4);
  for(int i=0;i<4;i++)Assert(side==0?!seen[i,3]&&d[i,3]==float.MaxValue:!seen[3,i]&&d[3,i]==float.MaxValue);
 }
 Console.WriteLine("PASS: both AI cache directions");
 Console.WriteLine("PASS: "+n+" transfers including 160 injected failures; 16 queued-spawn guards");}
}


