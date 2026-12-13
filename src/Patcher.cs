using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;

public static class SailwindRussianPatcher
{
    public static IEnumerable<string> TargetDLLs { get { yield return "Assembly-CSharp.dll"; } }
    static IEnumerable<TypeDefinition> All(IEnumerable<TypeDefinition> types)
    {
        foreach(var t in types) { yield return t; foreach(var child in All(t.NestedTypes)) yield return child; }
    }
    public static void Patch(AssemblyDefinition game)
    {
        var module=game.MainModule;
        var runtime=new AssemblyNameReference("Sailwind.Russian.Core",new System.Version(0,0,0,0));
        module.AssemblyReferences.Add(runtime);
        var view=new TypeReference("SailwindLocal","View",module,runtime);
        var book=new TypeReference("SailwindLocal","BookArt",module,runtime);
        foreach(var t in All(module.Types))
        foreach(var m in t.Methods)
        {
            if(!m.HasBody) continue;
            foreach(var i in m.Body.Instructions)
            {
                if(i.OpCode!=OpCodes.Callvirt && i.OpCode!=OpCodes.Call) continue;
                var original=i.Operand as MethodReference;
                if(original==null) continue;
                string n=original.Name, type=original.DeclaringType.FullName;
                bool text=type=="UnityEngine.TextMesh" && (n=="get_text" || n=="set_text");
                bool art=type=="UnityEngine.Material" && n=="set_mainTexture" && (t.Name=="ShipItemScroll" || t.Name=="MissionDetailsUI");
                if(!text && !art) continue;
                var proxy=new MethodReference(art?"Assign":n=="get_text"?"Read":"Write",original.ReturnType,art?book:view);
                proxy.Parameters.Add(new ParameterDefinition(original.DeclaringType));
                foreach(var p in original.Parameters) proxy.Parameters.Add(new ParameterDefinition(p.ParameterType));
                i.OpCode=OpCodes.Call;
                i.Operand=proxy;
            }
        }
    }
}
