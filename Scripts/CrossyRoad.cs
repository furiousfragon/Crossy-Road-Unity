using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayerStuff;
using Unity.VisualScripting;

public enum terrainType
{
    road, grass, tree, rock
}
namespace CrossyBackEnd
{
    public class CrossyRoad : MonoBehaviour
    {
        public static terrainType[,] terrain;
        public GameObject[,] placedSprites;
        public GameObject[] sprites;
        public List<int> RoadRows = new List<int>();
        public void Start()
        {
            Car.speed = 0.015f;
            terrain = new terrainType[12, 14];
            placedSprites = new GameObject[12, 14];
            initializeTerrain();
        }
        public void Update()
        {
            if(Player.isYFour == 4)
            {
                Player.changeY = 5;
                addTerrain();
            }
        }
        public void addTerrain()
        {
            for (int i = 12; i >= 0; i--)
            {
                for (int j = 0; j < 12; j++)
                {
                    terrain[j,i+1] = terrain[j,i];
                }
            }

            if (Random.Range(0, 2) == 1)
            {
                for (int i = 0; i < 12; i++)
                {
                    switch (Random.Range(0, 7))
                    {
                        case 0:
                            terrain[i, 0] = terrainType.grass; break;
                        case 1:
                            terrain[i, 0] = terrainType.grass; break;
                        case 2:
                            terrain[i, 0] = terrainType.grass; break;
                        case 3:
                            terrain[i, 0] = terrainType.grass; break;
                        case 4:
                            terrain[i, 0] = terrainType.grass; break;
                        case 5:
                            terrain[i, 0] = terrainType.tree; break;
                        case 6:
                            terrain[i, 0] = terrainType.rock; break;
                    }
                }
            }
            else
            {
                for (int i = 0; i < 12; i++)
                {
                    terrain[i,0] = (terrainType)0;
                }
            }
            replaceTerrain();
        }
        //change it so that the first 2 at the bottom is grass and the next are all random
        public void initializeTerrain()
        {
            for (int i = 0; i < 14; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    terrain[j, i] = terrainType.grass;
                }
            }
            
            for (int row = 0; row < 14; row++)
            {
                for (int col = 0; col < 12; col++)
                {
                    int selection = (int)terrain[col, row];
                    GameObject SelectedObject = sprites[selection];
                    GameObject Current = Instantiate(SelectedObject);
                    Current.transform.SetParent(transform);
                    Vector3 pos = new Vector3(-0.458f + 0.0831f * col, 0.18f + 0.124f * (8 - row), -1);
                    Current.transform.localPosition = pos;
                    placedSprites[col, row] = Current;
                }
            }
        }
        public void replaceTerrain()
        {
            for (int row = 0; row < 14; row++)
            {
                for (int col = 0; col < 12; col++)
                {
                    int selection = (int)terrain[col, row];
                    GameObject Current = placedSprites[col, row];
                    Vector3 position = Current.transform.position;
                    Quaternion rotation = Current.transform.rotation;
                    Destroy(Current);
                    Current = Instantiate(sprites[selection],position,rotation);
                    placedSprites[col, row] = Current;
                }
                
            }
            IsRoad();
        }
        public void IsRoad()
        {
            if ((int)terrain[0, 0] == 0)
            {
                GameObject Current = Instantiate(sprites[4]);
                Car CurrentSpace = Current.GetComponent<Car>();
                CurrentSpace.row = 0;
                CurrentSpace.isFirst = true;
                CurrentSpace.car = sprites[4];
                Vector3 pos = new Vector3(10.55f, 3.88f + 1.21f * 7, -4);
                Current.transform.localPosition = pos;
            }
        }
    }
}