using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace TeamSwitch
{
    [BepInPlugin("rf.deploymentteamswitch", "TeamSwitch", "0.5.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        readonly TranslatorFont translator = new TranslatorFont();
        readonly Text[] labels = new Text[3];
        RectTransform panel, anchor;
        Font fallback;
        bool failed;
        int lastTeam = -1;
        float nextRefresh;

        static bool Ready()
        {
            var ui = LoadoutUi.instance;
            var player = LocalPlayer.actor;
            if (player == null || !player.dead || ui == null || !ui.isActiveAndEnabled ||
                ui.loadoutContainer == null || !ui.loadoutContainer.gameObject.activeInHierarchy ||
                ui.primaryButton == null || !ui.primaryButton.gameObject.activeInHierarchy ||
                GameManager.instance == null || !LoadoutUi.IsOpen() ||
                GameManager.IsSpectating()) return false;
            var plan = BattlePlanUi.instance;
            return plan == null || plan.tacticsPanel == null || !plan.tacticsPanel.gameObject.activeInHierarchy;
        }

        void LateUpdate()
        {
            if (failed) return;
            try
            {
                if (!Ready()) { Hide(); return; }
                var button = LoadoutUi.instance.primaryButton;
                if (panel == null || anchor != button) Create(button);
                PositionPanel();
                int team = GameManager.PlayerTeam();
                if (team != 0 && team != 1) { Hide(); return; }
                if (!panel.gameObject.activeSelf || lastTeam != team || Time.unscaledTime >= nextRefresh)
                    Refresh(team);
                if (!panel.gameObject.activeSelf) panel.gameObject.SetActive(true);
            }
            catch (Exception e) { failed = true; Hide(); Logger.LogError(e); }
        }

        void Hide() { if (panel != null && panel.gameObject.activeSelf) panel.gameObject.SetActive(false); }
        void OnDisable() { Hide(); }
        void OnDestroy() { if (panel != null) Destroy(panel.gameObject); }

        void PositionPanel()
        {
            // Sibling, not a child of the weapon button: avoid its clipping and click handlers.
            var top = anchor.TransformPoint(new Vector3(anchor.rect.xMin,anchor.rect.yMax,0));
            var pos = anchor.parent.InverseTransformPoint(top);
            panel.localPosition = new Vector3(pos.x,pos.y+16,0);
        }

        void Create(RectTransform button)
        {
            if (panel != null) { Hide(); Destroy(panel.gameObject); }
            anchor = button;
            panel = new GameObject("TeamSwitch Panel", typeof(RectTransform)).GetComponent<RectTransform>();
            panel.gameObject.SetActive(false);
            panel.SetParent(anchor.parent, false);
            panel.anchorMin = panel.anchorMax = ((RectTransform)anchor.parent).pivot;
            panel.pivot = Vector2.zero;
            panel.sizeDelta = new Vector2(380,136);
            panel.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var bg = panel.gameObject.AddComponent<Image>();
            bg.raycastTarget = false;
            bg.color = new Color32(25,23,24,255);
            fallback = Resources.GetBuiltinResource<Font>(Application.unityVersion.StartsWith("2022") ? "LegacyRuntime.ttf" : "Arial.ttf");
            for (int i=0; i<3; i++)
            {
                var go = new GameObject(i==0 ? "TEAM" : "Team " + i, typeof(RectTransform));
                var rect = (RectTransform)go.transform;
                rect.SetParent(panel,false);
                rect.sizeDelta = new Vector2(360,40);
                rect.anchoredPosition = new Vector2(0,42-i*42);
                var t = labels[i] = go.AddComponent<Text>();
                t.font = fallback;
                t.alignment = TextAnchor.MiddleCenter;
                t.supportRichText = false;
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 10;
                t.raycastTarget = i != 0;
                if (i==0) { t.text="TEAM"; t.fontStyle=FontStyle.Bold; continue; }
                int target=i-1;
                var b=go.AddComponent<Button>();
                b.targetGraphic=t;
                b.transition=Selectable.Transition.None;
                b.navigation=new Navigation { mode=Navigation.Mode.None };
                b.onClick.AddListener(()=>SelectTeam(target));
            }
        }

        void Refresh(int team)
        {
            int size;
            var font = translator.Read(out size) ?? fallback;
            for(int i=0;i<3;i++)
            {
                var t=labels[i];
                t.font=font;
                t.resizeTextMaxSize=t.fontSize=(size>0?size:18)+(i==0?2:0);
                if(i==0) continue;
                t.text=GameManager.instance.GetTeamName(i-1);
                t.color=i-1==team ? Color.white : new Color32(160,160,160,255);
            }
            lastTeam=team;
            nextRefresh=Time.unscaledTime+1f;
        }

        void SelectTeam(int team)
        {
            try {
                if (!Ready() || GameManager.PlayerTeam()==team) return;
                Transfer.Move(team);
                Refresh(team);
            } catch(Exception e) { Logger.LogError(e); }
        }
    }
}



