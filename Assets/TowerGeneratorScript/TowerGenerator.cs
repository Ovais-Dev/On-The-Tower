using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerGenerator : MonoBehaviour
{

    //[SerializeField] private float startingYPos = 1f;
    [SerializeField] private float Yoffset = 1f;
    [SerializeField] private float towerHeight = 100f;
    [SerializeField] private float towerWidth = 20f;
    private AnimationCurve widthCurve;
    [SerializeField] private float heightVariation = 20f;
    [SerializeField] private float broadnessVariation = 10f;
    [SerializeField] private int tileAlignVariation = 0;
    [SerializeField] private Vector2 tileDimension;

    [System.Serializable]
    public struct TileProperties
    {
        public string name;
        public GameObject tile;
        [Range(0, 4)] public int index;
    }
    public GameObject fan;
    public TileProperties[] tiles;
    int totalVerticalTile, totalHorizontalTile;
    int section;
    float unitBroad;
    private void Awake()
    {
        towerHeight += Random.Range(-heightVariation, heightVariation);
        towerWidth += Random.Range(-broadnessVariation, broadnessVariation);
        totalVerticalTile = (int)(towerHeight / tileDimension.y);
        totalHorizontalTile = (int)(towerWidth / tileDimension.x);
        section = (int)(towerHeight / towerWidth);
        unitBroad = towerWidth / towerHeight;
        SetBroadnessCurve();
        CreateTower2();
    }
    // Start is called before the first frame update
    void Start()
    {
       
        
       
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    void SetBroadnessCurve()
    {
        
        Keyframe initial = new Keyframe(0.0f, totalHorizontalTile);
        Keyframe final = new Keyframe(totalVerticalTile, 0);
        Keyframe[] keyframes = new Keyframe[2];
        keyframes[0] = initial;
        keyframes[1] = final;
        widthCurve = new AnimationCurve(keyframes);
        
    }
    /*void CreateTower()
    {
        for(int i = 0;i < totalVerticalTile; i++)
        {

            //for (int j = -(int)widthCurve.Evaluate(i); j < (int)widthCurve.Evaluate(i); j++)
            //{
            //    GameObject obj = Instantiate(tiles[Random.Range(0, tiles.Length)].tile, transform);
            //    obj.transform.position = new Vector2(j, i * tileDimension.y + startingYPos);
            //}
            //variation of tower just outline one
           
            GameObject obj = Instantiate(tiles[Random.Range(0, tiles.Length)].tile, transform);
            obj.transform.position = new Vector2(-(int)widthCurve.Evaluate(i), i * tileDimension.y + startingYPos);
            GameObject obj2 = Instantiate(tiles[Random.Range(0, tiles.Length)].tile, transform);
            obj2.transform.position = new Vector2(-(int)widthCurve.Evaluate(i)+1f, i * tileDimension.y + startingYPos);
            GameObject obj3 = Instantiate(tiles[Random.Range(0, tiles.Length)].tile, transform);
            obj3.transform.position = new Vector2((int)widthCurve.Evaluate(i), i * tileDimension.y + startingYPos);
            GameObject obj4 = Instantiate(tiles[Random.Range(0, tiles.Length)].tile, transform);
            obj4.transform.position = new Vector2((int)widthCurve.Evaluate(i) - 1f, i * tileDimension.y + startingYPos);
        }
    }*/
    void CreateTower2()
    {
        int x = 0;
        float currentWidth = towerWidth*2;
        float crossBroad = currentWidth / section;
        float xOffset = 0;
        for (int i = 0; i < totalVerticalTile; i++)
        {
            xOffset += unitBroad;

            //float xPos = (int)widthCurve.Evaluate(i);
            float yPos = i * tileDimension.y+Yoffset;
            if (-totalHorizontalTile + xOffset + 1 < totalHorizontalTile - xOffset)
            {
                GameObject obj = Instantiate(tiles[0].tile, transform);
                obj.transform.position = (Vector2)transform.position + new Vector2(-totalHorizontalTile + xOffset, yPos);
                GameObject obj2 = Instantiate(tiles[1].tile, transform);
                obj2.transform.position = (Vector2)transform.position + new Vector2(-totalHorizontalTile + 0.5f + xOffset, yPos);
                GameObject obj22 = Instantiate(tiles[1].tile, transform);
                obj22.transform.position = (Vector2)transform.position + new Vector2(-totalHorizontalTile - 0.5f + xOffset, yPos);
                GameObject obj3 = Instantiate(tiles[0].tile, transform);
                obj3.transform.position = (Vector2)transform.position + new Vector2(totalHorizontalTile - xOffset, yPos);
                GameObject obj4 = Instantiate(tiles[1].tile, transform);
                obj4.transform.position = (Vector2)transform.position + new Vector2(totalHorizontalTile - 0.5f - xOffset, yPos);
                GameObject obj44 = Instantiate(tiles[1].tile, transform);
                obj44.transform.position = (Vector2)transform.position + new Vector2(totalHorizontalTile + 0.5f - xOffset, yPos);
            }
            else
            {
                yPos += 3*tileDimension.y;
                GameObject newFan = Instantiate(fan, transform);
                newFan.transform.position = (Vector2)transform.position + new Vector2(-0.5f, yPos);
                break;
            }
            if (x <= section)
            {
                if (currentWidth - 2 > 0)
                {
                    if (-totalHorizontalTile + xOffset + crossBroad * x <= totalHorizontalTile - xOffset)
                    {
                        GameObject obj5 = Instantiate(tiles[2].tile, transform);
                        obj5.transform.position = (Vector2)transform.position + new Vector2(-totalHorizontalTile + xOffset + crossBroad * x, yPos);
                        GameObject obj55 = Instantiate(tiles[3].tile, transform);
                        obj55.transform.position = (Vector2)transform.position + new Vector2(-totalHorizontalTile + xOffset - 0.3f + crossBroad * x, yPos);

                    }
                    if (totalHorizontalTile - xOffset - crossBroad * x >= -totalHorizontalTile + xOffset)
                    {
                        GameObject obj6 = Instantiate(tiles[2].tile, transform);
                        obj6.transform.position = (Vector2)transform.position + new Vector2(totalHorizontalTile - xOffset - crossBroad * x, yPos);
                        GameObject obj66 = Instantiate(tiles[3].tile, transform);
                        obj66.transform.position = (Vector2)transform.position + new Vector2(totalHorizontalTile - xOffset + 0.3f - crossBroad * x, yPos);
                    }
                    x++;
                }
            }
            else
            {
                //create a strips
                float newYPos = yPos - 8f;
                int emptyPart = 3;
                if (-totalHorizontalTile + xOffset + 3 > totalHorizontalTile - xOffset)
                {
                    newYPos = yPos + 2;
                    emptyPart = -1;
                    // Debug.Log("Yes, it is happening");
                }
                //shouldPerformLimit = true;
                int secBreadth = (int)(totalHorizontalTile - xOffset) + 8;
                int secHeight = 8;
                int limiter = 8;
                int randomVariation = Random.Range(tileAlignVariation-1, tileAlignVariation);
                if (randomVariation < 0) randomVariation = 0;
                for (int h = 0; h < secHeight; h++)
                {
                    for (int w = -secBreadth + h; w < secBreadth - h; w++)
                    {

                        if (h > emptyPart)
                        {
                            GameObject sec = Instantiate(tiles[4].tile, transform);
                            sec.transform.position = (Vector2)transform.position + new Vector2(w, newYPos + h);
                            if (h == secHeight - 1)
                            {
                                sec.layer = LayerMask.NameToLayer("NewGround");
                            }
                        }
                        else
                        {
                            if (w < -secBreadth + limiter + h || w > secBreadth - limiter - h)
                            {
                                GameObject sec = Instantiate(tiles[4].tile, transform);
                                sec.transform.position = (Vector2)transform.position + new Vector2(w, newYPos + h);
                            }
                        }
                    }
                    limiter--;
                }
                if (randomVariation != 0)
                {
                    int times = randomVariation;
                    int count = 0;
                    int notSpawnCount = 0;
                    int newCount = 0;
                    if (0 < emptyPart)
                    {
                        bool shouldSpawn = Random.Range(0, randomVariation) > 0 ? true : false;
                        for (int l = -secBreadth + secHeight; l < secBreadth - secHeight; l++)
                        {
                            if (notSpawnCount < 3)
                            {
                                if (!shouldSpawn) { count = 2; notSpawnCount++; continue; }
                                count--;
                                if (count > 0)
                                {
                                    continue;
                                }
                                if (count < -times)
                                {
                                    shouldSpawn = Random.Range(0, randomVariation) > 0 ? true : false;
                                    if (!shouldSpawn) { count = 2; notSpawnCount++; continue; }
                                    count = 0;
                                }
                            }
                            for (int k = 0; k < randomVariation; k++)
                            {
                                if (k != 0)
                                {
                                    newCount = Random.Range(0, randomVariation + k - count);
                                    //Debug.Log(newCount) ;
                                    if (newCount > 2)
                                    {
                                        break;
                                    }
                                }
                                GameObject sec = Instantiate(tiles[4].tile, transform);
                                sec.transform.position = (Vector2)transform.position + new Vector2(l, newYPos + secHeight + k);
                            }
                        }

                    }
                }
            
                //for(int i = )
                x = 0;
                currentWidth -= unitBroad*section;
               // crossBroad = currentWidth / section;
            }

        }
       
    }
}
