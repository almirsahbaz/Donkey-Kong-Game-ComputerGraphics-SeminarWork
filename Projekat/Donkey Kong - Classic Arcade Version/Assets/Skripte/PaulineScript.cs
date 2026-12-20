using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PaulineScript : MonoBehaviour {

	public GameObject princess;
	public GameObject player;
	private Animator myAnimator;
	private bool isWalking;
	private GameObject txtLabel;

	private GameObject heart;
	private GameObject heartBroken;
	private bool showHeart;

	private int sideFace = 0;

	void Start () {

		myAnimator = princess.GetComponent<Animator> ();

        txtLabel = GameObject.Find("Canvas/HelpPicture");
        //txtLabel.SetActive(false);

		heart = GameObject.Find ("FullHeart");
		heart.SetActive (false);

		heartBroken = GameObject.Find ("HeartBroken");
		heartBroken.SetActive (false);

		StartCoroutine (RunPauline (3));
	}
	
	// Update is called once per frame
	void Update () {

		if (!GameVariables.Instance.isGame) 
		{
			myAnimator.SetBool ("princessHelp", false);
			myAnimator.SetBool ("helpLeft", false);
            //txtLabel.SetActive(false);
		}
		if (GameVariables.Instance.isWin) 
		{
			if (!heartBroken.activeSelf) 
			{
				heart.SetActive (true);
			}
		}
	}

	public void HidePauline()
	{
		princess.SetActive (false);
		heart.SetActive (false);
		heartBroken.SetActive (true);

	}

	IEnumerator RunPauline(float delay)
	{
		
		yield return new WaitForSeconds (delay);

		if (GameVariables.Instance.isGame) 
		{
			if (GameVariables.Instance.currentLevel < 4) 
			{
				if (!isWalking) {
					myAnimator.SetBool ("princessHelp", true);//pWalk
					isWalking = true;

					//txtLabel.SetActive(true);
				} else {
					myAnimator.SetBool ("princessHelp", false);
					isWalking = false;
					// txtLabel.SetActive(false);
				

				}
			} else {
				if (!isWalking) 
				{
					Flip ();
					isWalking = true;
				} else {
					isWalking = false;

					if (sideFace == -1) 
					{
						myAnimator.SetBool ("helpLeft", false);

					} else {

						myAnimator.SetBool ("princessHelp", false);

					}
				}
			}
		}

			StartCoroutine (RunPauline (3));

	}

	private void Flip ()
	{
		 
		Vector2 scale = princess.transform.localScale;
		if (scale.x >= 1&&sideFace==0) {
			myAnimator.SetBool ("helpLeft", true);
			sideFace = -1;
		} else {
			sideFace = 0;
			myAnimator.SetBool ("princessHelp", true);
		}

		princess.transform.localScale = scale;


	}


}
