using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace UnityEditor.Tilemaps
{
    [CustomGridBrush(false, false, false, "Brick Brush")]
    public class BrickBrush : GridBrush
    {
        [SerializeField]
        private Tilemap brickLayer;
        [SerializeField]
        private TileBase brickTile;
        [SerializeField]
        private TileBase[] brickVariantTiles;
        [SerializeField]
        private int inverseProbability;

        [SerializeField]
        private Tilemap borderLayer;
        [SerializeField]
        private TileBase borderTile;
        
        public override void Paint(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
        {
            //Undo.RecordObject(brickLayer, "Brick Layer");
            //Undo.RecordObject(borderLayer, "Border Layer");
            if (UnityEngine.Random.Range(0, inverseProbability) == 0)
            {
                brickLayer.SetTile(position, brickVariantTiles[UnityEngine.Random.Range(0, brickVariantTiles.Length)]);
                EditorUtility.SetDirty(brickLayer);
            }
            else 
            {
                brickLayer.SetTile(position, brickTile);
                EditorUtility.SetDirty(brickLayer);
            }
            borderLayer.SetTile(position, borderTile);
            EditorUtility.SetDirty(borderLayer);
        }
        public override void Erase(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
        {
            //Undo.RecordObject(brickLayer, "Brick Layer");
            //Undo.RecordObject(borderLayer, "Border Layer");
            brickLayer.SetTile(position, null);
            borderLayer.SetTile(position, null);
        }
    }
}