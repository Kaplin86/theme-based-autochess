using Godot;
using Godot.Collections;
using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

[GlobalClass]
public partial class GlobalAccess : Node
{

    public Dictionary<string,SynergyResource> addedSynergies = [];

    public string getThemepackFolder(string themepack)
    {
        if (ResourceLoader.ListDirectory("res://themepacks/").Contains(themepack+"/"))
        {
            return "res://themepacks/"+themepack;
        }

        return "";
    }

    public Variant getThemepackFileViaLOAD(string themepack, string path, string[] validFileTypes = null)
    {
        string packPath = getThemepackFolder(themepack);
        if (packPath != "")
        {
            foreach (string type in validFileTypes)
            {
                var result = GD.Load(packPath + "/" + path + type) ;
                if (result != null)
                {
                    return result;
                }
            }
        }


        return default;
    }

    public string getThemepackFileAsString(string themepack, string path)
    {
        string packPath = getThemepackFolder(themepack);
        if (packPath != "")
        {
            string test = Godot.FileAccess.GetFileAsString(themepack + " / " + path + ".txt");
            if (test != "")
            {
                return test;
            }
        }


        return default;
    }

    public Dictionary getThemepackFileAsDictionary(string themepack, string path)
    {
        string packPath = getThemepackFolder(themepack);
        if (packPath != "")
        {
            string test = Godot.FileAccess.GetFileAsString(packPath + "/" + path + ".json");
            if (test != "")
            {
                return (Dictionary)Json.ParseString(test);
            }
        }


        return default;
    }

    public Dictionary getThemepackStageData(string themepack)
    {
        return getThemepackFileAsDictionary(themepack,"stagedata");
    }

    public Resource getThemepackVisualAsset(string themepack, string subpath, int frames )
    {
        string packPath = getThemepackFolder(themepack);
        if (packPath == "") return default;
        if (frames > 1)
        {
            SpriteFrames sframes = new SpriteFrames();
            sframes.AddAnimation("main");
            for (int i = 0; i < frames; i++)
            {
                var result = getThemepackFileViaLOAD(themepack,subpath + "_" + i.ToString(),[".png",".jpg",".svg"]);
                if (!result.Equals(null))
                {
                    sframes.AddFrame("main", (Texture2D)result);
                } 
            }
            return sframes;

        } else
        {
            var result = getThemepackFileViaLOAD(themepack,subpath + "_0",[".png",".jpg",".svg"]);
            if (!result.Equals(null))
            {
                return (Texture2D)result;
            } 
        }
        return default;
    }

    public Texture2D extractTextureFromThemepackFile(Resource resource, bool loop = true, bool reset = false, float FPS = 3.0f)
    {
        
        if (resource is Texture2D)
        {
            return (Texture2D)resource;
        }
        if (resource is SpriteFrames)
        {
            if (!resource.HasMeta("start"))
            {
                resource.SetMeta("start",Time.GetTicksUsec());
            }
            if (reset)
            {
                resource.SetMeta("start",Time.GetTicksUsec());
                GD.Print("reseting it");
            }
            ulong dist = Time.GetTicksUsec() - (ulong)resource.GetMeta("start");
            float seconds = dist / 1000000f;
            seconds = seconds * FPS;
            SpriteFrames frames = (SpriteFrames)resource;
            if (loop)
            {
                return frames.GetFrameTexture("main", (int)(seconds % frames.GetFrameCount("main")));
            } else
            {
                return frames.GetFrameTexture("main", (int)Math.Min(seconds,frames.GetFrameCount("main") - 1) );
            }
            
        }
        return default;
    }

    internal Texture2D extractTextureFromThemepackFile(Variant variant)
    {
        throw new NotImplementedException();
    }

    public override void _Ready()
    {
        addedSynergies["spherical"] = (SynergyResource)GD.Load("res://themepacks/shapes/synergies/spherical.tres");
        addedSynergies["simplistic"] = (SynergyResource)GD.Load("res://themepacks/shapes/synergies/simplistic.tres");
    }


}
