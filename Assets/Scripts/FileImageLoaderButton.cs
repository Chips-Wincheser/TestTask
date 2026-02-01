using UnityEngine;
using UnityEngine.UI;
using System.IO;
using SFB;

public class FileImageLoaderButton : ButtonBase
{
    [SerializeField]private Image _targetImage;
    [SerializeField] private Pin _targetPin;

    private void LoadImageFromFile(string path, Pin pin)
    {
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        _targetImage.sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f)
        );

        string saveDir = Path.Combine(Application.persistentDataPath, "PinImages");
        if (!Directory.Exists(saveDir))
            Directory.CreateDirectory(saveDir);

        string fileName = pin.id + Path.GetExtension(path);
        string savePath = Path.Combine(saveDir, fileName);

        File.WriteAllBytes(savePath, bytes);

        pin.imagePath = savePath;
    }

    protected override void HandleButtonClick()
    {
        string[] paths = StandaloneFileBrowser.OpenFilePanel("Select image", "", "", false);
        
        if (paths.Length > 0)
        {
            LoadImageFromFile(paths[0], _targetPin);
        }
    }
}
