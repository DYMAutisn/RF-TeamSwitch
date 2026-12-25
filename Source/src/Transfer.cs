using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace TeamSwitch
{
    // Match the game's dense indices. Only the last actor of the source team
    // changes index; nobody else needs renumbering. Invoked on button clicks only.
    internal static class Transfer
    {
        const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        static FieldInfo Field(Type t, string name) => t.GetField(name, Flags) ?? throw new MissingFieldException(t.Name,name);
        static MethodInfo Method(string name) => typeof(ActorManager).GetMethod(name,Flags) ?? throw new MissingMethodException(name);
        static readonly FieldInfo Counts = Field(typeof(ActorManager),"nextActorIndexTeam");
        static readonly FieldInfo Rows = Field(typeof(ScoreboardUi),"entriesOfTeam");
        static readonly FieldInfo Selection = Field(typeof(MinimapUi),"selectedSpawnPoint");
        static readonly FieldInfo I0 = Field(typeof(ActorManager),"interactionIteratorTeam0");
        static readonly FieldInfo I1 = Field(typeof(ActorManager),"interactionIteratorTeam1");
        static readonly FieldInfo Sight = Field(typeof(ActorManager),"actorsCanSeeEachOther");
        static readonly FieldInfo Distance = Field(typeof(ActorManager),"actorsDistance");
        static readonly MethodInfo Resize = Method("SetupLookupTables2d");
        static readonly MethodInfo ResetPlayer = Method("SetupLookupTablesPlayerTeam");
        static readonly MethodInfo Timing = Method("UpdateInteractionTime");

        static void Reset(ActorManager manager)
        {
            I0.SetValue(manager,0);
            I1.SetValue(manager,0);
            ResetPlayer.Invoke(manager,null);
            Timing.Invoke(manager,null);
        }

        internal static void Move(int target)
        {
            Actor p = LocalPlayer.actor;
            ActorManager m = ActorManager.instance;
            var board = ScoreboardUi.instance;
            if (p == null || !p.dead || p.isScheduledToSpawn || m == null || board == null || MinimapUi.instance == null)
                throw new InvalidOperationException("Deployment not ready or spawn already queued");
            int old = p.team;
            if (target < 0 || target > 1 || old != 1-target || old != GameManager.PlayerTeam()) return;
            var src = ActorManager.ActorsOnTeam(old);
            var dst = ActorManager.ActorsOnTeam(target);
            var counts = (int[])Counts.GetValue(m);
            int slot = p.teamActorIndex, last = src.Count-1, next = dst.Count;
            if (slot < 0 || slot > last || src[slot] != p || src[last].teamActorIndex != last ||
                counts[old] != src.Count || counts[target] != next || dst.Contains(p) ||
                ActorManager.AliveActorsOnTeam(old).Contains(p) || ActorManager.AliveActorsOnTeam(target).Contains(p))
                throw new InvalidOperationException("Inconsistent team roster; no changes made");
            var tail = src[last];
            var rows = (Dictionary<int,List<ScoreboardActorEntry>>)Rows.GetValue(board);
            var entry = p.scoreboardEntry;
            int index = rows[old].IndexOf(entry);
            var panel = target==0 ? board.team0Panel : board.team1Panel;
            if (entry == null || panel == null || index < 0 || rows[target].Contains(entry))
                throw new InvalidOperationException("Unsupported scoreboard; no changes made");
            var parent = entry.transform.parent;
            int sibling = entry.transform.GetSiblingIndex();
            var selected = (SpawnPoint)Selection.GetValue(MinimapUi.instance);
            var sight = (bool[,])Sight.GetValue(m);
            var distance = (float[,])Distance.GetValue(m);
            if (sight == null || distance == null || sight.GetLength(old)<=last || sight.GetLength(target)<next ||
                sight.GetLength(0)!=distance.GetLength(0) || sight.GetLength(1)!=distance.GetLength(1))
                throw new InvalidOperationException("AI tables not ready");
            var gp = GameManager.instance.gameModeParameters;
            // Reserve before removing anything. Reuse the score entry, including its statistics.
            dst.Add(p);
            src[slot] = tail;
            src.RemoveAt(last);
            tail.teamActorIndex = slot;
            p.teamActorIndex = next;
            counts[old]--; counts[target]++;
            p.team = gp.playerTeam = target;
            try
            {
                rows[target].Add(entry);
                rows[old].RemoveAt(index);
                entry.transform.SetParent(panel,false);
                ActorManager.ApplyGlobalTeamSkin(p);
                MinimapUi.SelectSpawnPoint(null);
                Reset(m);
                // Rebuild only when crossing a capacity boundary. Otherwise preserve
                // bot-to-bot data and invalidate only the new player's row/column.
                if (next >= sight.GetLength(target)) Resize.Invoke(m,null);
                else FixPairs(sight,distance,old,slot,last,next);
            }
            catch
            {
                dst.RemoveAt(next);
                src.Add(tail);
                src[slot]=p;
                tail.teamActorIndex=last;
                p.teamActorIndex=slot;
                counts[old]++; counts[target]--;
                p.team=gp.playerTeam=old;
                rows[target].Remove(entry);
                if (!rows[old].Contains(entry)) rows[old].Insert(index,entry);
                Sight.SetValue(m,sight); Distance.SetValue(m,distance);
                Restore(()=>Reset(m));
                Restore(()=>{ entry.transform.SetParent(parent,false); entry.transform.SetSiblingIndex(sibling); });
                Restore(()=>MinimapUi.SelectSpawnPoint(selected));
                Restore(()=>ActorManager.ApplyGlobalTeamSkin(p));
                throw;
            }
        }

        static void Restore(Action action)
        {
            try { action(); } catch(Exception e) { Debug.LogException(e); }
        }

        internal static void FixPairs(bool[,] seen, float[,] dist, int old, int slot, int last, int next)
        {
            if (slot != last)
                for (int j=0; j<next; j++)
                    if (old==0) { seen[slot,j]=seen[last,j]; dist[slot,j]=dist[last,j]; }
                    else { seen[j,slot]=seen[j,last]; dist[j,slot]=dist[j,last]; }
            for (int i=0; i<=last; i++)
                if (old==0) { seen[i,next]=false; dist[i,next]=float.MaxValue; }
                else { seen[next,i]=false; dist[next,i]=float.MaxValue; }
        }
    }
}

