using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using CrossyBackEnd;
using PlayerStuff;

public class Car : MonoBehaviour
{
    public static float speed;
    public float x_value;
    public float y_value;
    public GameObject car;
    public BoxCollider2D myCollider;
    public int row;
    public int timer;
    public bool isFirst = false;
    public int randomWait;
    public int min;
    public int max;

    public void Start()
    {
        min = 1000;
        max = 2000;
        randomWait = UnityEngine.Random.Range(600,872);
        timer = 0;
        x_value = 10.55f;
        y_value = 3f + 1.21f * (7-row);
    }
    public void Update()
    {
        Vector3 pos = new Vector3(x_value - speed, y_value, -4);
        car.transform.localPosition = pos;
        x_value -= Car.speed;
        if (isFirst==true)
        {
            if (timer == randomWait) { 
                timer = 0;
                CreateCar();
                randomWait = UnityEngine.Random.Range(min, max);
                min -= 50;
                max -= 50;
            }
        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (CrossyRoad.terrain[Player.ChickenX, 11] != terrainType.tree & CrossyRoad.terrain[Player.ChickenX, 11] != terrainType.rock)
            {
                row++;
                y_value = 3f + 1.21f * (7 - row);
            }
        }
        if(y_value < -9f)
        {
            Destroy(this.gameObject);
        }
        timer++;
    }
    public void CreateCar()
    {
        GameObject Current = Instantiate(Car);
        Car CurrentSpace = Current.GetComponent<Car>();
        CurrentSpace.isFirst = false;
        CurrentSpace.row = row;
        CurrentSpace.x_value = x_value;
        Vector3 pos = new Vector3(10.55f, -3.88f + 1.21f * (7-row), -4);
        Current.transform.localPosition = pos;
    }
}