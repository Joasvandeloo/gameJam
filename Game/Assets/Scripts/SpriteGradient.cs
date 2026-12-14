using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(Image))]
public class SpriteGradient : MonoBehaviour
{
    public Color bottomColor = Color.blue;
    public Color topColor = Color.cyan;

    private void OnEnable() => ApplyGradient();
    private void OnValidate() => ApplyGradient();

    public void ApplyGradient()
    {
        Texture2D texture = new Texture2D(1, 2);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        texture.SetPixel(0, 0, bottomColor);
        texture.SetPixel(0, 1, topColor);
        texture.Apply();

        Image img = GetComponent<Image>();
        img.sprite = Sprite.Create(texture, new Rect(0, 0, 1, 2), new Vector2(0.5f, 0.5f));
    }
}

