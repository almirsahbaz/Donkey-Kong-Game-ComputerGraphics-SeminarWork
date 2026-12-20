using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiddleScene : MonoBehaviour {

	public Transform kong1;
	public Transform kong2;
	public Transform kong3;
    public Transform kong4;

    public Text text1;
	public Text text2;
	public Text text3;
    public Text text4;
    public Text text5;

    public AudioSource middleSound;
	// Use this for initialization
	void Start () {

		middleSound.Play ();
		StartCoroutine (GotoNextScene (middleSound.clip.length));
		switch (GameVariables.Instance.currentLevel) 
		{

		case 1:
			text3.gameObject.SetActive (false);
			text4.gameObject.SetActive (false);
            text5.gameObject.SetActive(false);
            kong2.gameObject.SetActive (false);
			kong3.gameObject.SetActive (false);
            kong4.gameObject.SetActive(false);
            break;
		case 2:
			kong3.gameObject.SetActive (false);
            kong4.gameObject.SetActive(false);
            text4.gameObject.SetActive(false);
            text5.gameObject.SetActive(false);
                break;
          case 3:
                kong4.gameObject.SetActive(false);
                text5.gameObject.SetActive(false);
                break;
		case 5:
			text3.gameObject.SetActive (false);
			text4.gameObject.SetActive (false);
			text5.gameObject.SetActive(false);
			kong2.gameObject.SetActive (false);
			kong3.gameObject.SetActive (false);
			kong4.gameObject.SetActive(false);
			break;

        }
			
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	IEnumerator GotoNextScene(float delay)
	{
		yield return new WaitForSeconds (delay);

		if (!GameVariables.Instance.isWin) 
		{
			//GameVariables.Instance.DecreasePlayerLife ();
		}

		GameVariables.Instance.SetDefault ();
		GameVariables.Instance.LoadScene (GameVariables.Instance.GetSceneByLevel());
	}
}
