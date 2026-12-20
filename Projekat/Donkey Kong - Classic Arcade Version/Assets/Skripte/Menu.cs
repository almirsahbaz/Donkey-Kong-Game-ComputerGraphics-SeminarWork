
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour {

	public void LoadScene (string scenename){

		SceneManager.LoadScene (scenename);
       //Debug.Log("test  "+ scenename);
        Debug.Log(GameVariables.Instance.Player);
    }
}
