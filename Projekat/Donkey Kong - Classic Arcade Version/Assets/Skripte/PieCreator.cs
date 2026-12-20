using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieCreator : MonoBehaviour 
{
	private float creationTime = 8f;

	private Transform[] pointArray;

	public Transform piePoints;
	public Transform Pie;


	// Use this for initialization
	void Start () 
	{

		pointArray = new Transform[4];

		string[] ptStr = new string[]{"PiePoint1","PiePoint2","PiePoint3","PiePoint4"};
		int counter = 0;
		foreach (string str in ptStr) 
		{
			Transform newTransform = piePoints.Find (str);
			pointArray[counter] = newTransform;

			counter++;
		}



		StartCoroutine (PieInstantiation (1f));


	}

	void Update () 
	{
		
	}

	IEnumerator PieInstantiation(float delay)
	{
		yield return new WaitForSeconds (delay);

		Transform randomPoint = pointArray [Random.Range (0, 4)];

		Transform pie = Instantiate (Pie, randomPoint.transform.position, Quaternion.identity);
		PieScript pieScript = (PieScript)pie.gameObject.GetComponent<PieScript> ();
		pieScript.pointArray = new Transform[4];
		System.Array.Copy (pointArray, 0, pieScript.pointArray, 0, 4);

		StartCoroutine (PieInstantiation (creationTime));

		 
	}



}
