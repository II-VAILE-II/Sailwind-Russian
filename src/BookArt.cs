using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SailwindLocal
{
    public static class BookArt
    {
        private static readonly Dictionary<string, string> files =
            new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<Texture, Texture2D> replacements =
            new Dictionary<Texture, Texture2D>();
        private static readonly Dictionary<Texture, Texture> originals =
            new Dictionary<Texture, Texture>();
        private static readonly HashSet<string> failed = new HashSet<string>(StringComparer.Ordinal);
        private static readonly int mainTex = Shader.PropertyToID("_MainTex");
        private static bool russian;

        public static void Init(string pngDir)
        {
            SetLanguage(false);
            files.Clear();
            failed.Clear();
            if (String.IsNullOrEmpty(pngDir) || !Directory.Exists(pngDir))
                return;

            foreach (string path in Directory.GetFiles(pngDir, "*.png"))
                files[Path.GetFileNameWithoutExtension(path)] = path;
        }

        public static void SetLanguage(bool ru)
        {
            russian = ru;
            ApplyLoaded();
        }

        public static void ApplyLoaded()
        {
            if ((!russian || files.Count == 0) && replacements.Count == 0)
                return;

            var visible = new HashSet<Texture>();
            foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (!material || !material.shader || !material.HasProperty(mainTex))
                    continue;

                Texture current = material.mainTexture;
                if (!current)
                    continue;

                Texture target = Select(current);
                if (target != current)
                    material.mainTexture = target;
                if (target && originals.ContainsKey(target))
                    visible.Add(target);
            }

            // A scene unload or a language change can release both the uploaded
            // PNG and its original asset once no material uses the substitution.
            foreach (var source in new List<Texture>(replacements.Keys))
            {
                Texture2D replacement = replacements[source];
                if (replacement && visible.Contains(replacement))
                    continue;
                originals.Remove(replacement);
                replacements.Remove(source);
                if (replacement)
                    UnityEngine.Object.Destroy(replacement);
            }
        }

        // Called where the game assigns a page to its material, also on page turns.
        public static void Assign(Material mat, Texture original)
        {
            if (mat)
                mat.mainTexture = Select(original);
        }

        // The archive contains typography and coordinates only. The original
        // texture can be GPU-only, so use a temporary readable render target.
        private static void FillIllustrations(Texture2D source, Texture2D page, string file)
        {
            string[] regions = File.ReadAllLines(file);
            if (regions.Length == 0) { page.Apply(page.mipmapCount > 1, true); return; }
            RenderTexture previous = RenderTexture.active;
            RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;
                foreach (string line in regions)
                {
                    int[] box = Array.ConvertAll(line.Split(' '), int.Parse);
                    if (box.Length != 4 || box[0] < 0 || box[1] < 0 || box[2] > source.width ||
                        box[3] > source.height || box[0] >= box[2] || box[1] >= box[3])
                        throw new InvalidDataException("Invalid illustration bounds");
                    int x = box[0], y = source.height - box[3];
                    page.ReadPixels(new Rect(x, y, box[2]-x, box[3]-box[1]), x, y, false);
                }
                page.Apply(page.mipmapCount > 1, true);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
            }
        }

        private static Texture Select(Texture current)
        {
            if (!current)
                return current;

            Texture original;
            if (originals.TryGetValue(current, out original))
                return russian || !original ? current : original;
            if (!russian)
                return current;

            string path;
            var source = current as Texture2D;
            if (!source || !files.TryGetValue(source.name, out path) || failed.Contains(path))
                return current;

            Texture2D cached;
            if (replacements.TryGetValue(source, out cached) && cached)
                return cached;

            Texture2D copy = null;
            try
            {
                // These are colour illustrations; their original assets use sRGB.
                // The importer used one mip level for separate pages and a chain
                // for the older four-page atlas.
                copy = new Texture2D(2, 2, TextureFormat.RGBA32, source.mipmapCount > 1, false);
                if (!ImageConversion.LoadImage(copy, File.ReadAllBytes(path), false)
                    || copy.width != source.width || copy.height != source.height)
                    throw new InvalidDataException("Размер или формат PNG не совпадает с оригиналом.");

                string regions = Path.ChangeExtension(path, ".regions");
                if (File.Exists(regions)) FillIllustrations(source, copy, regions);
                else copy.Apply(copy.mipmapCount > 1, true);
                copy.name = source.name + " [ru]";
                copy.filterMode = source.filterMode;
                copy.wrapModeU = source.wrapModeU;
                copy.wrapModeV = source.wrapModeV;
                copy.anisoLevel = source.anisoLevel;
                copy.mipMapBias = source.mipMapBias;
                replacements[source] = copy;
                originals[copy] = source;
                return copy;
            }
            catch (Exception e)
            {
                if (copy)
                    UnityEngine.Object.Destroy(copy);
                failed.Add(path);
                Debug.LogWarning("Sailwind RU: " + Path.GetFileName(path) + ": " + e.Message);
                return current;
            }
        }
    }
}
