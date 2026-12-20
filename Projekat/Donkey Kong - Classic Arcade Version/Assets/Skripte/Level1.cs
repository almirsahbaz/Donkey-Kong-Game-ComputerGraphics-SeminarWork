using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level1 : MonoBehaviour {


	public Transform KongItem;
	public Transform MarioItem;

	public AudioSource hammerSound;
	public AudioSource gameOverSnd;
	public AudioSource bcgSnd;
	public AudioSource winSnd;
	public AudioSource winAddSnd;
	public AudioSource kongWalk;
	public AudioSource kongLastDance;
	public AudioSource kongFall;
	public AudioSource finalWinSound;

	public Transform Spring;
	public Transform springPT;
	public Transform marioTopPoint;

	public Transform FireSecond;
	public Transform fireRisePoints;
	private Transform[] pointArray;

	public Transform maska;
	public Transform fallPlatforms;

	private bool gameFinished;
	private List<Transform> fireArray;
	private bool isHammerTime;

	private Transform fallPlatform;
	private Transform finalPoint;
	private Transform removablePlatform;

	public GameObject inGameObjects;
	// Use this for initialization
	void Start () 
	{
		//bcgSnd.Play ();
		if (GameVariables.Instance.currentLevel == 3) 
		{
			StartCoroutine (InitSprings (2f));
		}

		if (GameVariables.Instance.currentLevel == 4) 
		{

			removablePlatform = GameObject.Find ("PlatformBottomRemove").transform;
		
			fallPlatform = GameObject.Find ("FinalBluePlatform").transform;

			finalPoint = GameObject.Find ("FinalBluePlatformPoint").transform;
			finalPoint.gameObject.SetActive (false);


			pointArray = new Transform[2];

			string[] ptStr = new string[]{"FCreationPt1","FCreationPt2"};
			int counter = 0;
			foreach (string str in ptStr) 
			{
				Transform newTransform = fireRisePoints.Find (str);
				pointArray[counter] = newTransform;

				counter++;
			}

			Transform fire1 = GameObject.Find("FireSecond").transform;

			fireArray = new List<Transform>();
			fireArray.Add (fire1);


			StartCoroutine (CreateFires (5f));

			maska.gameObject.SetActive (false);
			fallPlatforms.gameObject.SetActive (false);
		}
		gameFinished = false;

	}
	
	// Update is called once per frame
	void Update () 
	{

		if (GameVariables.Instance.isFinalWin&&!gameFinished) 
		{
			DisableAllObjects ();
			StopSound ("bcg");
			gameFinished = true;
			maska.gameObject.SetActive (true);
			fallPlatforms.gameObject.SetActive (true);
			Kong kongScript = KongItem.gameObject.GetComponent<Kong>();
			kongScript.KongEndDance ();
			PlaySound ("KongLastDance");
			StartCoroutine(MarioFinalPosition (4f));

		}
	} 

	public float PlaySound(string _soundName)
	{
		switch (_soundName) 
		{

		case "bcg":
			bcgSnd.Play();
			break;
		case "hammer":
			bcgSnd.Stop();
			hammerSound.Play ();
			return hammerSound.clip.length;
			break;
		case "winadd":
			winAddSnd.Play ();
			return winAddSnd.clip.length;
			break;
		case "win":
			if (GameVariables.Instance.currentLevel == 2) 
			{
				kongWalk.Stop ();
			}
			bcgSnd.Stop();
			winSnd.Play ();
			return winSnd.clip.length;
			break;
		case "GameOver":
			
			bcgSnd.Stop();
			gameOverSnd.Play ();
			return gameOverSnd.clip.length;
			break;

		case "KongLastDance":
			kongLastDance.Play ();
			break;
		case "KongFall":
			kongFall.Play ();
			return kongFall.clip.length;
			break;

		case "FinalWin":
			finalWinSound.Play ();
			return finalWinSound.clip.length;
			break;
		}

		return 0f;
	}

	public void StopSound(string _soundName)
	{
		switch (_soundName) 
		{
		case "bcg":
			if (GameVariables.Instance.currentLevel == 2) 
			{
				kongWalk.loop = false;
				kongWalk.Stop ();
			}
			bcgSnd.Stop();
			break;
		case "hammer":
			hammerSound.Stop();
			bcgSnd.Play();
			break;
		case "win":
			winSnd.Stop ();
			break;
		case "GameOver":
			gameOverSnd.Stop ();
			break;
		}
	}

	IEnumerator InitSprings(float delay)
	{
		yield return new WaitForSeconds(delay);

		Transform pie = Instantiate (Spring, springPT.transform.position, Quaternion.identity);

		if (GameVariables.Instance.isGame) 
		{
			StartCoroutine (InitSprings (3f));
		}
	}

	IEnumerator CreateFires(float delay)
	{
		yield return new WaitForSeconds(delay);

		int ranNum = Random.Range (0, pointArray.Length);

		Transform pt = pointArray [ranNum];

		Transform fire = Instantiate (FireSecond, pt.transform.position, Quaternion.identity);
		fireArray.Add (fire);
		if (isHammerTime) {
			Animator anim = fire.gameObject.GetComponent<Animator> ();
			anim.SetBool ("isHammer",true);
		}
		if (GameVariables.Instance.isGame) 
		{
			StartCoroutine (CreateFires (5f));
		}
	}

	IEnumerator PrincessPlatformFallDown(float delay)
	{
		yield return new WaitForSeconds(delay);

		removablePlatform.gameObject.SetActive (false);
		finalPoint.gameObject.SetActive (true);

		Rigidbody2D rb = fallPlatform.gameObject.GetComponent<Rigidbody2D> ();
		rb.isKinematic = false;

		StartCoroutine(PlayFinalSound (2f));
	}

	IEnumerator MarioFinalPosition(float delay)
	{
		yield return new WaitForSeconds(delay);

		StartCoroutine(PrincessPlatformFallDown(PlaySound ("KongFall")));
	}

	IEnumerator PlayFinalSound(float delay)
	{
		yield return new WaitForSeconds(delay);

		MarioItem.transform.position = marioTopPoint.transform.position;

		MarioKretanje mScript = MarioItem.gameObject.GetComponent<MarioKretanje> ();
		mScript.Flip (-1.3f);
		StartCoroutine (GotoMiddle (PlaySound ("FinalWin")));
	}

	IEnumerator GotoMiddle(float delay)
	{
		yield return new WaitForSeconds(delay);
		GameVariables.Instance.IncreaseLevel ();
		GameVariables.Instance.LoadScene ("MiddleScene");
	}

	public void FireHammerTime()
	{

		foreach(Transform fireItem in fireArray)
		{
			Transform trs = (Transform)fireItem;
			Animator anim = trs.gameObject.GetComponent<Animator> ();
			anim.SetBool ("isHammer",true);
		}
		isHammerTime = true;
	}

	public void FireHammerTimeOff()
	{

		foreach(Transform fireItem in fireArray)
		{
			Transform trs = (Transform)fireItem;
			if (trs != null) 
			{
				Animator anim = trs.gameObject.GetComponent<Animator> ();
				anim.SetBool ("isHammer", false);
			}

		}
		isHammerTime = false;
	}

	private void DisableAllObjects()
	{

		foreach (Transform item in inGameObjects.transform) {
			
			Destroy (item.gameObject);
		}

	}

}
