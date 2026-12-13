using System;
using System.Collections.Generic;
using UnityEngine;

namespace SailwindLocal
{
    public static class View
    {
        sealed class Entry
        {
            public string source, display;
            public Font font;
            public Material material;
            public bool changedFont;
        }
        static readonly Dictionary<TextMesh,Entry> entries=new Dictionary<TextMesh,Entry>();
        static readonly Dictionary<string,Font> fonts=new Dictionary<string,Font>();
        static readonly Dictionary<Material,Dictionary<Font,Material>> materials=new Dictionary<Material,Dictionary<Font,Material>>();
        static readonly HashSet<string> localFonts=new HashSet<string> { "Polo-SemiBold","AlexBrush-Regular","KaushanScript-Regular","Callimundial","IMMORTAL","ArchitectsDaughter" };
        static bool ready;
        public static void Start() { ready=true; Font.textureRebuilt+=Rebuilt; }
        static void Rebuilt(Font f)
        {
            foreach(var variants in materials.Values)
            {
                Material mat;
                if(variants.TryGetValue(f,out mat) && mat!=null && f.material!=null) mat.mainTexture=f.material.mainTexture;
            }
        }
        static Font FontFor(Font f)
        {
            string name=f==null?"":f.name;
            if(f!=null && !localFonts.Contains(name) && f.HasCharacter('Я') && f.HasCharacter('ё')) return f;
            string family=name=="IMMORTAL" || name=="Callimundial" || name=="AlexBrush-Regular" || name=="KaushanScript-Regular" ? "Georgia" : "Segoe UI";
            Font result;
            if(!fonts.TryGetValue(family,out result))
            {
                result=Font.CreateDynamicFontFromOSFont(new[]{family,"Arial"},16);
                fonts[family]=result;
            }
            return result;
        }
        static bool Cyrillic(string text)
        {
            foreach(char c in text) if(c>='\u0400' && c<='\u04ff') return true;
            return false;
        }
        static void Typeface(TextMesh mesh,Entry e,bool ru)
        {
            if (ru==e.changedFont) return;
            Renderer renderer=mesh.GetComponent<Renderer>();
            if(ru)
            {
                Font replacement=FontFor(mesh.font);
                if(replacement==null || mesh.font==replacement) return;
                e.font=mesh.font;
                e.material=renderer==null?null:renderer.sharedMaterial;
                mesh.font=replacement;
                if (renderer!=null)
                {
                    Material material=replacement.material;
                    if (e.material!=null && e.material.HasProperty("_MainTex"))
                    {
                        Dictionary<Font,Material> variants;
                        if(!materials.TryGetValue(e.material,out variants)) materials[e.material]=variants=new Dictionary<Font,Material>();
                        if(!variants.TryGetValue(replacement,out material) || material==null)
                        {
                            material=new Material(e.material);
                            material.mainTexture=replacement.material.mainTexture;
                            variants[replacement]=material;
                        }
                    }
                    renderer.sharedMaterial=material;
                }
            }
            else
            {
                mesh.font=e.font;
                if(renderer!=null) renderer.sharedMaterial=e.material;
                e.font=null; e.material=null;
            }
            e.changedFont=ru;
        }
        static void Apply(TextMesh mesh, Entry entry,string source)
        {
            string display=Words.Display(source);
            entry.source=source;
            entry.display=display;
            Typeface(mesh,entry,Words.Russian && !String.IsNullOrEmpty(display) && Cyrillic(display) && source!=display);
            if (mesh.text!=display) mesh.text=display;
        }
        // The game can build a label using its own previous text (including +=).
        // Keep that API in the game's language, independent of rendered glyphs.
        public static string Read(TextMesh mesh)
        {
            Entry entry;
            string current=mesh.text;
            return ready && entries.TryGetValue(mesh,out entry) && current==entry.display ? entry.source : current;
        }
        public static void Write(TextMesh mesh,string source)
        {
            if(!ready) { mesh.text=source; return; }
            Entry e;
            if(!entries.TryGetValue(mesh,out e)) entries[mesh]=e=new Entry();
            else if(e.source==source && mesh.text==e.display) return;
            Apply(mesh,e,source);
        }
        public static void Refresh()
        {
            var dead=new List<TextMesh>();
            foreach(var pair in entries) if(pair.Key==null) dead.Add(pair.Key);
            foreach(var key in dead) entries.Remove(key);
            foreach(var mesh in Resources.FindObjectsOfTypeAll<TextMesh>())
            {
                if(mesh==null || !mesh.gameObject.scene.IsValid()) continue;
                Entry e;
                if(!entries.TryGetValue(mesh,out e)) entries[mesh]=e=new Entry();
                string source=mesh.text==e.display ? e.source : mesh.text;
                Apply(mesh,e,source);
            }
        }
        public static void Discover()
        {
            foreach(var mesh in UnityEngine.Object.FindObjectsOfType<TextMesh>())
            {
                Entry e;
                if(!entries.TryGetValue(mesh,out e)) Write(mesh,mesh.text);
                else if(e.display!=mesh.text) Apply(mesh,e,mesh.text);
            }
        }
    }
}
