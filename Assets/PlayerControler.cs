using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class PlayerControler: MonoBehaviour
{
    public float speed = 0.5f;
    public Text  title;
    public Text scoreText;
    int score = 0;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void AddScore()
    {
        score++;
    }

    // Update is called once per frame
    void Update()
    {
         if (Input.GetKey("up"))
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        if (Input.GetKey("down"))
        {
            transform.position -= transform.forward * speed * Time.deltaTime;
        }
    }

   

    void OnCollisionEnter(Collision collision)
    {
         title.gameObject.SetActive(true);
        scoreText.text = "SCORE: 1 " + score.ToString();
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == " wall")
        {
            
        }
    }


}

