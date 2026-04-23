using CrossyBackEnd;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public enum WhatSprite
{
    RFootLeft, LFootLeft, NoFootLeft, RFootForward, LFootForward, NoFootForward, RFootRight, LFootRight, NoFootRight, RFootBack, LFootBack, NoFootBack,
}
namespace PlayerStuff
{
    public class Player : MonoBehaviour
    {
        public float speed;
        public static int ChickenX;
        public static int ChickenY;
        public SpriteRenderer DisplayRenderer;
        public ClickEvent Click;
        public Vector3 Position;
        public WhatSprite chickenSprite;
        public BoxCollider2D Collision;

        public static int isYFour { get { return ChickenY; } }
        public static int changeY { set { ChickenY = 5; } }
        private void Start()
        {
            Position = new Vector3(-0.76f, -3.06f, -3f);
            transform.position = Position;
            ChickenX = 5;
            ChickenY = 12;
        }

        public void goLeft(float distance)
        {
            Vector3 position = transform.position;
            transform.position = transform.position + new Vector3(-1.47f, 0, 0);
        }
        
        public void goRight(float distance)
        {
            Vector3 position = transform.position;
            position.x += Mathf.Abs(distance);
            transform.position = transform.position + new Vector3(1.47f, 0, 0);
        }

        public void goForward()
        {
            ChickenY--;
            Car.speed = Car.speed + 0.00005f;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if (CrossyRoad.terrain[ChickenX-1,12] != terrainType.tree & CrossyRoad.terrain[ChickenX - 1, 12] != terrainType.rock)
                {
                    chickenSprite = WhatSprite.LFootLeft;
                    goLeft(speed);
                    ChickenX--;
                    chickenSprite = WhatSprite.RFootLeft;
                    chickenSprite = WhatSprite.NoFootLeft;
                }
            }

            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (CrossyRoad.terrain[ChickenX + 1, 12] != terrainType.tree & CrossyRoad.terrain[ChickenX + 1, 12] != terrainType.rock)
                {
                    chickenSprite = WhatSprite.LFootRight;
                    goRight(speed);
                    ChickenX++;
                    chickenSprite = WhatSprite.RFootRight;
                    chickenSprite = WhatSprite.NoFootRight;
                }
            }
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (CrossyRoad.terrain[ChickenX,11] != terrainType.tree & CrossyRoad.terrain[ChickenX,11] != terrainType.rock)
                {
                    chickenSprite = WhatSprite.LFootForward;
                    goForward();
                    chickenSprite = WhatSprite.RFootForward;
                    chickenSprite = WhatSprite.NoFootForward;
                } 
            }
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.name == "car(Clone)")
            {
                SceneManager.LoadScene("Die");
            }
        }
    }
}