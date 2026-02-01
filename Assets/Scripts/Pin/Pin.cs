using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Pin : MonoBehaviour
{
    public string id;
    public string Name;
    public string Description;
    public string imagePath;

    public float posX;
    public float posY;

    public Image targetImage;
    public TMP_Text nameText;
    public TMP_Text descriptionText;

    public event Action<Pin> OnRequestDeleted;

    public PinData ToData()
    {
        posX = transform.position.x;
        posY = transform.position.y;

        return new PinData
        {
            id = id,
            Name = Name,
            Description = Description,
            imagePath = imagePath,
            posX = posX,
            posY = posY
        };
    }

    public void FromData(PinData data)
    {
        id = data.id;
        Name = data.Name;
        Description = data.Description;
        imagePath = data.imagePath;

        transform.position = new Vector3(data.posX, data.posY, 0);

        UpdateUI();
        LoadImage();
    }

    public void UpdateUI()
    {
        if (nameText != null)
            nameText.text = Name;

        if (descriptionText != null)
            descriptionText.text = Description;
    }

    public void LoadImage()
    {
        if (targetImage == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
        {
            byte[] bytes = File.ReadAllBytes(imagePath);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(bytes);

            targetImage.sprite = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f)
            );
        }
    }

    public void SetText(string name, string description)
    {
        Name = name;
        Description = description;
        UpdateUI();
    }

    public void RequestDelete()
    {
        if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
            System.IO.File.Delete(imagePath);

        OnRequestDeleted?.Invoke(this);
    }
}