using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KongRageScript : MonoBehaviour {

	// Use this for initialization
	void Start () 
	{
		if (this.gameObject.activeSelf) {


		}
	}

	// Update is called once per frame
	void Update () {
		
	}

	public void CallEnd()
	{
		StartCoroutine (GoToGame ());
	}

	IEnumerator GoToGame()
	{
		yield return new WaitForSeconds (2f);

		GameVariables.Instance.LoadScene("MiddleScene");
	}

}
