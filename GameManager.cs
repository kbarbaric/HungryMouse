using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager gm;
    public GameObject player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI scoreSystem;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI highScoreText;
    const string highScoreKey = "highScoreKey";
    public GameObject playButton;
    public GameObject[] food;
    public GameObject[] enemy;
    public GameObject[] livesLeft;
    int health, caughtCounter, score;
    float startWait = 2.0f;
    float dropWaitMin = 0.7f;
    float dropWaitMax = 2f;
    float dropHeight = 8f;
    public float dropSpeed= 3f;
    public float bottomLine= -7f;
    AudioSource audioSource;

    void Start(){
        if(gm==null){
            gm=this;
        }
        audioSource = GetComponent<AudioSource>();
        audioSource.enabled = true;
        playButton.SetActive(true);
        gameOverText.enabled = false;
        for(int i =0; i<livesLeft.Length; i++){
            livesLeft[i].SetActive(false);
        }
        scoreSystem.enabled = true; // score system se prikazuje samo na prvom pokretanju igre ne i kasnije
        // razlog tomu je izbjegavanje stalnog prezasićenja igraćeg prostora, mislim da je jedno prikazivanje sasvim ok
        PauseGame();
        
    }
    IEnumerator runGame(){
        scoreText.text = score.ToString();
        yield return new WaitForSeconds(startWait);
        
        while (true) {
            Vector3 dropPosition = new Vector3(Random.Range(-3.5f, 3.5f), dropHeight, 0f);
            if(EnemyAtack()){ //returns true == dropEnemy; returns false == dropFood
                Instantiate(enemy[Random.Range(0, enemy.Length)], dropPosition, Quaternion.identity);
            }
            else{
                Instantiate(food[Random.Range(0, food.Length)], dropPosition, Quaternion.identity);
            }
            if(!CheckForLives())
                break;
                /*Postojala je i opcija da se while petlja vrti dok je health>0,
                                        ali u tom slučaju je bio značajno veći razmak od gubitka zadnjeg života do kraja igrice
                                        stoga je ovo korak optimizacije iako se na prvu čini kao okolišanje*/
            yield return new WaitForSeconds(Random.Range(dropWaitMin, dropWaitMax));
        }
        EndGame();
    }

    bool EnemyAtack(){
        int choice = Random.Range(0,10);
        if (choice<3) //šansa je 30% za enemy
            return true; //drop enemy
        return false; //drop food
    }

    bool CheckForLives(){
        if(health>0)
            return true;
        return false;
    }

    public void CaughtFood(int scoreAdded){
        score += scoreAdded;
        scoreText.text = score.ToString();
        caughtCounter++;
        if(caughtCounter%10==0)
            dropSpeed *= 1.1f;
    }

    public void CaughtByEnemy(){
        if(health>0)
            health--;
        //ponekad se dogodi da u vremenu dok igrica detektira kraj, igrac dotakne jos jednog enemya
        // ova projera if(health>0) je preventiva za crash koji se dogodi u tome slucaju
        livesLeft[health].SetActive(false);
    }

    public void StartGame(){
        scoreSystem.enabled = false;
        gameOverText.enabled = false;
        highScoreText.enabled = false;
        Time.timeScale = 1f;
        caughtCounter = 0;
        health = 3;
        for(int i =0; i<livesLeft.Length; i++){
            livesLeft[i].SetActive(true);
        }
        score = 0;
        player.GetComponent<PlayerController>().enabled = true;
        playButton.SetActive(false);
        StartCoroutine(runGame());
    }

    void PauseGame(){
        Time.timeScale = 0f;
        player.GetComponent<PlayerController>().enabled = false;
    }
     public void EndGame(){
        
        Time.timeScale = 0f;
        player.GetComponent<PlayerController>().enabled = false;

        EnemyController[] enemiesLeft = FindObjectsOfType<EnemyController>();
        for(int i =0; i<enemiesLeft.Length; i++){
            Destroy(enemiesLeft[i].gameObject);
        }
        FoodController[] foodLeft = FindObjectsOfType<FoodController>();
        for(int i =0; i<foodLeft.Length; i++){
            Destroy(foodLeft[i].gameObject);
        }
        gameOverText.enabled = true;
        playButton.SetActive(true);

        if (!PlayerPrefs.HasKey(highScoreKey) || (!PlayerPrefs.HasKey(highScoreKey) || PlayerPrefs.GetInt(highScoreKey)<score)){
            PlayerPrefs.SetInt(highScoreKey, score);
            highScoreText.text = "HIGH SCORE: " + score;
        }
        else{
            highScoreText.text = "HIGH SCORE: " + PlayerPrefs.GetInt(highScoreKey);
        }
        highScoreText.enabled = true;
    }
}
