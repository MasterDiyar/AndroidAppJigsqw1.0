using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class JigsawTogether : MonoBehaviour
{
    public Texture2D jigsawImage;
    public int Column = 4;
    public int Row = 4;
    public float Offset = 1.2f;
    void Start()
    {
        float Width = (float)jigsawImage.width / Column;
        float Height = (float)jigsawImage.height / Row;

        var poses = positions(Column * Row, Offset);
        int i=0;
        for (int y = 0; y < Column; y++)
        for (int x = 0; x < Row; x++) {
            GameObject piece = new GameObject($"Piece_{x}_{y}");
            
            SpriteRenderer spriteRenderer = piece.AddComponent<SpriteRenderer>();
            
            Rect rect = new Rect(x * Width, y * Height, Width, Height);
            spriteRenderer.sprite = Sprite.Create(jigsawImage, rect, new Vector2(0.5f, 0.5f));

            piece.transform.position = poses[i];
            i++;

            var col = piece.AddComponent<BoxCollider2D>();
            col.size = spriteRenderer.sprite.bounds.size;
            
            var drara = piece.AddComponent<DragAndDrop>();
            
        }
         
    }

    List<Vector3> positions(int count, float offset)
    {
        List<Vector3> positionList = new();

        for (int i = 0; i < count; i++)
            positionList.Add(new Vector3(i * offset, 0, 0));
        

        for (int i = 0; i < positionList.Count; i++) {
            int j = Random.Range(i, positionList.Count - i);
            (positionList[i], positionList[j]) = (positionList[j], positionList[i]);
        }
        
        return positionList;
    }

}
