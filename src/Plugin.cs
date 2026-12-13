using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SailwindLocal
{
    [BepInPlugin("local.sailwind.russian","Sailwind — Русский язык","1.0.2")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance { get; private set; }
        ConfigEntry<bool> russian;
        float nextScan;
        bool changedScene, initialNotice=true;
        float noticeUntil;
        void Awake()
        {
            Instance=this;
            string dir=Path.GetDirectoryName(Info.Location);
            Words.Load(Path.Combine(dir,"dictionary.lang"));
            BookArt.Init(Path.Combine(dir,"Textures"));
            russian=Config.Bind("Language","Russian",true,"Русский при true, English при false. F2 переключает язык в игре.");
            View.Start();
            SetLanguage();
            SceneManager.sceneLoaded+=Loaded;
            Logger.LogInfo("Language: "+(Words.Russian?"RU":"EN")+"; F2 switches language.");
        }
        void Loaded(Scene s, LoadSceneMode mode) { changedScene=true; }
        void SetLanguage()
        {
            Words.SetLanguage(russian.Value);
            View.Refresh();
            BookArt.SetLanguage(russian.Value);
        }
        public void ToggleLanguage()
        {
            russian.Value=!russian.Value;
            Config.Save();
            SetLanguage();
            noticeUntil=Time.realtimeSinceStartup+2.4f;
            Logger.LogInfo("Language: "+(Words.Russian?"RU":"EN"));
        }
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.F2)) ToggleLanguage();
            if(changedScene)
            {
                changedScene=false;
                View.Refresh();
                BookArt.ApplyLoaded();
                if(initialNotice && SceneManager.GetActiveScene().buildIndex!=0)
                {
                    initialNotice=false;
                    noticeUntil=Time.realtimeSinceStartup+7;
                }
            }
            if(Time.unscaledTime>=nextScan)
            {
                nextScan=Time.unscaledTime+1.2f;
                View.Discover();
            }
        }
        void OnGUI()
        {
            if(Time.realtimeSinceStartup<noticeUntil)
                GUI.Box(new Rect(Screen.width-205,12,193,26),Words.Russian?"Русский  ·  F2 → English":"English  ·  F2 → Русский");
        }
        void OnDestroy() { SceneManager.sceneLoaded-=Loaded; }
    }
}
