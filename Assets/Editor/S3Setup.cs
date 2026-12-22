using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class S3Setup
{
    const string ScenePath = "Assets/Scenes/S3.unity";
    static readonly Color Dark = new Color32(80,103,54,255);
    static readonly Color Light = new Color32(225,231,230,255);
    static readonly Color Moss = new Color32(155,170,140,255);

    [MenuItem("Tools/AR Plant/Setup S3")]
    public static void Setup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sprites = new Sprite[5];
        for (int i=0;i<5;i++)
        {
            string path = "Assets/Plant/plant_0" + (i+1) + (i==4 ? ".jpg" : ".png");
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer) { Debug.LogError("Missing image: " + path); return; }
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprites[i]) { Debug.LogError("Cannot load sprite: " + path); return; }
        }
        var scene = EditorSceneManager.OpenScene(ScenePath);
        GameObject Find(string name) => scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t=>t.name.Trim()==name)?.gameObject;
        var canvas = Find("Canvas");
        var title = Find("PlanName(TMP)")?.GetComponent<TMP_Text>();
        var intro = Find("introduce(TMP)")?.GetComponent<TMP_Text>();
        var image = Find("Image")?.GetComponent<Image>();
        var home = Find("Home_btn")?.GetComponent<Button>();
        var lib = Find("Lib_btn")?.GetComponent<Button>();
        var exit = Find("Exit_btn")?.GetComponent<Button>();
        if (!canvas || !title || !intro || !image || !home || !lib || !exit) { Debug.LogError("S3 required UI objects missing."); return; }
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (!scaler) scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(440,957);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = .5f;
        var controller = canvas.GetComponent<PlantInfoController>();
        if (!controller) controller = canvas.AddComponent<PlantInfoController>();
        controller.plantName=title; controller.introduction=intro; controller.plantImage=image; controller.pictures=sprites;
        void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            for(int i=button.onClick.GetPersistentEventCount()-1;i>=0;i--) UnityEditor.Events.UnityEventTools.RemovePersistentListener(button.onClick,i);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick,action);
            EditorUtility.SetDirty(button);
        }
        Bind(home,controller.Home); Bind(lib,controller.Library); Bind(exit,controller.Exit);
        void Tint(string name, Color color) { var graphic=Find(name)?.GetComponent<Graphic>(); if(graphic) graphic.color=color; }
        Tint("BG_Panel",Light); Tint("PanelUp",Dark); Tint("introduce_Panel",Moss);
        title.color=Dark; intro.color=new Color32(38,52,27,255);
        var heading=Find("Title_introduce(TMP)")?.GetComponent<TMP_Text>();
        if(heading) { heading.text="植物介紹"; heading.color=Dark; }
        title.enableAutoSizing=true; title.fontSizeMin=18; title.fontSizeMax=32;
        intro.enableAutoSizing=true; intro.fontSizeMin=14; intro.fontSizeMax=22;
        image.color=Color.white; image.preserveAspect=true;
        // Runtime controller displays the scan result; editor setup only binds assets.
        image.sprite = sprites[Mathf.Clamp(controller.previewId, 1, sprites.Length) - 1];
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("S3 setup saved. Check portrait Game view and Chinese font glyphs.");
    }
}
