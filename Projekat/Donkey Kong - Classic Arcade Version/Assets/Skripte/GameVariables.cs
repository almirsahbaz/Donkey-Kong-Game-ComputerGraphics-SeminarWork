using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameVariables : MonoBehaviour {

    public static GameVariables Instance;
    public string Player = "Mario";
	// Use this for initialization
	public bool isGame;

	public bool isPause;

	public int currentLevel;

	public string currentSceneName;

	public int playerLife = 3;

	public bool isWin;

	public bool isFinalWin;

	public int score = 0;

	public int bonusStart = 5000;

	public int hiScore = 0;

	void Start () 
	{

		InitVariables ();
	}


	public void InitVariables()
	{
		playerLife = 3;

		score = 0;

		bonusStart = 5000;

		hiScore = 0;

		isGame = true;

		isWin = false;

		isFinalWin = false;

		currentLevel = 1;//hack
	}
	
	// Update is called once per frame
	void Awake () 
	{
        if (Instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
			LoadScene ("Menu");
			//LoadScene ("Nivo4");//hack

        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
	}

	public string GetSceneByLevel()
	{
		switch (currentLevel) 
		{

		case 1:
			return "Nivo1";
			break;
		case 2:
			return "Nivo2";
			break;
		case 3:
			return "Nivo3";
			break;
		case 4:
			return "Nivo4";
			break;

		case 5:
			if (playerLife != 0) 
			{
				isFinalWin = false;
				currentLevel = 1;
				return "Nivo1";

			} else {

				InitVariables ();
				return "Menu";
			}

			break;
		}

		return "";
	}

	public void SetDefault()
	{
		isGame = true;

		isWin = false;
	}

	public void ResetValues()
	{
		InitVariables ();
		/*score = 0;
		currentLevel = 1;
		playerLife = 3;*/
	}

	public void IncreaseScore(int value=100)
	{
		score += value;

		if (score > hiScore) {

			hiScore = score;
		}
	}

	public void IncreaseScoreByBonus(int bonus)
	{
		score += bonus;
		if (score > hiScore) {

			hiScore = score;
		}
	}

	public void IncreaseLevel()
	{
		currentLevel++;

	}

	public void DecreasePlayerLife()
	{
		playerLife--;
	}

	public void ResetScore()
	{
		score = 0;
	}

	public void LoadScene (string scenename)
	{
		currentSceneName = scenename;

		SceneManager.LoadScene (scenename);

	}
}
