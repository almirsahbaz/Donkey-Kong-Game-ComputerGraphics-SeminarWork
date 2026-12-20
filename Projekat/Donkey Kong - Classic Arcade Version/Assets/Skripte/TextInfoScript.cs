using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextInfoScript : MonoBehaviour {

	// Use this for initialization
	private GameObject live1;
	private GameObject live2;
	private GameObject live3;

	private Text bonusText;
	private Text scoreText;
	private Text hiScoreText;

	private int bonus;
	private bool isBonusSet;

	void Start () {

		bonus = GameVariables.Instance.bonusStart;

		hiScoreText = GameObject.Find ("Canvas/HiScoreText").GetComponent<UnityEngine.UI.Text>();
		hiScoreText.text = "000000";

		if (GameVariables.Instance.currentSceneName != "MiddleScene") 
		{
			bonusText = GameObject.Find ("Canvas/BonusText").GetComponent<UnityEngine.UI.Text> ();
			bonusText.text = bonus.ToString ();
		}


		scoreText = GameObject.Find ("Canvas/ScoreText").GetComponent<UnityEngine.UI.Text>();
		string scoreStr = GameVariables.Instance.score.ToString ();



		live1 = GameObject.Find ("live1");
		live2 = GameObject.Find ("live2");
		live3 = GameObject.Find ("live3");

		SetLostLife ();

		if (bonusText != null) 
		{
			StartCoroutine (StartCountDownBonus (3));
		}


		UpdateScore(GameVariables.Instance.score);
		UpdateHiScore (GameVariables.Instance.hiScore);

	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void SetLostLife()
	{
		//GameVariables.Instance.DecreasePlayerLife ();

		switch(GameVariables.Instance.playerLife)
		{
			case 3:
				live3.SetActive (false);
			break;
			case 2:
				live3.SetActive (false);
				live2.SetActive (false);
			break;
			case 1:
				live3.SetActive (false);
				live2.SetActive (false);
				live1.SetActive (false);
				break;
		}
	}

	public IEnumerator StartCountDownBonus(float delay)
	{
		yield return new WaitForSeconds (3.0f);

		if(bonus > 0) 
		{
			
			bonus -= 100;
			if (GameVariables.Instance.isGame) 
			{
				bonusText.text = bonus.ToString ();
			}
			if (GameVariables.Instance.isWin&&!isBonusSet) 
			{
				int sc = 0;
				int.TryParse (bonusText.text, out sc);
				GameVariables.Instance.IncreaseScoreByBonus (sc);
				isBonusSet = true;
				UpdateScore (GameVariables.Instance.score);
	
			}
			StartCoroutine(StartCountDownBonus (3));
		}
	}

	public void UpdateScore(int score)
	{
		string scoreStr = score.ToString ();
		switch (scoreStr.Length) 
		{
		case 1:
			scoreStr = scoreStr.Insert (0, "000000");
			break;
		case 3:
			scoreStr = scoreStr.Insert (0, "000");
			break;

		case 4:
			scoreStr= scoreStr.Insert (0, "00");
			break;
		case 5:
			scoreStr=scoreStr.Insert (0, "0");
			break;
		}
		if (scoreText) {
			scoreText.text = scoreStr;
		}
	}

	public void UpdateHiScore(int score)
	{
		string scoreStr = score.ToString ();
		switch (scoreStr.Length) 
		{
		case 1:
			scoreStr = scoreStr.Insert (0, "000000");
			break;
		case 3:
			scoreStr = scoreStr.Insert (0, "000");
			break;

		case 4:
			scoreStr= scoreStr.Insert (0, "00");
			break;
		case 5:
			scoreStr=scoreStr.Insert (0, "0");
			break;
		}
		if (hiScoreText) {
			hiScoreText.text = scoreStr;
		}
	}
}
