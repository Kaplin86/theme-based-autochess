using Godot;
using Godot.Collections;
using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Linq;

public partial class GlobalAccess : Node
{
    public string getThemepackFolder(string themepack)
    {
        if (ResourceLoader.ListDirectory("res://themepack").Contains(themepack+"/"))
        {
            return "res://themepack/"+themepack;
        }

        return "";
    }

    public Variant getThemepackFile(string themepack, string path, string[] validFileTypes = null)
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

    public Dictionary getThemepackStageData(string themepack)
    {
        string packPath = getThemepackFolder(themepack);
        if (packPath != "")
        {
           
        }


        return [];
    }
}
